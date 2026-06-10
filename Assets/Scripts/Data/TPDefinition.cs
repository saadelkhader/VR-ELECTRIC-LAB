using System;
using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Components;

namespace VRElectricLab.Data
{
    /// <summary>Niveau de difficulté d'un TP.</summary>
    public enum DifficultyLevel { Easy, Medium, Hard }

    /// <summary>
    /// Définition complète d'un TP (travaux pratiques) sous forme de ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "TP_", menuName = "VR Electric Lab/TP Definition")]
    public class TPDefinition : ScriptableObject
    {
        /// <summary>Une étape unitaire du TP.</summary>
        [Serializable]
        public class Step
        {
            public string StepTitle;
            [TextArea(1, 3)] public string Instruction; // texte affiché à l'étudiant
            [TextArea(1, 2)] public string Hint;         // indice si bloqué
            public ComponentType ExpectedComponent;       // composant à utiliser
            public bool RequiresConnection;                // doit-on connecter un fil ?
            public float TimeoutSeconds;                   // 0 = pas de limite
        }

        /// <summary>Exigence de composant pour la composition du circuit.</summary>
        [Serializable]
        public class ComponentRequirement
        {
            public ComponentType Type;
            public int Quantity = 1;
            public float? SpecificValue; // ex : résistance de 100 Ω exactement (null = libre)
        }

        [Header("Identité")]
        public string TPName = "TP1 — Loi d'Ohm";
        [TextArea(2, 5)] public string TPDescription;
        public Sprite TPThumbnail;

        [Header("Déroulé")]
        public List<Step> Steps = new List<Step>();

        [Header("Validation")]
        public TPSolution Solution;

        [Header("Paramètres")]
        public DifficultyLevel Difficulty = DifficultyLevel.Easy;
        public float MaxScorePoints = 100f;
        public bool AllowHints = true;
    }
}
