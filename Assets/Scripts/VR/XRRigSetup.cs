using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace VRElectricLab.VR
{
    /// <summary>
    /// Configure le XR Origin pour Meta Quest au démarrage.
    /// Bascule en mode Desktop (souris/clavier) si aucun casque n'est détecté.
    /// </summary>
    public class XRRigSetup : MonoBehaviour
    {
        [Header("Références XR")]
        [SerializeField] private Transform xrOrigin;
        [SerializeField] private Camera xrCamera;
        [SerializeField] private ActionBasedController leftController;
        [SerializeField] private ActionBasedController rightController;
        [SerializeField] private TeleportationProvider teleportProvider;

        [Header("Fallback / Simulation")]
        [SerializeField, Tooltip("Rig de secours souris/clavier")]
        private GameObject desktopRig;
        [SerializeField, Tooltip("XR Device Simulator (objet de scène)")]
        private GameObject xrDeviceSimulator;

        /// <summary>Vrai si un casque VR est actif.</summary>
        public bool IsVRActive { get; private set; }

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Détecte la VR ; bascule en Desktop si aucun casque.</summary>
        private void Awake()
        {
            IsVRActive = XRSettings.isDeviceActive;

            if (!IsVRActive)
                SetupDesktopFallback();
            else
                ConfigureQuestSettings();
        }

        /// <summary>Configure le rendu Quest et active le simulateur si besoin.</summary>
        private void Start()
        {
            // Fixed Foveated Rendering / échelle de résolution des yeux.
            XRSettings.eyeTextureResolutionScale = 1.0f;

            // Active le XR Device Simulator en l'absence de casque.
            if (!IsVRActive && xrDeviceSimulator != null)
                xrDeviceSimulator.SetActive(true);
        }

        // ─── Configuration ───────────────────────────────────────────────────────

        /// <summary>Active le mode Desktop (souris + clavier) en l'absence de casque.</summary>
        public void SetupDesktopFallback()
        {
            Debug.Log("[XRRigSetup] Aucun casque détecté — mode Desktop (souris + WASD + clic gauche).");

            if (desktopRig != null)
                desktopRig.SetActive(true);

            // Désactive les contrôleurs VR pour éviter les conflits d'input.
            if (leftController != null) leftController.gameObject.SetActive(false);
            if (rightController != null) rightController.gameObject.SetActive(false);
        }

        /// <summary>Applique les réglages de performance recommandés pour Quest.</summary>
        public void ConfigureQuestSettings()
        {
            Application.targetFrameRate = 72;
            QualitySettings.vSyncCount = 0;

            Debug.Log("[XRRigSetup] Mode VR (Quest) — 72 FPS, vSync off.");
        }
    }
}
