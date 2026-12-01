using System.Collections;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Interaction;
using UnityEngine;
using UnityEngine.EventSystems;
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
        [SerializeField] private float walkSpeed = 2.4f;
        [SerializeField] private float standEyeHeight = 1.66f;
        [SerializeField] private float postureDuration = 0.3f;
        [SerializeField] private float sitDistance = 2.4f;
        [SerializeField] private GameObject monitorCanvas;
        [SerializeField] private GameObject documentCanvas;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private GameObject interactPrompt;
        [SerializeField] private Text interactPromptText;

        private Rigidbody body;
        private InputAction lookAction;
        private InputAction moveAction;
        private InputAction interactAction;
        private float pitch;
        private bool overlayOpen;
        private bool modalOverlay;
        private bool seated = true;
        private bool postureBusy;
        private Coroutine focusRoutine;
        private Coroutine restoreFocusRoutine;
        private Coroutine postureRoutine;
        private Quaternion focusReturnRotation;
        private float focusReturnPitch;
        private bool hasFocusReturn;
        private Vector3 seatPosition;
        private Quaternion seatRotation;
        private float seatPitch;
        private float sitEyeHeight = 1.52f;
        private DeskHoverHighlighter activeHighlighter;
        private IDeskInteractable hoveredInteractable;
        private IAssistantInteractable hoveredAssistant;
        private ChairSeatInteractable hoveredChair;
        private CoffeeMugInteractable hoveredMug;
        private ChairSeatInteractable activeChair;
        private OfficeRoomRuntime roomRuntime;

        public bool IsSeated => seated;

        public bool IsModalOverlayOpen => modalOverlay;

        public bool IsPaused { get; private set; }

        public System.Action PauseToggle { get; set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            seatPosition = transform.position;
            seatRotation = transform.rotation;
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
                seatPitch = pitch;
                if (cameraPivot.localPosition.y > 0f)
                {
                    sitEyeHeight = cameraPivot.localPosition.y;
                }
            }
            if (inputActions != null)
            {
                InputActionMap playerMap = inputActions.FindActionMap("Player", false);
                InputActionMap deskMap = inputActions.FindActionMap("Desk", false);
                if (playerMap != null)
                {
                    lookAction = playerMap.FindAction("Look", false);
                    moveAction = playerMap.FindAction("Move", false);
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
            ApplyStoredSettings();
            GameSettingsStore.OnSettingsChanged += ApplyStoredSettings;
            lookAction?.Enable();
            moveAction?.Enable();
            if (interactAction != null)
            {
                interactAction.Enable();
                interactAction.performed += OnInteractPerformed;
            }
        }

        private void OnDisable()
        {
            GameSettingsStore.OnSettingsChanged -= ApplyStoredSettings;
            ClearHover();
            if (interactAction != null)
            {
                interactAction.performed -= OnInteractPerformed;
                interactAction.Disable();
            }
            lookAction?.Disable();
            moveAction?.Disable();
        }

        private void ApplyStoredSettings()
        {
            lookSensitivity = GameSettingsStore.MouseSensitivity;
        }

        private void Start()
        {
            if (body != null)
            {
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                body.constraints = RigidbodyConstraints.FreezeRotation;
            }

            roomRuntime = OfficeRoomRuntime.Ensure(transform, seatPosition, seatRotation, seatPitch, sitEyeHeight);
            if (roomRuntime != null)
            {
                activeChair = roomRuntime.AryaDeskChair;
                if (activeChair != null)
                {
                    activeChair.SetOccupied(seated);
                }

                roomRuntime.SetDeskBlockerEnabled(!seated);
            }

            LockCursor();
        }

        private void Update()
        {
            if (IsPaused)
            {
                if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    PauseToggle?.Invoke();
                }

                return;
            }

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
                else if (PauseToggle != null)
                {
                    PauseToggle();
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
                    // Jangan kunci kursor kalau pemain sedang mengklik elemen UI yang masih aktif
                    bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                    if (!overUi)
                    {
                        LockCursor();
                    }
                }
                return;
            }

            if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            {
                if (seated && IsAimingAtCurrentChair())
                {
                    Stand();
                }
            }

            UpdateLook();
            UpdatePrompt();
        }

        private void UpdateLook()
        {
            if (postureBusy || lookAction == null || cameraPivot == null)
            {
                return;
            }
            Vector2 look = lookAction.ReadValue<Vector2>();
            if (look.sqrMagnitude <= 0f)
            {
                return;
            }
            transform.Rotate(Vector3.up, look.x * lookSensitivity, Space.Self);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -60f, 78f);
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
                transform.position = seatPosition + Vector3.up * 0.05f;
                return;
            }

            Vector3 velocity = body.linearVelocity;
            Vector2 input = !seated && !postureBusy && !overlayOpen && !IsPaused && moveAction != null
                ? moveAction.ReadValue<Vector2>()
                : Vector2.zero;
            Vector3 move = transform.right * input.x + transform.forward * input.y;
            if (move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            Vector3 horizontalVel = move * walkSpeed;
            if (horizontalVel.sqrMagnitude > 0.0001f)
            {
                horizontalVel = ResolveAntiClipVelocity(horizontalVel, Time.fixedDeltaTime);
            }

            velocity.x = horizontalVel.x;
            velocity.z = horizontalVel.z;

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

        private Vector3 ResolveAntiClipVelocity(Vector3 horizontalVelocity, float deltaTime)
        {
            const float radius = 0.28f;
            const float skin = 0.05f;
            var p1 = transform.position + Vector3.up * 0.34f;
            var p2 = transform.position + Vector3.up * 1.42f;

            var vel = horizontalVelocity;
            for (var iter = 0; iter < 2; iter++)
            {
                var speed = vel.magnitude;
                if (speed <= 0.0001f)
                {
                    return Vector3.zero;
                }

                var dir = vel / speed;
                var castDist = speed * deltaTime + skin;
                if (Physics.CapsuleCast(p1, p2, radius, dir, out var hit, castDist, groundMask, QueryTriggerInteraction.Ignore))
                {
                    var wallNormal = new Vector3(hit.normal.x, 0f, hit.normal.z);
                    if (wallNormal.sqrMagnitude > 0.0001f)
                    {
                        wallNormal.Normalize();
                        vel = Vector3.ProjectOnPlane(vel, wallNormal);
                    }
                    else
                    {
                        return Vector3.zero;
                    }
                }
                else
                {
                    break;
                }
            }

            return vel;
        }

        private bool CheckGrounded()
        {
            Vector3 origin = transform.position + Vector3.up * 0.1f;
            Vector3 halfExtents = new Vector3(0.26f, 0.05f, 0.26f);
            return Physics.BoxCast(origin, halfExtents, Vector3.down, out _, Quaternion.identity, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);
        }

        private void UpdatePrompt()
        {
            string label = ResolveInteractTarget(out hoveredInteractable, out DeskHoverHighlighter highlighter, out string keyPrefix);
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
                interactPromptText.text = keyPrefix + "   " + label;
            }
        }

        private string ResolveInteractTarget(out IDeskInteractable interactable, out DeskHoverHighlighter highlighter, out string keyPrefix)
        {
            interactable = null;
            highlighter = null;
            hoveredAssistant = null;
            hoveredChair = null;
            hoveredMug = null;
            keyPrefix = "E";

            if (cameraPivot == null)
            {
                return null;
            }

            // Raycast all hits along sightline so trigger aim zones (chairs & coffee mug) work cleanly without punching through walls
            var hits = Physics.RaycastAll(cameraPivot.position, cameraPivot.forward, Mathf.Max(interactDistance, 3.4f), interactMask, QueryTriggerInteraction.Collide);
            if (hits == null || hits.Length == 0)
            {
                return null;
            }

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            if (!seated)
            {
                for (var i = 0; i < hits.Length; i++)
                {
                    var col = hits[i].collider;
                    if (col == null)
                    {
                        continue;
                    }

                    var mug = col.GetComponentInParent<CoffeeMugInteractable>();
                    if (mug != null)
                    {
                        var mugLabel = mug.InteractionLabel;
                        if (!string.IsNullOrEmpty(mugLabel))
                        {
                            hoveredMug = mug;
                            return mugLabel;
                        }
                        continue;
                    }

                    var assistant = col.GetComponentInParent<IAssistantInteractable>();
                    if (assistant != null && !string.IsNullOrEmpty(assistant.InteractionLabel))
                    {
                        hoveredAssistant = assistant;
                        return assistant.InteractionLabel;
                    }

                    var chair = col.GetComponentInParent<ChairSeatInteractable>();
                    if (chair != null)
                    {
                        hoveredChair = chair;
                        return chair.SeatLabel;
                    }

                    if (!col.isTrigger)
                    {
                        // Solid wall or furniture blocks objects behind it
                        break;
                    }
                }

                return null;
            }

            // Seated: prioritize coffee mug, assistant, and desk items BEFORE returning C BERDIRI on own chair
            var atDeskSeat = activeChair == null || activeChair.IsDeskSeat;
            ChairSeatInteractable ownChairHit = null;
            for (var i = 0; i < hits.Length; i++)
            {
                var col = hits[i].collider;
                if (col == null)
                {
                    continue;
                }

                var mug = col.GetComponentInParent<CoffeeMugInteractable>();
                if (mug != null)
                {
                    var mugLabel = mug.InteractionLabel;
                    if (!string.IsNullOrEmpty(mugLabel))
                    {
                        hoveredMug = mug;
                        return mugLabel;
                    }
                    continue;
                }

                var assistant = col.GetComponentInParent<IAssistantInteractable>();
                if (assistant != null && !string.IsNullOrEmpty(assistant.InteractionLabel))
                {
                    hoveredAssistant = assistant;
                    return assistant.InteractionLabel;
                }

                if (atDeskSeat && !col.isTrigger)
                {
                    var deskObj = col.GetComponentInParent<IDeskInteractable>();
                    var deskHi = col.GetComponentInParent<DeskHoverHighlighter>();
                    if (deskHi == null && deskObj is Component interactComponent)
                    {
                        deskHi = interactComponent.GetComponentInChildren<DeskHoverHighlighter>();
                    }

                    if (deskObj != null)
                    {
                        interactable = deskObj;
                        highlighter = deskHi;
                        return LabelForItemId(deskObj.ItemId);
                    }

                    var target = FindTargetName(col.transform);
                    if (target != null)
                    {
                        highlighter = deskHi;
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
                    }
                }

                var chair = col.GetComponentInParent<ChairSeatInteractable>();
                if (chair != null && chair == activeChair)
                {
                    ownChairHit = chair;
                    continue;
                }

                if (!col.isTrigger)
                {
                    break;
                }
            }

            if (ownChairHit != null)
            {
                hoveredChair = ownChairHit;
                keyPrefix = "C";
                return "BERDIRI";
            }

            return null;
        }

        private bool IsAimingAtCurrentChair()
        {
            if (cameraPivot == null)
            {
                return false;
            }

            if (activeChair == null)
            {
                // Fallback if no chair runtime exists (e.g. stripped test scene)
                return true;
            }

            var hits = Physics.RaycastAll(cameraPivot.position, cameraPivot.forward, Mathf.Max(interactDistance, 2.8f), interactMask, QueryTriggerInteraction.Collide);
            for (var i = 0; i < hits.Length; i++)
            {
                var chair = hits[i].collider != null ? hits[i].collider.GetComponentInParent<ChairSeatInteractable>() : null;
                if (chair == activeChair)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsNearSeat()
        {
            Vector3 delta = transform.position - seatPosition;
            delta.y = 0f;
            return delta.sqrMagnitude <= sitDistance * sitDistance;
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
            hoveredAssistant = null;
            hoveredChair = null;
            hoveredMug = null;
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
            if (overlayOpen || postureBusy || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }
            string label = ResolveInteractTarget(out IDeskInteractable interactable, out DeskHoverHighlighter _, out string keyPrefix);
            if (label == null || keyPrefix != "E")
            {
                return;
            }
            if (hoveredMug != null)
            {
                hoveredMug.Interact(cameraPivot);
                return;
            }
            if (hoveredAssistant != null)
            {
                hoveredAssistant.Interact();
                return;
            }
            if (!seated)
            {
                if (hoveredChair != null)
                {
                    SitOn(hoveredChair);
                }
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
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            if (open)
            {
                overlayOpen = true;
                UnlockCursor();
            }
            else
            {
                bool deskOverlayStillActive =
                    (monitorCanvas != null && monitorCanvas.activeSelf) ||
                    (documentCanvas != null && documentCanvas.activeSelf) ||
                    (phoneCanvas != null && phoneCanvas.activeSelf);

                overlayOpen = deskOverlayStillActive;
                if (deskOverlayStillActive)
                {
                    UnlockCursor();
                }
                else
                {
                    LockCursor();
                }
            }
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            ClearHover();
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            if (paused)
            {
                UnlockCursor();
            }
            else if (!modalOverlay && !overlayOpen)
            {
                LockCursor();
            }
        }

        public void Stand()
        {
            if (!seated || postureBusy)
            {
                return;
            }

            var exitingChair = activeChair;
            seated = false;
            ClearHover();
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            Vector3? standTarget = null;
            if (exitingChair != null)
            {
                standTarget = FindSafeExitPosition(exitingChair.ExitPosition, transform.position);
            }

            StartPosture(standEyeHeight, false, standTarget, null, null, exitingChair);
        }

        public void Sit()
        {
            if (seated || postureBusy || !IsNearSeat())
            {
                return;
            }

            if (roomRuntime != null && roomRuntime.AryaDeskChair != null)
            {
                SitOn(roomRuntime.AryaDeskChair);
                return;
            }

            seated = true;
            ClearHover();
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
            StartPosture(sitEyeHeight, true, seatPosition, seatRotation, seatPitch, null);
        }

        public void SitOn(ChairSeatInteractable chair)
        {
            if (chair == null || seated || postureBusy)
            {
                return;
            }

            if (activeChair != null && activeChair != chair)
            {
                activeChair.SetOccupied(false);
            }

            activeChair = chair;
            activeChair.SetOccupied(true);
            if (roomRuntime != null)
            {
                roomRuntime.SetDeskBlockerEnabled(!chair.IsDeskSeat);
            }

            seated = true;
            ClearHover();
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            StartPosture(chair.SeatEyeHeight, true, chair.SeatPosition, chair.SeatRotation, chair.SeatPitch, null);
        }

        private Vector3 FindSafeExitPosition(Vector3 preferred, Vector3 fallback)
        {
            var candidate = new Vector3(preferred.x, 0f, preferred.z);
            var p1 = candidate + Vector3.up * 0.36f;
            var p2 = candidate + Vector3.up * 1.42f;
            if (!Physics.CheckCapsule(p1, p2, 0.24f, groundMask, QueryTriggerInteraction.Ignore))
            {
                return candidate;
            }

            return new Vector3(fallback.x, 0f, fallback.z);
        }

        private void StartPosture(
            float eyeHeight,
            bool restoreSeat,
            Vector3? targetPos,
            Quaternion? targetRot,
            float? targetPitch,
            ChairSeatInteractable releasingChair)
        {
            if (postureRoutine != null)
            {
                StopCoroutine(postureRoutine);
            }
            postureRoutine = StartCoroutine(PostureRoutine(eyeHeight, restoreSeat, targetPos, targetRot, targetPitch, releasingChair));
        }

        private IEnumerator PostureRoutine(
            float eyeHeight,
            bool restoreSeat,
            Vector3? targetPos,
            Quaternion? targetRot,
            float? targetPitch,
            ChairSeatInteractable releasingChair)
        {
            postureBusy = true;
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
            }

            Vector3 startPosition = transform.position;
            Quaternion startRotation = transform.rotation;
            Vector3 startCamera = cameraPivot != null ? cameraPivot.localPosition : Vector3.zero;
            float startPitch = pitch;
            float duration = Mathf.Max(0.01f, postureDuration);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                if (targetPos.HasValue)
                {
                    transform.position = Vector3.Lerp(startPosition, targetPos.Value, t);
                }

                if (restoreSeat && targetRot.HasValue)
                {
                    transform.rotation = Quaternion.Slerp(startRotation, targetRot.Value, t);
                }

                if (restoreSeat && targetPitch.HasValue)
                {
                    pitch = Mathf.Lerp(startPitch, targetPitch.Value, t);
                    if (cameraPivot != null)
                    {
                        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                    }
                }

                if (cameraPivot != null)
                {
                    cameraPivot.localPosition = new Vector3(startCamera.x, Mathf.Lerp(startCamera.y, eyeHeight, t), startCamera.z);
                }
                yield return null;
            }

            if (targetPos.HasValue)
            {
                transform.position = targetPos.Value;
            }

            if (restoreSeat && targetRot.HasValue)
            {
                transform.rotation = targetRot.Value;
            }

            if (restoreSeat && targetPitch.HasValue)
            {
                pitch = targetPitch.Value;
                if (cameraPivot != null)
                {
                    cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                }
            }

            if (cameraPivot != null)
            {
                cameraPivot.localPosition = new Vector3(startCamera.x, eyeHeight, startCamera.z);
            }

            if (!restoreSeat)
            {
                if (releasingChair != null)
                {
                    releasingChair.SetOccupied(false);
                }

                activeChair = null;
                if (roomRuntime != null)
                {
                    roomRuntime.SetDeskBlockerEnabled(true);
                }
            }

            postureBusy = false;
            postureRoutine = null;
        }

        public void FocusOn(Transform target, float duration = 0.45f)
        {
            if (target == null || cameraPivot == null)
            {
                return;
            }

            if (!hasFocusReturn)
            {
                focusReturnRotation = transform.rotation;
                focusReturnPitch = pitch;
                hasFocusReturn = true;
            }

            if (restoreFocusRoutine != null)
            {
                StopCoroutine(restoreFocusRoutine);
                restoreFocusRoutine = null;
            }

            if (focusRoutine != null)
            {
                StopCoroutine(focusRoutine);
            }

            focusRoutine = StartCoroutine(FocusRoutine(target, Mathf.Max(0.01f, duration)));
        }

        public void RestoreFocus(float duration = 0.3f)
        {
            if (!hasFocusReturn || cameraPivot == null)
            {
                return;
            }

            if (focusRoutine != null)
            {
                StopCoroutine(focusRoutine);
                focusRoutine = null;
            }

            if (restoreFocusRoutine != null)
            {
                StopCoroutine(restoreFocusRoutine);
            }

            restoreFocusRoutine = StartCoroutine(RestoreFocusRoutine(Mathf.Max(0.01f, duration)));
        }

        private IEnumerator RestoreFocusRoutine(float duration)
        {
            float startYaw = transform.eulerAngles.y;
            float startPitch = pitch;
            float targetYaw = focusReturnRotation.eulerAngles.y;
            float targetPitch = focusReturnPitch;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(startYaw, targetYaw, t), 0f);
                pitch = Mathf.Lerp(startPitch, targetPitch, t);
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                yield return null;
            }

            transform.rotation = Quaternion.Euler(0f, targetYaw, 0f);
            pitch = targetPitch;
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            restoreFocusRoutine = null;
            hasFocusReturn = false;
        }

        private IEnumerator FocusRoutine(Transform target, float duration)
        {
            Vector3 direction = target.position - cameraPivot.position;
            if (direction.sqrMagnitude < 0.0001f)
            {
                focusRoutine = null;
                yield break;
            }

            Vector3 euler = Quaternion.LookRotation(direction, Vector3.up).eulerAngles;
            float targetYaw = euler.y;
            float targetPitch = euler.x > 180f ? euler.x - 360f : euler.x;
            float startYaw = transform.eulerAngles.y;
            float startPitch = pitch;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(startYaw, targetYaw, t), 0f);
                pitch = Mathf.Lerp(startPitch, targetPitch, t);
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                yield return null;
            }

            transform.rotation = Quaternion.Euler(0f, targetYaw, 0f);
            pitch = targetPitch;
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            focusRoutine = null;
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
