using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Investigation
{
    public sealed class InvestigationSystem : IDisposable
    {
        private readonly EventBus _bus;
        private readonly MeterSystem _meters;
        private readonly GameClock _clock;
        private readonly InvestigationDefinition _definition;
        private int _questionIndex = -1;
        private bool _subscribed;
        private bool _pendingImmediate;
        private bool _pendingStart;
        private bool _immediateTriggeredToday;

        public InvestigationSystem(
            EventBus bus,
            MeterSystem meters,
            GameClock clock,
            InvestigationDefinition definition)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _definition = definition;

            _bus.Subscribe<DayEnded>(OnDayEnded);
            _bus.Subscribe<DayStarted>(OnDayStarted);
            _bus.Subscribe<MeterChanged>(OnMeterChanged);
            _bus.Subscribe<MeterMaxed>(OnMeterMaxed);
            _bus.Subscribe<ClockResumed>(OnClockResumed);
            _subscribed = true;
        }

        public InvestigationDefinition Definition => _definition;

        public Func<bool> CanStart { get; set; }

        public int ScheduledDay { get; private set; }

        public bool IsActive { get; private set; }

        public bool IsFinished { get; private set; }

        public bool IsArrested { get; private set; }

        public int CurrentIndex => _questionIndex;

        public InvestigationQuestion CurrentQuestion
        {
            get
            {
                if (_definition == null || _definition.Questions == null)
                {
                    return null;
                }

                if (_questionIndex < 0 || _questionIndex >= _definition.Questions.Length)
                {
                    return null;
                }

                return _definition.Questions[_questionIndex];
            }
        }

        public void RestoreSchedule(int arrivalDay)
        {
            ScheduledDay = Math.Max(0, arrivalDay);
        }

        public void Reset()
        {
            ScheduledDay = 0;
            IsActive = false;
            IsFinished = false;
            IsArrested = false;
            _questionIndex = -1;
            _pendingImmediate = false;
            _pendingStart = false;
            _immediateTriggeredToday = false;
        }

        public bool Start()
        {
            if (_definition == null || _definition.Questions == null || _definition.Questions.Length == 0)
            {
                return false;
            }

            if (_meters == null || _meters.IsBusted || IsArrested)
            {
                return false;
            }

            if (CanStart != null && !CanStart())
            {
                _pendingStart = true;
                return false;
            }

            _pendingStart = false;
            IsActive = true;
            IsFinished = false;
            IsArrested = false;
            _questionIndex = 0;
            _bus.Publish(new InspectorArrived(_clock.Day, _definition.DefinitionId));
            AskCurrentQuestion();
            return true;
        }

        public bool Answer(string answerId)
        {
            if (!IsActive)
            {
                return false;
            }

            var question = CurrentQuestion;
            if (question == null)
            {
                return false;
            }

            var answer = question.FindAnswer(answerId);
            if (answer == null)
            {
                return false;
            }

            if (Math.Abs(answer.SuspicionDelta) > 0.0001f)
            {
                _meters.Add(MeterType.Suspicion, answer.SuspicionDelta, "investigation." + answer.Id);
            }

            if (answer.ArrestsPlayer && !_meters.IsBusted)
            {
                _meters.Set(
                    MeterType.Suspicion,
                    MeterSystem.MaxValue,
                    "investigation.fatal." + answer.Id);
            }

            _bus.Publish(new InspectorAnswerEvaluated(
                question.Id,
                answer.Id,
                answer.SuspicionDelta,
                answer.ArrestsPlayer,
                _meters.Suspicion));

            if (_meters.IsBusted)
            {
                if (!IsArrested)
                {
                    Arrest("Kecurigaan mencapai 100% saat interogasi.");
                }
                return true;
            }

            if (_questionIndex + 1 >= _definition.Questions.Length)
            {
                Finish();
                return true;
            }

            _questionIndex++;
            AskCurrentQuestion();
            return true;
        }

        public void Abort()
        {
            IsActive = false;
            IsFinished = false;
            _questionIndex = -1;
            _pendingImmediate = false;
            _pendingStart = false;
            ScheduledDay = 0;
        }

        public void Dispose()
        {
            if (!_subscribed)
            {
                return;
            }

            _bus.Unsubscribe<DayEnded>(OnDayEnded);
            _bus.Unsubscribe<DayStarted>(OnDayStarted);
            _bus.Unsubscribe<MeterChanged>(OnMeterChanged);
            _bus.Unsubscribe<MeterMaxed>(OnMeterMaxed);
            _bus.Unsubscribe<ClockResumed>(OnClockResumed);
            _subscribed = false;
        }

        private void OnDayEnded(DayEnded evt)
        {
            if (_definition == null || _meters.IsBusted || _definition.ImmediateTrigger)
            {
                return;
            }

            if (evt.Day < _definition.FirstTriggerDay || evt.Day > _definition.LastTriggerDay)
            {
                return;
            }

            if (_meters.Suspicion < _definition.SuspicionThreshold)
            {
                return;
            }

            if (ScheduledDay != 0)
            {
                return;
            }

            var arrivalDay = evt.Day + 1;
            ScheduledDay = arrivalDay;
            _bus.Publish(new InspectorScheduled(evt.Day, arrivalDay));
        }

        private void OnDayStarted(DayStarted evt)
        {
            _pendingImmediate = false;
            _pendingStart = false;
            _immediateTriggeredToday = false;

            if (ScheduledDay == 0 || evt.Day != ScheduledDay || IsActive)
            {
                return;
            }

            if (_definition == null)
            {
                return;
            }

            if (_clock.Hour * 60 + _clock.Minute < _definition.ArrivalHour * 60)
            {
                _pendingStart = true;
                return;
            }

            Start();
        }

        private void OnMeterChanged(MeterChanged evt)
        {
            if (_definition == null || !_definition.ImmediateTrigger)
            {
                return;
            }

            if (evt.Type != MeterType.Suspicion || evt.After < _definition.SuspicionThreshold)
            {
                return;
            }

            if (_immediateTriggeredToday || IsActive || IsArrested || _meters.IsBusted)
            {
                return;
            }

            if (_clock.Day < _definition.FirstTriggerDay || _clock.Day > _definition.LastTriggerDay)
            {
                return;
            }

            if (!_clock.IsRunning)
            {
                _pendingImmediate = true;
                return;
            }

            StartImmediate();
        }

        private void OnClockResumed(ClockResumed evt)
        {
            if (!_pendingImmediate)
            {
                return;
            }

            _pendingImmediate = false;

            if (_definition == null || !_definition.ImmediateTrigger)
            {
                return;
            }

            if (_immediateTriggeredToday || IsActive || IsArrested || _meters.IsBusted)
            {
                return;
            }

            if (_meters.Suspicion < _definition.SuspicionThreshold)
            {
                return;
            }

            if (_clock.Day < _definition.FirstTriggerDay || _clock.Day > _definition.LastTriggerDay)
            {
                return;
            }

            StartImmediate();
        }

        public bool TryStartPending()
        {
            if (!_pendingStart)
            {
                return false;
            }

            if (IsActive || IsArrested || _meters == null || _meters.IsBusted || _definition == null)
            {
                _pendingStart = false;
                return false;
            }

            if (CanStart != null && !CanStart())
            {
                return false;
            }

            if (_definition.ImmediateTrigger)
            {
                if (_immediateTriggeredToday ||
                    _meters.Suspicion < _definition.SuspicionThreshold ||
                    _clock.Day < _definition.FirstTriggerDay ||
                    _clock.Day > _definition.LastTriggerDay)
                {
                    _pendingStart = false;
                    return false;
                }

                _pendingStart = false;
                _immediateTriggeredToday = true;
                if (Start())
                {
                    return true;
                }

                _immediateTriggeredToday = false;
                return false;
            }

            if (ScheduledDay == 0 || ScheduledDay != _clock.Day)
            {
                _pendingStart = false;
                return false;
            }

            if (_clock.Hour * 60 + _clock.Minute < _definition.ArrivalHour * 60)
            {
                return false;
            }

            return Start();
        }

        private void StartImmediate()
        {
            _immediateTriggeredToday = true;
            if (!Start())
            {
                _immediateTriggeredToday = false;
            }
        }

        private void OnMeterMaxed(MeterMaxed evt)
        {
            _pendingImmediate = false;

            if (!IsActive || evt.Type != MeterType.Suspicion)
            {
                return;
            }

            Arrest("Kecurigaan mencapai 100% saat interogasi.");
        }

        private void AskCurrentQuestion()
        {
            var question = CurrentQuestion;
            if (question == null)
            {
                Finish();
                return;
            }

            _bus.Publish(new InspectorQuestionAsked(
                question.Id,
                _questionIndex,
                _definition.Questions.Length));
        }

        private void Arrest(string reason)
        {
            if (IsArrested)
            {
                return;
            }

            IsActive = false;
            IsArrested = true;
            _pendingStart = false;
            _pendingImmediate = false;
            ScheduledDay = 0;
            _bus.Publish(new PlayerArrested(reason));
        }

        private void Finish()
        {
            IsActive = false;
            IsFinished = true;
            _pendingStart = false;
            _pendingImmediate = false;
            ScheduledDay = 0;
            _bus.Publish(new InvestigationFinished(_clock.Day, _definition.Questions.Length));
        }
    }
}
