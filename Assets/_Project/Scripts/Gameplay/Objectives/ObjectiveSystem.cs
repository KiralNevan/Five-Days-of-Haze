using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class ObjectiveSystem
    {
        private readonly EventBus _bus;
        private readonly MeterSystem _meters;
        private readonly List<ObjectiveStatus> _statuses = new List<ObjectiveStatus>();

        private bool _hotspotOpened;
        private bool _briefingArchiveOpened;
        private bool _briefingBudgetCommitted;

        public ObjectiveSystem(EventBus bus, MeterSystem meters)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));

            _bus.Subscribe<TabOpened>(OnTabOpened);
            _bus.Subscribe<BudgetAllocated>(OnBudgetAllocated);
            _bus.Subscribe<BudgetCommitted>(OnBudgetCommitted);
            _bus.Subscribe<DocumentOpened>(OnDocumentOpened);
            _bus.Subscribe<DocumentStamped>(OnDocumentStamped);
            _bus.Subscribe<CallResolved>(OnCallResolved);
            _bus.Subscribe<MeetingResolved>(OnMeetingResolved);
            _bus.Subscribe<DailyReportSubmitted>(OnDailyReportSubmitted);
            _bus.Subscribe<DayEnded>(OnDayEnded);
        }

        public DayConfig Config { get; private set; }

        public IReadOnlyList<ObjectiveStatus> All => _statuses;

        public int Version { get; private set; }

        public int HotspotCount => Config != null ? Config.HotspotCount : 0;

        public string AirQuality => Config != null ? Config.AirQuality : string.Empty;

        public void LoadDay(DayConfig config)
        {
            Config = config;
            _statuses.Clear();
            _hotspotOpened = false;
            _briefingArchiveOpened = false;
            _briefingBudgetCommitted = false;

            if (config != null)
            {
                var objectives = config.Objectives;
                for (var i = 0; i < objectives.Count; i++)
                {
                    if (objectives[i] != null)
                    {
                        _statuses.Add(new ObjectiveStatus(objectives[i]));
                    }
                }
            }

            Version++;
        }

        public int CompletedCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < _statuses.Count; i++)
                {
                    if (_statuses[i].State == ObjectiveState.Completed)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int FailedCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < _statuses.Count; i++)
                {
                    if (_statuses[i].State == ObjectiveState.Failed)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        private void OnTabOpened(TabOpened evt)
        {
            if (string.Equals(evt.TabId, "hotspot", StringComparison.OrdinalIgnoreCase))
            {
                _hotspotOpened = true;
            }

            if (string.Equals(evt.TabId, "arsip", StringComparison.OrdinalIgnoreCase))
            {
                _briefingArchiveOpened = true;
                TryCompleteBriefing();
            }

            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State != ObjectiveState.Active || status.Definition.Kind != ObjectiveKind.TabOpened)
                {
                    continue;
                }

                if (string.Equals(status.Definition.TargetId, evt.TabId, StringComparison.OrdinalIgnoreCase))
                {
                    Complete(status);
                }
            }
        }

        private void OnBudgetAllocated(BudgetAllocated evt)
        {
            if (evt.Category != BudgetCategory.Damkar)
            {
                return;
            }

            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State != ObjectiveState.Active || status.Definition.Kind != ObjectiveKind.BudgetMin)
                {
                    continue;
                }

                status.ProgressAmount = evt.Amount;
                if (evt.Amount >= status.Definition.TargetAmount)
                {
                    Complete(status);
                }
                else
                {
                    Fail(status);
                }
            }
        }

        private void OnBudgetCommitted(BudgetCommitted evt)
        {
            _briefingBudgetCommitted = true;
            TryCompleteBriefing();
        }

        private void TryCompleteBriefing()
        {
            if (!_briefingArchiveOpened || !_briefingBudgetCommitted)
            {
                return;
            }

            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State == ObjectiveState.Active && status.Definition.Kind == ObjectiveKind.BriefingReviewed)
                {
                    Complete(status);
                }
            }
        }

        private void OnDocumentOpened(DocumentOpened evt)
        {
            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State != ObjectiveState.Active || status.Definition.Kind != ObjectiveKind.DocumentOpened)
                {
                    continue;
                }

                var target = status.Definition.TargetId;
                if (!string.IsNullOrEmpty(target) &&
                    !string.Equals(target, evt.DocumentId, StringComparison.Ordinal))
                {
                    continue;
                }

                status.Progress++;
                if (status.Progress >= status.Target)
                {
                    Complete(status);
                }
            }
        }

        private void OnMeetingResolved(MeetingResolved evt)
        {
            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State != ObjectiveState.Active || status.Definition.Kind != ObjectiveKind.MeetingResolved)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(status.Definition.TargetId) ||
                    string.Equals(status.Definition.TargetId, evt.MeetingId, StringComparison.Ordinal))
                {
                    Complete(status);
                }
            }
        }

        private void OnDailyReportSubmitted(DailyReportSubmitted evt)
        {
            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State == ObjectiveState.Active && status.Definition.Kind == ObjectiveKind.ReportSubmitted)
                {
                    Complete(status);
                }
            }
        }

        private void OnDocumentStamped(DocumentStamped evt)
        {
            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State != ObjectiveState.Active)
                {
                    continue;
                }

                var definition = status.Definition;
                switch (definition.Kind)
                {
                    case ObjectiveKind.DocumentCount:
                        status.Progress++;
                        if (status.Progress >= status.Target)
                        {
                            Complete(status);
                        }

                        break;

                    case ObjectiveKind.DocumentStamped:
                        if (string.IsNullOrEmpty(definition.TargetId) ||
                            string.Equals(definition.TargetId, evt.DocumentId, StringComparison.Ordinal))
                        {
                            Complete(status);
                        }

                        break;

                    case ObjectiveKind.DocumentApproved:
                        if (string.Equals(definition.TargetId, evt.DocumentId, StringComparison.Ordinal))
                        {
                            if (evt.Approved)
                            {
                                Complete(status);
                            }
                            else
                            {
                                Fail(status);
                            }
                        }

                        break;

                    case ObjectiveKind.HotspotBeforeDocument:
                        if (string.Equals(definition.TargetId, evt.DocumentId, StringComparison.Ordinal) && evt.Approved)
                        {
                            if (_hotspotOpened)
                            {
                                Complete(status);
                            }
                            else
                            {
                                Fail(status);
                            }
                        }

                        break;
                }
            }
        }

        private void OnCallResolved(CallResolved evt)
        {
            for (var i = 0; i < _statuses.Count; i++)
            {
                var status = _statuses[i];
                if (status.State != ObjectiveState.Active || status.Definition.Kind != ObjectiveKind.CallResolved)
                {
                    continue;
                }

                if (string.Equals(status.Definition.TargetId, evt.ObjectiveId, StringComparison.Ordinal))
                {
                    Complete(status);
                }
            }
        }

        private void OnDayEnded(DayEnded evt)
        {
            for (var i = 0; i < _statuses.Count; i++)
            {
                if (_statuses[i].State == ObjectiveState.Active && !_statuses[i].IsHidden)
                {
                    Fail(_statuses[i]);
                }
            }
        }

        private void Complete(ObjectiveStatus status)
        {
            if (status.State != ObjectiveState.Active)
            {
                return;
            }

            status.State = ObjectiveState.Completed;
            status.Progress = status.Target;
            if (status.Definition.TargetAmount > 0L)
            {
                status.ProgressAmount = status.Definition.TargetAmount;
            }

            Publish(status);
        }

        private void Fail(ObjectiveStatus status)
        {
            if (status.State != ObjectiveState.Active)
            {
                return;
            }

            status.State = ObjectiveState.Failed;
            var ruleId = status.Definition.MissedRuleId;
            if (!string.IsNullOrEmpty(ruleId))
            {
                _meters.Apply(ruleId);
            }

            Publish(status);
        }

        private void Publish(ObjectiveStatus status)
        {
            Version++;
            _bus.Publish(new ObjectiveStateChanged(
                status.Id,
                status.Title,
                status.State,
                status.Progress,
                status.Target,
                status.ProgressAmount,
                status.Definition.TargetAmount,
                status.IsOptional,
                status.IsHidden));
        }
    }
}
