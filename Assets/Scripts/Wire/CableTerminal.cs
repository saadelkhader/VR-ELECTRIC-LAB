using UnityEngine;
using VRElectricLab.Electric;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Borne de connexion simple : point où une extrémité de câble peut se brancher.
    /// Porte le CircuitNode électrique. Pas de dépendance XRI socket : le câble
    /// (SimpleCable) détecte la borne la plus proche et s'y branche tout seul.
    ///
    /// À placer sur chaque terminal d'un composant (avec un petit collider trigger
    /// pour la détection visuelle, optionnel).
    /// </summary>
    public class CableTerminal : MonoBehaviour
    {
        [Tooltip("Nœud électrique de cette borne (auto-trouvé sur le même objet si vide)")]
        [SerializeField] private CircuitNode node;

        [Tooltip("Renderer optionnel pour le retour visuel (vert = branché)")]
        [SerializeField] private Renderer visual;

        /// <summary>Nœud électrique de la borne.</summary>
        public CircuitNode Node => node;

        /// <summary>Nombre de câbles actuellement branchés sur cette borne.</summary>
        public int ConnectedCount { get; private set; }

        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
        private static readonly Color Libre = new Color(0.8f, 0.7f, 0.2f);
        private static readonly Color Branche = new Color(0.2f, 0.9f, 0.3f);

        private void Awake()
        {
            if (node == null) node = GetComponent<CircuitNode>();
            if (node == null) node = GetComponentInParent<CircuitNode>();
            if (visual == null) visual = GetComponent<Renderer>();
            propBlock = new MaterialPropertyBlock();
            Teinter(Libre);
        }

        /// <summary>Signale qu'un câble vient de se brancher ici.</summary>
        public void OnConnected()
        {
            ConnectedCount++;
            Teinter(Branche);
        }

        /// <summary>Signale qu'un câble vient de se débrancher.</summary>
        public void OnDisconnected()
        {
            ConnectedCount = Mathf.Max(0, ConnectedCount - 1);
            if (ConnectedCount == 0) Teinter(Libre);
        }

        private void Teinter(Color c)
        {
            if (visual == null) return;
            visual.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorID, c);
            visual.SetPropertyBlock(propBlock);
        }
    }
}
