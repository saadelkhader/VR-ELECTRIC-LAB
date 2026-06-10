using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Components;

namespace VRElectricLab.Data
{
    /// <summary>
    /// Solution attendue d'un TP : composants requis et valeurs cibles
    /// (avec tolérance). Sert de référence à CircuitValidator.
    /// </summary>
    [CreateAssetMenu(fileName = "TPSolution_", menuName = "VR Electric Lab/TP Solution")]
    public class TPSolution : ScriptableObject
    {
        [Header("Identité")]
        public string TPName;

        [Header("Composants requis")]
        public List<ComponentType> RequiredComponents = new List<ComponentType>();

        [Header("Valeurs attendues (± tolérance)")]
        public float ExpectedVoltage;
        public float ExpectedCurrent;
        public float ExpectedResistance;

        [Range(0f, 1f), Tooltip("Tolérance relative (0.05 = 5 %)")]
        public float Tolerance = 0.05f;

        [Header("Retour pédagogique")]
        [TextArea(1, 3)] public string SuccessMessage = "Circuit correct !";
        public List<string> HintMessages = new List<string>();
    }
}
