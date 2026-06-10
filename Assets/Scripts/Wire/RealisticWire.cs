using UnityEngine;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Câble électrique 3D réaliste : génère un tube cylindrique torsadé
    /// le long d'une courbe de Bézier cubique entre deux points.
    /// Donne du volume au fil (contrairement au simple LineRenderer de Wire.cs).
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class RealisticWire : MonoBehaviour
    {
        [Header("Apparence")]
        [SerializeField] private Color cableColor = Color.red;
        [SerializeField] private float cableRadius = 0.004f;   // 4 mm de diamètre
        [SerializeField] private int tubeSegments = 8;          // octogone
        [SerializeField] private int curveResolution = 30;      // points le long de la courbe
        [SerializeField] private float twistAmount = 720f;      // 2 tours complets
        [SerializeField] private Material cableMaterial;

        [Header("État électrique")]
        [SerializeField] private ParticleSystem sparkParticles;
        [SerializeField] private float emissionActive = 0.4f;
        [SerializeField] private float emissionShort = 2.5f;

        [Header("Régénération")]
        [Tooltip("Si vrai, le mesh est recalculé chaque frame (fil saisi/déplacé)")]
        public bool IsBeingHeld = false;

        [Header("Suivi automatique des extrémités")]
        [Tooltip("Transforms des deux fiches : le tube est généré et suivi automatiquement entre elles")]
        [SerializeField] private Transform endA;
        [SerializeField] private Transform endB;
        [Tooltip("Régénère le tube en continu pour suivre les fiches (édition + runtime)")]
        [SerializeField] private bool autoFollowEndpoints = true;

        // ─── Cache ───────────────────────────────────────────────────────────────

        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private Mesh cableMesh;
        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorID = Shader.PropertyToID("_Color");
        private static readonly int EmissionID = Shader.PropertyToID("_EmissionColor");

        private Vector3 cachedStart;
        private Vector3 cachedEnd;
        private bool hasEndpoints;

        // Buffers réutilisés pour éviter les allocations à chaque régénération.
        private Vector3[] vertices;
        private Vector3[] normals;
        private Vector2[] uvs;
        private int[] triangles;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Initialise le mesh, le renderer et le cache de rendu.</summary>
        private void Awake()
        {
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();

            cableMesh = new Mesh { name = "RealisticCableMesh" };
            cableMesh.MarkDynamic();
            // sharedMesh est sûr en mode édition (ExecuteAlways) comme en runtime.
            meshFilter.sharedMesh = cableMesh;

            if (cableMaterial != null)
                meshRenderer.sharedMaterial = cableMaterial;

            // Aligne la couleur logique du câble sur celle de son matériau,
            // pour que l'émission (état électrique) soit teintée correctement.
            if (meshRenderer.sharedMaterial != null)
            {
                if (meshRenderer.sharedMaterial.HasProperty(BaseColorID))
                    cableColor = meshRenderer.sharedMaterial.GetColor(BaseColorID);
                else if (meshRenderer.sharedMaterial.HasProperty(ColorID))
                    cableColor = meshRenderer.sharedMaterial.GetColor(ColorID);
            }

            propBlock = new MaterialPropertyBlock();
            AppliquerCouleur(cableColor, 0f);

            // Retrouve automatiquement les fiches par nom si non assignées (robuste au reload).
            if (endA == null)
            {
                Transform t = transform.Find("EndpointA");
                if (t != null) endA = t;
            }
            if (endB == null)
            {
                Transform t = transform.Find("EndpointB");
                if (t != null) endB = t;
            }
        }

        /// <summary>Génère un premier tube dès le démarrage si les fiches sont assignées.</summary>
        private void Start()
        {
            SuivreEndpoints();
        }

        /// <summary>Régénère le mesh en continu (suivi des fiches ou manipulation).</summary>
        private void Update()
        {
            if (autoFollowEndpoints && endA != null && endB != null)
                SuivreEndpoints();
            else if (IsBeingHeld && hasEndpoints)
                GenerateCableMesh(cachedStart, cachedEnd);
        }

        /// <summary>Régénère le tube entre les positions actuelles des deux fiches.</summary>
        private void SuivreEndpoints()
        {
            if (endA == null || endB == null) return;
            GenerateCableMesh(endA.position, endB.position);
        }

        /// <summary>Permet d'assigner les transforms des fiches par code.</summary>
        public void SetEndpointTransforms(Transform a, Transform b)
        {
            endA = a;
            endB = b;
            SuivreEndpoints();
        }

        // ─── API publique ────────────────────────────────────────────────────────

        /// <summary>Définit les deux extrémités du câble et régénère le mesh.</summary>
        public void SetEndpoints(Vector3 start, Vector3 end)
        {
            cachedStart = start;
            cachedEnd = end;
            hasEndpoints = true;
            GenerateCableMesh(start, end);
        }

        /// <summary>Change la couleur de base du câble.</summary>
        public void SetColor(Color c)
        {
            cableColor = c;
            AppliquerCouleur(cableColor, 0f);
        }

        /// <summary>
        /// Met à jour l'état visuel selon le courant.
        /// hasCurrent : émission légère. isShort : rouge + émission forte + étincelles.
        /// </summary>
        public void SetActive(bool hasCurrent, bool isShort)
        {
            if (isShort)
            {
                AppliquerCouleur(new Color(0.9f, 0.15f, 0.1f), emissionShort);
                if (sparkParticles != null && !sparkParticles.isPlaying) sparkParticles.Play();
            }
            else
            {
                AppliquerCouleur(cableColor, hasCurrent ? emissionActive : 0f);
                if (sparkParticles != null && sparkParticles.isPlaying) sparkParticles.Stop();
            }
        }

        // ─── Génération du mesh ──────────────────────────────────────────────────

        /// <summary>
        /// Génère le tube torsadé le long d'une courbe de Bézier cubique start→end.
        /// </summary>
        public void GenerateCableMesh(Vector3 start, Vector3 end)
        {
            cachedStart = start;
            cachedEnd = end;
            hasEndpoints = true;

            int rings = Mathf.Max(2, curveResolution);
            int sides = Mathf.Max(3, tubeSegments);

            // ── ÉTAPE 1 — Points de la courbe de Bézier cubique ──────────────────
            float dist = Vector3.Distance(start, end);
            Vector3 dir = dist > 1e-5f ? (end - start) / dist : Vector3.forward;

            Vector3 p0 = start;
            Vector3 p3 = end;
            Vector3 p1 = p0 + Vector3.up * dist * 0.3f + dir * dist * 0.2f;
            Vector3 p2 = p3 + Vector3.up * dist * 0.3f - dir * dist * 0.2f;

            // (Ré)alloue les buffers seulement si la taille change.
            int vertexCount = rings * sides + 2; // + 2 centres pour les end caps
            int triCount = (rings - 1) * sides * 6 + sides * 3 * 2;
            if (vertices == null || vertices.Length != vertexCount)
            {
                vertices = new Vector3[vertexCount];
                normals = new Vector3[vertexCount];
                uvs = new Vector2[vertexCount];
                triangles = new int[triCount];
            }

            Vector3 previousUp = Vector3.up;

            // ── ÉTAPES 2-4 — Anneaux de vertices autour de la courbe ─────────────
            for (int i = 0; i < rings; i++)
            {
                float t = i / (float)(rings - 1);
                Vector3 center = CubicBezier(p0, p1, p2, p3, t);
                Vector3 tangent = CubicBezierTangent(p0, p1, p2, p3, t).normalized;

                // Frenet frame : repère stable le long de la courbe.
                Vector3 normalRef = Vector3.ProjectOnPlane(previousUp, tangent).normalized;
                if (normalRef.sqrMagnitude < 1e-4f)
                    normalRef = Vector3.ProjectOnPlane(Vector3.right, tangent).normalized;
                Vector3 binormal = Vector3.Cross(tangent, normalRef).normalized;
                previousUp = normalRef;

                // Torsade progressive.
                float twistRad = Mathf.Deg2Rad * (twistAmount * t);

                for (int s = 0; s < sides; s++)
                {
                    float ang = (s / (float)sides) * Mathf.PI * 2f + twistRad;
                    Vector3 radial = Mathf.Cos(ang) * normalRef + Mathf.Sin(ang) * binormal;

                    int idx = i * sides + s;
                    vertices[idx] = transform.InverseTransformPoint(center + radial * cableRadius);
                    normals[idx] = transform.InverseTransformDirection(radial);
                    uvs[idx] = new Vector2(s / (float)sides, t); // ÉTAPE 4 — UVs
                }
            }

            // ── ÉTAPE 5 — Triangles entre anneaux consécutifs ────────────────────
            int tri = 0;
            for (int i = 0; i < rings - 1; i++)
            {
                for (int s = 0; s < sides; s++)
                {
                    int next = (s + 1) % sides;
                    int a = i * sides + s;
                    int b = i * sides + next;
                    int c = (i + 1) * sides + s;
                    int d = (i + 1) * sides + next;

                    triangles[tri++] = a; triangles[tri++] = c; triangles[tri++] = b;
                    triangles[tri++] = b; triangles[tri++] = c; triangles[tri++] = d;
                }
            }

            // ── ÉTAPE 6 — End caps (extrémités fermées) ──────────────────────────
            int capStart = rings * sides;
            int capEnd = capStart + 1;
            vertices[capStart] = transform.InverseTransformPoint(p0);
            normals[capStart] = transform.InverseTransformDirection(-dir);
            uvs[capStart] = new Vector2(0.5f, 0f);
            vertices[capEnd] = transform.InverseTransformPoint(p3);
            normals[capEnd] = transform.InverseTransformDirection(dir);
            uvs[capEnd] = new Vector2(0.5f, 1f);

            for (int s = 0; s < sides; s++)
            {
                int next = (s + 1) % sides;
                // Cap de départ.
                triangles[tri++] = capStart; triangles[tri++] = s; triangles[tri++] = next;
                // Cap de fin.
                int ringLast = (rings - 1) * sides;
                triangles[tri++] = capEnd; triangles[tri++] = ringLast + next; triangles[tri++] = ringLast + s;
            }

            // ── Application au mesh ──────────────────────────────────────────────
            cableMesh.Clear();
            cableMesh.vertices = vertices;
            cableMesh.normals = normals;
            cableMesh.uv = uvs;
            cableMesh.triangles = triangles;
            cableMesh.RecalculateBounds();
        }

        // ─── Helpers Bézier ──────────────────────────────────────────────────────

        /// <summary>Point sur la courbe de Bézier cubique au paramètre t.</summary>
        private static Vector3 CubicBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return (u * u * u) * p0
                 + (3f * u * u * t) * p1
                 + (3f * u * t * t) * p2
                 + (t * t * t) * p3;
        }

        /// <summary>Tangente (dérivée) de la courbe de Bézier cubique au paramètre t.</summary>
        private static Vector3 CubicBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return (3f * u * u) * (p1 - p0)
                 + (6f * u * t) * (p2 - p1)
                 + (3f * t * t) * (p3 - p2);
        }

        // ─── Rendu interne ───────────────────────────────────────────────────────

        /// <summary>Applique couleur + émission via MaterialPropertyBlock.</summary>
        private void AppliquerCouleur(Color couleur, float emission)
        {
            if (meshRenderer == null) return;
            meshRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorID, couleur);
            propBlock.SetColor(ColorID, couleur);
            propBlock.SetColor(EmissionID, couleur * emission);
            meshRenderer.SetPropertyBlock(propBlock);
        }
    }
}
