using System;
using FiveDaysOfHaze.Core;

namespace FiveDaysOfHaze.Documents
{
    public sealed class AssistantSystem
    {
        private readonly DocumentSystem _documents;
        private readonly GameClock _clock;

        public AssistantSystem(DocumentSystem documents, GameClock clock)
        {
            _documents = documents ?? throw new ArgumentNullException(nameof(documents));
            _clock = clock;
        }

        public DocumentDefinition NextDocument
        {
            get
            {
                for (var i = 0; _documents.Queue.TryPeek(i, out var document); i++)
                {
                    if (document != null && !_documents.IsDelivered(document.Id))
                    {
                        return document;
                    }
                }

                return null;
            }
        }

        public int NextDeliveryMinute => NextDocument != null ? NextDocument.AvailableMinute : 0;

        public bool IsDue
        {
            get
            {
                var document = NextDocument;
                return document != null && IsDocumentDue(document);
            }
        }

        public bool TryBeginDelivery(out DocumentDefinition document)
        {
            document = NextDocument;
            if (document == null || !IsDocumentDue(document))
            {
                document = null;
                return false;
            }

            return true;
        }

        public bool CompleteDelivery(DocumentDefinition document)
        {
            return document != null && _documents.Deliver(document.Id);
        }

        public int DeliverDueNow()
        {
            var delivered = 0;
            for (var i = 0; _documents.Queue.TryPeek(i, out var document); i++)
            {
                if (document == null || _documents.IsDelivered(document.Id) || !IsDocumentDue(document))
                {
                    continue;
                }

                if (_documents.Deliver(document.Id))
                {
                    delivered++;
                }
            }

            return delivered;
        }

        private bool IsDocumentDue(DocumentDefinition document)
        {
            return document.AvailableMinute <= 0 ||
                   _clock == null ||
                   _clock.Hour * 60 + _clock.Minute >= document.AvailableMinute;
        }
    }
}
