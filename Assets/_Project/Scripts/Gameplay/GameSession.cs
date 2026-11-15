using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class GameSession
    {
        public GameSession(MeterRuleCatalog rules, GameConfig config)
        {
            Bus = new EventBus();
            Meters = new MeterSystem(Bus, rules != null ? rules : throw new ArgumentNullException(nameof(rules)));
            Clock = new GameClock(Bus, config != null ? config : throw new ArgumentNullException(nameof(config)));
            State = new GameState(Bus);
        }

        public EventBus Bus { get; }
        public MeterSystem Meters { get; }
        public GameClock Clock { get; }
        public GameState State { get; }

        public void StartNewGame(int day = 1)
        {
            Meters.Reset();
            State.Reset();
            Clock.StartDay(day);
        }

        public void EndSession()
        {
            Clock.Stop();
            Bus.Clear();
        }
    }
}
