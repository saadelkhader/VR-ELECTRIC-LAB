using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using VRElectricLab.Components;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Système de survol pédagogique : quand le joueur regarde un composant
    /// pendant un certain temps, un « ? » apparaît au-dessus. En cliquant dessus,
    /// un panneau affiche nom + description + astuce + rôle/symbole.
    ///
    /// Fonctionne en PC (raycast caméra) comme en VR (regard caméra/contrôleur).
    /// À placer sur la caméra. Référence un marqueur « ? » et un panneau d'info
    /// (TextMeshPro) en World Space, suivant le composant visé.
    /// </summary>
    public class HoverInfoSystem : MonoBehaviour
    {
        [Header("Détection")]
        [SerializeField] private float dwellTime = 1.2f;      // temps de regard avant le ?
        [SerializeField] private float maxDistance = 4f;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Visuels (World Space)")]
        [Tooltip("Marqueur '?' qui apparaît au-dessus du composant visé")]
        [SerializeField] private GameObject questionMarker;
        [Tooltip("Panneau d'info ouvert au clic sur le ?")]
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private TextMeshPro infoText;
        [SerializeField] private float markerHeight = 0.12f;

        private ComponentInfo current;       // composant actuellement regardé
        private ComponentInfo shownFor;      // composant dont le ? est affiché
        private float dwellTimer;
        private bool panelOpen;

        private void Start()
        {
            if (questionMarker != null) questionMarker.SetActive(false);
            if (infoPanel != null) infoPanel.SetActive(false);
        }

        private void Update()
        {
            DetecterRegard();
            GererClic();
            FaireFaceCamera();
        }

        // ─── Détection du regard ─────────────────────────────────────────────────

        /// <summary>Raycast depuis la caméra ; gère le minuteur de survol.</summary>
        private void DetecterRegard()
        {
            ComponentInfo vise = null;
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask))
                vise = hit.collider.GetComponentInParent<ComponentInfo>();

            if (vise != current)
            {
                current = vise;
                dwellTimer = 0f;
            }

            if (current != null && shownFor != current)
            {
                dwellTimer += Time.deltaTime;
                if (dwellTimer >= dwellTime)
                    AfficherMarqueur(current);
            }
            else if (current == null && !panelOpen)
            {
                // Plus rien regardé → cacher le ? (sauf si le panneau est ouvert).
                MasquerMarqueur();
            }
        }

        /// <summary>Affiche le « ? » au-dessus du composant.</summary>
        private void AfficherMarqueur(ComponentInfo info)
        {
            shownFor = info;
            if (questionMarker == null) return;
            questionMarker.SetActive(true);
            questionMarker.transform.position = info.transform.position + Vector3.up * markerHeight;
        }

        /// <summary>Cache le « ? » et réinitialise.</summary>
        private void MasquerMarqueur()
        {
            shownFor = null;
            if (questionMarker != null) questionMarker.SetActive(false);
        }

        // ─── Clic sur le ? → ouvre/ferme le panneau ──────────────────────────────

        /// <summary>Au clic, si le ? est visé, ouvre le panneau d'info.</summary>
        private void GererClic()
        {
            var mouse = Mouse.current;
            bool clic = mouse != null && mouse.leftButton.wasPressedThisFrame;
            if (!clic) return;

            // Le clic touche-t-il le marqueur '?' ou son composant ?
            if (shownFor != null)
            {
                if (panelOpen) FermerPanneau();
                else OuvrirPanneau(shownFor);
            }
        }

        /// <summary>Remplit et ouvre le panneau d'info pour un composant.</summary>
        private void OuvrirPanneau(ComponentInfo info)
        {
            panelOpen = true;
            if (infoPanel != null)
            {
                infoPanel.SetActive(true);
                infoPanel.transform.position = info.transform.position + Vector3.up * (markerHeight + 0.1f);
            }
            if (infoText != null)
            {
                infoText.text =
                    $"<b>{info.ComponentName}</b>\n" +
                    $"{info.Description}\n\n" +
                    $"{info.RoleSymbol}\n" +
                    $"<i>{info.EducationalTip}</i>";
            }
        }

        /// <summary>Ferme le panneau d'info.</summary>
        private void FermerPanneau()
        {
            panelOpen = false;
            if (infoPanel != null) infoPanel.SetActive(false);
        }

        // ─── Orientation ─────────────────────────────────────────────────────────

        /// <summary>Le ? et le panneau font face à la caméra (lisibles en VR).</summary>
        private void FaireFaceCamera()
        {
            if (questionMarker != null && questionMarker.activeSelf)
                questionMarker.transform.forward = questionMarker.transform.position - transform.position;
            if (infoPanel != null && infoPanel.activeSelf)
                infoPanel.transform.forward = infoPanel.transform.position - transform.position;
        }
    }
}
