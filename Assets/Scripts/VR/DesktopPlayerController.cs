using UnityEngine;
using UnityEngine.InputSystem;
using VRElectricLab.Components;
using VRElectricLab.UI;

namespace VRElectricLab.VR
{
    /// <summary>
    /// Contrôleur joueur clavier/souris pour tester le labo sur PC (hors casque VR).
    /// Utilise le NOUVEAU Input System (Keyboard/Mouse), compatible avec le projet VR.
    /// - ZQSD / WASD : se déplacer
    /// - Souris : regarder autour
    /// - Espace : monter ; Shift gauche : descendre ; Ctrl : plus vite
    /// - Échap : libérer/recapturer le curseur
    /// - Clic gauche : attraper / relâcher l'objet visé (Rigidbody)
    /// </summary>
    public class DesktopPlayerController : MonoBehaviour
    {
        [Header("Déplacement")]
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private float fastMultiplier = 2f;

        [Header("Caméra")]
        [SerializeField] private float lookSensitivity = 0.1f;
        [SerializeField] private float pitchMin = -85f;
        [SerializeField] private float pitchMax = 85f;

        [Header("Saisie d'objets")]
        [SerializeField] private float grabDistance = 3f;
        [SerializeField] private float holdDistance = 0.6f;
        [SerializeField] private LayerMask grabbableMask = ~0;

        private float yaw;
        private float pitch;
        private Rigidbody heldObject;
        private bool heldWasKinematic;

        /// <summary>Initialise les angles et capture le curseur.</summary>
        private void Start()
        {
            Vector3 e = transform.eulerAngles;
            yaw = e.y;
            pitch = e.x;
            VerrouillerCurseur(true);
        }

        /// <summary>Gère regard, déplacement et saisie chaque frame.</summary>
        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null) return; // pas de périphérique (ex. casque only)

            GererCurseur(keyboard);

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Regarder(mouse);
                Deplacer(keyboard);
            }

            GererSaisie(mouse);
        }

        /// <summary>Oriente la caméra selon le déplacement de la souris.</summary>
        private void Regarder(Mouse mouse)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * lookSensitivity;
            pitch -= delta.y * lookSensitivity;
            pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        /// <summary>Déplace le joueur (ZQSD/WASD + monter/descendre).</summary>
        private void Deplacer(Keyboard k)
        {
            float h = 0f, v = 0f;
            if (k.aKey.isPressed || k.qKey.isPressed) h -= 1f;
            if (k.dKey.isPressed) h += 1f;
            if (k.wKey.isPressed || k.zKey.isPressed) v += 1f;
            if (k.sKey.isPressed) v -= 1f;

            Vector3 dir = transform.right * h + transform.forward * v;
            dir.y = 0f;
            dir.Normalize();

            if (k.spaceKey.isPressed) dir += Vector3.up;
            if (k.leftShiftKey.isPressed) dir += Vector3.down;

            float speed = moveSpeed * (k.leftCtrlKey.isPressed ? fastMultiplier : 1f);
            transform.position += dir * speed * Time.deltaTime;
        }

        /// <summary>Capture/libère le curseur avec Échap.</summary>
        private void GererCurseur(Keyboard k)
        {
            if (k.escapeKey.wasPressedThisFrame)
                VerrouillerCurseur(Cursor.lockState != CursorLockMode.Locked);
        }

        /// <summary>Verrouille (true) ou libère (false) le curseur au centre.</summary>
        private void VerrouillerCurseur(bool verrouiller)
        {
            Cursor.lockState = verrouiller ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !verrouiller;
        }

        // ─── Saisie d'objets ─────────────────────────────────────────────────────

        /// <summary>Attrape/relâche au clic gauche ; bascule un interrupteur si visé.</summary>
        private void GererSaisie(Mouse mouse)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (heldObject != null) { Relacher(); }
                else if (!TenterCliquerBouton() && !TenterBasculerInterrupteur()) Attraper();
            }

            if (heldObject != null)
            {
                Vector3 cible = transform.position + transform.forward * holdDistance;
                heldObject.MovePosition(cible);
            }
        }

        /// <summary>Si l'objet visé est un bouton de spawn, l'active et retourne vrai.</summary>
        private bool TenterCliquerBouton()
        {
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, grabDistance, grabbableMask))
            {
                SpawnButton btn = hit.collider.GetComponentInParent<SpawnButton>();
                if (btn != null) { btn.Press(); return true; }
            }
            return false;
        }

        /// <summary>Si l'objet visé contient un interrupteur, le bascule et retourne vrai.</summary>
        private bool TenterBasculerInterrupteur()
        {
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, grabDistance, grabbableMask))
            {
                Switch sw = hit.collider.GetComponentInParent<Switch>();
                if (sw != null)
                {
                    sw.Toggle();
                    return true;
                }
            }
            return false;
        }

        /// <summary>Tente d'attraper l'objet visé par le centre de l'écran.</summary>
        private void Attraper()
        {
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, grabDistance, grabbableMask))
            {
                // Cherche le Rigidbody sur le collider OU sur un parent (modèles GLB).
                Rigidbody rb = hit.rigidbody;
                if (rb == null) rb = hit.collider.GetComponentInParent<Rigidbody>();
                if (rb != null)
                {
                    heldObject = rb;
                    heldWasKinematic = rb.isKinematic;
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }
            }
        }

        /// <summary>Relâche l'objet tenu ; si c'est une extrémité de câble, tente le branchement.</summary>
        private void Relacher()
        {
            if (heldObject == null) return;
            heldObject.isKinematic = heldWasKinematic;
            heldObject.useGravity = true;

            // Si l'objet relâché est une extrémité de câble, déclenche le branchement.
            var cableEnd = heldObject.GetComponentInParent<VRElectricLab.Wire.CableEnd>();
            if (cableEnd != null) cableEnd.OnReleased();

            heldObject = null;
        }
    }
}
