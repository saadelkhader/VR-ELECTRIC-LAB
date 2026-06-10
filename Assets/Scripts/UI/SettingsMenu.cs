using UnityEngine;
using UnityEngine.InputSystem;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Menu de réglages attaché au contrôleur (poignet en VR).
    /// Le bouton « Réglages » est toujours visible ; un clic ouvre/ferme le panneau
    /// d'ajout de composants. En VR le panneau suit le contrôleur ; sur PC on peut
    /// l'ouvrir avec une touche pour tester.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        [Header("Panneau")]
        [Tooltip("Le panneau de menu (Canvas/GameObject) ouvert/fermé par le bouton")]
        [SerializeField] private GameObject menuPanel;
        [Tooltip("Affiché en permanence : la petite icône/bouton Réglages")]
        [SerializeField] private GameObject settingsButton;

        [Header("Ouverture")]
        [Tooltip("Touche PC pour ouvrir/fermer le menu (test sans casque)")]
        [SerializeField] private Key pcToggleKey = Key.Tab;
        [Tooltip("Ouvert au démarrage ?")]
        [SerializeField] private bool openOnStart = false;

        [Header("Spawn")]
        [SerializeField] private ComponentSpawner spawner;

        private bool isOpen;

        /// <summary>Initialise l'état du menu.</summary>
        private void Start()
        {
            isOpen = openOnStart;
            ApplyState();
        }

        /// <summary>Gère l'ouverture du menu via la touche PC (et plus tard le bouton VR).</summary>
        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[pcToggleKey].wasPressedThisFrame)
                Toggle();
        }

        // ─── API publique (branchée sur les boutons UI) ──────────────────────────

        /// <summary>Ouvre ou ferme le menu (appelé par le bouton Réglages).</summary>
        public void Toggle()
        {
            isOpen = !isOpen;
            ApplyState();
        }

        /// <summary>Ferme le menu.</summary>
        public void Close()
        {
            isOpen = false;
            ApplyState();
        }

        /// <summary>Crée le composant d'index donné (appelé par les boutons du menu).</summary>
        public void SpawnComponent(int index)
        {
            if (spawner != null) spawner.Spawn(index);
        }

        /// <summary>Crée un composant par son nom (Batterie, Lampe…).</summary>
        public void SpawnComponentByLabel(string label)
        {
            if (spawner != null) spawner.SpawnByLabel(label);
        }

        // ─── Interne ─────────────────────────────────────────────────────────────

        /// <summary>Applique l'état d'ouverture au panneau.</summary>
        private void ApplyState()
        {
            if (menuPanel != null) menuPanel.SetActive(isOpen);
            // Le bouton Réglages reste toujours visible.
            if (settingsButton != null) settingsButton.SetActive(true);
        }
    }
}
