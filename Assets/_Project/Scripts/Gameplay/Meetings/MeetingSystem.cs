using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class MeetingSystem
    {
        private readonly EventBus _bus;
        private readonly MeterSystem _meters;
        private readonly GameClock _clock;

        private MeetingDefinition _meeting;
        private bool _started;
        private bool _resolved;
        private bool _closed;

        public MeetingSystem(EventBus bus, MeterSystem meters, GameClock clock)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public MeetingDefinition Current => _meeting;

        public bool IsStarted => _started;

        public bool IsResolved => _resolved;

        public bool IsActive => _started && !_closed;

        public void LoadDay(MeetingDefinition meeting)
        {
            _meeting = meeting;
            _started = false;
            _resolved = false;
            _closed = false;
        }

        public void Tick()
        {
            if (_meeting == null || _started || _closed)
            {
                return;
            }

            if (_meeting.Day != _clock.Day)
            {
                return;
            }

            var minute = _clock.Hour * 60 + _clock.Minute;
            if (minute < _meeting.StartMinute)
            {
                return;
            }

            Start();
        }

        public bool Start()
        {
            if (_meeting == null || _started || _closed)
            {
                return false;
            }

            _started = true;
            _clock.Pause();
            _bus.Publish(new MeetingStarted(_meeting.Id));
            return true;
        }

        public MeetingChoice Resolve(string choiceId)
        {
            if (_meeting == null || !_started || _resolved)
            {
                return null;
            }

            var choice = _meeting.FindChoice(choiceId);
            if (choice == null)
            {
                return null;
            }

            var applied = !string.IsNullOrEmpty(choice.RuleId) && _meters.Apply(choice.RuleId);
            _bus.Publish(new MeetingResolved(_meeting.Id, choice.Id, choice.RuleId, applied));
            if (!string.IsNullOrEmpty(choice.FlagId))
            {
                _bus.Publish(new FlagChanged(choice.FlagId, true));
            }

            _resolved = true;
            return choice;
        }

        public void Close()
        {
            if (!_started || _closed)
            {
                return;
            }

            _closed = true;
            _clock.Resume();
        }
    }
}
