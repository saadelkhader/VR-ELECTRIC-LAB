using System;
using System.Collections.Generic;
using VRElectricLab.Components;
using VRElectricLab.Electric;

namespace VRElectricLab.Core
{
    /// <summary>
    /// Bus d'événements central du projet (pattern Singleton).
    /// Système pub/sub générique : les abonnés sont stockés dans un dictionnaire
    /// indexé par le type d'événement. Toutes les opérations sont thread-safe.
    ///
    /// Chaque « événement » est représenté par un type de message :
    ///   OnCircuitChanged()        → CircuitChanged
    ///   OnCircuitSolved(result)   → CircuitSolved
    ///   OnComponentSelected(c)    → ComponentSelected
    ///   OnTPStepCompleted(i)      → TPStepCompleted
    ///   OnShortCircuitDetected()  → ShortCircuitDetected
    ///   OnCircuitOpen()           → CircuitOpen
    /// </summary>
    public sealed class EventBus
    {
        // ─── Singleton ───────────────────────────────────────────────────────────

        private static EventBus instance;
        private static readonly object verrouInstance = new object();

        /// <summary>Accès à l'instance unique du bus (créée à la demande, thread-safe).</summary>
        public static EventBus Instance
        {
            get
            {
                lock (verrouInstance)
                {
                    if (instance == null)
                        instance = new EventBus();
                    return instance;
                }
            }
        }

        /// <summary>Constructeur privé — empêche toute instanciation externe.</summary>
        private EventBus() { }

        // ─── Stockage des abonnés ────────────────────────────────────────────────

        // Dictionnaire type d'événement → délégués abonnés (combinés en multicast).
        private readonly Dictionary<Type, Delegate> abonnes = new Dictionary<Type, Delegate>();
        private readonly object verrouAbonnes = new object();

        // ─── Abonnement ──────────────────────────────────────────────────────────

        /// <summary>Abonne un handler aux événements du type T.</summary>
        public void Subscribe<T>(Action<T> handler)
        {
            if (handler == null) return;

            lock (verrouAbonnes)
            {
                Type type = typeof(T);
                if (abonnes.TryGetValue(type, out Delegate existant))
                    abonnes[type] = Delegate.Combine(existant, handler);
                else
                    abonnes[type] = handler;
            }
        }

        // ─── Désabonnement ───────────────────────────────────────────────────────

        /// <summary>Désabonne un handler des événements du type T (évite les memory leaks).</summary>
        public void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null) return;

            lock (verrouAbonnes)
            {
                Type type = typeof(T);
                if (!abonnes.TryGetValue(type, out Delegate existant)) return;

                Delegate restant = Delegate.Remove(existant, handler);
                if (restant == null)
                    abonnes.Remove(type);
                else
                    abonnes[type] = restant;
            }
        }

        // ─── Publication ─────────────────────────────────────────────────────────

        /// <summary>Publie un événement du type T à tous les abonnés.</summary>
        public void Publish<T>(T evenement)
        {
            Action<T> handlers;

            // Copie locale sous verrou pour pouvoir invoquer hors du lock (thread-safe).
            lock (verrouAbonnes)
            {
                if (!abonnes.TryGetValue(typeof(T), out Delegate existant)) return;
                handlers = existant as Action<T>;
            }

            handlers?.Invoke(evenement);
        }

        // ─── Nettoyage ───────────────────────────────────────────────────────────

        /// <summary>Supprime tous les abonnements (à appeler lors d'un rechargement de scène).</summary>
        public void ClearAll()
        {
            lock (verrouAbonnes)
            {
                abonnes.Clear();
            }
        }
    }

    // ─── Types de messages ───────────────────────────────────────────────────────

    /// <summary>Déclenché quand un fil est connecté ou déconnecté.</summary>
    public readonly struct CircuitChanged { }

    /// <summary>Déclenché après la résolution du circuit ; transporte le résultat.</summary>
    public readonly struct CircuitSolved
    {
        public readonly CircuitResult Result;

        /// <summary>Crée le message avec le résultat de résolution.</summary>
        public CircuitSolved(CircuitResult result) => Result = result;
    }

    /// <summary>Déclenché quand un composant est sélectionné par l'utilisateur.</summary>
    public readonly struct ComponentSelected
    {
        public readonly ElectricComponent Component;

        /// <summary>Crée le message avec le composant sélectionné.</summary>
        public ComponentSelected(ElectricComponent component) => Component = component;
    }

    /// <summary>Déclenché quand une étape du TP est complétée ; transporte son index.</summary>
    public readonly struct TPStepCompleted
    {
        public readonly int StepIndex;

        /// <summary>Crée le message avec l'index de l'étape complétée.</summary>
        public TPStepCompleted(int stepIndex) => StepIndex = stepIndex;
    }

    /// <summary>Déclenché quand un court-circuit est détecté.</summary>
    public readonly struct ShortCircuitDetected { }

    /// <summary>Déclenché quand le circuit est ouvert (aucun courant ne circule).</summary>
    public readonly struct CircuitOpen { }
}
