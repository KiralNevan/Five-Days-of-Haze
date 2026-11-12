using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Interaction;
using UnityEngine;

namespace FiveDaysOfHaze.Documents
{
    public sealed class DocumentDeskController : MonoBehaviour
    {
        private DocumentSystem _documents;

        public DocumentSystem Documents => _documents;

        public DocumentDefinition Current => _documents != null ? _documents.Current : null;

        public void Initialize(EventBus bus, DocumentSystem documents)
        {
            if (bus == null)
            {
                throw new ArgumentNullException(nameof(bus));
            }

            _documents = documents ?? throw new ArgumentNullException(nameof(documents));
            bus.Subscribe<ItemInspected>(OnItemInspected);
        }

        public void StampApprove()
        {
            Stamp(true);
        }

        public void StampReject()
        {
            Stamp(false);
        }

        public StampResult Stamp(bool approve)
        {
            if (_documents == null)
            {
                throw new InvalidOperationException("DocumentDeskController is not initialized.");
            }

            return _documents.Stamp(approve);
        }

        private void OnItemInspected(ItemInspected evt)
        {
            if (_documents == null)
            {
                return;
            }

            if (evt.ItemId == DeskItemId.Berkas)
            {
                _documents.OpenNext();
            }
        }
    }
}
