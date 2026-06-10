using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRElectricLab.Core
{
    /// <summary>
    /// Gère le chargement et le rechargement des scènes.
    /// Référencé par GameManager — ne pas utiliser FindObjectOfType pour y accéder.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        // ─── Cycle de vie Unity ──────────────────────────────────────────────────

        /// <summary>S'abonne aux événements de changement de scène Unity.</summary>
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneChargee;
        }

        /// <summary>Se désabonne pour éviter les memory leaks.</summary>
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneChargee;
        }

        // ─── Chargement de scènes ────────────────────────────────────────────────

        /// <summary>Recharge la scène actuellement active.</summary>
        public void RechargerSceneActive()
        {
            int index = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(index);
        }

        /// <summary>Charge une scène par son nom (doit figurer dans les Build Settings).</summary>
        public void ChargerScene(string nomScene)
        {
            if (string.IsNullOrEmpty(nomScene))
            {
                Debug.LogError("[SceneLoader] Nom de scène invalide.");
                return;
            }
            SceneManager.LoadScene(nomScene);
        }

        /// <summary>Charge une scène par son index de build.</summary>
        public void ChargerScene(int indexScene)
        {
            if (indexScene < 0 || indexScene >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError($"[SceneLoader] Index de scène invalide : {indexScene}");
                return;
            }
            SceneManager.LoadScene(indexScene);
        }

        // ─── Callback ────────────────────────────────────────────────────────────

        /// <summary>Appelé automatiquement par Unity après chaque chargement de scène.</summary>
        private void OnSceneChargee(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"[SceneLoader] Scène chargée : {scene.name}");
        }
    }
}
