using System;
using UnityEngine;
using UnityEngine.XR;
using VRElectricLab.Electric;
using VRElectricLab.Data;

namespace VRElectricLab.Core
{
    /// <summary>États globaux de l'application.</summary>
    public enum GameState
    {
        MainMenu,
        Learning,
        Exam,
        Paused
    }

    /// <summary>
    /// Point d'entrée principal — Singleton persistant (DontDestroyOnLoad).
    /// Gère l'état global, le mode VR et le cycle de vie des sessions de TP.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ─── Singleton ───────────────────────────────────────────────────────────

        public static GameManager Instance { get; private set; }

        // ─── Références sérialisées ──────────────────────────────────────────────

        [Header("Références scène")]
        [SerializeField] private CircuitEngine circuitEngine;

        // ─── Propriétés publiques ────────────────────────────────────────────────

        /// <summary>État actuel de l'application.</summary>
        public GameState CurrentState { get; private set; }

        /// <summary>Vrai si un casque VR est connecté et actif.</summary>
        public bool IsVRMode { get; private set; }

        /// <summary>Horodatage (Time.time) du début de la session en cours.</summary>
        public float SessionStartTime { get; private set; }

        // ─── État interne ────────────────────────────────────────────────────────

        /// <summary>TP actuellement chargé (null si aucun).</summary>
        public TPDefinition CurrentTP { get; private set; }

        private GameState etatAvantPause;

        // ─── Cycle de vie Unity ──────────────────────────────────────────────────

        /// <summary>Initialise le singleton et l'état de départ.</summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            CurrentState = GameState.MainMenu;
            SessionStartTime = 0f;
        }

        /// <summary>Configure le mode VR une fois la scène prête.</summary>
        private void Start()
        {
            DetecterModeVR();
        }

        /// <summary>S'abonne aux événements du bus (règle OnEnable).</summary>
        private void OnEnable()
        {
            EventBus.Instance.Subscribe<ShortCircuitDetected>(OnShortCircuitDetected);
        }

        /// <summary>Se désabonne pour éviter les memory leaks (règle OnDisable).</summary>
        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<ShortCircuitDetected>(OnShortCircuitDetected);
        }

        /// <summary>Nettoie le singleton à la destruction.</summary>
        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ─── Détection VR ────────────────────────────────────────────────────────

        /// <summary>Détecte la présence d'un casque VR actif et met à jour IsVRMode.</summary>
        private void DetecterModeVR()
        {
            IsVRMode = XRSettings.isDeviceActive && !string.IsNullOrEmpty(XRSettings.loadedDeviceName);
            Debug.Log($"[GameManager] Mode VR : {(IsVRMode ? "actif" : "inactif")} ({XRSettings.loadedDeviceName})");
        }

        // ─── Gestion des sessions ────────────────────────────────────────────────

        /// <summary>Démarre une session en mode apprentissage avec le TP fourni.</summary>
        public void StartLearningMode(TPDefinition tp)
        {
            if (tp == null)
            {
                Debug.LogError("[GameManager] StartLearningMode : TPDefinition null.");
                return;
            }

            CurrentTP = tp;
            CurrentState = GameState.Learning;
            SessionStartTime = Time.time;
            Debug.Log($"[GameManager] Mode Apprentissage démarré — TP : {tp.name}");
        }

        /// <summary>Démarre une session en mode examen avec le TP fourni.</summary>
        public void StartExamMode(TPDefinition tp)
        {
            if (tp == null)
            {
                Debug.LogError("[GameManager] StartExamMode : TPDefinition null.");
                return;
            }

            CurrentTP = tp;
            CurrentState = GameState.Exam;
            SessionStartTime = Time.time;
            Debug.Log($"[GameManager] Mode Examen démarré — TP : {tp.name}");
        }

        /// <summary>Met la session en pause en mémorisant l'état précédent.</summary>
        public void PauseSession()
        {
            if (CurrentState == GameState.Paused) return;

            etatAvantPause = CurrentState;
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
            Debug.Log("[GameManager] Session en pause.");
        }

        /// <summary>Reprend la session à partir de l'état mémorisé avant la pause.</summary>
        public void ResumeSession()
        {
            if (CurrentState != GameState.Paused) return;

            CurrentState = etatAvantPause;
            Time.timeScale = 1f;
            Debug.Log("[GameManager] Session reprise.");
        }

        // ─── Gestionnaires d'événements ──────────────────────────────────────────

        /// <summary>Logge la détection d'un court-circuit reçue via le bus.</summary>
        private void OnShortCircuitDetected(ShortCircuitDetected evt)
        {
            Debug.LogWarning("[GameManager] Court-circuit détecté dans le circuit !");
        }
    }
}
