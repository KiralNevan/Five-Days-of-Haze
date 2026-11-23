using FiveDaysOfHaze.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.Player
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundCheckDistance = 0.2f;
        [SerializeField] private LayerMask groundMask = ~(1 << 2);
        [SerializeField] private float interactDistance = 2.6f;
        [SerializeField] private LayerMask interactMask = ~(1 << 2);
        [SerializeField] private GameObject monitorCanvas;
        [SerializeField] private GameObject documentCanvas;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private GameObject interactPrompt;
        [SerializeField] private Text interactPromptText;

        private Rigidbody body;
        private InputAction lookAction;
        private InputAction interactAction;
        private float pitch;
        private bool overlayOpen;
        private bool modalOverlay;
        private DeskHoverHighlighter activeHighlighter;
        private IDeskInteractable hoveredInteractable;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (cameraPivot == null && Camera.main != null)
            {
                cameraPivot = Camera.main.transform;
            }
            if (cameraPivot != null)
            {
                pitch = cameraPivot.localEulerAngles.x;
                if (pitch > 180f)
                {
                    pitch -= 360f;
                }
            }
            if (inputActions != null)
            {
                InputActionMap playerMap = inputActions.FindActionMap("Player", false);
                InputActionMap deskMap = inputActions.FindActionMap("Desk", false);
                if (playerMap != null)
                {
                    lookAction = playerMap.FindAction("Look", false);
                }
                if (deskMap != null)
                {
                    interactAction = deskMap.FindAction("Interact", false);
                }
            }
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
            if (monitorCanvas != null)
            {
                monitorCanvas.SetActive(false);
            }
            if (documentCanvas != null)
            {
                documentCanvas.SetActive(false);
            }
            if (phoneCanvas != null)
            {
                phoneCanvas.SetActive(false);
            }
        }

        private void OnEnable()
        {
            lookAction?.Enable();
            if (interactAction != null)
            {
                interactAction.Enable();
                interactAction.performed += OnInteractPerformed;
            }
        }

        private void OnDisable()
        {
            ClearHover();
            if (interactAction != null)
            {
                interactAction.performed -= OnInteractPerformed;
                interactAction.Disable();
            }
            lookAction?.Disable();
        }

        private void Start()
        {
            LockCursor();
        }

        private void Update()
        {
            if (modalOverlay)
            {
                return;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (overlayOpen)
                {
                    CloseOverlay();
                }
                else
                {
                    UnlockCursor();
                }
                return;
            }

            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                if (overlayOpen)
                {
                    CloseOverlay();
                }
                return;
            }

            if (overlayOpen)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    LockCursor();
                }
                return;
            }

            UpdateLook();
            UpdatePrompt();
        }

        private void UpdateLook()
        {
            if (lookAction == null || cameraPivot == null)
            {
                return;
            }
            Vector2 look = lookAction.ReadValue<Vector2>();
            if (look.sqrMagnitude <= 0f)
            {
                return;
            }
            transform.Rotate(Vector3.up, look.x * lookSensitivity, Space.Self);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -55f, 65f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void FixedUpdate()
        {
            if (body == null)
            {
                return;
            }

            // Safety net: jika pemain jatuh menembus lantai (y < -0.5), kembalikan ke posisi awal yang aman
            if (transform.position.y < -0.5f)
            {
                body.linearVelocity = Vector3.zero;
                transform.position = new Vector3(0f, 0.05f, 1.75f);
                return;
            }

            Vector3 velocity = body.linearVelocity;
            velocity.x = 0f;
            velocity.z = 0f;

            if (CheckGrounded())
            {
                if (velocity.y < 0f)
                {
                    velocity.y = -2f;
                }
            }
            else
            {
                velocity.y += gravity * Time.fixedDeltaTime;
            }
            body.linearVelocity = velocity;
        }

        private bool CheckGrounded()
        {
            Vector3 origin = transform.position + Vector3.up * 0.1f;
            Vector3 halfExtents = new Vector3(0.26f, 0.05f, 0.26f);
            return Physics.BoxCast(origin, halfExtents, Vector3.down, out _, Quaternion.identity, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);
        }

        private void UpdatePrompt()
        {
            string label = ResolveInteractTarget(out hoveredInteractable, out DeskHoverHighlighter highlighter);
            SetHoverHighlighter(highlighter);

            if (interactPrompt == null)
            {
                return;
            }
            bool show = label != null;
            if (interactPrompt.activeSelf != show)
            {
                interactPrompt.SetActive(show);
            }
            if (show && interactPromptText != null)
            {
                interactPromptText.text = "E   " + label;
            }
        }

        private string ResolveInteractTarget(out IDeskInteractable interactable, out DeskHoverHighlighter highlighter)
        {
            interactable = null;
            highlighter = null;
            if (cameraPivot == null)
            {
                return null;
            }
            if (!Physics.Raycast(cameraPivot.position, cameraPivot.forward, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
            {
                return null;
            }

            interactable = hit.collider.GetComponentInParent<IDeskInteractable>();
            highlighter = hit.collider.GetComponentInParent<DeskHoverHighlighter>();
            if (highlighter == null && interactable is Component interactComponent)
            {
                highlighter = interactComponent.GetComponentInChildren<DeskHoverHighlighter>();
            }

            if (interactable != null)
            {
                return LabelForItemId(interactable.ItemId);
            }

            string target = FindTargetName(hit.collider.transform);
            if (target == null)
            {
                return null;
            }
            if (target.StartsWith("Monitor"))
            {
                return "BUKA MONITOR";
            }
            if (target.StartsWith("Phone"))
            {
                return "ANGKAT TELEPON";
            }
            if (target.StartsWith("Document") || target.StartsWith("Stamp"))
            {
                return "PERIKSA DOKUMEN";
            }
            return null;
        }

        private static string LabelForItemId(string itemId)
        {
            if (itemId == DeskItemId.Monitor)
            {
                return "BUKA MONITOR";
            }
            if (itemId == DeskItemId.Telepon)
            {
                return "ANGKAT TELEPON";
            }
            if (itemId == DeskItemId.Berkas)
            {
                return "PERIKSA DOKUMEN";
            }
            return null;
        }

        private void SetHoverHighlighter(DeskHoverHighlighter next)
        {
            if (activeHighlighter == next)
            {
                return;
            }
            if (activeHighlighter != null)
            {
                activeHighlighter.SetHovered(false);
            }
            activeHighlighter = next;
            if (activeHighlighter != null)
            {
                activeHighlighter.SetHovered(true);
            }
        }

        private void ClearHover()
        {
            hoveredInteractable = null;
            SetHoverHighlighter(null);
        }

        private static string FindTargetName(Transform current)
        {
            while (current != null)
            {
                string name = current.name;
                if (name.StartsWith("Monitor") || name.StartsWith("Phone") || name.StartsWith("Document") || name.StartsWith("Stamp"))
                {
                    return name;
                }
                current = current.parent;
            }
            return null;
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (overlayOpen || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }
            string label = ResolveInteractTarget(out IDeskInteractable interactable, out DeskHoverHighlighter _);
            if (label == null)
            {
                return;
            }
            if (interactable is DeskInteractable deskItem && deskItem.IsInitialized)
            {
                deskItem.Interact();
            }
            if (label == "BUKA MONITOR")
            {
                OpenOverlay(monitorCanvas);
            }
            else if (label == "ANGKAT TELEPON")
            {
                OpenOverlay(phoneCanvas);
            }
            else
            {
                OpenOverlay(documentCanvas);
            }
        }

        private void OpenOverlay(GameObject canvas)
        {
            if (canvas == null)
            {
                return;
            }
            ClearHover();
            overlayOpen = true;
            canvas.SetActive(true);
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
            UnlockCursor();
        }

        public void CloseOverlay()
        {
            if (monitorCanvas != null)
            {
                monitorCanvas.SetActive(false);
            }
            if (documentCanvas != null)
            {
                documentCanvas.SetActive(false);
            }
            if (phoneCanvas != null)
            {
                phoneCanvas.SetActive(false);
            }
            ClearHover();
            overlayOpen = false;
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
            LockCursor();
        }

        public void SetModalOverlay(bool open)
        {
            ClearHover();
            modalOverlay = open;
            overlayOpen = open;
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            if (open)
            {
                UnlockCursor();
            }
            else
            {
                LockCursor();
            }
        }

        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
