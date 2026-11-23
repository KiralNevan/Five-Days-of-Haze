using System;
using FiveDaysOfHaze.Core;
using UnityEngine;

namespace FiveDaysOfHaze.Interaction
{
    public sealed class DeskInteractable : MonoBehaviour, IDeskInteractable
    {
        [SerializeField] private string itemId = DeskItemId.Monitor;
        [SerializeField] private Renderer highlightRenderer;

        private EventBus _bus;

        public string ItemId => itemId;

        public Renderer HighlightRenderer => highlightRenderer;

        public bool IsInitialized => _bus != null;

        public void Configure(string id, Renderer renderer = null)
        {
            itemId = id;
            if (renderer != null)
            {
                highlightRenderer = renderer;
            }
        }

        public void Initialize(EventBus bus)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        }

        public void Interact()
        {
            if (_bus == null)
            {
                throw new InvalidOperationException("DeskInteractable.Initialize must be called before Interact.");
            }

            _bus.Publish(new ItemInspected(itemId));
        }
    }
}
