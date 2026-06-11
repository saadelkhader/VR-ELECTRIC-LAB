using UnityEngine;
using VRElectricLab.Electric;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Construit TOUT le système de câblage à l'exécution, de façon fiable :
    ///  1) ajoute une petite sphère visible sur chaque CableTerminal (point à viser)
    ///  2) crée plusieurs câbles saisissables (SimpleCable + 2 extrémités CableEnd)
    ///
    /// Évite l'assemblage fragile dans l'éditeur : un seul script monte tout au démarrage.
    /// À placer sur un GameObject vide de la scène (ex. __CableSystem__).
    /// </summary>
    public class CableSystemBootstrap : MonoBehaviour
    {
        [Header("Câbles à créer")]
        [SerializeField] private int cableCount = 3;
        [SerializeField] private Vector3 cablesOrigin = new Vector3(0f, 1.05f, 1.0f);
        [SerializeField] private float cableLength = 0.4f;
        [SerializeField] private float endRadius = 0.03f;

        [Header("Bornes visibles")]
        [SerializeField] private float terminalSize = 0.03f;

        private System.Collections.IEnumerator Start()
        {
            // Laisse les ComponentAutoWirer relier les bornes d'abord.
            yield return null;
            yield return null;

            RendreBornesVisibles();
            for (int i = 0; i < cableCount; i++)
                CreerCable(cablesOrigin + new Vector3(i * 0.1f, 0f, 0f), i);

            Debug.Log("[CableSystem] Bornes visibles + " + cableCount + " câbles créés. " +
                      "Clic gauche pour attraper une fiche rouge, relâche près d'une borne jaune pour brancher.");
        }

        // ─── 1) Bornes visibles ──────────────────────────────────────────────────

        private void RendreBornesVisibles()
        {
            var terminals = Object.FindObjectsByType<CableTerminal>(FindObjectsSortMode.None);
            foreach (var t in terminals)
            {
                // Sphère enfant pour voir où brancher.
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = "TerminalMarker";
                sphere.transform.SetParent(t.transform, false);
                sphere.transform.localPosition = Vector3.zero;
                sphere.transform.localScale = Vector3.one * terminalSize;
                // Pas de collider bloquant la saisie des composants.
                var col = sphere.GetComponent<Collider>();
                if (col != null) Destroy(col);

                // Couleur jaune (libre).
                var rend = sphere.GetComponent<Renderer>();
                if (rend != null)
                {
                    var mpb = new MaterialPropertyBlock();
                    mpb.SetColor("_BaseColor", new Color(0.9f, 0.8f, 0.2f));
                    rend.SetPropertyBlock(mpb);
                    // Donne le renderer à la borne pour le retour visuel (vert quand branché).
                }
            }
        }

        // ─── 2) Câbles saisissables ──────────────────────────────────────────────

        private void CreerCable(Vector3 center, int index)
        {
            // Racine du câble + LineRenderer + SimpleCable.
            var root = new GameObject($"SimpleCable_{index}");
            root.transform.position = center;

            var lr = root.AddComponent<LineRenderer>();
            lr.widthMultiplier = 0.006f;
            lr.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
                          ?? new Material(Shader.Find("Sprites/Default"));
            lr.startColor = lr.endColor = new Color(0.85f, 0.6f, 0.1f);

            var cable = root.AddComponent<SimpleCable>();

            // Deux extrémités saisissables.
            var endA = CreerExtremite(root.transform, center + Vector3.left * cableLength * 0.5f, true);
            var endB = CreerExtremite(root.transform, center + Vector3.right * cableLength * 0.5f, false);

            // Relie les références du câble par réflexion (champs privés sérialisés).
            SetPrive(cable, "endA", endA.transform);
            SetPrive(cable, "endB", endB.transform);
            SetPrive(cable, "line", lr);
        }

        private GameObject CreerExtremite(Transform parent, Vector3 pos, bool isA)
        {
            // Petite sphère = fiche saisissable.
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = isA ? "EndA" : "EndB";
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * (endRadius * 2f);

            // Couleur rouge (fiche).
            var rend = go.GetComponent<Renderer>();
            if (rend != null)
            {
                var mpb = new MaterialPropertyBlock();
                mpb.SetColor("_BaseColor", new Color(0.85f, 0.15f, 0.15f));
                rend.SetPropertyBlock(mpb);
            }

            // Rigidbody kinematic (saisissable par le contrôleur PC/VR, ne tombe pas).
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            // Marqueur d'extrémité (déclenche le snap au relâchement).
            var end = go.AddComponent<CableEnd>();
            SetPrive(end, "isEndA", isA);

            return go;
        }

        // ─── Réflexion ───────────────────────────────────────────────────────────

        private static void SetPrive(object cible, string champ, object valeur)
        {
            var f = cible.GetType().GetField(champ,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            if (f != null) f.SetValue(cible, valeur);
        }
    }
}
