using System.Collections.Generic;
using System.Text;
using UnityEngine;
using VRElectricLab.Components;
using VRElectricLab.Electric;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Backend des réglages du laboratoire :
    ///  - Luminosité de la salle (intensité globale des lumières)
    ///  - Réinitialisation / nettoyage du circuit (supprime les composants ajoutés)
    ///  - Statistiques (nombre de composants par type)
    ///  - Infos projet / licence
    ///
    /// Appelé par les boutons du menu de réglages.
    /// </summary>
    public class LabSettings : MonoBehaviour
    {
        [Header("Luminosité")]
        [Tooltip("Lumières de la salle dont on règle l'intensité")]
        [SerializeField] private Light[] roomLights;
        [SerializeField] private float minIntensity = 0.2f;
        [SerializeField] private float maxIntensity = 2f;

        [Header("Infos projet")]
        [TextArea(3, 6)]
        [SerializeField] private string projectInfo =
            "VR Electric Lab — ENSAM\n" +
            "Laboratoire d'électricité virtuel.\n" +
            "Licence : usage pédagogique.\n" +
            "Moteur : Unity 6 + XR Interaction Toolkit.";

        private float[] baseIntensities;

        private void Awake()
        {
            // Mémorise les intensités d'origine pour les moduler.
            if (roomLights != null)
            {
                baseIntensities = new float[roomLights.Length];
                for (int i = 0; i < roomLights.Length; i++)
                    if (roomLights[i] != null) baseIntensities[i] = roomLights[i].intensity;
            }
        }

        // ─── Luminosité ──────────────────────────────────────────────────────────

        /// <summary>Règle la luminosité de la salle (t = 0..1, branché sur un slider).</summary>
        public void SetBrightness(float t)
        {
            t = Mathf.Clamp01(t);
            float facteur = Mathf.Lerp(minIntensity, maxIntensity, t);
            if (roomLights == null) return;

            for (int i = 0; i < roomLights.Length; i++)
            {
                if (roomLights[i] == null) continue;
                float bas = baseIntensities != null && i < baseIntensities.Length ? baseIntensities[i] : 1f;
                roomLights[i].intensity = bas * facteur;
            }
        }

        // ─── Réinitialisation du circuit ─────────────────────────────────────────

        /// <summary>
        /// Réinitialise le circuit : supprime les composants ajoutés (nommés "_Copy")
        /// et remet les autres à leur état initial.
        /// </summary>
        public void ResetCircuit()
        {
            var composants = Object.FindObjectsByType<ElectricComponent>(FindObjectsSortMode.None);
            foreach (var c in composants)
            {
                if (c == null) continue;
                if (c.name.EndsWith("_Copy"))
                {
                    if (CircuitEngine.Instance != null) CircuitEngine.Instance.UnregisterComponent(c);
                    Destroy(c.gameObject);
                }
                else
                {
                    c.ResetComponent();
                }
            }
            Debug.Log("[LabSettings] Circuit réinitialisé.");
        }

        // ─── Statistiques ────────────────────────────────────────────────────────

        /// <summary>Retourne un récapitulatif texte du nombre de composants par type.</summary>
        public string GetStats()
        {
            var counts = new Dictionary<ComponentType, int>();
            var composants = Object.FindObjectsByType<ElectricComponent>(FindObjectsSortMode.None);
            foreach (var c in composants)
            {
                if (c == null) continue;
                counts.TryGetValue(c.Type, out int n);
                counts[c.Type] = n + 1;
            }

            var sb = new StringBuilder();
            sb.AppendLine($"<b>Composants : {composants.Length}</b>");
            foreach (var kv in counts)
                sb.AppendLine($"  • {kv.Key} : {kv.Value}");
            return sb.ToString();
        }

        /// <summary>Retourne les infos du projet / licence.</summary>
        public string GetProjectInfo() => projectInfo;
    }
}
