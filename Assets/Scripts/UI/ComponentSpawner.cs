using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using VRElectricLab.Components;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Permet d'ajouter de nouveaux composants électriques en cours d'utilisation.
    /// Clone un composant « modèle » déjà configuré (script + bornes + auto-wirer)
    /// pour que la copie soit immédiatement fonctionnelle dans le circuit.
    ///
    /// Utilisé par le menu de réglages (bouton sur le contrôleur VR).
    /// </summary>
    public class ComponentSpawner : MonoBehaviour
    {
        /// <summary>Un modèle de composant clonable + son libellé pour le menu.</summary>
        [System.Serializable]
        public class SpawnEntry
        {
            [Tooltip("Nom affiché dans le menu (ex. 'Lampe', 'Batterie')")]
            public string label;
            [Tooltip("Composant déjà configuré dans la scène, servant de modèle à cloner")]
            public ElectricComponent template;
        }

        [Header("Composants disponibles à la création")]
        [SerializeField] private List<SpawnEntry> entries = new List<SpawnEntry>();

        [Header("Placement")]
        [Tooltip("Point où apparaissent les nouveaux composants (ex. centre de la table)")]
        [SerializeField] private Transform spawnPoint;
        [Tooltip("Décalage aléatoire pour éviter que les copies se superposent (m)")]
        [SerializeField] private float scatterRadius = 0.15f;

        [Header("Auto-découverte (si entries vide)")]
        [Tooltip("Si aucune entrée n'est assignée, cherche automatiquement un modèle de chaque type dans la scène au démarrage")]
        [SerializeField] private bool autoFindTemplates = true;

        /// <summary>Au démarrage, remplit les entrées automatiquement si elles sont vides.</summary>
        private void Awake()
        {
            if (autoFindTemplates && entries.Count == 0)
                DecouvrirModeles();
        }

        /// <summary>Cherche un composant de chaque type principal dans la scène comme modèle.</summary>
        private void DecouvrirModeles()
        {
            AjouterSiTrouve<Battery>("Batterie");
            AjouterSiTrouve<Resistor>("Résistance");
            AjouterSiTrouve<Lamp>("Lampe");
            AjouterSiTrouve<Switch>("Interrupteur");
            AjouterSiTrouve<Ammeter>("Ampèremètre");
            AjouterSiTrouve<Voltmeter>("Voltmètre");
        }

        /// <summary>Ajoute le premier composant trouvé du type T comme modèle.</summary>
        private void AjouterSiTrouve<T>(string label) where T : ElectricComponent
        {
            T modele = Object.FindAnyObjectByType<T>();
            if (modele != null)
                entries.Add(new SpawnEntry { label = label, template = modele });
        }

        [Header("Test clavier (PC)")]
        [Tooltip("Touches 1..6 pour créer chaque composant (test sans casque)")]
        [SerializeField] private bool enableKeyboardSpawn = true;

        /// <summary>Accès en lecture aux entrées (pour construire le menu).</summary>
        public IReadOnlyList<SpawnEntry> Entries => entries;

        /// <summary>Raccourcis clavier 1..6 pour créer un composant (test PC).</summary>
        private void Update()
        {
            if (!enableKeyboardSpawn) return;
            var k = Keyboard.current;
            if (k == null) return;

            if (k.digit1Key.wasPressedThisFrame) Spawn(0);
            else if (k.digit2Key.wasPressedThisFrame) Spawn(1);
            else if (k.digit3Key.wasPressedThisFrame) Spawn(2);
            else if (k.digit4Key.wasPressedThisFrame) Spawn(3);
            else if (k.digit5Key.wasPressedThisFrame) Spawn(4);
            else if (k.digit6Key.wasPressedThisFrame) Spawn(5);
        }

        /// <summary>
        /// Crée une copie du composant d'index donné et la place au point de spawn.
        /// Retourne le GameObject créé, ou null si l'index est invalide.
        /// </summary>
        public GameObject Spawn(int index)
        {
            if (index < 0 || index >= entries.Count) return null;
            return SpawnTemplate(entries[index].template);
        }

        /// <summary>Crée une copie d'un composant par son libellé.</summary>
        public GameObject SpawnByLabel(string label)
        {
            foreach (var e in entries)
                if (e.label == label) return SpawnTemplate(e.template);
            return null;
        }

        /// <summary>Clone le modèle et le positionne (avec léger éparpillement).</summary>
        private GameObject SpawnTemplate(ElectricComponent template)
        {
            if (template == null)
            {
                Debug.LogWarning("[ComponentSpawner] Modèle non assigné.");
                return null;
            }

            Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
            Vector2 jitter = Random.insideUnitCircle * scatterRadius;
            pos += new Vector3(jitter.x, 0.05f, jitter.y);

            GameObject copie = Instantiate(template.gameObject, pos, template.transform.rotation);
            copie.name = template.name + "_Copy";

            // Le ComponentAutoWirer du clone re-câble ses bornes et s'enregistre
            // automatiquement dans CircuitEngine au démarrage du nouvel objet.
            return copie;
        }
    }
}
