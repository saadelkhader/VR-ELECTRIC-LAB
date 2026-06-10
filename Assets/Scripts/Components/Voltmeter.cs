using UnityEngine;
using TMPro;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Voltmètre — mesure la tension. Se branche EN PARALLÈLE sur un composant.
    /// Résistance interne très élevée (1 MΩ) pour ne pas dériver de courant.
    /// </summary>
    public class Voltmeter : ElectricComponent
    {
        [Header("Affichage")]
        [SerializeField] private TextMeshProUGUI displayText;
        [SerializeField, Tooltip("Aiguille animée du cadran")]
        private Transform needle;
        [SerializeField, Tooltip("Facteur de conversion tension → degrés de rotation")]
        private float scaleFactor = 10f;

        /// <summary>Dernière valeur de tension mesurée (V).</summary>
        public float TensionMesuree { get; private set; }

        /// <summary>Résistance interne très élevée = 1 MΩ.</summary>
        public override float Resistance => 1000000f;
        public override string ComponentName => "Voltmètre";
        public override ComponentType Type => ComponentType.Voltmeter;

        /// <summary>Affiche la tension et oriente l'aiguille en conséquence.</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            TensionMesuree = voltage;

            if (displayText != null)
                displayText.text = voltage.ToString("F2") + " V";

            if (needle != null)
                needle.localRotation = Quaternion.Euler(0f, 0f, voltage * scaleFactor);
        }

        /// <summary>Remet l'affichage et l'aiguille à zéro.</summary>
        public override void ResetComponent()
        {
            TensionMesuree = 0f;
            if (displayText != null) displayText.text = "0.00 V";
            if (needle != null) needle.localRotation = Quaternion.identity;
        }
    }
}
