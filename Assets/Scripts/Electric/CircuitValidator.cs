using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Components;
using VRElectricLab.Data;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Résultat d'une validation du circuit de l'étudiant.
    /// </summary>
    public struct ValidationResult
    {
        public bool IsCorrect;
        public float ScorePercent;          // 0 à 100
        public List<string> Errors;
        public List<string> Warnings;
        public float MeasuredVoltage;
        public float MeasuredCurrent;
        public float MeasuredResistance;

        /// <summary>Crée un résultat vide avec ses listes initialisées.</summary>
        public static ValidationResult CreerVide()
        {
            return new ValidationResult
            {
                Errors = new List<string>(),
                Warnings = new List<string>()
            };
        }
    }

    /// <summary>
    /// Compare le circuit réalisé par l'étudiant avec la solution attendue
    /// et produit un retour pédagogique. Valide automatiquement à chaque
    /// résolution du circuit.
    /// </summary>
    public class CircuitValidator : MonoBehaviour
    {
        [Header("Solution de référence")]
        [SerializeField] private TPSolution currentSolution;

        /// <summary>Dernier résultat de validation calculé.</summary>
        public ValidationResult LastValidation { get; private set; }

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>S'abonne à la résolution du circuit pour valider automatiquement.</summary>
        private void OnEnable()
        {
            EventBus.Instance.Subscribe<CircuitSolved>(OnCircuitSolved);
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<CircuitSolved>(OnCircuitSolved);
        }

        // ─── Solution courante ───────────────────────────────────────────────────

        /// <summary>Définit la solution de référence à valider.</summary>
        public void SetSolution(TPSolution solution)
        {
            currentSolution = solution;
        }

        // ─── Validation ──────────────────────────────────────────────────────────

        /// <summary>
        /// Compare un résultat de circuit avec la solution attendue.
        /// Vérifie les composants présents, compare les valeurs (± tolérance)
        /// et calcule un score partiel avec messages d'erreur précis.
        /// </summary>
        public ValidationResult Validate(CircuitResult circuit, TPSolution solution)
        {
            ValidationResult vr = ValidationResult.CreerVide();
            vr.MeasuredVoltage = circuit.TotalVoltage;
            vr.MeasuredCurrent = circuit.TotalCurrent;
            vr.MeasuredResistance = circuit.TotalResistance;

            if (solution == null)
            {
                vr.Errors.Add("Aucune solution de référence définie.");
                return vr;
            }

            int total = 0;
            int reussis = 0;

            // Composants requis présents.
            if (solution.RequiredComponents != null)
            {
                foreach (ComponentType type in solution.RequiredComponents)
                {
                    total++;
                    if (CheckComponentPresent(type)) reussis++;
                    else vr.Errors.Add($"Composant manquant : {type}");
                }
            }

            // Le circuit doit être fermé pour des mesures valides.
            if (!circuit.IsComplete)
                vr.Warnings.Add("Le circuit n'est pas fermé : aucun courant ne circule.");

            // Tension.
            total++;
            if (CheckValueInRange(circuit.TotalVoltage, solution.ExpectedVoltage, solution.Tolerance))
                reussis++;
            else
                vr.Errors.Add($"Tension mesurée {circuit.TotalVoltage:F2} V — attendue ~{solution.ExpectedVoltage:F2} V");

            // Courant.
            total++;
            if (CheckValueInRange(circuit.TotalCurrent, solution.ExpectedCurrent, solution.Tolerance))
                reussis++;
            else
                vr.Errors.Add($"Courant mesuré {circuit.TotalCurrent:F3} A — attendu ~{solution.ExpectedCurrent:F3} A");

            // Résistance.
            total++;
            if (CheckValueInRange(circuit.TotalResistance, solution.ExpectedResistance, solution.Tolerance))
                reussis++;
            else
                vr.Errors.Add($"Résistance mesurée {circuit.TotalResistance:F1} Ω — attendue ~{solution.ExpectedResistance:F1} Ω");

            // Score partiel.
            vr.ScorePercent = total > 0 ? (reussis / (float)total) * 100f : 0f;
            vr.IsCorrect = vr.Errors.Count == 0;

            // Indices en cas d'échec.
            if (!vr.IsCorrect && solution.HintMessages != null)
                vr.Warnings.AddRange(solution.HintMessages);

            return vr;
        }

        /// <summary>Vrai si un composant du type donné est présent dans le circuit.</summary>
        public bool CheckComponentPresent(ComponentType type)
        {
            CircuitEngine moteur = CircuitEngine.Instance;
            if (moteur == null) return false;

            foreach (ElectricComponent c in moteur.RegisteredComponents)
                if (c != null && c.Type == type) return true;

            return false;
        }

        /// <summary>Vrai si la valeur mesurée est dans la tolérance relative autour de l'attendue.</summary>
        public bool CheckValueInRange(float measured, float expected, float tol)
        {
            float marge = Mathf.Approximately(expected, 0f) ? tol : Mathf.Abs(expected) * tol;
            return Mathf.Abs(measured - expected) <= marge;
        }

        // ─── Validation automatique ──────────────────────────────────────────────

        /// <summary>Valide automatiquement à chaque résolution du circuit.</summary>
        private void OnCircuitSolved(CircuitSolved evt)
        {
            if (currentSolution == null) return;

            LastValidation = Validate(evt.Result, currentSolution);

            if (LastValidation.IsCorrect)
                Debug.Log($"[CircuitValidator] ✓ {currentSolution.SuccessMessage} (score {LastValidation.ScorePercent:F0}%)");
        }
    }
}
