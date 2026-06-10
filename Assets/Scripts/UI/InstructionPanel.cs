using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VRElectricLab.Core;
using VRElectricLab.Electric;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Panneau d'instructions World Space (mur / pupitre de la salle).
    /// Affiche l'étape courante, la progression et le retour succès/erreur.
    /// </summary>
    public class InstructionPanel : MonoBehaviour
    {
        [Header("Textes")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI stepText;
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI hintText;

        [Header("Progression")]
        [SerializeField] private Image progressBar;
        [SerializeField] private List<Image> stepIndicators = new List<Image>();

        [Header("Panneaux de résultat")]
        [SerializeField] private GameObject successPanel;
        [SerializeField] private GameObject errorPanel;
        [SerializeField] private TextMeshProUGUI errorMessageText;

        // Couleurs des indicateurs d'étape.
        private static readonly Color IndicateurFait   = new Color(0.2f, 0.9f, 0.2f);
        private static readonly Color IndicateurAVenir = new Color(0.4f, 0.4f, 0.4f);

        private int currentStep;
        private int totalSteps = 1;

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>S'abonne aux événements de progression et de résolution.</summary>
        private void OnEnable()
        {
            EventBus.Instance.Subscribe<TPStepCompleted>(OnStepCompleted);
            EventBus.Instance.Subscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<TPStepCompleted>(OnStepCompleted);
            EventBus.Instance.Unsubscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Masque les panneaux de résultat au démarrage.</summary>
        private void Start()
        {
            HideAllPanels();
        }

        // ─── API publique ────────────────────────────────────────────────────────

        /// <summary>Affiche une étape avec son titre et son instruction.</summary>
        public void ShowStep(int stepIndex, string title, string instruction)
        {
            HideAllPanels();
            currentStep = stepIndex;

            if (titleText != null) titleText.text = title;
            if (stepText != null) stepText.text = $"Étape {stepIndex + 1}";
            if (instructionText != null) instructionText.text = instruction;
            if (hintText != null) hintText.text = string.Empty;
        }

        /// <summary>Affiche le panneau de succès avec le score obtenu.</summary>
        public void ShowSuccess(string message, float score)
        {
            if (successPanel != null) successPanel.SetActive(true);
            if (errorPanel != null) errorPanel.SetActive(false);

            if (instructionText != null) instructionText.text = message;
            if (stepText != null) stepText.text = $"Score : {score:F0} %";
        }

        /// <summary>Affiche le panneau d'erreur avec un message et un indice.</summary>
        public void ShowError(string errorMessage, string hint)
        {
            if (errorPanel != null) errorPanel.SetActive(true);
            if (successPanel != null) successPanel.SetActive(false);

            if (errorMessageText != null) errorMessageText.text = errorMessage;
            ShowHint(hint);
        }

        /// <summary>Affiche un indice dans la zone dédiée.</summary>
        public void ShowHint(string hint)
        {
            if (hintText != null) hintText.text = hint;
        }

        /// <summary>Met à jour la barre et les indicateurs de progression.</summary>
        public void UpdateProgress(int current, int total)
        {
            currentStep = current;
            totalSteps = Mathf.Max(1, total);

            if (progressBar != null)
                progressBar.fillAmount = Mathf.Clamp01(current / (float)totalSteps);

            for (int i = 0; i < stepIndicators.Count; i++)
            {
                if (stepIndicators[i] != null)
                    stepIndicators[i].color = i < current ? IndicateurFait : IndicateurAVenir;
            }
        }

        /// <summary>Masque les panneaux de succès et d'erreur.</summary>
        public void HideAllPanels()
        {
            if (successPanel != null) successPanel.SetActive(false);
            if (errorPanel != null) errorPanel.SetActive(false);
        }

        // ─── Gestionnaires d'événements ──────────────────────────────────────────

        /// <summary>Avance l'affichage de progression à l'étape complétée.</summary>
        private void OnStepCompleted(TPStepCompleted evt)
        {
            UpdateProgress(evt.StepIndex + 1, totalSteps);
        }

        /// <summary>Affiche un retour immédiat selon l'état du circuit résolu.</summary>
        private void OnCircuitSolved(CircuitSolved evt)
        {
            CircuitResult result = evt.Result;

            if (result.IsShortCircuit)
                ShowError("Court-circuit détecté !", "Ajoute une résistance pour limiter le courant.");
            else if (result.IsOpen)
                ShowHint("Le circuit est ouvert : vérifie tes connexions et l'interrupteur.");
        }
    }
}
