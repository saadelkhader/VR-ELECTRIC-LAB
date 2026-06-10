using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Extrémité d'un fil électrique (fiche / pince crocodile).
    /// Saisissable en VR ; se snappe automatiquement au ConnectionPort le plus
    /// proche lorsqu'elle est relâchée à portée.
    /// </summary>
    public class WireEndpoint : XRGrabInteractable
    {
        [Header("Fil")]
        [SerializeField] private Wire parentWire;

        [SerializeField, Tooltip("Renderer de la fiche pour le retour visuel")]
        private MeshRenderer endpointRenderer;

        [SerializeField, Tooltip("Rayon de recherche d'un port au relâchement (m)")]
        private float snapRadius = 0.05f;

        // ─── Propriétés ──────────────────────────────────────────────────────────

        /// <summary>Fil auquel cette extrémité appartient.</summary>
        public Wire ParentWire
        {
            get => parentWire;
            set => parentWire = value;
        }

        /// <summary>Port sur lequel l'extrémité est snappée (null si libre).</summary>
        public ConnectionPort SnappedPort { get; set; }

        /// <summary>Vrai si l'extrémité est branchée sur un port.</summary>
        public bool IsSnapped => SnappedPort != null;

        /// <summary>L'autre extrémité du même fil.</summary>
        public WireEndpoint OtherEnd
        {
            get
            {
                if (parentWire == null) return null;
                return this == parentWire.EndpointA ? parentWire.EndpointB : parentWire.EndpointA;
            }
        }

        // ─── Renderer ────────────────────────────────────────────────────────────

        /// <summary>Renderer de la fiche (accès pour le retour visuel).</summary>
        public MeshRenderer EndpointRenderer => endpointRenderer;

        // ─── Interaction VR ──────────────────────────────────────────────────────

        /// <summary>À la saisie : se détache du port si elle y était snappée.</summary>
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);

            if (IsSnapped)
                SnappedPort.OnWireRemoved(this);
        }

        /// <summary>
        /// Au relâchement : cherche le ConnectionPort libre le plus proche dans
        /// le rayon de snap et s'y connecte ; sinon reste libre.
        /// </summary>
        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);

            ConnectionPort portProche = TrouverPortProche();
            if (portProche != null)
                portProche.OnWireSnapped(this);
        }

        // ─── Snap ────────────────────────────────────────────────────────────────

        /// <summary>Cherche le ConnectionPort libre le plus proche dans snapRadius.</summary>
        private ConnectionPort TrouverPortProche()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, snapRadius);
            float distMin = float.MaxValue;
            ConnectionPort portProche = null;

            foreach (Collider hit in hits)
            {
                ConnectionPort port = hit.GetComponent<ConnectionPort>();
                if (port == null || port.IsOccupied) continue;

                float dist = Vector3.Distance(transform.position, port.transform.position);
                if (dist < distMin)
                {
                    distMin = dist;
                    portProche = port;
                }
            }
            return portProche;
        }
    }
}
