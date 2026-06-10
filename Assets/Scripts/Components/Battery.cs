using UnityEngine;
using VRElectricLab.Electric;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Batterie — SOURCE de tension continue du circuit.
    /// Fournit une force électromotrice (emf) avec une résistance interne.
    /// Émet des particules + une lueur quand un courant circule.
    /// </summary>
    public class Battery : ElectricComponent
    {
        [Header("Batterie")]
        [SerializeField, Tooltip("Force électromotrice en volts")]
        private float emf = 9f;

        [SerializeField, Tooltip("Résistance interne en ohms")]
        private float internalResistance = 0.5f;

        [SerializeField, Tooltip("Courant de référence pour l'intensité de la lueur (A)")]
        private float maxCurrent = 0.5f;

        [Header("Bornes")]
        [SerializeField] private CircuitNode terminalPlus;
        [SerializeField] private CircuitNode terminalMinus;

        [Header("Feedback visuel")]
        [SerializeField] private MeshRenderer batteryBody;
        [SerializeField] private ParticleSystem currentParticles;
        [SerializeField] private Light batteryGlow;

        /// <summary>Borne positive de la batterie.</summary>
        public CircuitNode TerminalPlus => terminalPlus;

        /// <summary>Borne négative de la batterie.</summary>
        public CircuitNode TerminalMinus => terminalMinus;

        /// <summary>Tension aux bornes (égale à l'emf pour une source idéale).</summary>
        public float Voltage => emf;

        /// <summary>Résistance interne de la source.</summary>
        public override float Resistance => internalResistance;

        public override string ComponentName => "Batterie";
        public override ComponentType Type => ComponentType.Battery;

        /// <summary>Coupe les effets au démarrage.</summary>
        protected override void Awake()
        {
            base.Awake();
            if (batteryGlow != null) batteryGlow.enabled = false;
        }

        /// <summary>Active la lueur et les particules proportionnellement au courant débité.</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            float abs = Mathf.Abs(current);

            if (abs > 0.001f)
            {
                if (currentParticles != null && !currentParticles.isPlaying)
                    currentParticles.Play();

                if (batteryGlow != null)
                {
                    batteryGlow.enabled = true;
                    batteryGlow.intensity = Mathf.Lerp(0.2f, 1.5f, Mathf.Clamp01(abs / maxCurrent));
                }
            }
            else
            {
                if (currentParticles != null && currentParticles.isPlaying)
                    currentParticles.Stop();
                if (batteryGlow != null) batteryGlow.enabled = false;
            }
        }

        /// <summary>Coupe les effets visuels.</summary>
        public override void ResetComponent()
        {
            if (currentParticles != null) currentParticles.Stop();
            if (batteryGlow != null) batteryGlow.enabled = false;
        }
    }
}
