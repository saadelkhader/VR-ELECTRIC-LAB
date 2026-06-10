using UnityEngine;
using TMPro;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Ampèremètre — mesure le courant. Se branche EN SÉRIE dans le circuit.
    /// Résistance interne très faible pour ne pas perturber la mesure.
    /// </summary>
    public class Ammeter : ElectricComponent
    {
        [Header("Affichage")]
        [SerializeField] private TextMeshProUGUI displayText;
        [SerializeField, Tooltip("Aiguille animée du cadran")]
        private Transform needle;
        [SerializeField, Tooltip("Facteur de conversion courant → degrés de rotation")]
        private float scaleFactor = 30f;

        /// <summary>Dernière valeur de courant mesurée (A).</summary>
        public float CourantMesure { get; private set; }

        /// <summary>Résistance interne très faible.</summary>
        public override float Resistance => 0.001f;
        public override string ComponentName => "Ampèremètre";
        public override ComponentType Type => ComponentType.Ammeter;

        /// <summary>Affiche le courant et oriente l'aiguille en conséquence.</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            CourantMesure = current;

            if (displayText != null)
                displayText.text = current.ToString("F3") + " A";

            if (needle != null)
                needle.localRotation = Quaternion.Euler(0f, 0f, current * scaleFactor);
        }

        /// <summary>Remet l'affichage et l'aiguille à zéro.</summary>
        public override void ResetComponent()
        {
            CourantMesure = 0f;
            if (displayText != null) displayText.text = "0.000 A";
            if (needle != null) needle.localRotation = Quaternion.identity;
        }
    }
}
