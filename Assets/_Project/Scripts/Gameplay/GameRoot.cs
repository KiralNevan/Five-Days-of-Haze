using System;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public sealed class GameRoot : MonoBehaviour
    {
        [SerializeField] private MeterRuleCatalog meterRules;
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private BudgetConfig budgetConfig;
        [SerializeField] private DayConfig[] dayConfigs = Array.Empty<DayConfig>();
        [SerializeField] private bool autoStart = true;
        [SerializeField] private int startDay = 1;

        public static GameRoot Instance { get; private set; }
        public GameSession Session { get; private set; }

        public MeterRuleCatalog MeterRules => meterRules;

        public GameConfig Config => gameConfig;

        public BudgetConfig BudgetConfig => budgetConfig;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            var config = gameConfig != null ? gameConfig : ScriptableObject.CreateInstance<GameConfig>();
            var rules = meterRules != null ? meterRules : ScriptableObject.CreateInstance<MeterRuleCatalog>();
            Session = new GameSession(rules, config, budgetConfig);
        }

        private void Start()
        {
            if (autoStart)
            {
                Session.StartNewGame(startDay, ResolveDay(startDay));
            }
        }

        private void Update()
        {
            if (Session != null && Session.Clock.IsRunning)
            {
                Session.Clock.Tick(Time.deltaTime);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            Session?.EndSession();
            Session = null;
        }

        public void StartNewGame(int day = 1)
        {
            Session?.StartNewGame(day, ResolveDay(day));
        }

        private DayConfig ResolveDay(int day)
        {
            if (dayConfigs == null)
            {
                return null;
            }

            for (var i = 0; i < dayConfigs.Length; i++)
            {
                if (dayConfigs[i] != null && dayConfigs[i].Day == day)
                {
                    return dayConfigs[i];
                }
            }

            return null;
        }
    }
}
