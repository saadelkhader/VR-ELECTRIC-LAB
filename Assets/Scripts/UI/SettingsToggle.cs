using UnityEngine;
using UnityEngine.InputSystem;
using VRElectricLab.Components;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Affiche/masque le menu de réglages à la demande, pour qu'il ne gêne PAS
    /// la saisie des composants le reste du temps.
    ///
    ///  • PC      : touche Tab pour ouvrir/fermer + touches 1..6 pour ajouter un composant
    ///  • Casque  : un bouton du contrôleur (à brancher) ouvre/ferme le menu
    ///
    /// Le menu est masqué au démarrage. Quand fermé, aucun objet n'est devant la caméra.
    /// </summary>
    public class SettingsToggle : MonoBehaviour
    {
        [Header("Menu à afficher/masquer")]
        [Tooltip("Le GameObject racine du panneau de réglages (boutons, etc.)")]
        [SerializeField] private GameObject settingsPanel;

        [Header("Ouverture PC")]
        [SerializeField] private Key toggleKey = Key.Tab;

        [Header("Création de composants (1..6)")]
        [SerializeField] private ComponentSpawner spawner;
        [Tooltip("Les touches 1..6 ne créent un composant QUE si le menu est ouvert")]
        [SerializeField] private bool requireOpenToSpawn = true;

        private bool isOpen;

        private void Start()
        {
            if (spawner == null) spawner = Object.FindAnyObjectByType<ComponentSpawner>();
            isOpen = false;
            Apply();
        }

        private void Update()
        {
            var k = Keyboard.current;
            if (k == null) return;

            // Ouvre/ferme le menu.
            if (k[toggleKey].wasPressedThisFrame)
                Toggle();

            // Création de composants (seulement si le menu est ouvert, pour ne pas gêner).
            if (!requireOpenToSpawn || isOpen)
                GererTouchesSpawn(k);
        }

        /// <summary>Ouvre/ferme le menu de réglages.</summary>
        public void Toggle()
        {
            isOpen = !isOpen;
            Apply();
        }

        /// <summary>Force l'état ouvert/fermé.</summary>
        public void SetOpen(bool open)
        {
            isOpen = open;
            Apply();
        }

        private void Apply()
        {
            if (settingsPanel != null) settingsPanel.SetActive(isOpen);
        }

        /// <summary>Touches 1..6 : ajoute un composant via le spawner.</summary>
        private void GererTouchesSpawn(Keyboard k)
        {
            if (spawner == null) return;
            if (k.digit1Key.wasPressedThisFrame) spawner.Spawn(0);
            else if (k.digit2Key.wasPressedThisFrame) spawner.Spawn(1);
            else if (k.digit3Key.wasPressedThisFrame) spawner.Spawn(2);
            else if (k.digit4Key.wasPressedThisFrame) spawner.Spawn(3);
            else if (k.digit5Key.wasPressedThisFrame) spawner.Spawn(4);
            else if (k.digit6Key.wasPressedThisFrame) spawner.Spawn(5);
        }
    }
}
