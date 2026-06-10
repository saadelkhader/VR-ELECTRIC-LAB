using UnityEngine;
using TMPro;
using VRElectricLab.Components;

namespace VRElectricLab.UI
{
    /// <summary>
    /// Affiche en permanence un petit nom flottant au-dessus du composant
    /// (ex. « Batterie »). Crée automatiquement le texte ; toujours face caméra.
    /// Simple et léger — remplace l'ancien système ? cliquable.
    /// </summary>
    public class ComponentLabel : MonoBehaviour
    {
        [SerializeField] private string labelOverride;
        [SerializeField] private float height = 0.12f;
        [SerializeField] private float fontSize = 1.5f;

        private TextMeshPro tmp;
        private Transform cam;

        private void Start()
        {
            // Nom : surcharge, sinon nom du composant, sinon nom de l'objet.
            string nom = labelOverride;
            if (string.IsNullOrEmpty(nom))
            {
                var comp = GetComponent<ElectricComponent>();
                nom = comp != null ? comp.ComponentName : name;
            }

            // Crée le texte flottant.
            var go = new GameObject("Label");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.up * height;

            tmp = go.AddComponent<TextMeshPro>();
            tmp.text = nom;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            // Petit rectangle pour le texte.
            var rt = tmp.rectTransform;
            rt.sizeDelta = new Vector2(2f, 0.5f);
            go.transform.localScale = Vector3.one * 0.05f;

            if (Camera.main != null) cam = Camera.main.transform;
        }

        private void LateUpdate()
        {
            if (tmp == null) return;
            if (cam == null && Camera.main != null) cam = Camera.main.transform;
            if (cam != null)
                tmp.transform.forward = tmp.transform.position - cam.position;
        }
    }
}
