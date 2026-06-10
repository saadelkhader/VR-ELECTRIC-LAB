using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Components;
using VRElectricLab.Wire;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Orchestre la résolution du circuit. Singleton.
    /// Écoute CircuitChanged et lance une résolution différée (anti-spam),
    /// puis applique les résultats aux composants et aux fils.
    /// Ne résout JAMAIS dans Update().
    /// </summary>
    public class CircuitEngine : MonoBehaviour
    {
        // ─── Singleton ───────────────────────────────────────────────────────────

        public static CircuitEngine Instance { get; private set; }

        // ─── Configuration / état ────────────────────────────────────────────────

        [Header("Composants du circuit")]
        [SerializeField] private List<ElectricComponent> registeredComponents = new List<ElectricComponent>();

        [SerializeField, Tooltip("Délai avant résolution pour éviter le spam (s)")]
        private float solveDelay = 0.1f;

        /// <summary>Composants enregistrés dans le circuit.</summary>
        public List<ElectricComponent> RegisteredComponents => registeredComponents;

        /// <summary>Dernier résultat de résolution.</summary>
        public CircuitResult LastResult { get; private set; }

        /// <summary>Vrai pendant une résolution (évite les double-résolutions).</summary>
        public bool IsSolving { get; private set; }

        // ─── Cycle de vie ────────────────────────────────────────────────────────

        /// <summary>Initialise le singleton et s'abonne au changement de circuit.</summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            EventBus.Instance.Subscribe<CircuitChanged>(OnCircuitChanged);
        }

        /// <summary>Se désabonne proprement et nettoie le singleton.</summary>
        private void OnDestroy()
        {
            if (Instance == this)
            {
                EventBus.Instance.Unsubscribe<CircuitChanged>(OnCircuitChanged);
                Instance = null;
            }
        }

        // ─── Enregistrement des composants ───────────────────────────────────────

        /// <summary>Ajoute un composant à la liste suivie par le moteur.</summary>
        public void RegisterComponent(ElectricComponent c)
        {
            if (c != null && !registeredComponents.Contains(c))
                registeredComponents.Add(c);
        }

        /// <summary>Retire un composant de la liste suivie.</summary>
        public void UnregisterComponent(ElectricComponent c)
        {
            registeredComponents.Remove(c);
        }

        // ─── Résolution différée ─────────────────────────────────────────────────

        /// <summary>Réagit à un changement de topologie en planifiant une résolution.</summary>
        private void OnCircuitChanged(CircuitChanged evt)
        {
            if (IsSolving) return; // une résolution est déjà en cours
            StartCoroutine(SolveWithDelay());
        }

        /// <summary>Attend un court délai puis résout le circuit (anti-spam).</summary>
        private IEnumerator SolveWithDelay()
        {
            IsSolving = true;
            yield return new WaitForSeconds(solveDelay);

            LastResult = CircuitSolver.Solve(registeredComponents);
            ApplyResults(LastResult);

            EventBus.Instance.Publish(new CircuitSolved(LastResult));
            IsSolving = false;
        }

        // ─── Application des résultats ───────────────────────────────────────────

        /// <summary>Distribue tension/courant aux composants, colore les fils et signale les états.</summary>
        private void ApplyResults(CircuitResult result)
        {
            // 1) Mise à jour de chaque composant.
            for (int i = 0; i < registeredComponents.Count; i++)
            {
                ElectricComponent c = registeredComponents[i];
                if (c == null) continue;

                float courant = 0f;
                if (result.BranchCurrents != null)
                    result.BranchCurrents.TryGetValue(c.GetEntityId().ToString(), out courant);

                float tension;
                float courantComposant = courant;

                switch (c.Type)
                {
                    case ComponentType.Battery:
                        tension = result.TotalVoltage;
                        break;
                    case ComponentType.Voltmeter:
                        tension = result.TotalVoltage;
                        courantComposant = 0f;
                        break;
                    default:
                        tension = courant * c.Resistance;
                        break;
                }

                c.OnCircuitUpdated(tension, courantComposant);
            }

            // 2) Couleur des fils selon l'état du courant.
            bool circuitActif = result.IsComplete && Mathf.Abs(result.TotalCurrent) > 0.0001f;
            if (WireManager.Instance != null)
            {
                var fils = WireManager.Instance.ActiveWires;
                for (int i = 0; i < fils.Count; i++)
                {
                    if (fils[i] != null)
                        fils[i].SetCurrentState(circuitActif, result.IsShortCircuit);
                }
            }

            // 3) Signalement des états particuliers.
            if (result.IsShortCircuit)
                EventBus.Instance.Publish(new ShortCircuitDetected());
            else if (result.IsOpen)
                EventBus.Instance.Publish(new CircuitOpen());
        }
    }
}
