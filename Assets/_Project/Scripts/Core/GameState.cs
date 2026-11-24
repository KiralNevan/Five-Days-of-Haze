using System;
using System.Collections.Generic;

namespace FiveDaysOfHaze.Core
{
    public sealed class GameState
    {
        private readonly EventBus _bus;
        private readonly HashSet<string> _flags = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _processedDocuments = new HashSet<string>(StringComparer.Ordinal);

        public GameState(EventBus bus)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _bus.Subscribe<DayStarted>(evt => Day = evt.Day);
            _bus.Subscribe<FlagChanged>(ApplyFlagChanged);
            _bus.Subscribe<DocumentStamped>(evt => MarkDocumentProcessed(evt.DocumentId));
        }

        public int Day { get; private set; }
        public long PersonalMoney { get; private set; }
        public IReadOnlyCollection<string> Flags => _flags;
        public IReadOnlyCollection<string> ProcessedDocuments => _processedDocuments;

        public bool HasFlag(string flagId)
        {
            return !string.IsNullOrEmpty(flagId) && _flags.Contains(flagId);
        }

        public bool SetFlag(string flagId, bool value = true)
        {
            if (string.IsNullOrEmpty(flagId))
            {
                return false;
            }

            var changed = value ? _flags.Add(flagId) : _flags.Remove(flagId);
            if (changed)
            {
                _bus.Publish(new FlagChanged(flagId, value));
            }

            return changed;
        }

        public bool MarkDocumentProcessed(string documentId)
        {
            return !string.IsNullOrEmpty(documentId) && _processedDocuments.Add(documentId);
        }

        public bool IsDocumentProcessed(string documentId)
        {
            return !string.IsNullOrEmpty(documentId) && _processedDocuments.Contains(documentId);
        }

        public void AddMoney(long amount)
        {
            if (amount == 0)
            {
                return;
            }

            PersonalMoney = Math.Max(0L, PersonalMoney + amount);
        }

        public void Restore(long personalMoney, IEnumerable<string> flags, IEnumerable<string> processedDocuments)
        {
            PersonalMoney = Math.Max(0L, personalMoney);
            _flags.Clear();
            _processedDocuments.Clear();

            if (flags != null)
            {
                foreach (var flag in flags)
                {
                    if (!string.IsNullOrEmpty(flag))
                    {
                        _flags.Add(flag);
                    }
                }
            }

            if (processedDocuments != null)
            {
                foreach (var documentId in processedDocuments)
                {
                    if (!string.IsNullOrEmpty(documentId))
                    {
                        _processedDocuments.Add(documentId);
                    }
                }
            }
        }

        public void Reset()
        {
            Day = 0;
            PersonalMoney = 0L;
            _flags.Clear();
            _processedDocuments.Clear();
        }

        private void ApplyFlagChanged(FlagChanged evt)
        {
            if (string.IsNullOrEmpty(evt.FlagId))
            {
                return;
            }

            if (evt.Value)
            {
                _flags.Add(evt.FlagId);
            }
            else
            {
                _flags.Remove(evt.FlagId);
            }
        }
    }
}
