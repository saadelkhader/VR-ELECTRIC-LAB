using System.Collections.Generic;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Résultat d'une résolution de circuit produit par CircuitSolver.
    /// Struct transportée dans l'événement CircuitSolved.
    /// </summary>
    public struct CircuitResult
    {
        /// <summary>Vrai si le circuit est fermé (boucle complète).</summary>
        public bool IsComplete;

        /// <summary>Vrai si court-circuit (résistance totale < 0.01 Ω).</summary>
        public bool IsShortCircuit;

        /// <summary>Vrai si le circuit est ouvert (boucle incomplète).</summary>
        public bool IsOpen;

        /// <summary>Tension totale fournie par la source (V).</summary>
        public float TotalVoltage;

        /// <summary>Résistance totale du circuit (Ω).</summary>
        public float TotalResistance;

        /// <summary>Courant principal (A).</summary>
        public float TotalCurrent;

        /// <summary>Tensions par nœud, indexées par NodeId.</summary>
        public Dictionary<string, float> NodeVoltages;

        /// <summary>Courants par branche, indexés par identifiant de composant.</summary>
        public Dictionary<string, float> BranchCurrents;

        /// <summary>Messages d'erreur éventuels rencontrés pendant la résolution.</summary>
        public List<string> Errors;

        /// <summary>Crée un résultat vide avec ses collections initialisées.</summary>
        public static CircuitResult CreerVide()
        {
            return new CircuitResult
            {
                NodeVoltages = new Dictionary<string, float>(),
                BranchCurrents = new Dictionary<string, float>(),
                Errors = new List<string>()
            };
        }
    }
}
