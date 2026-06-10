using UnityEngine;

namespace VRElectricLab.Components
{
    /// <summary>
    /// Empêche un composant de tomber à travers le sol :
    /// rend son Rigidbody kinematic au démarrage (il reste posé là où on le place).
    /// Le composant reste saisissable : le contrôleur le déplace puis le repose.
    /// </summary>
    public class StablePlacement : MonoBehaviour
    {
        private void Awake()
        {
            var rb = GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }
}
