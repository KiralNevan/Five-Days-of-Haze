using System;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Investigation;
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
        [SerializeField] private InvestigationDefinition investigationDefinition;
        [SerializeField] private bool autoStart = true;
        [SerializeField] private bool disableSaveFile;
        [SerializeField] private int startDay = 1;

        public static GameRoot Instance { get; private set; }
        public GameSession Session { get; private set; }

        public MeterRuleCatalog MeterRules => meterRules;

        public GameConfig Config => gameConfig;

        public BudgetConfig BudgetConfig => budgetConfig;

        public DayConfig GetDayConfig(int day)
        {
            return ResolveDay(day);
        }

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
            Session = new GameSession(rules, config, budgetConfig, investigationDefinition);
            Session.Bus.Subscribe<DayEnded>(OnDayEnded);
        }

        private void Start()
        {
            if (autoStart)
            {
                LoadOrStart();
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
            if (Session != null)
            {
                Session.Bus.Unsubscribe<DayEnded>(OnDayEnded);
            }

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
            SaveDayStart();
        }

        public bool ContinueToNextDay()
        {
            if (Session == null || !Session.Clock.IsShiftEnded || Session.Clock.Day >= 5)
            {
                return false;
            }

            var next = Session.Clock.Day + 1;
            var config = ResolveDay(next);
            if (config == null)
            {
                return false;
            }

            Session.StartDay(next, config);
            SaveDayStart();
            return true;
        }

        public bool AdvanceDay()
        {
            if (Session == null)
            {
                return false;
            }

            if (Session.Clock.Day >= 5)
            {
                Session.ResolveEnding();
                return false;
            }

            var next = Session.Clock.Day + 1;
            var config = ResolveDay(next);
            if (config == null)
            {
                return false;
            }

            Session.StartDay(next, config);
            SaveDayStart();
            return true;
        }

        public EndingKind TriggerEnding(EndingKind kind)
        {
            Session?.TriggerEnding(kind);
            SaveProgress();
            return kind;
        }

        public void ResetCampaign()
        {
            Session?.Save.Delete();
            Session?.StartNewGame(1, ResolveDay(1));
            SaveDayStart();
        }

        public void SaveProgress()
        {
            if (Session == null || disableSaveFile)
            {
                return;
            }

            if (Session.Meters.IsBusted && !Session.CurrentEnding.HasValue)
            {
                return;
            }

            var data = Session.CaptureSave();
            if (!data.ended && data.day < 5)
            {
                data.day++;
            }

            Session.Save.Save(data);
        }

        private void LoadOrStart()
        {
            if (!disableSaveFile && Session.Save.TryLoad(out var data))
            {
                var config = ResolveDay(data.day);
                if (config == null)
                {
                    Session.StartNewGame(startDay, ResolveDay(startDay));
                    SaveDayStart();
                    return;
                }

                if (data.busted && !data.ended)
                {
                    data.busted = false;
                }

                Session.ApplySave(data);
                if (data.ended)
                {
                    Session.TriggerEnding((EndingKind)data.endingKind);
                    return;
                }

                Session.StartDay(data.day, config);
                return;
            }

            Session.StartNewGame(startDay, ResolveDay(startDay));
            SaveDayStart();
        }

        private void SaveDayStart()
        {
            if (disableSaveFile || Session == null)
            {
                return;
            }

            Session.Save.Save(Session.CaptureSave());
        }

        private void OnDayEnded(DayEnded evt)
        {
            if (Session == null)
            {
                return;
            }

            if (evt.Day >= 5)
            {
                Session.ResolveEnding();
            }

            SaveProgress();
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
