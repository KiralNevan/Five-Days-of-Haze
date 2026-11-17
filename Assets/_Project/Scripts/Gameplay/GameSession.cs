using System;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class GameSession
    {
        public GameSession(MeterRuleCatalog rules, GameConfig config, BudgetConfig budgetConfig = null)
        {
            Bus = new EventBus();
            Meters = new MeterSystem(Bus, rules != null ? rules : throw new ArgumentNullException(nameof(rules)));
            Clock = new GameClock(Bus, config != null ? config : throw new ArgumentNullException(nameof(config)));
            State = new GameState(Bus);
            Budget = new BudgetManager(Bus, budgetConfig != null ? budgetConfig.Settings : BudgetSettings.Default);
            Objectives = new ObjectiveSystem(Bus, Meters);
            Meetings = new MeetingSystem(Bus, Meters, Clock);
            Fire = new FireCondition(Bus, Budget, State);
        }

        public EventBus Bus { get; }
        public MeterSystem Meters { get; }
        public GameClock Clock { get; }
        public GameState State { get; }
        public BudgetManager Budget { get; }
        public ObjectiveSystem Objectives { get; }
        public MeetingSystem Meetings { get; }
        public FireCondition Fire { get; }

        public void StartNewGame(int day = 1, DayConfig dayConfig = null)
        {
            Meters.Reset();
            State.Reset();
            Budget.Reset();
            Objectives.LoadDay(dayConfig);
            Meetings.LoadDay(dayConfig != null ? dayConfig.Meeting : null);
            Clock.StartDay(day);
        }

        public void EndSession()
        {
            Clock.Stop();
            Bus.Clear();
        }
    }
}
