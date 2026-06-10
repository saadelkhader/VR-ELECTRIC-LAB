using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Electric;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Gère la création, la connexion et la suppression des fils électriques.
    /// Singleton accessible globalement.
    /// </summary>
    public class WireManager : MonoBehaviour
    {
        // ─── Singleton ───────────────────────────────────────────────────────────

        public static WireManager Instance { get; private set; }

        // ─── Configuration ───────────────────────────────────────────────────────

        [Header("Pool de fils")]
        [SerializeField, Tooltip("Prefab Wire (avec LineRenderer et deux WireEndpoint)")]
        private GameObject wirePrefab;

        /// <summary>Fils actuellement présents dans la scène.</summary>
        public List<Wire> ActiveWires { get; private set; } = new List<Wire>();

        /// <summary>Nombre maximal de fils autorisés simultanément.</summary>
        public int MaxWires = 20;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Initialise le singleton.</summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>S'abonne au bus pour journaliser les changements de circuit.</summary>
        private void OnEnable()
        {
            EventBus.Instance.Subscribe<CircuitChanged>(OnCircuitChangedLog);
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<CircuitChanged>(OnCircuitChangedLog);
        }

        /// <summary>Nettoie le singleton à la destruction.</summary>
        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ─── Création ────────────────────────────────────────────────────────────

        /// <summary>
        /// Instancie un nouveau fil depuis le prefab, configure ses extrémités
        /// et l'ajoute à la liste des fils actifs.
        /// </summary>
        public Wire CreateWire()
        {
            if (wirePrefab == null)
            {
                Debug.LogError("[WireManager] wirePrefab non assigné.");
                return null;
            }

            if (ActiveWires.Count >= MaxWires)
            {
                Debug.LogWarning($"[WireManager] Limite de fils atteinte ({MaxWires}).");
                return null;
            }

            GameObject instance = Instantiate(wirePrefab);
            Wire wire = instance.GetComponent<Wire>();

            if (wire == null)
            {
                Debug.LogError("[WireManager] Le prefab ne contient pas de composant Wire.");
                Destroy(instance);
                return null;
            }

            // Les extrémités font partie du prefab ; on les rattache au fil parent.
            if (wire.EndpointA != null) wire.EndpointA.ParentWire = wire;
            if (wire.EndpointB != null) wire.EndpointB.ParentWire = wire;

            ActiveWires.Add(wire);
            return wire;
        }

        // ─── Connexion / Déconnexion ─────────────────────────────────────────────

        /// <summary>
        /// Connecte une extrémité de fil à un port : mémorise le port, relie le nœud
        /// du fil à celui du port, puis notifie le circuit.
        /// </summary>
        public void ConnectWire(WireEndpoint endpoint, ConnectionPort port)
        {
            if (endpoint == null || port == null) return;

            endpoint.SnappedPort = port;

            CircuitNode noeudFil = endpoint.ParentWire != null ? endpoint.ParentWire.GetNode() : null;
            if (noeudFil != null && port.LinkedNode != null)
                noeudFil.ConnectTo(port.LinkedNode);

            EventBus.Instance.Publish(new CircuitChanged());
        }

        /// <summary>
        /// Déconnecte une extrémité de fil d'un port : délie les nœuds, libère
        /// l'extrémité, puis notifie le circuit.
        /// </summary>
        public void DisconnectWire(WireEndpoint endpoint, ConnectionPort port)
        {
            if (endpoint == null) return;

            CircuitNode noeudFil = endpoint.ParentWire != null ? endpoint.ParentWire.GetNode() : null;
            if (noeudFil != null && port != null && port.LinkedNode != null)
                noeudFil.DisconnectFrom(port.LinkedNode);

            endpoint.SnappedPort = null;

            EventBus.Instance.Publish(new CircuitChanged());
        }

        // ─── Suppression / Reset ─────────────────────────────────────────────────

        /// <summary>Débranche un fil de ses ports, le retire de la liste et le détruit.</summary>
        public void DeleteWire(Wire wire)
        {
            if (wire == null) return;

            DebrancherFiches(wire);
            ActiveWires.Remove(wire);
            Destroy(wire.gameObject);
        }

        /// <summary>Déconnecte et supprime tous les fils (reset du TP).</summary>
        public void ResetAllWires()
        {
            for (int i = ActiveWires.Count - 1; i >= 0; i--)
                DeleteWire(ActiveWires[i]);

            ActiveWires.Clear();
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        /// <summary>Débranche les deux fiches du fil via leurs ports (nettoyage complet).</summary>
        private void DebrancherFiches(Wire wire)
        {
            if (wire.EndpointA != null && wire.EndpointA.IsSnapped)
                wire.EndpointA.SnappedPort.OnWireRemoved(wire.EndpointA);
            if (wire.EndpointB != null && wire.EndpointB.IsSnapped)
                wire.EndpointB.SnappedPort.OnWireRemoved(wire.EndpointB);
        }

        /// <summary>Journalise chaque changement de circuit.</summary>
        private void OnCircuitChangedLog(CircuitChanged evt)
        {
            Debug.Log($"[WireManager] Circuit modifié — {ActiveWires.Count} fil(s) actif(s).");
        }
    }
}
