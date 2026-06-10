using System.Collections.Generic;
using VRElectricLab.Components;

namespace VRElectricLab.Electric
{
    /// <summary>
    /// Solveur de circuit STATIQUE.
    /// JAMAIS appelé dans Update() — uniquement depuis CircuitEngine en réponse
    /// à l'événement CircuitChanged.
    /// Résout par parcours en largeur (BFS) du graphe de nœuds.
    /// </summary>
    public static class CircuitSolver
    {
        // Seuil en dessous duquel on considère un court-circuit.
        private const float SeuilCourtCircuit = 0.01f;

        /// <summary>Résout le circuit formé par les composants fournis.</summary>
        public static CircuitResult Solve(List<ElectricComponent> components)
        {
            CircuitResult result = CircuitResult.CreerVide();

            // ── ÉTAPE 1 — Trouver la batterie source ─────────────────────────────
            Battery batterie = TrouverBatterie(components);
            if (batterie == null)
            {
                result.IsOpen = true;
                result.Errors.Add("Aucune batterie trouvée dans le circuit.");
                return result;
            }

            result.TotalVoltage = batterie.Voltage;

            CircuitNode bornePlus = batterie.TerminalPlus;
            CircuitNode borneMinus = batterie.TerminalMinus;
            if (bornePlus == null || borneMinus == null)
            {
                result.IsOpen = true;
                result.Errors.Add("Les bornes de la batterie ne sont pas assignées.");
                return result;
            }

            // ── ÉTAPE 2 — Parcours BFS depuis la borne + de la batterie ──────────
            // On visite les nœuds via les fils (ConnectedNodes) et via le chemin
            // interne des composants (d'une borne à l'autre), sauf la batterie
            // elle-même et les interrupteurs ouverts qui coupent le passage.
            HashSet<CircuitNode> visites = new HashSet<CircuitNode>();
            Queue<CircuitNode> file = new Queue<CircuitNode>();

            List<ElectricComponent> traverses = new List<ElectricComponent>();
            HashSet<ElectricComponent> traversesSet = new HashSet<ElectricComponent>();

            file.Enqueue(bornePlus);
            visites.Add(bornePlus);

            while (file.Count > 0)
            {
                CircuitNode noeud = file.Dequeue();

                // Connexions externes par les fils.
                if (noeud.ConnectedNodes != null)
                {
                    foreach (CircuitNode voisin in noeud.ConnectedNodes)
                    {
                        if (voisin != null && visites.Add(voisin))
                            file.Enqueue(voisin);
                    }
                }

                // Chemin interne du composant parent (sauf batterie / interrupteur ouvert).
                ElectricComponent comp = noeud.ParentComponent;
                if (comp == null || comp is Battery) continue;

                if (comp is Switch interrupteur && interrupteur.IsOpen)
                    continue; // interrupteur ouvert → pas de passage interne

                if (traversesSet.Add(comp))
                    traverses.Add(comp);

                if (comp.Terminals != null)
                {
                    foreach (CircuitNode borne in comp.Terminals)
                    {
                        if (borne != null && borne != noeud && visites.Add(borne))
                            file.Enqueue(borne);
                    }
                }
            }

            // ── ÉTAPE 3 — Le circuit est-il fermé ? ──────────────────────────────
            result.IsComplete = visites.Contains(borneMinus);
            if (!result.IsComplete)
            {
                result.IsOpen = true;
                result.Errors.Add("Circuit ouvert : la borne - n'est pas atteinte.");
                return result;
            }

            // ── ÉTAPE 4 — Résistance totale (série pour MVP) ─────────────────────
            float rTotal = 0f;
            foreach (ElectricComponent c in traverses)
                rTotal += c.Resistance;

            result.TotalResistance = rTotal;

            if (rTotal < SeuilCourtCircuit)
            {
                result.IsShortCircuit = true;
                result.Errors.Add("Court-circuit : résistance totale quasi nulle.");
            }

            // ── ÉTAPE 5 — Loi d'Ohm : I = U / R ──────────────────────────────────
            float rEffective = result.IsShortCircuit ? SeuilCourtCircuit : rTotal;
            float courant = batterie.Voltage / rEffective;
            result.TotalCurrent = courant;

            // Tensions des bornes de la source et courant de chaque branche.
            result.NodeVoltages[bornePlus.NodeId] = batterie.Voltage;
            result.NodeVoltages[borneMinus.NodeId] = 0f;

            foreach (ElectricComponent c in traverses)
            {
                // V_composant = I * R_composant (chute de tension).
                result.BranchCurrents[c.GetEntityId().ToString()] = courant;
            }

            // ── ÉTAPE 6 — Retourner le résultat ──────────────────────────────────
            return result;
        }

        /// <summary>Cherche le premier composant de type Battery dans la liste.</summary>
        private static Battery TrouverBatterie(List<ElectricComponent> components)
        {
            if (components == null) return null;
            foreach (ElectricComponent c in components)
                if (c is Battery batterie) return batterie;
            return null;
        }
    }
}
