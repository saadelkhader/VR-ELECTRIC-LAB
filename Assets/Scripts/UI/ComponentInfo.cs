using UnityEngine;
using VRElectricLab.Components;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Porte les informations pédagogiques d'un composant électrique :
    /// nom, description, astuce, rôle/symbole. Lues par le système de survol (?).
    /// Si les champs sont vides, des valeurs par défaut sont déduites du type.
    /// </summary>
    public class ComponentInfo : MonoBehaviour
    {
        [Header("Informations affichées")]
        [SerializeField] private string componentName;
        [TextArea(2, 4)] [SerializeField] private string description;
        [TextArea(1, 3)] [SerializeField] private string educationalTip;
        [SerializeField] private string roleSymbol;

        private ElectricComponent comp;

        /// <summary>Nom du composant (déduit si vide).</summary>
        public string ComponentName => string.IsNullOrEmpty(componentName)
            ? (comp != null ? comp.ComponentName : name)
            : componentName;

        public string Description => string.IsNullOrEmpty(description) ? DefautDescription() : description;
        public string EducationalTip => string.IsNullOrEmpty(educationalTip) ? DefautTip() : educationalTip;
        public string RoleSymbol => string.IsNullOrEmpty(roleSymbol) ? DefautSymbole() : roleSymbol;

        /// <summary>Valeurs électriques courantes (si un composant est présent).</summary>
        public ElectricComponent Component => comp;

        private void Awake()
        {
            comp = GetComponent<ElectricComponent>();
        }

        // ─── Valeurs par défaut selon le type ────────────────────────────────────

        private string DefautDescription()
        {
            if (comp == null) return "Composant électrique.";
            switch (comp.Type)
            {
                case ComponentType.Battery:   return "Source de tension continue (DC). Fournit l'énergie au circuit.";
                case ComponentType.Resistor:  return "Composant passif qui limite le courant (loi d'Ohm : U = R·I).";
                case ComponentType.Lamp:      return "S'allume quand un courant suffisant la traverse.";
                case ComponentType.Switch:    return "Ouvre ou ferme le circuit pour laisser passer ou couper le courant.";
                case ComponentType.Ammeter:   return "Mesure le courant. Se branche EN SÉRIE dans le circuit.";
                case ComponentType.Voltmeter: return "Mesure la tension. Se branche EN PARALLÈLE sur un composant.";
                case ComponentType.Coil:      return "Bobine (inductance) : s'oppose aux variations de courant.";
                case ComponentType.Capacitor: return "Condensateur : stocke de l'énergie sous forme de charge.";
                default: return "Composant électrique.";
            }
        }

        private string DefautTip()
        {
            if (comp == null) return "";
            switch (comp.Type)
            {
                case ComponentType.Battery:   return "💡 Respecte la polarité : borne + et borne −.";
                case ComponentType.Resistor:  return "💡 Plus la résistance est grande, plus le courant est faible.";
                case ComponentType.Lamp:      return "💡 Une surtension peut la faire griller !";
                case ComponentType.Switch:    return "💡 Ferme l'interrupteur pour que le courant circule.";
                case ComponentType.Ammeter:   return "💡 Toujours en SÉRIE, jamais en parallèle.";
                case ComponentType.Voltmeter: return "💡 Toujours en PARALLÈLE sur le composant à mesurer.";
                default: return "";
            }
        }

        private string DefautSymbole()
        {
            if (comp == null) return "";
            switch (comp.Type)
            {
                case ComponentType.Battery:   return "Symbole : ─┤├─   (source DC)";
                case ComponentType.Resistor:  return "Symbole : ─▭─   (résistance)";
                case ComponentType.Lamp:      return "Symbole : ─⊗─   (lampe)";
                case ComponentType.Switch:    return "Symbole : ─o/o─   (interrupteur)";
                case ComponentType.Ammeter:   return "Symbole : ─(A)─   (ampèremètre)";
                case ComponentType.Voltmeter: return "Symbole : ─(V)─   (voltmètre)";
                default: return "";
            }
        }
    }
}
