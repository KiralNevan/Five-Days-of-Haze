using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Documents
{
    public sealed class DocumentSystem
    {
        private readonly EventBus _bus;
        private readonly MeterSystem _meters;
        private readonly GameClock _clock;
        private readonly DocumentQueue _queue = new DocumentQueue();
        private readonly HashSet<string> _delivered = new HashSet<string>();

        public DocumentSystem(EventBus bus, MeterSystem meters, GameClock clock = null)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));
            _clock = clock;
        }

        public DocumentQueue Queue => _queue;

        public long ApprovedAmount { get; private set; }

        public DocumentDefinition Current { get; private set; }

        public bool RequireDelivery { get; set; }

        public int NextAvailableMinute
        {
            get
            {
                if (!_queue.TryPeek(out var document) || IsAvailable(document))
                {
                    return 0;
                }

                return document.AvailableMinute;
            }
        }

        public void LoadDay(IEnumerable<DocumentDefinition> documents)
        {
            _queue.Load(documents);
            _delivered.Clear();
            Current = null;
            ApprovedAmount = 0L;
        }

        public bool Deliver(string documentId)
        {
            if (string.IsNullOrEmpty(documentId) || !_delivered.Add(documentId))
            {
                return false;
            }

            _bus.Publish(new DocumentDelivered(documentId));
            return true;
        }

        public bool IsDelivered(string documentId)
        {
            return !string.IsNullOrEmpty(documentId) && _delivered.Contains(documentId);
        }

        public bool OpenNext()
        {
            if (!_queue.TryPeek(out var document) || !IsAvailable(document))
            {
                Current = null;
                return false;
            }

            if (!ReferenceEquals(Current, document))
            {
                Current = document;
                _bus.Publish(new DocumentOpened(document.Id));
            }

            return true;
        }

        private bool IsAvailable(DocumentDefinition document)
        {
            if (document == null)
            {
                return false;
            }

            if (RequireDelivery && !_delivered.Contains(document.Id))
            {
                return false;
            }

            if (_clock == null || document.AvailableMinute <= 0)
            {
                return true;
            }

            return _clock.Hour * 60 + _clock.Minute >= document.AvailableMinute;
        }

        public StampResult Stamp(bool approve, string reason = null)
        {
            if (Current == null)
            {
                throw new InvalidOperationException("No document is open.");
            }

            var document = Current;
            var ruleId = document.RuleIdFor(approve);
            var applied = !string.IsNullOrEmpty(ruleId) && _meters.Apply(ruleId);
            var flagId = document.FlagIdFor(approve);

            _bus.Publish(new DocumentStamped(document.Id, approve, reason));
            if (!string.IsNullOrEmpty(flagId))
            {
                _bus.Publish(new FlagChanged(flagId, true));
            }

            if (approve && document.AmountRupiah > 0)
            {
                ApprovedAmount += document.AmountRupiah;
            }

            _queue.Advance();
            Current = null;

            return new StampResult(document.Id, approve, ruleId, applied);
        }
    }
}
