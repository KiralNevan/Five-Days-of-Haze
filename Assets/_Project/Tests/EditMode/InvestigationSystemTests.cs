using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Investigation;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class InvestigationSystemTests
    {
        private MeterRuleCatalog _rules;
        private GameConfig _config;
        private EventBus _bus;
        private MeterSystem _meters;
        private GameClock _clock;
        private InvestigationDefinition _definition;
        private InvestigationSystem _system;

        [SetUp]
        public void SetUp()
        {
            _rules = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            _config = ScriptableObject.CreateInstance<GameConfig>();
            _config.Configure(540, 1020, 1f);

            _bus = new EventBus();
            _meters = new MeterSystem(_bus, _rules);
            _clock = new GameClock(_bus, _config);
            _definition = BuildDefinition(4);
            _system = new InvestigationSystem(_bus, _meters, _clock, _definition);
        }

        [TearDown]
        public void TearDown()
        {
            _system.Dispose();
            Object.DestroyImmediate(_rules);
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_definition);
        }

        private static InvestigationAnswer Answer(string id, float delta, bool arrests)
        {
            var answer = new InvestigationAnswer();
            answer.Configure(id, id, delta, arrests, "reaction");
            return answer;
        }

        private static InvestigationQuestion Question(string id)
        {
            var question = new InvestigationQuestion();
            question.Configure(id, id, new[]
            {
                Answer(id + ".safe", -5f, false),
                Answer(id + ".wrong", 5f, false),
                Answer(id + ".fatal", 0f, true)
            });
            return question;
        }

        private static InvestigationDefinition BuildDefinition(int questionCount, bool immediate = false)
        {
            var questions = new InvestigationQuestion[questionCount];
            for (var i = 0; i < questionCount; i++)
            {
                questions[i] = Question("q" + (i + 1));
            }

            var definition = ScriptableObject.CreateInstance<InvestigationDefinition>();
            definition.Configure(
                "police.inspector",
                "Inspektur",
                "Inspektorat Kepolisian",
                "Buka",
                questions,
                70f,
                1,
                4,
                9,
                immediate);
            return definition;
        }

        private void Rebuild(int questionCount, bool immediate)
        {
            _system.Dispose();
            Object.DestroyImmediate(_definition);
            _definition = BuildDefinition(questionCount, immediate);
            _system = new InvestigationSystem(_bus, _meters, _clock, _definition);
        }

        private void ScheduleFromDayOne(float suspicion)
        {
            _clock.StartDay(1);
            _meters.Add(MeterType.Suspicion, suspicion, "test");
            _bus.Publish(new DayEnded(1));
        }

        [Test]
        public void SuspicionAtThreshold_SchedulesInspectorForTomorrow()
        {
            var scheduled = 0;
            _bus.Subscribe<InspectorScheduled>(_ => scheduled++);

            ScheduleFromDayOne(70f);

            Assert.AreEqual(2, _system.ScheduledDay);
            Assert.AreEqual(1, scheduled);
        }

        [Test]
        public void SuspicionBelowThreshold_DoesNotSchedule()
        {
            ScheduleFromDayOne(69f);

            Assert.AreEqual(0, _system.ScheduledDay);
        }

        [Test]
        public void DayFive_DoesNotSchedule()
        {
            _clock.StartDay(5);
            _meters.Add(MeterType.Suspicion, 90f, "test");

            _bus.Publish(new DayEnded(5));

            Assert.AreEqual(0, _system.ScheduledDay);
        }

        [Test]
        public void BustedPlayer_DoesNotSchedule()
        {
            _clock.StartDay(1);
            _meters.Add(MeterType.Suspicion, 100f, "test");
            Assert.IsTrue(_meters.IsBusted);

            _bus.Publish(new DayEnded(1));

            Assert.AreEqual(0, _system.ScheduledDay);
        }

        [Test]
        public void ExistingSchedule_IsNotDuplicated()
        {
            var scheduled = 0;
            _bus.Subscribe<InspectorScheduled>(_ => scheduled++);

            ScheduleFromDayOne(80f);
            _bus.Publish(new DayEnded(1));

            Assert.AreEqual(1, scheduled);
            Assert.AreEqual(2, _system.ScheduledDay);
        }

        [Test]
        public void Arrival_PublishesEventAndKeepsClockRunning()
        {
            var arrived = 0;
            _bus.Subscribe<InspectorArrived>(_ => arrived++);
            ScheduleFromDayOne(80f);

            _clock.StartDay(2);

            Assert.AreEqual(1, arrived);
            Assert.IsTrue(_system.IsActive);
            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void SafeAnswer_LowersSuspicionAndAdvances()
        {
            ScheduleFromDayOne(80f);
            _clock.StartDay(2);

            var evaluated = 0;
            _bus.Subscribe<InspectorAnswerEvaluated>(_ => evaluated++);

            Assert.IsTrue(_system.Answer("q1.safe"));
            Assert.AreEqual(75f, _meters.Suspicion);
            Assert.AreEqual(1, _system.CurrentIndex);
            Assert.AreEqual(1, evaluated);
        }

        [Test]
        public void FatalAnswer_PublishesPlayerArrestedAndStops()
        {
            ScheduleFromDayOne(80f);
            _clock.StartDay(2);

            var arrested = 0;
            var suspicionWhenArrested = 0f;
            _bus.Subscribe<PlayerArrested>(_ =>
            {
                arrested++;
                suspicionWhenArrested = _meters.Suspicion;
            });

            Assert.IsTrue(_system.Answer("q1.fatal"));
            Assert.AreEqual(MeterSystem.MaxValue, _meters.Suspicion);
            Assert.AreEqual(MeterSystem.MaxValue, suspicionWhenArrested);
            Assert.AreEqual(1, arrested);
            Assert.IsTrue(_system.IsArrested);
            Assert.IsFalse(_system.IsActive);
            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void ReachingMaximumDuringInterrogation_ArrestsOnlyOnce()
        {
            ScheduleFromDayOne(95f);
            _clock.StartDay(2);

            var arrested = 0;
            _bus.Subscribe<PlayerArrested>(_ => arrested++);

            Assert.IsTrue(_system.Answer("q1.wrong"));
            Assert.AreEqual(100f, _meters.Suspicion);
            Assert.AreEqual(1, arrested);
            Assert.IsTrue(_system.IsArrested);
            Assert.IsFalse(_system.IsActive);
        }

        [Test]
        public void LastQuestion_FinishesAndKeepsClockRunning()
        {
            Object.DestroyImmediate(_definition);
            _definition = BuildDefinition(1);
            _system.Dispose();
            _system = new InvestigationSystem(_bus, _meters, _clock, _definition);

            var finished = 0;
            _bus.Subscribe<InvestigationFinished>(_ => finished++);
            ScheduleFromDayOne(80f);
            _clock.StartDay(2);

            Assert.IsTrue(_system.Answer("q1.safe"));
            Assert.AreEqual(1, finished);
            Assert.IsTrue(_system.IsFinished);
            Assert.IsFalse(_system.IsActive);
            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void StillAboveThreshold_AfterInterrogation_SchedulesNextDay()
        {
            Object.DestroyImmediate(_definition);
            _definition = BuildDefinition(1);
            _system.Dispose();
            _system = new InvestigationSystem(_bus, _meters, _clock, _definition);

            ScheduleFromDayOne(90f);
            _clock.StartDay(2);
            _system.Answer("q1.safe");
            Assert.AreEqual(85f, _meters.Suspicion);

            _bus.Publish(new DayEnded(2));

            Assert.AreEqual(3, _system.ScheduledDay);
        }

        [Test]
        public void ImmediateTrigger_StartsAtThresholdAndKeepsClockRunning()
        {
            Rebuild(4, true);
            var arrived = 0;
            _bus.Subscribe<InspectorArrived>(_ => arrived++);

            _clock.StartDay(1);
            _meters.Add(MeterType.Suspicion, 70f, "test");

            Assert.AreEqual(1, arrived);
            Assert.IsTrue(_system.IsActive);
            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void ImmediateTrigger_WaitsForClockResume()
        {
            Rebuild(4, true);
            _clock.StartDay(1);
            _clock.Pause();

            _meters.Add(MeterType.Suspicion, 70f, "test");

            Assert.IsFalse(_system.IsActive);

            _clock.Resume();

            Assert.IsTrue(_system.IsActive);
            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void Start_DoesNotStartWhenBusted()
        {
            _clock.StartDay(1);
            _meters.Add(MeterType.Suspicion, 100f, "test");

            Assert.IsFalse(_system.Start());
            Assert.IsFalse(_system.IsActive);
        }

        [Test]
        public void ImmediateTrigger_WaitsForCanStartGate()
        {
            Rebuild(4, true);
            _clock.StartDay(1);
            _system.CanStart = () => false;

            _meters.Add(MeterType.Suspicion, 70f, "test");

            Assert.IsFalse(_system.IsActive);

            _system.CanStart = () => true;

            Assert.IsTrue(_system.TryStartPending());
            Assert.IsTrue(_system.IsActive);
        }

        [Test]
        public void ImmediateTrigger_DoesNotRepeatSameDay()
        {
            Rebuild(1, true);
            var arrived = 0;
            _bus.Subscribe<InspectorArrived>(_ => arrived++);

            _clock.StartDay(1);
            _meters.Add(MeterType.Suspicion, 70f, "test");
            Assert.IsTrue(_system.Answer("q1.safe"));
            Assert.IsTrue(_system.IsFinished);

            _meters.Add(MeterType.Suspicion, 10f, "test");

            Assert.IsFalse(_system.IsActive);
            Assert.AreEqual(1, arrived);
        }
    }
}
