using System.Collections;
using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Components;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Démo autonome : relie automatiquement les composants 3D de la scène en
    /// un circuit série fermé (Batterie+ → Lampe → Batterie-) au démarrage,
    /// pour voir la lampe s'allumer SANS câblage manuel.
    ///
    /// Trouve les composants par leur type. À retirer/désactiver une fois que
    /// le câblage VR par fils est en place.
    /// </summary>
    public class DemoCircuitWirer : MonoBehaviour
    {
        [SerializeField] private bool inclureInterrupteur = false;
        [SerializeField] private bool fermerInterrupteur = true;

        private IEnumerator Start()
        {
            // Laisse les Awake/Start des composants + ComponentAutoWirer s'exécuter.
            yield return null;
            yield return null;

            var battery = FindFirst<Battery>();
            var lamp = FindFirst<Lamp>();
            var sw = inclureInterrupteur ? FindFirst<Switch>() : null;

            if (battery == null || lamp == null)
            {
                Debug.LogWarning("[DemoCircuitWirer] Batterie ou Lampe introuvable dans la scène.");
                yield break;
            }

            if (battery.TerminalPlus == null || battery.TerminalMinus == null
                || lamp.Terminals.Count < 2)
            {
                Debug.LogWarning("[DemoCircuitWirer] Bornes non câblées (ComponentAutoWirer manquant ?).");
                yield break;
            }

            // Câblage série : Bat+ → Lampe.A , Lampe.B → Bat-
            //   (avec interrupteur optionnel intercalé : Bat+ → SW → Lampe.A)
            if (sw != null && sw.Terminals.Count >= 2)
            {
                if (fermerInterrupteur && sw.IsOpen) sw.Toggle();
                battery.TerminalPlus.ConnectTo(sw.Terminals[0]);
                sw.Terminals[1].ConnectTo(lamp.Terminals[0]);
            }
            else
            {
                battery.TerminalPlus.ConnectTo(lamp.Terminals[0]);
            }

            lamp.Terminals[1].ConnectTo(battery.TerminalMinus);

            // Déclenche la résolution.
            EventBus.Instance.Publish(new CircuitChanged());

            yield return new WaitForSeconds(0.3f);

            var engine = CircuitEngine.Instance;
            if (engine != null)
            {
                var r = engine.LastResult;
                Debug.Log($"[DEMO 3D] Circuit complet ? {r.IsComplete} | I = {r.TotalCurrent:F4} A | Lampe allumée ? {lamp.IsOn}");
                if (r.IsComplete && r.TotalCurrent > 0.001f)
                    Debug.Log("✅ [DEMO 3D] La belle ampoule 3D reçoit du courant et s'allume !");
            }
        }

        /// <summary>Trouve le premier composant actif d'un type donné.</summary>
        private static T FindFirst<T>() where T : ElectricComponent
        {
#if UNITY_2023_1_OR_NEWER
            return Object.FindFirstObjectByType<T>();
#else
            return Object.FindObjectOfType<T>();
#endif
        }
    }
}
