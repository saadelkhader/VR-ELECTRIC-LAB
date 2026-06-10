using UnityEngine;
using UnityEngine.Rendering;
using VRElectricLab.Electric;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Fil électrique physique entre deux fiches (WireEndpoint).
    /// Purement visuel : trace une courbe de Bézier et change de couleur
    /// selon l'état électrique. La liaison des nœuds est gérée par ConnectionPort.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class Wire : MonoBehaviour
    {
        [Header("Extrémités")]
        [SerializeField] private WireEndpoint endpointA;
        [SerializeField] private WireEndpoint endpointB;

        [Header("Couleurs")]
        [SerializeField] private Color defaultColor = Color.gray;
        [SerializeField] private Color activeColor = Color.yellow;
        [SerializeField] private Color shortCircuitColor = Color.red;

        [Header("Tracé")]
        [SerializeField] private int bezierResolution = 20;

        // ─── Propriétés ──────────────────────────────────────────────────────────

        /// <summary>Première fiche du fil.</summary>
        public WireEndpoint EndpointA => endpointA;

        /// <summary>Deuxième fiche du fil.</summary>
        public WireEndpoint EndpointB => endpointB;

        /// <summary>Vrai si les deux fiches sont snappées sur des ports.</summary>
        public bool IsConnected => endpointA != null && endpointB != null
                                && endpointA.IsSnapped && endpointB.IsSnapped;

        /// <summary>Vrai si le fil transporte du courant (mis à jour par le solveur).</summary>
        public bool CarriesCurrent { get; private set; }

        // ─── Nœud électrique ─────────────────────────────────────────────────────

        [SerializeField] private CircuitNode node;

        /// <summary>
        /// Retourne le nœud électrique du fil (un fil idéal = un seul nœud).
        /// Le crée si nécessaire.
        /// </summary>
        public CircuitNode GetNode()
        {
            if (node == null)
            {
                node = GetComponent<CircuitNode>();
                if (node == null)
                    node = gameObject.AddComponent<CircuitNode>();
            }
            return node;
        }

        // ─── Cache ───────────────────────────────────────────────────────────────

        private LineRenderer lineRenderer;
        private Vector3[] bezierPoints; // tableau réutilisé (pas d'alloc dans Update)

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Configure le LineRenderer et associe les fiches.</summary>
        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            InitializeLineRenderer();

            if (endpointA != null) endpointA.ParentWire = this;
            if (endpointB != null) endpointB.ParentWire = this;
        }

        /// <summary>Recalcule la courbe de Bézier entre les deux extrémités.</summary>
        private void Update()
        {
            if (endpointA == null || endpointB == null) return;

            Vector3[] points = CalculateBezierCurve(
                endpointA.transform.position,
                endpointB.transform.position,
                bezierResolution);

            if (lineRenderer.positionCount != points.Length)
                lineRenderer.positionCount = points.Length;

            lineRenderer.SetPositions(points);
        }

        // ─── Configuration du rendu ──────────────────────────────────────────────

        /// <summary>Initialise le LineRenderer : épaisseur fine, ombres désactivées.</summary>
        public void InitializeLineRenderer()
        {
            lineRenderer.widthMultiplier = 0.005f;
            lineRenderer.useWorldSpace = true;
            lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            lineRenderer.numCornerVertices = 2;
            lineRenderer.numCapVertices = 2;
            lineRenderer.positionCount = bezierResolution;
            AppliquerCouleur(defaultColor);
        }

        // ─── Calcul de la courbe ─────────────────────────────────────────────────

        /// <summary>
        /// Calcule une courbe de Bézier quadratique entre p0 et p1.
        /// Le point de contrôle est le milieu abaissé en Y pour un affaissement naturel.
        /// </summary>
        public Vector3[] CalculateBezierCurve(Vector3 p0, Vector3 p1, int steps)
        {
            if (steps < 2) steps = 2;

            // (Ré)alloue le tableau seulement si la taille change.
            if (bezierPoints == null || bezierPoints.Length != steps)
                bezierPoints = new Vector3[steps];

            // Point de contrôle : milieu + offset Y (affaissement proportionnel à la longueur).
            Vector3 milieu = (p0 + p1) * 0.5f;
            float affaissement = Vector3.Distance(p0, p1) * 0.15f;
            Vector3 controle = milieu + Vector3.down * affaissement;

            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)(steps - 1);
                float u = 1f - t;
                // B(t) = u²·p0 + 2·u·t·controle + t²·p1
                bezierPoints[i] = (u * u) * p0
                                + (2f * u * t) * controle
                                + (t * t) * p1;
            }

            return bezierPoints;
        }

        // ─── État électrique ─────────────────────────────────────────────────────

        /// <summary>Met à jour la couleur du fil selon l'état du courant.</summary>
        public void SetCurrentState(bool hasCurrent, bool isShort)
        {
            CarriesCurrent = hasCurrent;

            Color couleur = defaultColor;
            if (isShort) couleur = shortCircuitColor;
            else if (hasCurrent) couleur = activeColor;

            AppliquerCouleur(couleur);
        }

        // ─── Rendu interne ───────────────────────────────────────────────────────

        /// <summary>Applique une couleur uniforme aux deux extrémités du tracé.</summary>
        private void AppliquerCouleur(Color couleur)
        {
            if (lineRenderer == null) return;
            lineRenderer.startColor = couleur;
            lineRenderer.endColor = couleur;
        }
    }
}
