using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VRElectricLab.Core;
using VRElectricLab.Components;
using VRElectricLab.Electric;

namespace VRElectricLab.Pedagogy
{
    /// <summary>
    /// Retour sensoriel (audio, particules, flashs, messages) selon l'état du circuit
    /// et les interactions de l'étudiant.
    /// </summary>
    public class FeedbackSystem : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip successSound;
        [SerializeField] private AudioClip errorSound;
        [SerializeField] private AudioClip connectSound;
        [SerializeField] private AudioClip shortCircuitSound;

        [Header("Particules")]
        [SerializeField] private ParticleSystem successParticles;   // confettis
        [SerializeField] private ParticleSystem shortCircuitSparks; // étincelles

        [Header("Surbrillance d'erreur")]
        [SerializeField] private GameObject errorHighlightPrefab;

        [Header("Écran / message (optionnels)")]
        [SerializeField] private Image screenFlashImage;            // overlay plein écran
        [SerializeField] private TMP_Text feedbackMessageText;      // message temporaire
        [SerializeField] private float messageDuration = 3f;

        // Couleurs de flash.
        private static readonly Color FlashVert = new Color(0.2f, 1f, 0.2f, 0.5f);
        private static readonly Color FlashRouge = new Color(1f, 0.1f, 0.1f, 0.5f);

        // Garde anti-double déclenchement (CircuitSolved + ShortCircuitDetected même frame).
        private int dernierFrameCourtCircuit = -1;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>S'abonne aux événements de circuit et d'interaction.</summary>
        private void OnEnable()
        {
            EventBus.Instance.Subscribe<CircuitSolved>(OnCircuitSolved);
            EventBus.Instance.Subscribe<ComponentSelected>(OnComponentSelected);
            EventBus.Instance.Subscribe<ShortCircuitDetected>(OnShortCircuitDetected);
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<CircuitSolved>(OnCircuitSolved);
            EventBus.Instance.Unsubscribe<ComponentSelected>(OnComponentSelected);
            EventBus.Instance.Unsubscribe<ShortCircuitDetected>(OnShortCircuitDetected);
        }

        // ─── Gestionnaires d'événements ──────────────────────────────────────────

        /// <summary>Réagit à la résolution du circuit selon son état.</summary>
        private void OnCircuitSolved(CircuitSolved evt)
        {
            CircuitResult result = evt.Result;

            // L'ordre est important : un court-circuit est aussi "complet".
            if (result.IsShortCircuit)
                PlayShortCircuit();
            else if (result.IsOpen)
                PlayOpenCircuit();
            else if (result.IsComplete)
                PlaySuccess();
        }

        /// <summary>Joue un son léger lors de la sélection d'un composant.</summary>
        private void OnComponentSelected(ComponentSelected evt)
        {
            PlaySelectSound();
        }

        /// <summary>Réagit à la détection d'un court-circuit.</summary>
        private void OnShortCircuitDetected(ShortCircuitDetected evt)
        {
            PlayShortCircuit();
        }

        // ─── Retours sensoriels ──────────────────────────────────────────────────

        /// <summary>Succès : son, confettis et flash vert.</summary>
        public void PlaySuccess()
        {
            JouerClip(successSound);
            if (successParticles != null) successParticles.Play();
            FlashEcran(FlashVert);
        }

        /// <summary>Court-circuit : son, étincelles, flash rouge et message d'alerte.</summary>
        public void PlayShortCircuit()
        {
            // Évite un double déclenchement dans la même frame.
            if (dernierFrameCourtCircuit == Time.frameCount) return;
            dernierFrameCourtCircuit = Time.frameCount;

            JouerClip(shortCircuitSound);
            if (shortCircuitSparks != null) shortCircuitSparks.Play();
            FlashEcran(FlashRouge);
            AfficherMessage("COURT-CIRCUIT ! Vérifiez vos connexions");
        }

        /// <summary>Circuit ouvert : son d'erreur et message.</summary>
        public void PlayOpenCircuit()
        {
            JouerClip(errorSound);
            AfficherMessage("Circuit ouvert — un fil manque");
        }

        /// <summary>Son joué à la sélection / connexion d'un composant.</summary>
        public void PlaySelectSound()
        {
            JouerClip(connectSound);
        }

        /// <summary>Place une surbrillance d'erreur sur un composant avec un motif 3D temporaire.</summary>
        public void HighlightError(ElectricComponent comp, string reason)
        {
            if (comp == null || errorHighlightPrefab == null) return;

            GameObject marqueur = Instantiate(errorHighlightPrefab, comp.transform.position, Quaternion.identity, comp.transform);

            // Renseigne le motif dans un éventuel texte 3D enfant.
            TMP_Text tooltip = marqueur.GetComponentInChildren<TMP_Text>();
            if (tooltip != null) tooltip.text = reason;

            StartCoroutine(DetruireApresDelai(marqueur, 3f));
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        /// <summary>Joue un clip audio s'il est assigné.</summary>
        private void JouerClip(AudioClip clip)
        {
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);
        }

        /// <summary>Lance un flash plein écran de la couleur donnée.</summary>
        private void FlashEcran(Color couleur)
        {
            if (screenFlashImage == null) return;
            StopCoroutine(nameof(FlashCoroutine));
            StartCoroutine(FlashCoroutine(couleur));
        }

        /// <summary>Estompe progressivement l'overlay depuis la couleur donnée.</summary>
        private IEnumerator FlashCoroutine(Color couleur)
        {
            float duree = 0.5f;
            float t = 0f;
            while (t < duree)
            {
                t += Time.deltaTime;
                Color c = couleur;
                c.a = Mathf.Lerp(couleur.a, 0f, t / duree);
                screenFlashImage.color = c;
                yield return null;
            }
            Color fin = couleur; fin.a = 0f;
            screenFlashImage.color = fin;
        }

        /// <summary>Affiche un message temporaire à l'écran.</summary>
        private void AfficherMessage(string message)
        {
            if (feedbackMessageText == null) return;
            StopCoroutine(nameof(MessageCoroutine));
            StartCoroutine(MessageCoroutine(message));
        }

        /// <summary>Affiche puis masque le message après messageDuration secondes.</summary>
        private IEnumerator MessageCoroutine(string message)
        {
            feedbackMessageText.text = message;
            feedbackMessageText.gameObject.SetActive(true);
            yield return new WaitForSeconds(messageDuration);
            feedbackMessageText.gameObject.SetActive(false);
        }

        /// <summary>Détruit un objet après un délai (pour la surbrillance d'erreur).</summary>
        private IEnumerator DetruireApresDelai(GameObject obj, float delai)
        {
            yield return new WaitForSeconds(delai);
            if (obj != null) Destroy(obj);
        }
    }
}
