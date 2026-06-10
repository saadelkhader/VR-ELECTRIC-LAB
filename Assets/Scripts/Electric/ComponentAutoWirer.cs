using UnityEngine;
using VRElectricLab.Components;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Câble automatiquement un composant électrique à ses bornes enfants (CircuitNode)
    /// et l'enregistre dans le CircuitEngine.
    ///
    /// Contourne la limite de MCP qui ne peut pas assigner de références vers des
    /// types abstraits (ElectricComponent) via l'éditeur distant.
    ///
    /// À placer sur le MÊME GameObject que le composant (Battery, Lamp, Switch, Ammeter…).
    /// Au démarrage, il :
    ///   1) relie chaque CircuitNode enfant à ce composant (parentComponent)
    ///   2) assigne les bornes de la batterie (terminalPlus/minus) si applicable
    ///   3) enregistre le composant dans CircuitEngine.Instance
    /// </summary>
    [RequireComponent(typeof(ElectricComponent))]
    public class ComponentAutoWirer : MonoBehaviour
    {
        [Tooltip("Index du CircuitNode enfant servant de borne + (batterie)")]
        [SerializeField] private int plusTerminalIndex = 0;
        [Tooltip("Index du CircuitNode enfant servant de borne - (batterie)")]
        [SerializeField] private int minusTerminalIndex = 1;

        private ElectricComponent comp;

        /// <summary>Câble les bornes au démarrage.</summary>
        private void Awake()
        {
            comp = GetComponent<ElectricComponent>();
            CablerBornes();
        }

        /// <summary>Enregistre dans le moteur une fois que tout est prêt.</summary>
        private void Start()
        {
            if (CircuitEngine.Instance != null)
                CircuitEngine.Instance.RegisterComponent(comp);
        }

        /// <summary>Relie chaque CircuitNode enfant au composant parent.</summary>
        private void CablerBornes()
        {
            CircuitNode[] nodes = GetComponentsInChildren<CircuitNode>();
            if (nodes.Length == 0) return;

            for (int i = 0; i < nodes.Length; i++)
                AssignerChampPrive(nodes[i], "parentComponent", comp);

            // Cas particulier de la batterie : relier terminalPlus / terminalMinus.
            if (comp is Battery battery)
            {
                int p = Mathf.Clamp(plusTerminalIndex, 0, nodes.Length - 1);
                int m = Mathf.Clamp(minusTerminalIndex, 0, nodes.Length - 1);
                AssignerChampPrive(battery, "terminalPlus", nodes[p]);
                AssignerChampPrive(battery, "terminalMinus", nodes[m]);
                AssignerChampPrive(nodes[p], "isPositiveTerminal", true);
                AssignerChampPrive(nodes[m], "isPositiveTerminal", false);
            }
        }

        /// <summary>Assigne un champ privé sérialisé par réflexion.</summary>
        private static void AssignerChampPrive(object cible, string nomChamp, object valeur)
        {
            var champ = cible.GetType().GetField(nomChamp,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            if (champ != null) champ.SetValue(cible, valeur);
        }
    }
}
