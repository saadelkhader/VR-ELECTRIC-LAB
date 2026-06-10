using UnityEngine;
using TMPro;

namespace VRElectricLab.Components
{
    /// <summary>Couleur d'anneau du code des résistances.</summary>
    public enum ResistorBand
    {
        Noir,    // 0
        Marron,  // 1
        Rouge,   // 2
        Orange,  // 3
        Jaune,   // 4
        Vert,    // 5
        Bleu,    // 6
        Violet,  // 7
        Gris,    // 8
        Blanc    // 9
    }

    /// <summary>
    /// Résistance — composant passif dissipant de la puissance par effet Joule.
    /// </summary>
    public class Resistor : ElectricComponent
    {
        [Header("Résistance")]
        [SerializeField, Tooltip("Valeur de la résistance en ohms")]
        private float resistanceValue = 100f;

        [SerializeField, Tooltip("Anneau de couleur (code des résistances)")]
        private ResistorBand colorBand = ResistorBand.Marron;

        [Header("Affichage VR")]
        [SerializeField, Tooltip("Étiquette flottante affichant la valeur en ohms")]
        private TextMeshPro tooltipLabel;

        /// <summary>Puissance actuellement dissipée par la résistance (W).</summary>
        public float PuissanceDissipee { get; private set; }

        public override float Resistance => resistanceValue;
        public override string ComponentName => "Résistance";
        public override ComponentType Type => ComponentType.Resistor;

        /// <summary>Anneau de couleur (code des résistances).</summary>
        public ResistorBand ColorBand => colorBand;

        /// <summary>Affiche la valeur en ohms dès le démarrage.</summary>
        protected override void Awake()
        {
            base.Awake();
            AfficherInfos(0f);
        }

        /// <summary>Calcule et affiche la puissance dissipée P = R·I².</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            PuissanceDissipee = resistanceValue * current * current;
            AfficherInfos(PuissanceDissipee);
        }

        /// <summary>Réinitialise l'affichage de puissance.</summary>
        public override void ResetComponent()
        {
            PuissanceDissipee = 0f;
            AfficherInfos(0f);
        }

        /// <summary>Met à jour l'étiquette VR : valeur en ohms + puissance dissipée.</summary>
        private void AfficherInfos(float puissance)
        {
            if (tooltipLabel == null) return;
            tooltipLabel.text = $"{resistanceValue:0} Ω\n{puissance:F2} W";
        }
    }
}
