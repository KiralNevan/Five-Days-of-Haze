using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Investigation;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class GameSession
    {
        public GameSession(
            MeterRuleCatalog rules,
            GameConfig config,
            BudgetConfig budgetConfig = null,
            InvestigationDefinition investigationDefinition = null,
            SaveSystem saveSystem = null)
        {
            Bus = new EventBus();
            Meters = new MeterSystem(Bus, rules != null ? rules : throw new ArgumentNullException(nameof(rules)));
            Clock = new GameClock(Bus, config != null ? config : throw new ArgumentNullException(nameof(config)));
            State = new GameState(Bus);
            Budget = new BudgetManager(Bus, budgetConfig != null ? budgetConfig.Settings : BudgetSettings.Default);
            Objectives = new ObjectiveSystem(Bus, Meters);
            Meetings = new MeetingSystem(Bus, Meters, Clock);
            Fire = new FireCondition(Bus, Budget, State);
            Consequences = new ConsequenceSystem(Bus, Meters, State);
            Investigation = new InvestigationSystem(Bus, Meters, Clock, investigationDefinition);
            Save = saveSystem ?? new SaveSystem();
            Bus.Subscribe<MeterMaxed>(OnMeterMaxed);
        }

        public EventBus Bus { get; }
        public MeterSystem Meters { get; }
        public GameClock Clock { get; }
        public GameState State { get; }
        public BudgetManager Budget { get; }
        public ObjectiveSystem Objectives { get; }
        public MeetingSystem Meetings { get; }
        public FireCondition Fire { get; }
        public ConsequenceSystem Consequences { get; }
        public InvestigationSystem Investigation { get; }
        public SaveSystem Save { get; }
        public EndingKind? CurrentEnding { get; private set; }

        public void StartNewGame(int day = 1, DayConfig dayConfig = null)
        {
            Meters.Reset();
            State.Reset();
            Budget.Reset();
            Investigation.Reset();
            CurrentEnding = null;
            StartDay(day, dayConfig);
        }

        public void StartDay(int day, DayConfig dayConfig = null)
        {
            Objectives.LoadDay(dayConfig);
            Meetings.LoadDay(dayConfig != null ? dayConfig.Meeting : null);
            Budget.Reset();
            Clock.StartDay(day);
        }

        public bool AdvanceToNextDay(DayConfig nextDayConfig)
        {
            if (Clock.Day >= 5)
            {
                return false;
            }

            StartDay(Clock.Day + 1, nextDayConfig);
            return true;
        }

        public SaveData CaptureSave()
        {
            return new SaveData
            {
                day = Clock.Day,
                corruption = Meters.Corruption,
                suspicion = Meters.Suspicion,
                busted = Meters.IsBusted,
                personalMoney = State.PersonalMoney,
                flags = ToArray(State.Flags),
                processedDocuments = ToArray(State.ProcessedDocuments),
                pendingInspectorDay = Investigation.ScheduledDay,
                ended = CurrentEnding.HasValue,
                endingKind = CurrentEnding.HasValue ? (int)CurrentEnding.Value : 0
            };
        }

        public void ApplySave(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            State.Restore(data.personalMoney, data.flags, data.processedDocuments);
            Meters.Restore(data.corruption, data.suspicion, data.busted);
            Investigation.RestoreSchedule(data.pendingInspectorDay);
        }

        public EndingKind ResolveEnding()
        {
            var kind = EndingResolver.Resolve(Meters.Corruption, Fire.ApiTertangani);
            PublishEnding(kind);
            return kind;
        }

        public void TriggerEnding(EndingKind kind)
        {
            PublishEnding(kind);
        }

        public void EndSession()
        {
            Clock.Stop();
            Investigation.Dispose();
            Bus.Clear();
        }

        private void PublishEnding(EndingKind kind)
        {
            CurrentEnding = kind;
            Clock.Stop();
            Bus.Publish(new EndingResolved(kind, Meters.Corruption, Fire.ApiTertangani));
        }

        private void OnMeterMaxed(MeterMaxed evt)
        {
            if (evt.Type == MeterType.Suspicion)
            {
                Bus.Publish(new InstantBusted(Clock.Day, Meters.Suspicion));
            }
        }

        private static string[] ToArray(IReadOnlyCollection<string> values)
        {
            if (values == null || values.Count == 0)
            {
                return Array.Empty<string>();
            }

            var result = new List<string>(values);
            return result.ToArray();
        }
    }
}
