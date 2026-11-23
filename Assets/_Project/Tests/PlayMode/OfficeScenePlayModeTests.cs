using System.Collections;
using System.Reflection;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using FiveDaysOfHaze.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FiveDaysOfHaze.Tests.PlayMode
{
    public sealed class OfficeScenePlayModeTests
    {
        private const string SceneName = "Office";

        [UnityTest]
        public IEnumerator OfficeScene_ApproveDocument_RaisesCorruption()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(office.Session, "GameRoot did not create a GameSession.");
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 15, 0);
            yield return null;

            for (var i = 0; i < 3; i++)
            {
                Assert.IsTrue(office.ShowNextDocument(), "Scheduled document " + (i + 1) + " was not available.");
                Assert.IsTrue(office.ApproveCurrentDocument(), "Approving document " + (i + 1) + " failed.");
            }

            Assert.IsTrue(office.ShowNextDocument(), "The CV receipt was not available.");
            var before = office.Session.Meters.Corruption;
            Assert.IsTrue(office.ApproveCurrentDocument(), "Approve did not run.");
            Assert.Greater(office.Session.Meters.Corruption, before, "Approving the CV receipt should raise corruption.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_AnswerBudi_AppliesBribeRule()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            office.Session.Meetings.LoadDay(null);

            SetClock(office.Session.Clock, 15, 13);
            yield return null;

            Assert.AreEqual(PhoneState.Ringing, office.Phone.State, "Budi should ring by 15:13 on day 1.");

            var before = office.Session.Meters.Corruption;
            Assert.IsTrue(office.AnswerRingingCall(), "Answering the ringing phone failed.");
            Assert.IsTrue(office.ChooseOption(0), "Accepting the bribe option failed.");
            Assert.Greater(office.Session.Meters.Corruption, before, "Accepting the bribe should raise corruption.");
            Assert.AreEqual(PhoneState.Idle, office.Phone.State, "The call should be resolved.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_RejectSecondDocument_RaisesSuspicion()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 15, 0);
            yield return null;

            Assert.IsTrue(office.ShowNextDocument(), "The first document was not available.");
            Assert.IsTrue(office.ApproveCurrentDocument(), "Approving the first document failed.");
            var afterApprove = office.Session.Meters.Suspicion;

            Assert.IsTrue(office.ShowNextDocument(), "The second document was not available.");
            Assert.IsTrue(office.RejectCurrentDocument(), "Rejecting the second document failed.");
            Assert.Greater(office.Session.Meters.Suspicion, afterApprove, "Rejecting the emergency oxygen request should raise suspicion.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_InspectorTriggersAtSeventyPercent()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(office.Session.Investigation.Definition, "The inspector definition is not wired to GameRoot.");
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 10, 0);
            yield return null;

            office.Session.Meters.Add(MeterType.Suspicion, 70f, "test");
            yield return null;

            Assert.IsTrue(office.Session.Investigation.IsActive, "The inspector should start at 70% suspicion.");
            Assert.IsTrue(office.Session.Clock.IsPaused, "The clock should pause while the inspector is present.");

            var view = Object.FindFirstObjectByType<InspectorView>();
            Assert.IsNotNull(view, "InspectorView is missing from the Office scene.");
            Assert.IsTrue(view.IsVisible, "The inspector panel should be visible.");
        }

        private static void SetClock(GameClock clock, int hour, int minute)
        {
            var minuteField = typeof(GameClock).GetField("_minuteOfDay", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(minuteField, "GameClock._minuteOfDay not found.");
            minuteField.SetValue(clock, (float)(hour * 60 + minute));

            var hourField = typeof(GameClock).GetField("_lastHour", BindingFlags.Instance | BindingFlags.NonPublic);
            hourField?.SetValue(clock, hour);
        }
    }
}
