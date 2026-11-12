using System;
using FiveDaysOfHaze.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FiveDaysOfHaze.Interaction
{
    public sealed class DeskController : MonoBehaviour
    {
        [SerializeField] private Camera deskCamera;
        [SerializeField] private float maxDistance = 5f;
        [SerializeField] private InputActionReference pointAction;
        [SerializeField] private InputActionReference interactAction;

        private DeskInteractable _hovered;

        public DeskInteractable Hovered => _hovered;

        public void Initialize(EventBus bus)
        {
            if (bus == null)
            {
                throw new ArgumentNullException(nameof(bus));
            }

            var interactables = GetComponentsInChildren<DeskInteractable>(true);
            for (var i = 0; i < interactables.Length; i++)
            {
                interactables[i].Initialize(bus);
            }
        }

        private void Update()
        {
            if (deskCamera == null)
            {
                return;
            }

            if (!TryReadPointer(out var pointer))
            {
                return;
            }

            DeskInteractable hit = null;
            var ray = deskCamera.ScreenPointToRay(pointer);
            if (Physics.Raycast(ray, out var info, maxDistance))
            {
                hit = info.collider.GetComponentInParent<DeskInteractable>();
            }

            SetHovered(hit);

            if (hit != null && WasInteractPressed())
            {
                hit.Interact();
            }
        }

        private void SetHovered(DeskInteractable next)
        {
            if (_hovered == next)
            {
                return;
            }

            if (_hovered != null)
            {
                var previous = _hovered.GetComponent<DeskHoverHighlighter>();
                if (previous != null)
                {
                    previous.SetHovered(false);
                }
            }

            _hovered = next;

            if (_hovered != null)
            {
                var current = _hovered.GetComponent<DeskHoverHighlighter>();
                if (current != null)
                {
                    current.SetHovered(true);
                }
            }
        }

        private bool TryReadPointer(out Vector2 pointer)
        {
            if (pointAction != null && pointAction.action != null)
            {
                pointer = pointAction.action.ReadValue<Vector2>();
                return true;
            }

            var mouse = Mouse.current;
            if (mouse != null)
            {
                pointer = mouse.position.ReadValue();
                return true;
            }

            pointer = default;
            return false;
        }

        private bool WasInteractPressed()
        {
            if (interactAction != null && interactAction.action != null)
            {
                return interactAction.action.WasPressedThisFrame();
            }

            var mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
        }
    }
}
