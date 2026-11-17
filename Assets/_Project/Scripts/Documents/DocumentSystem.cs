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
        private readonly DocumentQueue _queue = new DocumentQueue();

        public DocumentSystem(EventBus bus, MeterSystem meters)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));
        }

        public DocumentQueue Queue => _queue;

        public DocumentDefinition Current { get; private set; }

        public void LoadDay(IEnumerable<DocumentDefinition> documents)
        {
            _queue.Load(documents);
            Current = null;
        }

        public bool OpenNext()
        {
            if (!_queue.TryPeek(out var document))
            {
                Current = null;
                return false;
            }

            Current = document;
            return true;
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

            _bus.Publish(new DocumentStamped(document.Id, approve, reason));
            _queue.Advance();
            Current = null;

            return new StampResult(document.Id, approve, ruleId, applied);
        }
    }
}
