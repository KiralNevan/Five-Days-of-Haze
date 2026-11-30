using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using UnityEngine;

namespace FiveDaysOfHaze.Phone
{
    public enum PhoneState
    {
        Idle,
        Ringing,
        InDialog
    }

    public sealed class PhoneSystem
    {
        private const int DefaultRingTimeoutMinutes = 5;

        private readonly EventBus _bus;
        private readonly MeterSystem _meters;
        private readonly GameClock _clock;
        private readonly GameState _state;
        private readonly List<PhoneCallDefinition> _calls = new List<PhoneCallDefinition>();
        private readonly HashSet<string> _handled = new HashSet<string>();
        private readonly Dictionary<string, int> _jitter = new Dictionary<string, int>();
        private int _ringStartedMinute = -1;

        public PhoneSystem(EventBus bus, MeterSystem meters, GameClock clock, GameState state)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public PhoneState State { get; private set; }

        public PhoneCallDefinition Ringing { get; private set; }

        public PhoneCallDefinition Active { get; private set; }

        public void LoadDay(IEnumerable<PhoneCallDefinition> calls)
        {
            _calls.Clear();
            _handled.Clear();
            _jitter.Clear();
            _ringStartedMinute = -1;
            State = PhoneState.Idle;
            Ringing = null;
            Active = null;

            if (calls == null)
            {
                return;
            }

            foreach (var call in calls)
            {
                if (call != null)
                {
                    _calls.Add(call);
                    if (call.RingJitterMinutes > 0)
                    {
                        _jitter[call.Id] = UnityEngine.Random.Range(-call.RingJitterMinutes, call.RingJitterMinutes + 1);
                    }
                }
            }
        }

        public void Tick()
        {
            var currentMinute = _clock.Hour * 60 + _clock.Minute;
            if (State == PhoneState.Ringing)
            {
                if (Ringing != null && _ringStartedMinute >= 0)
                {
                    var timeout = Ringing.RingTimeoutMinutes > 0
                        ? Ringing.RingTimeoutMinutes
                        : DefaultRingTimeoutMinutes;
                    if (currentMinute - _ringStartedMinute >= timeout)
                    {
                        DismissMissed();
                    }
                }

                return;
            }

            if (State != PhoneState.Idle)
            {
                return;
            }

            for (var i = 0; i < _calls.Count; i++)
            {
                var call = _calls[i];
                if (_handled.Contains(call.Id))
                {
                    continue;
                }

                if (call.Day != _clock.Day)
                {
                    continue;
                }

                if (!call.IsAvailable(_state))
                {
                    continue;
                }

                var ringMinute = call.RingHour * 60 + call.RingMinute;
                if (_jitter.TryGetValue(call.Id, out var jitter))
                {
                    ringMinute += jitter;
                }

                if (ringMinute > currentMinute)
                {
                    continue;
                }

                Ringing = call;
                _ringStartedMinute = currentMinute;
                State = PhoneState.Ringing;
                return;
            }
        }

        public bool Answer()
        {
            if (State != PhoneState.Ringing || Ringing == null)
            {
                return false;
            }

            Active = Ringing;
            _ringStartedMinute = -1;
            State = PhoneState.InDialog;
            return true;
        }

        public CallResult Choose(string choiceId)
        {
            if (State != PhoneState.InDialog || Active == null)
            {
                throw new InvalidOperationException("No active call.");
            }

            var call = Active;

            if (!call.TryGetChoice(choiceId, out var choice))
            {
                return new CallResult(call.Id, choiceId, null, false);
            }

            var applied = !string.IsNullOrEmpty(choice.ruleId) && _meters.Apply(choice.ruleId);
            _bus.Publish(new CallResolved(call.Id, call.ObjectiveId, choice.id));

            if (!string.IsNullOrEmpty(choice.flagId))
            {
                _bus.Publish(new FlagChanged(choice.flagId, true));
            }

            Complete(call);
            return new CallResult(call.Id, choice.id, choice.ruleId, applied);
        }

        public CallResult DismissMissed()
        {
            var call = Active ?? Ringing;
            if (call == null)
            {
                return new CallResult(null, null, null, false);
            }

            var applied = !string.IsNullOrEmpty(call.MissedRuleId) && _meters.Apply(call.MissedRuleId);
            _bus.Publish(new CallMissed(call.Id, call.MissedRuleId));
            Complete(call);
            return new CallResult(call.Id, null, call.MissedRuleId, applied);
        }

        public int DismissAllPending()
        {
            var dismissed = 0;
            for (var i = 0; i < _calls.Count; i++)
            {
                var call = _calls[i];
                if (call == null || _handled.Contains(call.Id) || call.Day != _clock.Day || !call.IsAvailable(_state))
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(call.MissedRuleId))
                {
                    _meters.Apply(call.MissedRuleId);
                }

                _bus.Publish(new CallMissed(call.Id, call.MissedRuleId));
                _handled.Add(call.Id);
                dismissed++;
            }

            _ringStartedMinute = -1;
            Active = null;
            Ringing = null;
            State = PhoneState.Idle;
            return dismissed;
        }

        private void Complete(PhoneCallDefinition call)
        {
            if (!string.IsNullOrEmpty(call.Id))
            {
                _handled.Add(call.Id);
            }

            _ringStartedMinute = -1;
            Active = null;
            Ringing = null;
            State = PhoneState.Idle;
        }
    }
}
