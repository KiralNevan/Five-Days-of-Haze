using System.Collections;
using System.Reflection;
using FiveDaysOfHaze.Core;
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
            Assert.IsTrue(office.ShowNextDocument(), "No document was available to stamp.");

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

            SetClock(office.Session.Clock, 15, 10);
            yield return null;

            Assert.AreEqual(PhoneState.Ringing, office.Phone.State, "Budi should ring at 15:10 on day 1.");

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

            Assert.IsTrue(office.ShowNextDocument(), "The first document was not available.");
            Assert.IsTrue(office.ApproveCurrentDocument(), "Approving the first document failed.");
            var afterApprove = office.Session.Meters.Suspicion;

            Assert.IsTrue(office.ShowNextDocument(), "The second document was not available.");
            Assert.IsTrue(office.RejectCurrentDocument(), "Rejecting the second document failed.");
            Assert.Greater(office.Session.Meters.Suspicion, afterApprove, "Rejecting the fire-department memo should raise suspicion.");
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
