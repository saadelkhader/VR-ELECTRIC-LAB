using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Electric;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Câble simple à deux extrémités, pour assembler un circuit à la main (VR ou PC).
    ///
    /// Chaque extrémité (un GameObject saisissable) se BRANCHE automatiquement
    /// sur la CableTerminal la plus proche quand on la relâche à portée. Quand les
    /// DEUX extrémités sont branchées, les nœuds électriques sont reliés et le
    /// circuit est résolu (la lampe peut s'allumer).
    ///
    /// Dessine le câble avec un LineRenderer entre les deux extrémités.
    /// Indépendant de XRI : marche avec n'importe quelle saisie (VR grab ou clic PC),
    /// car la connexion se fait sur la position des extrémités, pas sur un event XRI.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class SimpleCable : MonoBehaviour
    {
        [Header("Extrémités (objets saisissables)")]
        [SerializeField] private Transform endA;
        [SerializeField] private Transform endB;

        [Header("Branchement")]
        [SerializeField] private float snapDistance = 0.12f;   // portée de branchement (m) — tolérante
        [SerializeField] private LineRenderer line;

        [Header("Rendu courant")]
        [SerializeField] private Color idleColor = new Color(0.85f, 0.6f, 0.1f);
        [SerializeField] private Color liveColor = Color.yellow;

        private CableTerminal connectedA;
        private CableTerminal connectedB;
        private bool linked; // les deux nœuds sont reliés ?

        private void Awake()
        {
            if (line == null) line = GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            if (endA == null && transform.childCount > 0) endA = transform.GetChild(0);
            if (endB == null && transform.childCount > 1) endB = transform.GetChild(1);
        }

        private void OnEnable() => EventBus.Instance.Subscribe<CircuitSolved>(OnSolved);
        private void OnDisable() => EventBus.Instance.Unsubscribe<CircuitSolved>(OnSolved);

        private void Update()
        {
            // Trace le câble entre les deux extrémités.
            if (endA != null) line.SetPosition(0, endA.position);
            if (endB != null) line.SetPosition(1, endB.position);
        }

        // ─── API appelée quand une extrémité est relâchée ────────────────────────

        /// <summary>Branche l'extrémité A sur la borne la plus proche (appelé au relâchement).</summary>
        public void TrySnapA() => Snap(endA, ref connectedA, true);

        /// <summary>Branche l'extrémité B sur la borne la plus proche (appelé au relâchement).</summary>
        public void TrySnapB() => Snap(endB, ref connectedB, false);

        /// <summary>Branche les deux extrémités d'un coup (utile pour test/clic PC).</summary>
        public void TrySnapBoth() { TrySnapA(); TrySnapB(); }

        // ─── Logique de branchement ──────────────────────────────────────────────

        private void Snap(Transform end, ref CableTerminal connected, bool isA)
        {
            if (end == null) return;

            // Débranche l'ancienne borne si on rebranche ailleurs.
            if (connected != null) connected.OnDisconnected();

            CableTerminal best = TrouverBorneProche(end.position);
            connected = best;

            if (best != null)
            {
                end.position = best.transform.position; // aligne visuellement
                best.OnConnected();
            }

            MettreAJourLiaison();
        }

        /// <summary>Cherche la CableTerminal la plus proche dans le rayon de snap.</summary>
        private CableTerminal TrouverBorneProche(Vector3 pos)
        {
            CableTerminal[] terminals = Object.FindObjectsByType<CableTerminal>(FindObjectsSortMode.None);
            CableTerminal best = null;
            float min = snapDistance;
            foreach (var t in terminals)
            {
                float d = Vector3.Distance(pos, t.transform.position);
                if (d < min) { min = d; best = t; }
            }
            return best;
        }

        /// <summary>Relie ou sépare les nœuds selon l'état des deux extrémités.</summary>
        private void MettreAJourLiaison()
        {
            bool complet = connectedA != null && connectedB != null
                        && connectedA.Node != null && connectedB.Node != null;

            if (complet && !linked)
            {
                connectedA.Node.ConnectTo(connectedB.Node);
                linked = true;
                EventBus.Instance.Publish(new CircuitChanged());
            }
            else if (!complet && linked)
            {
                if (connectedA?.Node != null && connectedB?.Node != null)
                    connectedA.Node.DisconnectFrom(connectedB.Node);
                linked = false;
                EventBus.Instance.Publish(new CircuitChanged());
            }
        }

        // ─── Rendu courant ───────────────────────────────────────────────────────

        private void OnSolved(CircuitSolved evt)
        {
            bool actif = linked && evt.Result.IsComplete && Mathf.Abs(evt.Result.TotalCurrent) > 0.0001f;
            Color c = actif ? liveColor : idleColor;
            line.startColor = c;
            line.endColor = c;
        }
    }
}
