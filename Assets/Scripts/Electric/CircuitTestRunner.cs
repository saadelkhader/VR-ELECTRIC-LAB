using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VRElectricLab.Core;
using VRElectricLab.Components;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Banc de test autonome : construit par CODE un circuit série
    /// Batterie → Résistance → Lampe → retour, l'enregistre dans CircuitEngine,
    /// le relie, déclenche la résolution et affiche le résultat dans la console.
    ///
    /// But : prouver que le backend électrique fonctionne de bout en bout,
    /// indépendamment de la VR et des modèles 3D.
    /// </summary>
    public class CircuitTestRunner : MonoBehaviour
    {
        [Header("Paramètres du circuit de test")]
        [SerializeField] private float tensionBatterie = 9f;      // V
        [SerializeField] private float resistanceOhms = 100f;     // Ω
        [SerializeField] private bool lancerAuDemarrage = true;

        private CircuitEngine engine;
        private Battery battery;
        private Resistor resistor;
        private Lamp lamp;

        /// <summary>Construit et résout le circuit au démarrage.</summary>
        private void Start()
        {
            if (lancerAuDemarrage)
                StartCoroutine(ConstruireEtTester());
        }

        /// <summary>Monte le circuit, attend la résolution puis logge le résultat.</summary>
        private IEnumerator ConstruireEtTester()
        {
            Debug.Log("═══════════ TEST CIRCUIT — DÉBUT ═══════════");

            // 1) Moteur de circuit.
            engine = CircuitEngine.Instance;
            if (engine == null)
            {
                engine = new GameObject("CircuitEngine_Test").AddComponent<CircuitEngine>();
                yield return null; // laisse Awake s'exécuter (abonnement EventBus)
            }

            // 2) Construit les 3 composants par code.
            battery = CreerBatterie();
            resistor = CreerResistance();
            lamp = CreerLampe();

            // 3) Enregistre dans le moteur.
            engine.RegisterComponent(battery);
            engine.RegisterComponent(resistor);
            engine.RegisterComponent(lamp);

            // 4) Câblage série : + batterie → R → Lampe → - batterie.
            //    On relie les NŒUDS des bornes via ConnectTo (= un fil idéal).
            //    Battery.+  ──fil──  Resistor.borneA
            //    Resistor.borneB ──fil── Lamp.borneA
            //    Lamp.borneB ──fil── Battery.-
            Relier(battery.TerminalPlus, resistor.Terminals[0]);
            Relier(resistor.Terminals[1], lamp.Terminals[0]);
            Relier(lamp.Terminals[1], battery.TerminalMinus);

            // 5) Notifie le moteur → déclenche CircuitSolver (coroutine anti-spam).
            EventBus.Instance.Publish(new CircuitChanged());

            // 6) Attend la résolution différée + une frame de marge.
            yield return new WaitForSeconds(0.3f);

            // 7) Affiche le résultat calculé par le backend.
            CircuitResult r = engine.LastResult;
            Debug.Log($"[TEST] Circuit complet ? {r.IsComplete}");
            Debug.Log($"[TEST] Tension totale : {r.TotalVoltage:F2} V");
            Debug.Log($"[TEST] Résistance totale : {r.TotalResistance:F1} Ω");
            Debug.Log($"[TEST] Courant : {r.TotalCurrent:F4} A  (attendu ≈ {tensionBatterie / (resistanceOhms + 10f):F4} A)");
            Debug.Log($"[TEST] Lampe allumée ? {lamp.IsOn}  | luminosité interne calculée via OnCircuitUpdated");

            if (r.IsComplete && r.TotalCurrent > 0.001f)
                Debug.Log("✅ SUCCÈS : le circuit est fermé et un courant circule. La lampe reçoit du courant !");
            else
                Debug.LogWarning("❌ ÉCHEC : le circuit n'est pas fermé ou aucun courant. Vérifier le câblage.");

            Debug.Log("═══════════ TEST CIRCUIT — FIN ═══════════");
        }

        // ─── Construction des composants ─────────────────────────────────────────

        /// <summary>Crée une batterie avec 2 bornes (TerminalPlus/Minus).</summary>
        private Battery CreerBatterie()
        {
            var go = new GameObject("Battery_Test");
            var bat = go.AddComponent<Battery>();

            // Bornes = CircuitNode enfants, reliés au composant parent.
            var plus = CreerBorne(go, "Terminal_Plus", bat, estPositif: true);
            var minus = CreerBorne(go, "Terminal_Minus", bat, estPositif: false);

            // Injecte les valeurs sérialisées par réflexion (champs privés).
            AssignerChampPrive(bat, "emf", tensionBatterie);
            AssignerChampPrive(bat, "terminalPlus", plus);
            AssignerChampPrive(bat, "terminalMinus", minus);
            return bat;
        }

        /// <summary>Crée une résistance avec 2 bornes.</summary>
        private Resistor CreerResistance()
        {
            var go = new GameObject("Resistor_Test");
            var res = go.AddComponent<Resistor>();
            CreerBorne(go, "Terminal_A", res, true);
            CreerBorne(go, "Terminal_B", res, false);
            AssignerChampPrive(res, "resistanceValue", resistanceOhms);
            return res;
        }

        /// <summary>Crée une lampe avec 2 bornes.</summary>
        private Lamp CreerLampe()
        {
            var go = new GameObject("Lamp_Test");
            var lmp = go.AddComponent<Lamp>();
            CreerBorne(go, "Terminal_A", lmp, true);
            CreerBorne(go, "Terminal_B", lmp, false);
            return lmp;
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        /// <summary>Crée un CircuitNode enfant rattaché au composant et l'ajoute à ses Terminals.</summary>
        private CircuitNode CreerBorne(GameObject parent, string nom, ElectricComponent comp, bool estPositif)
        {
            var go = new GameObject(nom);
            go.transform.SetParent(parent.transform, false);
            var node = go.AddComponent<CircuitNode>();

            // Rattache le nœud au composant parent (champ privé parentComponent).
            AssignerChampPrive(node, "parentComponent", comp);
            AssignerChampPrive(node, "isPositiveTerminal", estPositif);

            // Ajoute à la liste Terminals du composant.
            comp.Terminals.Add(node);
            return node;
        }

        /// <summary>Relie deux nœuds (équivaut à un fil idéal).</summary>
        private void Relier(CircuitNode a, CircuitNode b)
        {
            if (a != null && b != null) a.ConnectTo(b);
        }

        /// <summary>Assigne un champ privé sérialisé par réflexion (pour le test uniquement).</summary>
        private static void AssignerChampPrive(object cible, string nomChamp, object valeur)
        {
            var champ = cible.GetType().GetField(nomChamp,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            if (champ != null) champ.SetValue(cible, valeur);
            else Debug.LogWarning($"[TEST] Champ privé '{nomChamp}' introuvable sur {cible.GetType().Name}");
        }
    }
}
