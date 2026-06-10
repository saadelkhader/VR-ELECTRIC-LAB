using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Components;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Point de connexion électrique (borne d'un composant).
    /// Maintient des connexions bidirectionnelles vers d'autres nœuds.
    /// Les valeurs Voltage/Current sont calculées par CircuitSolver.
    /// </summary>
    public class CircuitNode : MonoBehaviour
    {
        // ─── Identité ────────────────────────────────────────────────────────────

        [SerializeField] private string nodeId;

        /// <summary>Identifiant unique du nœud (GUID auto-généré).</summary>
        public string NodeId => nodeId;

        // ─── Grandeurs électriques ───────────────────────────────────────────────

        /// <summary>Tension au nœud en Volts (calculée par CircuitSolver).</summary>
        public float Voltage { get; set; }

        /// <summary>Courant au nœud en Ampères (calculé par CircuitSolver).</summary>
        public float Current { get; set; }

        // ─── Topologie ───────────────────────────────────────────────────────────

        [SerializeField] private List<CircuitNode> connectedNodes = new List<CircuitNode>();

        /// <summary>Liste des nœuds connectés à celui-ci.</summary>
        public List<CircuitNode> ConnectedNodes => connectedNodes;

        // ─── Composant parent ────────────────────────────────────────────────────

        [SerializeField] private ElectricComponent parentComponent;

        /// <summary>Composant électrique auquel appartient ce nœud.</summary>
        public ElectricComponent ParentComponent => parentComponent;

        [SerializeField] private bool isPositiveTerminal;

        /// <summary>Vrai si ce nœud est la borne positive du composant.</summary>
        public bool IsPositiveTerminal => isPositiveTerminal;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Génère le GUID si absent et tente de retrouver le composant parent.</summary>
        private void Awake()
        {
            if (string.IsNullOrEmpty(nodeId))
                nodeId = System.Guid.NewGuid().ToString();

            if (parentComponent == null)
                parentComponent = GetComponentInParent<ElectricComponent>();
        }

        // ─── Connexion / Déconnexion ─────────────────────────────────────────────

        /// <summary>Crée une connexion bidirectionnelle avec un autre nœud.</summary>
        public void ConnectTo(CircuitNode other)
        {
            if (other == null || other == this) return;

            if (!connectedNodes.Contains(other))
                connectedNodes.Add(other);

            if (!other.connectedNodes.Contains(this))
                other.connectedNodes.Add(this);
        }

        /// <summary>Supprime la connexion bidirectionnelle avec un autre nœud.</summary>
        public void DisconnectFrom(CircuitNode other)
        {
            if (other == null) return;

            connectedNodes.Remove(other);
            other.connectedNodes.Remove(this);
        }

        /// <summary>Déconnecte ce nœud de tous ses voisins (bidirectionnel).</summary>
        public void DisconnectAll()
        {
            // Copie défensive : on modifie les listes pendant l'itération.
            for (int i = connectedNodes.Count - 1; i >= 0; i--)
            {
                CircuitNode voisin = connectedNodes[i];
                if (voisin != null)
                    voisin.connectedNodes.Remove(this);
            }
            connectedNodes.Clear();
        }

        /// <summary>Retourne vrai si ce nœud est connecté au nœud donné.</summary>
        public bool IsConnectedTo(CircuitNode other)
        {
            return other != null && connectedNodes.Contains(other);
        }

        // ─── Visualisation éditeur ───────────────────────────────────────────────

        /// <summary>Dessine le nœud et ses connexions dans l'éditeur (Scene view).</summary>
        private void OnDrawGizmos()
        {
            // Sphère colorée selon la polarité de la borne.
            Gizmos.color = isPositiveTerminal ? Color.red : Color.blue;
            Gizmos.DrawSphere(transform.position, 0.01f);

            // Lignes vertes vers chaque nœud connecté.
            Gizmos.color = Color.green;
            if (connectedNodes == null) return;

            foreach (CircuitNode voisin in connectedNodes)
            {
                if (voisin != null)
                    Gizmos.DrawLine(transform.position, voisin.transform.position);
            }
        }
    }
}
