using UnityEngine;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Bobine (inductance). Pour le MVP, se comporte comme une simple résistance
    /// (résistance du fil de bobinage). Affiche un champ magnétique via particules.
    /// </summary>
    public class Coil : ElectricComponent
    {
        [Header("Bobine")]
        [SerializeField, Tooltip("Inductance en Henry")]
        private float inductance = 0.01f;

        [SerializeField, Tooltip("Résistance du fil de la bobine en ohms")]
        private float wireResistance = 10f;

        [Header("Effet visuel")]
        [SerializeField, Tooltip("Système de particules du champ magnétique")]
        private ParticleSystem champMagnetique;
        [SerializeField, Tooltip("Courant minimal pour activer l'effet (A)")]
        private float seuilActivation = 0.001f;

        /// <summary>Inductance en Henry.</summary>
        public float Inductance => inductance;

        /// <summary>MVP : résistance équivalente = résistance du bobinage.</summary>
        public override float Resistance => wireResistance;
        public override string ComponentName => "Bobine";
        public override ComponentType Type => ComponentType.Coil;

        /// <summary>Active ou coupe l'effet de champ magnétique selon le courant.</summary>
        public override void OnCircuitUpdated(float voltage, float current)
        {
            ActiverChamp(Mathf.Abs(current) >= seuilActivation);
        }

        /// <summary>Coupe l'effet visuel lors d'une réinitialisation.</summary>
        public override void ResetComponent()
        {
            ActiverChamp(false);
        }

        /// <summary>Démarre ou arrête le système de particules.</summary>
        private void ActiverChamp(bool actif)
        {
            if (champMagnetique == null) return;

            if (actif && !champMagnetique.isPlaying)
                champMagnetique.Play();
            else if (!actif && champMagnetique.isPlaying)
                champMagnetique.Stop();
        }
    }
}
