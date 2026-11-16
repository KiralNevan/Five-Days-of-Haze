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
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float sprintSpeed = 5f;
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
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction interactAction;
        private InputAction sprintAction;
        private Vector2 moveInput;
        private bool sprintHeld;
        private float pitch;
        private bool overlayOpen;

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
                    moveAction = playerMap.FindAction("Move", false);
                    lookAction = playerMap.FindAction("Look", false);
                    sprintAction = playerMap.FindAction("Sprint", false);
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
        }

        private void OnEnable()
        {
            moveAction?.Enable();
            lookAction?.Enable();
            sprintAction?.Enable();
            if (interactAction != null)
            {
                interactAction.Enable();
                interactAction.performed += OnInteractPerformed;
            }
        }

        private void OnDisable()
        {
            if (interactAction != null)
            {
                interactAction.performed -= OnInteractPerformed;
                interactAction.Disable();
            }
            moveAction?.Disable();
            lookAction?.Disable();
            sprintAction?.Disable();
        }

        private void Start()
        {
            LockCursor();
        }

        private void Update()
        {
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
                else
                {
                    OpenOverlay(monitorCanvas);
                }
                return;
            }

            if (overlayOpen)
            {
                moveInput = Vector2.zero;
                sprintHeld = false;
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                moveInput = Vector2.zero;
                sprintHeld = false;
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    LockCursor();
                }
                return;
            }

            UpdateLook();
            moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            sprintHeld = sprintAction != null && sprintAction.IsPressed();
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
            if (!overlayOpen && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
                if (move.sqrMagnitude > 1f)
                {
                    move.Normalize();
                }
                float speed = sprintHeld ? sprintSpeed : moveSpeed;
                velocity.x = move.x * speed;
                velocity.z = move.z * speed;
            }
            else
            {
                velocity.x = 0f;
                velocity.z = 0f;
            }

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
            if (interactPrompt == null)
            {
                return;
            }
            string label = GetInteractLabel();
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

        private string GetInteractLabel()
        {
            if (cameraPivot == null)
            {
                return null;
            }
            if (!Physics.Raycast(cameraPivot.position, cameraPivot.forward, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
            {
                return null;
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
            string label = GetInteractLabel();
            if (label == null)
            {
                return;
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
            overlayOpen = true;
            moveInput = Vector2.zero;
            sprintHeld = false;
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
            overlayOpen = false;
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
            LockCursor();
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
