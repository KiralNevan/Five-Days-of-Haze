using FiveDaysOfHaze.Core;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class EventBusTests
    {
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
        }

        [Test]
        public void SubscribePublish_DeliversEvent()
        {
            var received = 0;
            _bus.Subscribe<DayStarted>(evt => received = evt.Day);

            _bus.Publish(new DayStarted(3));

            Assert.AreEqual(3, received);
        }

        [Test]
        public void Unsubscribe_StopsDelivery()
        {
            var received = 0;
            void Handler(DayStarted evt) => received = evt.Day;

            _bus.Subscribe<DayStarted>(Handler);
            _bus.Unsubscribe<DayStarted>(Handler);
            _bus.Publish(new DayStarted(2));

            Assert.AreEqual(0, received);
        }

        [Test]
        public void Clear_RemovesAllHandlers()
        {
            var received = 0;
            _bus.Subscribe<DayStarted>(_ => received++);

            _bus.Clear();
            _bus.Publish(new DayStarted(1));

            Assert.AreEqual(0, received);
        }

        [Test]
        public void Publish_WithoutHandlers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _bus.Publish(new ShiftEnded(1, 1020)));
        }

        [Test]
        public void Publish_OnlyInvokesMatchingEventType()
        {
            var dayStarted = 0;
            var dayEnded = 0;
            _bus.Subscribe<DayStarted>(_ => dayStarted++);
            _bus.Subscribe<DayEnded>(_ => dayEnded++);

            _bus.Publish(new DayStarted(1));

            Assert.AreEqual(1, dayStarted);
            Assert.AreEqual(0, dayEnded);
        }
    }
}
