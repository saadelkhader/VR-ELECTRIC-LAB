using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using VRElectricLab.Core;
using VRElectricLab.Electric;

namespace VRElectricLab.Components
{
    /// <summary>Type d'un composant électrique de la simulation.</summary>
    public enum ComponentType
    {
        Battery,
        Resistor,
        Lamp,
        Switch,
        Ammeter,
        Voltmeter,
        Coil,
        Capacitor,
        Wire
    }

    /// <summary>
    /// Classe de base abstraite pour tous les composants électriques.
    /// Hérite de XRGrabInteractable : chaque composant est saisissable en VR.
    /// </summary>
    public abstract class ElectricComponent : XRGrabInteractable
    {
        // ─── Propriétés abstraites ───────────────────────────────────────────────

        /// <summary>Résistance caractéristique du composant en Ohms.</summary>
        public abstract float Resistance { get; }

        /// <summary>Nom lisible du composant (affichage pédagogique).</summary>
        public abstract string ComponentName { get; }

        /// <summary>Type du composant.</summary>
        public abstract ComponentType Type { get; }

        // ─── Propriétés communes ─────────────────────────────────────────────────

        [Header("Composant électrique")]
        [SerializeField] private List<CircuitNode> terminals = new List<CircuitNode>();

        /// <summary>Bornes (nœuds) du composant.</summary>
        public List<CircuitNode> Terminals => terminals;

        /// <summary>Vrai si le composant fait partie d'un circuit fermé.</summary>
        public bool IsInCircuit { get; set; }

        /// <summary>Vrai si le composant est actuellement en surbrillance pédagogique.</summary>
        public bool IsHighlighted { get; private set; }

        [SerializeField] private MeshRenderer componentRenderer;

        /// <summary>Renderer principal du composant.</summary>
        public MeshRenderer ComponentRenderer => componentRenderer;

        // ─── Cache de surbrillance ───────────────────────────────────────────────

        private MaterialPropertyBlock propBlock;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly string EmissionKeyword = "_EMISSION";

        // ─── Méthodes abstraites ─────────────────────────────────────────────────

        /// <summary>Appelé après chaque résolution du circuit pour mettre à jour l'état.</summary>
        public abstract void OnCircuitUpdated(float voltage, float current);

        /// <summary>Réinitialise le composant à son état de départ.</summary>
        public abstract void ResetComponent();

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Initialise les bornes depuis les CircuitNode enfants et le cache de rendu.</summary>
        protected override void Awake()
        {
            base.Awake();

            if (terminals == null || terminals.Count == 0)
            {
                terminals = new List<CircuitNode>();
                terminals.AddRange(GetComponentsInChildren<CircuitNode>());
            }

            if (componentRenderer == null)
                componentRenderer = GetComponentInChildren<MeshRenderer>();

            propBlock = new MaterialPropertyBlock();
        }

        // ─── Surbrillance pédagogique ────────────────────────────────────────────

        /// <summary>Applique une surbrillance colorée (mode apprentissage).</summary>
        public void Highlight(Color color)
        {
            IsHighlighted = true;
            if (componentRenderer == null) return;

            componentRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(EmissionColor, color);
            componentRenderer.SetPropertyBlock(propBlock);
            componentRenderer.material.EnableKeyword(EmissionKeyword);
        }

        /// <summary>Retire la surbrillance pédagogique.</summary>
        public void RemoveHighlight()
        {
            IsHighlighted = false;
            if (componentRenderer == null) return;

            componentRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(EmissionColor, Color.black);
            componentRenderer.SetPropertyBlock(propBlock);
            componentRenderer.material.DisableKeyword(EmissionKeyword);
        }

        // ─── Interaction XR ──────────────────────────────────────────────────────

        /// <summary>Notifie le bus quand le composant est sélectionné en VR.</summary>
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            EventBus.Instance.Publish(new ComponentSelected(this));
        }
    }
}
