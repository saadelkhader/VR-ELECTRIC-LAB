using UnityEngine;
using TMPro;
using VRElectricLab.Core;
using VRElectricLab.Electric;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Affiche les mesures du circuit (tension, courant, résistance, puissance)
    /// sur un Canvas World Space qui fait face à la caméra VR.
    /// </summary>
    public class MeasurementHUD : MonoBehaviour
    {
        [Header("Textes de mesure")]
        [SerializeField] private TextMeshProUGUI voltageText;
        [SerializeField] private TextMeshProUGUI currentText;
        [SerializeField] private TextMeshProUGUI resistanceText;
        [SerializeField] private TextMeshProUGUI powerText;
        [SerializeField] private TextMeshProUGUI circuitStatusText;

        [Header("Avertissements")]
        [SerializeField] private GameObject shortCircuitWarning;
        [SerializeField] private GameObject openCircuitWarning;

        [Header("Canvas")]
        [SerializeField] private Canvas hudCanvas;

        // Couleurs d'état.
        private static readonly Color CouleurOk = new Color(0.2f, 0.9f, 0.2f);
        private static readonly Color CouleurErreur = new Color(0.9f, 0.2f, 0.2f);

        // Caméra VR mise en cache (pas de Camera.main par frame).
        private Camera cameraVR;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Met en cache la caméra et s'abonne à la résolution du circuit.</summary>
        private void Awake()
        {
            cameraVR = Camera.main;
            EventBus.Instance.Subscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDestroy()
        {
            EventBus.Instance.Unsubscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Oriente le HUD vers la caméra VR (effet billboard).</summary>
        private void Update()
        {
            if (cameraVR == null) return;

            transform.LookAt(
                transform.position + cameraVR.transform.rotation * Vector3.forward,
                cameraVR.transform.rotation * Vector3.up);
        }

        // ─── Mise à jour de l'affichage ──────────────────────────────────────────

        /// <summary>Reçoit le résultat de résolution et rafraîchit l'affichage.</summary>
        private void OnCircuitSolved(CircuitSolved evt)
        {
            UpdateDisplay(evt.Result);
        }

        /// <summary>Met à jour tous les textes, les avertissements et les couleurs.</summary>
        public void UpdateDisplay(CircuitResult result)
        {
            if (voltageText != null) voltageText.text = FormatValue(result.TotalVoltage, "V");
            if (currentText != null) currentText.text = FormatValue(result.TotalCurrent, "A");
            if (resistanceText != null) resistanceText.text = FormatValue(result.TotalResistance, "Ω");
            if (powerText != null) powerText.text = FormatValue(result.TotalVoltage * result.TotalCurrent, "W");

            // Avertissements.
            if (shortCircuitWarning != null) shortCircuitWarning.SetActive(result.IsShortCircuit);
            if (openCircuitWarning != null) openCircuitWarning.SetActive(result.IsOpen);

            // Statut + couleur.
            bool erreur = result.IsShortCircuit || result.IsOpen || !result.IsComplete;
            if (circuitStatusText != null)
            {
                if (result.IsShortCircuit) circuitStatusText.text = "COURT-CIRCUIT";
                else if (result.IsOpen)    circuitStatusText.text = "CIRCUIT OUVERT";
                else                       circuitStatusText.text = "CIRCUIT OK";

                circuitStatusText.color = erreur ? CouleurErreur : CouleurOk;
            }
        }

        // ─── Formatage ───────────────────────────────────────────────────────────

        /// <summary>
        /// Formate une valeur avec préfixe k (>1000) ou m (&lt;0.001),
        /// sinon 3 décimales, suivie de l'unité.
        /// </summary>
        public string FormatValue(float val, string unit)
        {
            float abs = Mathf.Abs(val);

            if (abs >= 1000f)
                return $"{val / 1000f:F3} k{unit}";

            if (abs > 0f && abs < 0.001f)
                return $"{val * 1000f:F3} m{unit}";

            return $"{val:F3} {unit}";
        }
    }
}
