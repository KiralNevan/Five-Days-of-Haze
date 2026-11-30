using System.Collections;
using System.IO;
using System.Reflection;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using FiveDaysOfHaze.Player;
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

        private static string SavePath => SaveSystem.DefaultPath;
        private static string SaveBackupPath => SavePath + ".testbackup";
        private bool hadSave;

        [OneTimeSetUp]
        public void BackupSaveFile()
        {
            hadSave = File.Exists(SavePath);
            if (hadSave)
            {
                File.Copy(SavePath, SaveBackupPath, true);
                File.Delete(SavePath);
            }
        }

        [OneTimeTearDown]
        public void RestoreSaveFile()
        {
            if (hadSave && File.Exists(SaveBackupPath))
            {
                File.Copy(SaveBackupPath, SavePath, true);
                File.Delete(SaveBackupPath);
            }
            else
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }

                if (File.Exists(SaveBackupPath))
                {
                    File.Delete(SaveBackupPath);
                }
            }
        }

        [UnityTest]
        public IEnumerator OfficeScene_ApproveDocument_RaisesCorruption()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(office.Session, "GameRoot did not create a GameSession.");
            DismissMorningBriefing(office);
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 15, 0);
            office.Session.Clock.Pause();
            office.DeliverDueDocuments();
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
            DismissMorningBriefing(office);
            office.Session.Meetings.LoadDay(null);

            SetClock(office.Session.Clock, 15, 13);
            office.Session.Clock.Pause();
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
            DismissMorningBriefing(office);
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 15, 0);
            office.Session.Clock.Pause();
            office.DeliverDueDocuments();
            yield return null;

            Assert.IsTrue(office.ShowNextDocument(), "The first document was not available.");
            Assert.IsTrue(office.ApproveCurrentDocument(), "Approving the first document failed.");
            var afterApprove = office.Session.Meters.Suspicion;

            Assert.IsTrue(office.ShowNextDocument(), "The second document was not available.");
            Assert.IsTrue(office.RejectCurrentDocument(), "Rejecting the second document failed.");
            Assert.Greater(office.Session.Meters.Suspicion, afterApprove, "Rejecting the emergency oxygen request should raise suspicion.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_PlayerPosture_StartsSeatedAndReturnsToSeat()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            DismissMorningBriefing(office);

            var player = Object.FindFirstObjectByType<FirstPersonController>();
            Assert.IsNotNull(player, "FirstPersonController is missing from the Office scene.");
            Assert.IsTrue(player.IsSeated, "The player should start seated.");
            var camera = player.transform.Find("Main Camera");
            Assert.IsNotNull(camera, "The player camera is missing.");
            var seatPosition = player.transform.position;
            var sitHeight = camera.localPosition.y;

            player.Stand();
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(player.IsSeated, "Stand() should leave the player standing.");
            Assert.Greater(camera.localPosition.y, sitHeight + 0.05f, "The camera should rise when standing.");

            player.transform.position = seatPosition + new Vector3(0.6f, 0f, 0f);
            player.Sit();
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(player.IsSeated, "Sit() should seat the player near the desk.");
            Assert.Less(Vector3.Distance(player.transform.position, seatPosition), 0.05f, "Sitting should return the player to the seat.");
            Assert.AreEqual(sitHeight, camera.localPosition.y, 0.02f, "The camera should return to seated height.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_DocumentsWaitForAssistantDelivery()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            DismissMorningBriefing(office);
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 15, 0);
            office.Session.Clock.Pause();

            Assert.IsFalse(office.ShowNextDocument(), "A document should stay locked until Bu Ratna delivers it.");
            Assert.Greater(office.DeliverDueDocuments(), 0, "Due documents were not delivered.");
            Assert.IsTrue(office.ShowNextDocument(), "A delivered document should open.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_AssistantDialog_DoesNotPauseClock()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            var presenter = Object.FindFirstObjectByType<AssistantPresenter>();
            var view = Object.FindFirstObjectByType<AssistantView>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(presenter, "Bu Ratna is missing from the Office scene.");
            Assert.IsNotNull(view, "AssistantView is missing from the Office scene.");
            DismissMorningBriefing(office);
            SetClock(office.Session.Clock, 9, 0);
            yield return null;

            presenter.Interact();
            yield return null;

            Assert.IsTrue(view.IsVisible, "The assistant dialog should be visible.");
            Assert.IsFalse(office.Session.Clock.IsPaused, "Talking to Bu Ratna must not pause the office clock.");

            office.CloseAssistantDialog();
            yield return null;

            Assert.IsFalse(view.IsVisible, "The assistant dialog should close.");
            Assert.IsFalse(office.Session.Clock.IsPaused, "Closing the assistant dialog must leave the clock running.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_MorningBriefing_OpensWithoutPausingClock()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            var view = Object.FindFirstObjectByType<AssistantView>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(view, "AssistantView is missing from the Office scene.");
            Assert.IsTrue(view.IsVisible, "The morning briefing should open when the day starts.");
            Assert.IsFalse(office.Session.Clock.IsPaused, "The morning briefing must not pause the clock.");

            office.CloseAssistantDialog();
            yield return null;
            Assert.IsFalse(view.IsVisible, "The morning briefing should close when dismissed.");
            Assert.IsFalse(office.Session.Clock.IsPaused, "Closing the briefing must leave the clock running.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_AssistantBriefing_EndsWithTopicHub()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            var presenter = Object.FindFirstObjectByType<AssistantPresenter>();
            var view = Object.FindFirstObjectByType<AssistantView>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(presenter, "Bu Ratna is missing from the Office scene.");
            Assert.IsNotNull(view, "AssistantView is missing from the Office scene.");
            Assert.IsTrue(view.IsVisible, "The morning briefing should open on scene start.");

            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var modeField = typeof(OfficeSession).GetField("assistantMode", flags);
            var continueMethod = typeof(OfficeSession).GetMethod("OnAssistantContinue", flags);
            Assert.IsNotNull(modeField, "OfficeSession.assistantMode not found.");
            Assert.IsNotNull(continueMethod, "OfficeSession.OnAssistantContinue not found.");

            for (var i = 0; i < 10 && modeField.GetValue(office).ToString() == "Morning"; i++)
            {
                continueMethod.Invoke(office, null);
                yield return null;
            }

            Assert.IsFalse(view.IsVisible, "The briefing should close after its final line.");
            presenter.Interact();
            yield return null;

            Assert.IsTrue(view.IsVisible, "Interacting after the briefing should open the topic hub.");
            var topicField = typeof(AssistantView).GetField("_topicButtons", flags);
            Assert.IsNotNull(topicField, "AssistantView topic button list not found.");
            var topicButtons = topicField.GetValue(view) as System.Collections.IList;
            Assert.IsNotNull(topicButtons, "AssistantView topic buttons are missing.");
            Assert.Greater(topicButtons.Count, 0, "The topic hub should offer at least one player question.");

            office.CloseAssistantDialog();
            yield return null;
            Assert.IsFalse(view.IsVisible, "The topic hub should close.");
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
            DismissMorningBriefing(office);
            office.Session.Meetings.LoadDay(null);
            SetClock(office.Session.Clock, 10, 0);
            yield return null;

            office.Session.Meters.Add(MeterType.Suspicion, 70f, "test");
            yield return null;

            Assert.IsTrue(office.Session.Investigation.IsActive, "The inspector should start at 70% suspicion.");
            Assert.IsFalse(office.Session.Clock.IsPaused, "The inspector dialogue must not pause the office clock.");

            var view = Object.FindFirstObjectByType<InspectorView>();
            Assert.IsNotNull(view, "InspectorView is missing from the Office scene.");

            var deadline = Time.realtimeSinceStartup + 8f;
            while (!view.IsVisible && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsTrue(view.IsVisible, "The inspector panel should be visible after the inspector arrives.");

            var presenter = Object.FindFirstObjectByType<InspectorPresenter>();
            Assert.IsNotNull(presenter, "InspectorPresenter is missing from the Office scene.");
            var rootField = typeof(InspectorPresenter).GetField("_root", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(rootField, "InspectorPresenter._root was not found.");
            var inspectorRoot = rootField.GetValue(presenter) as GameObject;
            Assert.IsNotNull(inspectorRoot, "The inspector model is missing.");
            Assert.IsTrue(inspectorRoot.activeSelf, "The inspector should be visible in the room.");
            Assert.IsTrue((Camera.main.cullingMask & (1 << 31)) != 0, "The main camera should render the inspector layer.");
            Assert.Less(
                Vector3.Distance(
                    new Vector3(inspectorRoot.transform.position.x, 0f, inspectorRoot.transform.position.z),
                    new Vector3(1.6f, 0f, -1.2f)),
                0.1f,
                "The inspector should stand at Inspector_StandPoint.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_BustedSave_ShowsOtt()
        {
            var data = new SaveData
            {
                version = SaveSystem.CurrentVersion,
                day = 1,
                suspicion = 100f,
                busted = true,
                ended = false
            };
            File.WriteAllText(SavePath, SaveSystem.ToJson(data));

            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            var ott = Object.FindFirstObjectByType<OttOverlayView>();
            Assert.IsNotNull(ott, "OttOverlayView is missing from the Office scene.");

            var deadline = Time.realtimeSinceStartup + 5f;
            while (!ott.IsVisible && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsTrue(ott.IsVisible, "A busted save should show the OTT overlay.");
            Assert.IsTrue(office.Session.Meters.IsBusted, "The busted state should be restored.");
            Assert.IsFalse(office.Session.Clock.IsRunning, "The clock should stop during OTT.");

            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }

        [UnityTest]
        public IEnumerator OfficeScene_SuspicionMax_ShowsOttOnce()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            DismissMorningBriefing(office);
            office.Session.Meetings.LoadDay(null);
            office.Session.Investigation.CanStart = () => false;
            SetClock(office.Session.Clock, 10, 0);

            office.Session.Meters.Add(MeterType.Suspicion, 100f, "test");
            yield return null;
            yield return null;

            var ott = Object.FindFirstObjectByType<OttOverlayView>();
            Assert.IsNotNull(ott, "OttOverlayView is missing from the Office scene.");
            Assert.IsTrue(ott.IsVisible, "Reaching 100% suspicion should show OTT.");
            Assert.IsFalse(office.Session.Clock.IsRunning, "The clock should stop during OTT.");
        }

        [UnityTest]
        public IEnumerator OfficeScene_InspectorSuspendsMeeting()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            DismissMorningBriefing(office);
            SetClock(office.Session.Clock, 11, 0);
            yield return null;

            Assert.IsTrue(office.Session.Meetings.IsActive, "The meeting should start at 11:00.");
            var meetingView = Object.FindFirstObjectByType<MeetingView>();
            Assert.IsNotNull(meetingView, "MeetingView is missing from the Office scene.");
            Assert.IsTrue(meetingView.IsVisible, "The meeting should be visible.");

            office.Session.Meters.Add(MeterType.Suspicion, 70f, "test");
            yield return null;

            Assert.IsTrue(office.Session.Investigation.IsActive, "The inspector should interrupt the meeting.");
            Assert.IsFalse(meetingView.IsVisible, "The meeting should be suspended while the inspector is active.");

            var close = typeof(OfficeSession).GetMethod("OnInspectorClose", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(close, "OfficeSession.OnInspectorClose not found.");
            close.Invoke(office, null);
            yield return null;
            yield return null;

            Assert.IsTrue(meetingView.IsVisible, "The meeting should resume after the inspector closes.");
        }

        private static void DismissMorningBriefing(OfficeSession office)
        {
            if (office != null)
            {
                office.CloseAssistantDialog();
            }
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
