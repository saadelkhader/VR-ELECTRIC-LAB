using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using VRElectricLab.Core;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Interrupteur — ouvre ou ferme le circuit. Ouvert par défaut.
    /// Bascule à chaque sélection VR et anime un levier 3D.
    /// </summary>
    public class Switch : ElectricComponent
    {
        [Header("Interrupteur")]
        [SerializeField, Tooltip("Vrai = circuit ouvert (aucun courant)")]
        private bool isOpen = true;

        [Header("Animation")]
        [SerializeField, Tooltip("Animator du levier (paramètre bool 'IsOpen')")]
        private Animator leverAnimator;

        private static readonly int ParamIsOpen = Animator.StringToHash("IsOpen");

        /// <summary>Vrai si le circuit est ouvert (le courant ne passe pas).</summary>
        public bool IsOpen => isOpen;

        /// <summary>Ouvert : résistance infinie ; fermé : résistance quasi nulle.</summary>
        public override float Resistance => isOpen ? Mathf.Infinity : 0.001f;
        public override string ComponentName => "Interrupteur";
        public override ComponentType Type => ComponentType.Switch;

        /// <summary>Applique l'état visuel initial du levier.</summary>
        protected override void Awake()
        {
            base.Awake();
            AppliquerAnimation();
        }

        /// <summary>Bascule l'état à la sélection VR puis notifie le bus.</summary>
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args); // publie ComponentSelected
            Toggle();
        }

        /// <summary>Bascule ouvert/fermé, anime le levier et notifie le circuit.</summary>
        public void Toggle()
        {
            isOpen = !isOpen;
            AppliquerAnimation();
            EventBus.Instance.Publish(new CircuitChanged());
        }

        /// <summary>Interrupteur : aucune réaction à la résolution.</summary>
        public override void OnCircuitUpdated(float voltage, float current) { }

        /// <summary>Réinitialise l'interrupteur en position ouverte.</summary>
        public override void ResetComponent()
        {
            isOpen = true;
            AppliquerAnimation();
        }

        /// <summary>Met à jour le paramètre de l'Animator selon l'état.</summary>
        private void AppliquerAnimation()
        {
            if (leverAnimator != null)
                leverAnimator.SetBool(ParamIsOpen, isOpen);
        }
    }
}
