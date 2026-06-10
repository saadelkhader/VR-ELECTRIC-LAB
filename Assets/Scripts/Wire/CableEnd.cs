using UnityEngine;

namespace VRElectricLab.Wire
{
    /// <summary>
    /// Marque une extrémité de câble saisissable. Quand on la relâche (VR ou PC),
    /// elle demande au câble parent de se brancher sur la borne la plus proche.
    /// </summary>
    public class CableEnd : MonoBehaviour
    {
        [Tooltip("Vrai si c'est l'extrémité A du câble, faux pour B")]
        [SerializeField] private bool isEndA = true;

        private SimpleCable cable;

        private void Awake()
        {
            cable = GetComponentInParent<SimpleCable>();
        }

        /// <summary>Appelé quand l'extrémité est relâchée (par le contrôleur PC ou un event VR).</summary>
        public void OnReleased()
        {
            if (cable == null) return;
            if (isEndA) cable.TrySnapA();
            else cable.TrySnapB();
        }
    }
}
