using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Tableau de score affiché à la fin d'un TP : récapitule le résultat,
    /// colore le score et propose les actions (recommencer / TP suivant / menu).
    /// </summary>
    public class ScoreBoard : MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField] private Canvas scoreBoardCanvas;

        [Header("Champs de résultat")]
        [SerializeField] private TextMeshProUGUI studentNameText;
        [SerializeField] private TextMeshProUGUI tpNameText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private TextMeshProUGUI hintsUsedText;
        [SerializeField] private TextMeshProUGUI voltageResultText;
        [SerializeField] private TextMeshProUGUI currentResultText;
        [SerializeField] private TextMeshProUGUI resistanceResultText;
        [SerializeField] private List<TextMeshProUGUI> errorTexts = new List<TextMeshProUGUI>();

        [Header("Boutons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button nextTPButton;
        [SerializeField] private Button menuButton;

        // Seuils de couleur du score.
        private static readonly Color CouleurBonne = new Color(0.2f, 0.9f, 0.2f);
        private static readonly Color CouleurMoyenne = new Color(1f, 0.6f, 0.1f);
        private static readonly Color CouleurFaible = new Color(0.9f, 0.2f, 0.2f);

        /// <summary>Résultat d'une session de TP, sérialisable en JSON.</summary>
        [Serializable]
        public class SessionResult
        {
            public string TPName;
            public string StudentName;
            public float Score;
            public float CompletionTime;
            public int HintsUsed;
            public float MeasuredV;
            public float MeasuredI;
            public float MeasuredR;
            public List<string> Errors = new List<string>();

            [NonSerialized] public DateTime Date;   // ignoré par JsonUtility
            public string DateIso;                   // version sérialisable de la date
        }

        // ─── Événements d'action (branchés sur les boutons) ──────────────────────

        /// <summary>Invoqué quand l'étudiant veut recommencer le TP.</summary>
        public event Action OnRetryRequested;
        /// <summary>Invoqué quand l'étudiant veut passer au TP suivant.</summary>
        public event Action OnNextTPRequested;
        /// <summary>Invoqué quand l'étudiant veut revenir au menu.</summary>
        public event Action OnMenuRequested;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Branche les boutons et masque le tableau au démarrage.</summary>
        private void Awake()
        {
            if (retryButton != null) retryButton.onClick.AddListener(() => OnRetryRequested?.Invoke());
            if (nextTPButton != null) nextTPButton.onClick.AddListener(() => OnNextTPRequested?.Invoke());
            if (menuButton != null) menuButton.onClick.AddListener(() => OnMenuRequested?.Invoke());

            if (scoreBoardCanvas != null) scoreBoardCanvas.gameObject.SetActive(false);
        }

        // ─── Affichage ───────────────────────────────────────────────────────────

        /// <summary>Affiche le tableau de score, remplit les champs et sauvegarde en JSON.</summary>
        public void ShowResult(SessionResult result)
        {
            if (result == null) return;

            if (scoreBoardCanvas != null)
                scoreBoardCanvas.gameObject.SetActive(true);

            RemplirChamps(result);
            SaveResultToJSON(result);

            StartCoroutine(AnimerApparition());
        }

        /// <summary>Remplit tous les textes du tableau et colore le score.</summary>
        private void RemplirChamps(SessionResult result)
        {
            if (studentNameText != null) studentNameText.text = result.StudentName;
            if (tpNameText != null) tpNameText.text = result.TPName;
            if (timeText != null) timeText.text = $"Temps : {FormatTemps(result.CompletionTime)}";
            if (hintsUsedText != null) hintsUsedText.text = $"Indices : {result.HintsUsed}";
            if (voltageResultText != null) voltageResultText.text = $"U = {result.MeasuredV:F2} V";
            if (currentResultText != null) currentResultText.text = $"I = {result.MeasuredI:F3} A";
            if (resistanceResultText != null) resistanceResultText.text = $"R = {result.MeasuredR:F1} Ω";

            if (scoreText != null)
            {
                scoreText.text = $"{result.Score:F0} %";
                scoreText.color = CouleurScore(result.Score);
            }

            AfficherErreurs(result.Errors);
        }

        /// <summary>Affiche les messages d'erreur dans les emplacements disponibles.</summary>
        private void AfficherErreurs(List<string> erreurs)
        {
            for (int i = 0; i < errorTexts.Count; i++)
            {
                if (errorTexts[i] == null) continue;

                if (erreurs != null && i < erreurs.Count)
                {
                    errorTexts[i].text = erreurs[i];
                    errorTexts[i].gameObject.SetActive(true);
                }
                else
                {
                    errorTexts[i].gameObject.SetActive(false);
                }
            }
        }

        /// <summary>Retourne la couleur du score : vert >80 %, orange >50 %, rouge sinon.</summary>
        private Color CouleurScore(float score)
        {
            if (score > 80f) return CouleurBonne;
            if (score > 50f) return CouleurMoyenne;
            return CouleurFaible;
        }

        /// <summary>Formate une durée en minutes:secondes.</summary>
        private string FormatTemps(float secondes)
        {
            int min = Mathf.FloorToInt(secondes / 60f);
            int sec = Mathf.FloorToInt(secondes % 60f);
            return $"{min:00}:{sec:00}";
        }

        /// <summary>Anime l'apparition du tableau (montée d'échelle).</summary>
        private IEnumerator AnimerApparition()
        {
            if (scoreBoardCanvas == null) yield break;

            Transform t = scoreBoardCanvas.transform;
            float duree = 0.4f;
            float temps = 0f;
            Vector3 cible = Vector3.one;

            t.localScale = Vector3.zero;
            while (temps < duree)
            {
                temps += Time.unscaledDeltaTime;
                float k = Mathf.SmoothStep(0f, 1f, temps / duree);
                t.localScale = cible * k;
                yield return null;
            }
            t.localScale = cible;
        }

        // ─── Sauvegarde ──────────────────────────────────────────────────────────

        /// <summary>Sauvegarde le résultat en JSON dans le dossier persistant.</summary>
        public void SaveResultToJSON(SessionResult result)
        {
            if (result == null) return;

            // Conserve la date sous forme sérialisable (JsonUtility ignore DateTime).
            if (result.Date == default) result.Date = DateTime.Now;
            result.DateIso = result.Date.ToString("o");

            string json = JsonUtility.ToJson(result, true);
            string nomFichier = $"resultat_{result.TPName}_{result.Date:yyyyMMdd_HHmmss}.json";
            nomFichier = nomFichier.Replace(' ', '_').Replace('—', '-');

            string chemin = Path.Combine(Application.persistentDataPath, nomFichier);

            try
            {
                File.WriteAllText(chemin, json);
                Debug.Log($"[ScoreBoard] Résultat sauvegardé : {chemin}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[ScoreBoard] Échec de sauvegarde : {e.Message}");
            }
        }
    }
}
