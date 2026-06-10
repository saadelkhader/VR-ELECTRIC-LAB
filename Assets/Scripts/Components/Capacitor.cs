using UnityEngine;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Condensateur. Pour le MVP, modélisé par une résistance équivalente.
    /// Affiche un niveau de charge et explose au-delà de la tension maximale.
    /// </summary>
    public class Capacitor : ElectricComponent
    {
        [Header("Condensateur")]
        [SerializeField, Tooltip("Capacité en Farads")]
        private float capacitance = 0.001f;

        [SerializeField, Tooltip("Tension maximale supportée en volts")]
        private float maxVoltage = 25f;

        /// <summary>Niveau de charge normalisé (0 à 1).</summary>
        private float chargeLevel = 0f;

        [Header("Visuel de charge")]
        [SerializeField, Tooltip("Renderer dont la couleur indique la charge")]
        private Renderer chargeRenderer;

        [SerializeField, Tooltip("Effet de particules déclenché à la surtension")]
        private ParticleSystem explosionEffect;

        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private bool aExplose = false;

        /// <summary>Niveau de charge normalisé (0 à 1).</summary>
        public float ChargeLevel => chargeLevel;

        /// <summary>Capacité en Farads.</summary>
        public float Capacitance => capacitance;

        /// <summary>MVP : résistance équivalente.</summary>
        public override float Resistance => 10f;
        public override string ComponentName => "Condensateur";
        public override ComponentType Type => ComponentType.Capacitor;

        /// <summary>Initialise le cache de rendu.</summary>
        protected override void Awake()
        {
            base.Awake();
            propBlock = new MaterialPropertyBlock();
            MettreAJourVisuel();
        }

        /// <summary>Met à jour la charge et déclenche l'explosion en cas de surtension.</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            // Surtension : déclenchement unique de l'explosion.
            if (voltage > maxVoltage && !aExplose)
            {
                aExplose = true;
                if (explosionEffect != null) explosionEffect.Play();
                Debug.LogWarning($"[Capacitor] {name} a explosé (surtension : {voltage:F1} V).");
            }

            chargeLevel = Mathf.Clamp01(voltage / maxVoltage);
            MettreAJourVisuel();
        }

        /// <summary>Réinitialise la charge et l'état d'explosion.</summary>
        public override void ResetComponent()
        {
            chargeLevel = 0f;
            aExplose = false;
            MettreAJourVisuel();
        }

        /// <summary>Colore l'indicateur du vert (déchargé) au rouge (chargé).</summary>
        private void MettreAJourVisuel()
        {
            if (chargeRenderer == null) return;
            chargeRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColor, Color.Lerp(Color.green, Color.red, chargeLevel));
            chargeRenderer.SetPropertyBlock(propBlock);
        }
    }
}
