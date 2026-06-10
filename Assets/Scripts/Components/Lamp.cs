using System.Collections;
using UnityEngine;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Lampe — s'allume progressivement selon la tension reçue.
    /// Couleur orange chaud au démarrage → blanc chaud à pleine puissance.
    /// Grille (étincelles) en cas de surtension. R = U² / P.
    /// </summary>
    public class Lamp : ElectricComponent
    {
        [Header("Caractéristiques nominales")]
        [SerializeField, Tooltip("Tension nominale en volts")]
        private float ratedVoltage = 9f;

        [SerializeField, Tooltip("Puissance nominale en watts")]
        private float ratedPower = 1f;

        [Header("Rendu visuel")]
        [SerializeField] private Light bulbLight;
        [SerializeField] private MeshRenderer globeMesh;
        [SerializeField] private ParticleSystem sparkParticles;
        [SerializeField] private AudioSource buzSound;
        [SerializeField] private AudioClip burnOutSound;
        [SerializeField] private float maxIntensity = 2.5f;

        // Couleurs de filament.
        private static readonly Color ColdGlow = new Color(1f, 0.4f, 0.1f);   // orange au démarrage
        private static readonly Color HotGlow  = new Color(1f, 0.95f, 0.8f);  // blanc chaud pleine puissance
        private static readonly Color EmissiveTint = new Color(1f, 0.9f, 0.6f);

        private MaterialPropertyBlock propBlock;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

        private float currentBrightness = 0f;
        private float targetBrightness = 0f;

        /// <summary>Vrai tant que la lampe n'a pas grillé.</summary>
        public bool IsOn { get; private set; } = true;

        /// <summary>Vrai si la lampe a grillé.</summary>
        public bool IsBurned { get; private set; } = false;

        /// <summary>Luminosité courante lissée [0..1] (pour debug / pédagogie).</summary>
        public float CurrentBrightness => currentBrightness;

        /// <summary>Résistance déduite : R = U² / P (loi de Joule).</summary>
        public override float Resistance => (ratedVoltage * ratedVoltage) / ratedPower;
        public override string ComponentName => "Lampe";
        public override ComponentType Type => ComponentType.Lamp;

        /// <summary>Initialise le cache de rendu et éteint la lampe.</summary>
        protected override void Awake()
        {
            base.Awake();
            propBlock = new MaterialPropertyBlock();
            if (bulbLight != null) bulbLight.enabled = false;
            AppliquerEmission(0f);
        }

        /// <summary>Définit la luminosité cible selon la tension ; grille en surtension.</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            if (IsBurned)
            {
                targetBrightness = 0f;
                return;
            }

            targetBrightness = Mathf.Clamp01(voltage / ratedVoltage);

            // Surtension → grille avec étincelles.
            if (voltage > ratedVoltage * 1.5f)
            {
                if (sparkParticles != null) sparkParticles.Play();
                StartCoroutine(BurnOut());
            }
        }

        /// <summary>Lisse la luminosité et met à jour lumière + émission chaque frame.</summary>
        private void Update()
        {
            currentBrightness = Mathf.Lerp(currentBrightness, targetBrightness, Time.deltaTime * 3f);

            if (bulbLight != null)
            {
                bulbLight.enabled = currentBrightness > 0.01f;
                bulbLight.intensity = currentBrightness * maxIntensity;
                bulbLight.color = Color.Lerp(ColdGlow, HotGlow, currentBrightness);
            }

            AppliquerEmission(currentBrightness);
        }

        /// <summary>Réinitialise une lampe grillée et l'éteint.</summary>
        public override void ResetComponent()
        {
            IsOn = true;
            IsBurned = false;
            targetBrightness = 0f;
            currentBrightness = 0f;
            if (bulbLight != null) bulbLight.enabled = false;
            if (sparkParticles != null) sparkParticles.Stop();
            AppliquerEmission(0f);
        }

        // ─── Effets ──────────────────────────────────────────────────────────────

        /// <summary>Grille la lampe après un court délai (étincelles puis extinction).</summary>
        private IEnumerator BurnOut()
        {
            if (IsBurned) yield break;
            IsOn = false;

            yield return new WaitForSeconds(0.5f);

            if (sparkParticles != null) sparkParticles.Stop();
            IsBurned = true;
            targetBrightness = 0f;

            // Globe noirci.
            if (globeMesh != null)
            {
                globeMesh.GetPropertyBlock(propBlock);
                propBlock.SetColor(BaseColorID, new Color(0.1f, 0.08f, 0.05f));
                propBlock.SetColor(EmissionColor, Color.black);
                globeMesh.SetPropertyBlock(propBlock);
            }

            if (burnOutSound != null)
                AudioSource.PlayClipAtPoint(burnOutSound, transform.position);

            Debug.LogWarning($"[Lamp] {name} a grillé (surtension).");
        }

        /// <summary>Applique l'émission du globe selon la luminosité [0..1].</summary>
        private void AppliquerEmission(float brightness)
        {
            if (globeMesh == null || propBlock == null) return;
            globeMesh.GetPropertyBlock(propBlock);
            propBlock.SetColor(EmissionColor, EmissiveTint * (2f * brightness));
            globeMesh.SetPropertyBlock(propBlock);
        }
    }
}
