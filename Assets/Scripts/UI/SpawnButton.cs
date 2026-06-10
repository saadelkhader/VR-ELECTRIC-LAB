using UnityEngine;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Bouton 3D cliquable (sans Unity Event) qui crée un composant via ComponentSpawner.
    /// Réagit au clic du DesktopPlayerController (raycast) ou à un poke VR (collider).
    /// À placer sur un petit quad/cube avec un Collider servant de bouton.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SpawnButton : MonoBehaviour
    {
        [Tooltip("Index du composant à créer (0=Batterie, 1=Résistance, 2=Lampe, …)")]
        [SerializeField] private int spawnIndex = 0;

        [Tooltip("Spawner cible (auto-trouvé si laissé vide)")]
        [SerializeField] private ComponentSpawner spawner;

        [Header("Retour visuel")]
        [SerializeField] private Renderer buttonRenderer;
        [SerializeField] private Color idleColor = new Color(0.2f, 0.5f, 0.9f);
        [SerializeField] private Color pressColor = new Color(0.9f, 0.8f, 0.2f);

        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

        /// <summary>Trouve le spawner et initialise le rendu.</summary>
        private void Awake()
        {
            if (spawner == null) spawner = Object.FindAnyObjectByType<ComponentSpawner>();
            if (buttonRenderer == null) buttonRenderer = GetComponent<Renderer>();
            propBlock = new MaterialPropertyBlock();
            Teinter(idleColor);
        }

        /// <summary>Appelé par le contrôleur PC (raycast) ou un poke VR pour activer le bouton.</summary>
        public void Press()
        {
            if (spawner != null) spawner.Spawn(spawnIndex);
            Teinter(pressColor);
            CancelInvoke(nameof(ResetColor));
            Invoke(nameof(ResetColor), 0.2f);
        }

        /// <summary>Déclenchement par contact (poke VR) si un collider entre dans le bouton.</summary>
        private void OnTriggerEnter(Collider other)
        {
            Press();
        }

        private void ResetColor() => Teinter(idleColor);

        private void Teinter(Color c)
        {
            if (buttonRenderer == null) return;
            buttonRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorID, c);
            buttonRenderer.SetPropertyBlock(propBlock);
        }
    }
}
