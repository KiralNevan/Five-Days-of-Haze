using FiveDaysOfHaze.Interaction;
using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class AssistantInteractionProxy : MonoBehaviour, IAssistantInteractable
    {
        private AssistantPresenter _presenter;

        public string InteractionLabel => _presenter != null ? _presenter.InteractionLabel : string.Empty;

        public void Bind(AssistantPresenter presenter)
        {
            _presenter = presenter;
        }

        public void Interact()
        {
            _presenter?.Interact();
        }
    }
}
