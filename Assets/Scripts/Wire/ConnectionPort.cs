using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using VRElectricLab.Electric;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Borne physique d'un composant (crocodile, jack, vis) modélisée par un socket VR.
    /// Hérite de XRSocketInteractor : accueille l'extrémité d'un fil (WireEndpoint).
    /// La connexion est déclenchée par le WireEndpoint via OnWireSnapped/OnWireRemoved.
    /// </summary>
    public class ConnectionPort : XRSocketInteractor
    {
        [Header("Borne électrique")]
        [SerializeField, Tooltip("Nœud électrique associé à cette borne")]
        private CircuitNode linkedNode;

        [SerializeField, Tooltip("Vrai = borne positive (+), faux = borne négative (-)")]
        private bool isPositive = true;

        [SerializeField, Tooltip("Renderer du port pour le retour visuel")]
        private MeshRenderer portRenderer;

        [SerializeField, Tooltip("Rayon de capture du fil en mètres")]
        private float snapRadius = 0.03f;

        // ─── Propriétés ──────────────────────────────────────────────────────────

        /// <summary>Nœud électrique associé à cette borne.</summary>
        public CircuitNode LinkedNode => linkedNode;

        /// <summary>Vrai si un fil est déjà connecté à cette borne.</summary>
        public bool IsOccupied { get; private set; }

        /// <summary>Vrai si c'est une borne positive.</summary>
        public bool IsPositive => isPositive;

        /// <summary>Couleur de repos de la borne : rouge (+) ou noir (-).</summary>
        public Color portColor => isPositive ? Color.red : Color.black;

        /// <summary>Rayon de capture du fil (m).</summary>
        public float SnapRadius => snapRadius;

        // ─── Cache de rendu ──────────────────────────────────────────────────────

        private static readonly Color CouleurConnecte = Color.green;
        private static readonly Color CouleurDisponible = Color.yellow;
        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Initialise le nœud, le cache de rendu et la couleur de repos.</summary>
        protected override void Awake()
        {
            base.Awake();
            if (linkedNode == null)
                linkedNode = GetComponent<CircuitNode>();

            propBlock = new MaterialPropertyBlock();
            AppliquerCouleur(portColor);
        }

        // ─── Règles d'interaction ────────────────────────────────────────────────

        /// <summary>Empêche le survol si la borne est déjà occupée.</summary>
        public override bool CanHover(IXRHoverInteractable interactable)
        {
            return base.CanHover(interactable) && !IsOccupied;
        }

        // ─── Connexion (pilotée par WireEndpoint) ────────────────────────────────

        /// <summary>Connecte une extrémité de fil à cette borne (délègue la liaison à WireManager).</summary>
        public void OnWireSnapped(WireEndpoint endpoint)
        {
            if (endpoint == null || IsOccupied) return;

            IsOccupied = true;
            AppliquerCouleur(CouleurConnecte);
            WireManager.Instance?.ConnectWire(endpoint, this);
        }

        /// <summary>Déconnecte l'extrémité de fil (délègue la séparation à WireManager).</summary>
        public void OnWireRemoved(WireEndpoint endpoint)
        {
            IsOccupied = false;
            AppliquerCouleur(portColor);

            if (endpoint != null)
                WireManager.Instance?.DisconnectWire(endpoint, this);
        }

        // ─── Pédagogie ───────────────────────────────────────────────────────────

        /// <summary>Met la borne en évidence (mode apprentissage) si elle est libre.</summary>
        public void HighlightAvailable()
        {
            if (!IsOccupied)
                AppliquerCouleur(CouleurDisponible);
        }

        /// <summary>Restaure la couleur de repos de la borne.</summary>
        public void RemoveHighlight()
        {
            AppliquerCouleur(IsOccupied ? CouleurConnecte : portColor);
        }

        // ─── Rendu interne ───────────────────────────────────────────────────────

        /// <summary>Applique une couleur sur le renderer du port.</summary>
        private void AppliquerCouleur(Color couleur)
        {
            if (portRenderer == null) return;
            portRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColor, couleur);
            portRenderer.SetPropertyBlock(propBlock);
        }
    }
}
