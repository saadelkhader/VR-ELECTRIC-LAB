using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Components;
using VRElectricLab.Electric;
using VRElectricLab.Data;
using VRElectricLab.Wire;
using VRElectricLab.UI;

namespace VRElectricLab.Pedagogy
{
    /// <summary>
    /// Orchestre le déroulé d'un TP : chargement, progression des étapes,
    /// indices, validation automatique et score final. Singleton.
    /// </summary>
    public class TPManager : MonoBehaviour
    {
        // ─── Singleton ───────────────────────────────────────────────────────────

        public static TPManager Instance { get; private set; }

        // ─── Références sérialisées ──────────────────────────────────────────────

        [Header("Données")]
        [SerializeField] private List<TPDefinition> availableTPs = new List<TPDefinition>();

        [Header("Dépendances scène")]
        [SerializeField] private CircuitEngine circuitEngine;
        [SerializeField] private CircuitValidator validator;
        [SerializeField] private InstructionPanel instructionPanel;

        [Header("Pédagogie")]
        [SerializeField] private Color highlightColor = Color.yellow;
        [SerializeField] private float penaliteIndice = 5f; // points retirés par indice

        // ─── État ────────────────────────────────────────────────────────────────

        /// <summary>TP actuellement chargé.</summary>
        public TPDefinition CurrentTP { get; private set; }

        /// <summary>Index de l'étape courante.</summary>
        public int CurrentStepIndex { get; private set; }

        /// <summary>Vrai si un TP est en cours.</summary>
        public bool IsTPActive { get; private set; }

        /// <summary>Horodatage du début du TP.</summary>
        public float StartTime { get; private set; }

        /// <summary>Nombre d'indices utilisés (impacte le score).</summary>
        public int HintsUsed { get; private set; }

        // Débounce de l'auto-avance (transition incorrect → correct).
        private bool circuitEtaitCorrect;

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

        /// <summary>S'abonne à la résolution du circuit pour l'auto-avance.</summary>
        private void OnEnable()
        {
            EventBus.Instance.Subscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Nettoie le singleton.</summary>
        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // ─── Chargement du TP ────────────────────────────────────────────────────

        /// <summary>Charge un TP, réinitialise la salle et affiche la première étape.</summary>
        public void LoadTP(TPDefinition tp)
        {
            if (tp == null)
            {
                Debug.LogError("[TPManager] LoadTP : TPDefinition null.");
                return;
            }

            ResetLab();

            CurrentTP = tp;
            CurrentStepIndex = 0;
            HintsUsed = 0;
            IsTPActive = true;
            StartTime = Time.time;
            circuitEtaitCorrect = false;

            if (validator != null)
                validator.SetSolution(tp.Solution);

            EventBus.Instance.Publish(new TPStepCompleted(0));
            ShowCurrentStep();
        }

        // ─── Progression ─────────────────────────────────────────────────────────

        /// <summary>Passe à l'étape suivante, ou termine le TP si c'était la dernière.</summary>
        public void AdvanceStep()
        {
            if (!IsTPActive || CurrentTP == null) return;

            EventBus.Instance.Publish(new TPStepCompleted(CurrentStepIndex));
            CurrentStepIndex++;

            if (CurrentStepIndex >= CurrentTP.Steps.Count)
                FinishTP();
            else
                ShowCurrentStep();
        }

        /// <summary>Affiche l'étape courante et met en évidence le composant attendu.</summary>
        public void ShowCurrentStep()
        {
            if (CurrentTP == null || CurrentStepIndex < 0 || CurrentStepIndex >= CurrentTP.Steps.Count)
                return;

            TPDefinition.Step step = CurrentTP.Steps[CurrentStepIndex];

            if (instructionPanel != null)
            {
                instructionPanel.ShowStep(CurrentStepIndex, step.StepTitle, step.Instruction);
                instructionPanel.UpdateProgress(CurrentStepIndex, CurrentTP.Steps.Count);
            }

            HighlightExpectedComponent(step.ExpectedComponent);
        }

        /// <summary>Affiche l'indice de l'étape courante (compte une pénalité).</summary>
        public void RequestHint()
        {
            if (!IsTPActive || CurrentTP == null) return;
            if (!CurrentTP.AllowHints) return;

            HintsUsed++;
            string indice = CurrentTP.Steps[CurrentStepIndex].Hint;

            if (instructionPanel != null)
                instructionPanel.ShowHint(indice);
        }

        /// <summary>Termine le TP : calcule le score, l'affiche et le sauvegarde.</summary>
        public void FinishTP()
        {
            IsTPActive = false;

            float score = CalculerScore();
            string message = CurrentTP != null && CurrentTP.Solution != null
                ? CurrentTP.Solution.SuccessMessage
                : "TP terminé !";

            if (instructionPanel != null)
                instructionPanel.ShowSuccess(message, score);

            SauvegarderResultat(score);
        }

        /// <summary>Réinitialise la salle : supprime les fils et réinitialise les composants.</summary>
        public void ResetLab()
        {
            if (WireManager.Instance != null)
                WireManager.Instance.ResetAllWires();

            // Réinitialise l'état de chaque composant suivi par le moteur.
            if (circuitEngine != null)
            {
                foreach (ElectricComponent c in circuitEngine.RegisteredComponents)
                {
                    if (c == null) continue;
                    c.ResetComponent();
                    c.RemoveHighlight();
                }
            }
        }

        // ─── Validation automatique ──────────────────────────────────────────────

        /// <summary>Auto-avance lorsque le circuit devient correct (transition débouncée).</summary>
        private void OnCircuitSolved(CircuitSolved evt)
        {
            if (!IsTPActive || CurrentTP == null || validator == null) return;

            ValidationResult vr = validator.Validate(evt.Result, CurrentTP.Solution);
            bool correct = vr.IsCorrect;

            if (correct && !circuitEtaitCorrect)
                AdvanceStep();

            circuitEtaitCorrect = correct;
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        /// <summary>Met en évidence le premier composant du type attendu, retire le reste.</summary>
        private void HighlightExpectedComponent(ComponentType type)
        {
            if (circuitEngine == null) return;

            bool dejaMisEnEvidence = false;
            foreach (ElectricComponent c in circuitEngine.RegisteredComponents)
            {
                if (c == null) continue;

                if (!dejaMisEnEvidence && c.Type == type)
                {
                    c.Highlight(highlightColor);
                    dejaMisEnEvidence = true;
                }
                else
                {
                    c.RemoveHighlight();
                }
            }
        }

        /// <summary>Calcule le score final selon la justesse et les indices utilisés.</summary>
        private float CalculerScore()
        {
            float max = CurrentTP != null ? CurrentTP.MaxScorePoints : 100f;
            float baseScore = max; // circuit validé = score plein
            float penalite = HintsUsed * penaliteIndice;
            return Mathf.Clamp(baseScore - penalite, 0f, max);
        }

        /// <summary>Sauvegarde le score du TP dans les PlayerPrefs.</summary>
        private void SauvegarderResultat(float score)
        {
            if (CurrentTP == null) return;

            string cle = $"TP_Score_{CurrentTP.TPName}";
            PlayerPrefs.SetFloat(cle, score);
            PlayerPrefs.Save();

            Debug.Log($"[TPManager] TP '{CurrentTP.TPName}' terminé — score {score:F0}, indices {HintsUsed}.");
        }
    }
}
