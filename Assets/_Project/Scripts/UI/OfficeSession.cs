using System;
using System.Collections.Generic;
using System.Text;
using FiveDaysOfHaze.Audio;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Environment;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Investigation;
using FiveDaysOfHaze.Interaction;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using FiveDaysOfHaze.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using Yarn.Unity;

namespace FiveDaysOfHaze.UI
{
    public sealed class OfficeSession : MonoBehaviour
    {
        private enum AssistantDialogueMode
        {
            None,
            Morning,
            Topics,
            Response
        }

        [SerializeField] private GameRoot gameRoot;
        [SerializeField] private DocumentDefinition[] documents = Array.Empty<DocumentDefinition>();
        [SerializeField] private PhoneCallDefinition[] calls = Array.Empty<PhoneCallDefinition>();
        [SerializeField] private OfficeHud hud;
        [SerializeField] private DocumentView documentView;
        [SerializeField] private PhoneView phoneView;
        [SerializeField] private MonitorShell monitorShell;
        [SerializeField] private FirstPersonController player;
        [SerializeField] private Transform inspectorStandPoint;
        [SerializeField] private GameObject inspectorModelPrefab;
        [SerializeField] private GameObject documentCanvas;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private OverlaySkin overlaySkin = new OverlaySkin();
        [SerializeField] private YarnProject yarnProject;
        [SerializeField] private AssistantDefinition assistantDefinition;
        [SerializeField] private GameObject assistantStation;

        private GameSession session;
        private DocumentSystem documentSystem;
        private PhoneSystem phone;
        private DocumentDeskController documentController;
        private PhoneDeskController phoneController;
        private bool documentOpen;
        private bool phoneOpen;
        private int documentTotal;
        private int lastObjectiveVersion = int.MinValue;
        private DaySummaryView summaryView;
        private PauseMenuView pauseMenu;
        private OttOverlayView ottView;
        private InvestigationOverlayView investigationView;
        private EndingPresentationView endingView;
        private DayTransitionFade dayTransitionFade;
        private float lastStampAudioTime = -10f;
        private AudioManager audioManager;
        private SipdRevampView sipdRevamp;
        private MeetingView meetingView;
        private InspectorView inspectorView;
        private InspectorPresenter inspectorPresenter;
        private DialogueRunner inspectorDialogueRunner;
        private InspectorYarnPresenter inspectorYarnPresenter;
        private AssistantSystem assistantSystem;
        private AssistantView assistantView;
        private AssistantPresenter assistantPresenter;
        private bool assistantDialogOpen;
        private AssistantDialogueMode assistantMode;
        private List<string> assistantMorningLines;
        private int assistantMorningIndex;
        private int assistantMorningShownDay = -1;
        private bool hudHiddenForDialogue;
        private bool hudWasActive;
        private InspectorQuestionAsked? pendingInspectorRun;
        private string pendingInspectorAnswerId;
        private string inspectorArrestReason;
        private bool inspectorReady;
        private bool inspectorIntroActive;
        private bool inspectorClosingPending;
        private bool inspectorClosingRunning;
        private bool inspectorResultArrested;
        private string inspectorResultReason;
        private int inspectorResultAnswered;
        private int inspectorResultTotal;
        private bool ottShown;
        private bool meetingSuspendedByInspector;
        private bool pendingDayEndedSummary;
        private int pendingDayEndedDay;
        private int loadedDay = -1;

        public GameSession Session => session;

        public DocumentSystem Documents => documentSystem;

        public PhoneSystem Phone => phone;

        public AssistantSystem Assistant => assistantSystem;

        public AssistantPresenter AssistantPresenter => assistantPresenter;

        public int DeliverDueDocuments()
        {
            return assistantSystem != null ? assistantSystem.DeliverDueNow() : 0;
        }

        private void Awake()
        {
            EnsureEventSystem();

            if (gameRoot == null)
            {
                gameRoot = GameRoot.Instance != null ? GameRoot.Instance : FindFirstObjectByType<GameRoot>();
            }

            if (gameRoot == null || gameRoot.Session == null)
            {
                enabled = false;
                return;
            }

            session = gameRoot.Session;
            session.Investigation.CanStart = () =>
                !ottShown &&
                !session.CurrentEnding.HasValue;
            audioManager = AudioManager.Attach(transform, Resources.Load<AudioProfile>("OfficeAudioProfile"));
            audioManager?.SetSuspicion(session.Meters.Suspicion);
            WindowAtmosphere.Attach(transform, session);
            documentSystem = new DocumentSystem(session.Bus, session.Meters, session.Clock);
            documentSystem.RequireDelivery = true;
            assistantSystem = new AssistantSystem(documentSystem, session.Clock);
            phone = new PhoneSystem(session.Bus, session.Meters, session.Clock, session.State);

            documentController = gameObject.AddComponent<DocumentDeskController>();
            documentController.Initialize(session.Bus, documentSystem);

            phoneController = gameObject.AddComponent<PhoneDeskController>();
            phoneController.Initialize(session.Bus, phone);

            session.Bus.Subscribe<DayStarted>(OnDayStarted);
            session.Bus.Subscribe<DayEnded>(OnDayEnded);
            session.Bus.Subscribe<EndingResolved>(OnEndingResolved);
            session.Bus.Subscribe<BudgetCommitted>(OnBudgetCommitted);
            session.Bus.Subscribe<BudgetChanged>(OnBudgetChanged);
            session.Bus.Subscribe<MeterChanged>(OnMeterChanged);
            session.Bus.Subscribe<MeterMaxed>(OnMeterMaxed);
            session.Bus.Subscribe<InstantBusted>(OnInstantBusted);
            session.Bus.Subscribe<MeetingStarted>(OnMeetingStarted);
            monitorShell?.BindBudget(session.Budget);
            monitorShell?.BindBus(session.Bus);
            sipdRevamp = SipdRevampView.Attach(monitorShell, session, overlaySkin, documentSystem, gameRoot);

            var deskItems = FindObjectsByType<DeskInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < deskItems.Length; i++)
            {
                deskItems[i].Initialize(session.Bus);
            }

            summaryView = DaySummaryView.Attach(transform, overlaySkin);
            summaryView.Closed += OnSummaryClosed;
            dayTransitionFade = DayTransitionFade.Attach(transform, overlaySkin);
            ottView = OttOverlayView.Attach(transform, overlaySkin);
            investigationView = InvestigationOverlayView.Attach(transform, overlaySkin, AnswerInvestigation);
            endingView = EndingPresentationView.Attach(transform, overlaySkin, gameRoot, player);
            pauseMenu = PauseMenuView.Attach(transform, overlaySkin, player, session);
            if (player != null)
            {
                player.PauseToggle = pauseMenu.Toggle;
            }
            meetingView = MeetingView.Attach(transform, overlaySkin);
            meetingView.ChoiceRequested += OnMeetingChoice;
            meetingView.CloseRequested += OnMeetingClose;

            inspectorView = InspectorView.Attach(transform, overlaySkin);
            inspectorView.AnswerRequested += OnInspectorAnswer;
            inspectorView.ContinueRequested += OnInspectorContinue;
            inspectorView.CloseRequested += OnInspectorClose;
            inspectorPresenter = InspectorPresenter.Attach(transform, player, inspectorStandPoint, inspectorModelPrefab);
            BuildInspectorDialogue();

            assistantView = AssistantView.Attach(transform, overlaySkin);
            assistantView.CloseRequested += OnAssistantClose;
            assistantView.ContinueRequested += OnAssistantContinue;
            assistantView.TopicSelected += OnAssistantTopicSelected;
            assistantPresenter = AssistantPresenter.Attach(transform, player, assistantSystem, assistantDefinition, assistantStation);
            assistantPresenter.TalkRequested += OnAssistantTalkRequested;

            session.Bus.Subscribe<InspectorArrived>(OnInspectorArrived);
            session.Bus.Subscribe<InspectorQuestionAsked>(OnInspectorQuestionAsked);
            session.Bus.Subscribe<InvestigationFinished>(OnInvestigationFinished);
            session.Bus.Subscribe<PlayerArrested>(OnPlayerArrested);

            if (documentView != null)
            {
                documentView.ApproveRequested += ApproveDocument;
                documentView.RejectRequested += RejectDocument;
                documentView.CloseRequested += CloseOverlay;
                documentView.StampImpact += OnDocumentStampImpact;
            }

            if (phoneView != null)
            {
                phoneView.ChoiceRequested += OnChoiceRequested;
            }
        }

        private void Start()
        {
            if (loadedDay <= 0 && !session.CurrentEnding.HasValue && session.Clock.Day > 0)
            {
                LoadCurrentDayContent();
            }

            Refresh();
            sipdRevamp?.RefreshAll();
            audioManager?.SetSuspicion(session.Meters.Suspicion);

            if (session.Meters.IsBusted && !ottShown && !session.CurrentEnding.HasValue)
            {
                CloseAssistantDialog();
                BeginOtt("Kecurigaan publik mencapai 100%. Inspektorat menemukan aliran dana yang tidak wajar di meja Anda.");
            }
        }

        private void Update()
        {
            if (session == null)
            {
                return;
            }

            if (pauseMenu != null && pauseMenu.IsOpen)
            {
                return;
            }

            TickInspectorDialogue();
            var modalOpen = player != null && player.IsModalOverlayOpen;
            var canTickMeetings =
                !session.Investigation.IsActive &&
                !modalOpen &&
                !phoneOpen &&
                !session.Clock.IsShiftEnded &&
                !ottShown;
            if (canTickMeetings)
            {
                session.Meetings.Tick();
            }

            if (session.Clock.IsRunning && !ottShown)
            {
                session.Investigation.TryStartPending();
            }

            audioManager?.SetPhoneRinging(phone != null && phone.State == PhoneState.Ringing);
            Refresh();
            UpdateOverlays();
            assistantPresenter?.Tick(assistantDialogOpen || documentOpen);
        }

        private void OnDestroy()
        {
            if (player != null)
            {
                player.PauseToggle = null;
            }

            if (session != null)
            {
                session.Bus.Unsubscribe<DayStarted>(OnDayStarted);
                session.Bus.Unsubscribe<DayEnded>(OnDayEnded);
                session.Bus.Unsubscribe<EndingResolved>(OnEndingResolved);
                session.Bus.Unsubscribe<BudgetCommitted>(OnBudgetCommitted);
                session.Bus.Unsubscribe<BudgetChanged>(OnBudgetChanged);
                session.Bus.Unsubscribe<MeterChanged>(OnMeterChanged);
                session.Bus.Unsubscribe<MeterMaxed>(OnMeterMaxed);
                session.Bus.Unsubscribe<InstantBusted>(OnInstantBusted);
                session.Bus.Unsubscribe<MeetingStarted>(OnMeetingStarted);
                session.Bus.Unsubscribe<InspectorArrived>(OnInspectorArrived);
                session.Bus.Unsubscribe<InspectorQuestionAsked>(OnInspectorQuestionAsked);
                session.Bus.Unsubscribe<InvestigationFinished>(OnInvestigationFinished);
                session.Bus.Unsubscribe<PlayerArrested>(OnPlayerArrested);
            }

            if (inspectorView != null)
            {
                inspectorView.AnswerRequested -= OnInspectorAnswer;
                inspectorView.ContinueRequested -= OnInspectorContinue;
                inspectorView.CloseRequested -= OnInspectorClose;
            }

            if (assistantView != null)
            {
                assistantView.CloseRequested -= OnAssistantClose;
                assistantView.ContinueRequested -= OnAssistantContinue;
                assistantView.TopicSelected -= OnAssistantTopicSelected;
            }

            if (assistantPresenter != null)
            {
                assistantPresenter.TalkRequested -= OnAssistantTalkRequested;
            }

            if (summaryView != null)
            {
                summaryView.Closed -= OnSummaryClosed;
            }

            if (meetingView != null)
            {
                meetingView.ChoiceRequested -= OnMeetingChoice;
                meetingView.CloseRequested -= OnMeetingClose;
            }

            if (documentView != null)
            {
                documentView.ApproveRequested -= ApproveDocument;
                documentView.RejectRequested -= RejectDocument;
                documentView.CloseRequested -= CloseOverlay;
                documentView.StampImpact -= OnDocumentStampImpact;
            }

            if (phoneView != null)
            {
                phoneView.ChoiceRequested -= OnChoiceRequested;
            }
        }

        public bool ShowNextDocument()
        {
            if (documentSystem == null)
            {
                return false;
            }

            if (documentSystem.Current == null && !documentSystem.OpenNext())
            {
                var nextMinute = documentSystem.NextAvailableMinute;
                if (nextMinute > 0)
                {
                    documentView?.ShowLocked(nextMinute);
                }
                else
                {
                    documentView?.ShowEmpty();
                }

                return false;
            }

            RenderDocument();
            return true;
        }

        public bool ApproveCurrentDocument(string reason = null)
        {
            if (documentSystem == null || documentSystem.Current == null)
            {
                return false;
            }

            reason ??= documentView != null ? documentView.LastDecisionReason : null;
            documentController.StampApprove(reason);
            PlayStampAudioOnce();
            AdvanceAfterStamp();
            return true;
        }

        public bool RejectCurrentDocument(string reason = null)
        {
            if (documentSystem == null || documentSystem.Current == null)
            {
                return false;
            }

            reason ??= documentView != null ? documentView.LastDecisionReason : null;
            documentController.StampReject(reason);
            PlayStampAudioOnce();
            AdvanceAfterStamp();
            return true;
        }

        private void OnDocumentStampImpact()
        {
            PlayStampAudioOnce();
        }

        private void PlayStampAudioOnce()
        {
            if (Time.unscaledTime - lastStampAudioTime < 0.45f)
            {
                return;
            }

            lastStampAudioTime = Time.unscaledTime;
            audioManager?.PlayStamp();
        }

        public bool AnswerRingingCall()
        {
            if (phone == null || phone.State != PhoneState.Ringing || !phone.Answer())
            {
                return false;
            }

            RenderPhone();
            return true;
        }

        public bool ChooseOption(int index)
        {
            var active = phone != null ? phone.Active : null;
            if (active == null || active.Choices == null || index < 0 || index >= active.Choices.Length)
            {
                return false;
            }

            var choice = active.Choices[index];
            if (choice == null)
            {
                return false;
            }

            phoneController.Choose(choice.id);
            Refresh();
            CloseOverlay();
            return true;
        }

        private void ApproveDocument()
        {
            ApproveCurrentDocument();
        }

        private void RejectDocument()
        {
            RejectCurrentDocument();
        }

        private void OnChoiceRequested(int index)
        {
            ChooseOption(index);
        }

        private void OnMeetingStarted(MeetingStarted evt)
        {
            if (session == null || meetingView == null)
            {
                return;
            }

            CloseAssistantDialog();
            var meeting = session.Meetings.Current;
            if (meeting == null)
            {
                return;
            }

            CloseOverlay();
            player?.SetModalOverlay(true);
            meetingView.Show(meeting);
        }

        private void OnMeetingChoice(int index)
        {
            var meeting = session != null ? session.Meetings.Current : null;
            if (meeting == null || meeting.Choices == null || index < 0 || index >= meeting.Choices.Length)
            {
                return;
            }

            var choice = meeting.Choices[index];
            if (choice == null)
            {
                return;
            }

            var resolved = session.Meetings.Resolve(choice.Id);
            if (resolved != null)
            {
                meetingView?.ShowResult(resolved.ResponseText);
            }
        }

        private void SyncModalOverlay()
        {
            bool anyModalOpen =
                (meetingView != null && meetingView.IsVisible) ||
                (inspectorView != null && inspectorView.IsVisible) ||
                assistantDialogOpen ||
                (summaryView != null && summaryView.IsVisible) ||
                (endingView != null && endingView.IsVisible) ||
                (ottView != null && ottView.IsVisible) ||
                ottShown;
            player?.SetModalOverlay(anyModalOpen);
        }

        private void OnMeetingClose()
        {
            meetingSuspendedByInspector = false;
            session?.Meetings.Close();
            meetingView?.Hide();
            SyncModalOverlay();
        }

        private void OnInspectorArrived(InspectorArrived evt)
        {
            CloseAssistantDialog();
            if (meetingView != null && meetingView.IsVisible)
            {
                meetingSuspendedByInspector = true;
                meetingView.Hide();
            }

            pendingInspectorRun = null;
            pendingInspectorAnswerId = null;
            inspectorArrestReason = null;
            inspectorReady = false;
            inspectorIntroActive = false;
            inspectorClosingPending = false;
            inspectorClosingRunning = false;
            inspectorResultArrested = false;
            inspectorResultReason = null;
            inspectorResultAnswered = 0;
            inspectorResultTotal = 0;
            CloseOverlay();
            player?.SetModalOverlay(true);
            var definition = session != null ? session.Investigation.Definition : null;
            assistantPresenter?.SetNameTagVisible(false);
            if (inspectorPresenter != null)
            {
                inspectorPresenter.Show(
                    definition != null ? definition.InspectorName : "Inspektur",
                    StartInspectorIntro);
            }
            else
            {
                StartInspectorIntro();
            }

            SetDialogueHudVisible(false);
        }

        private void OnInspectorQuestionAsked(InspectorQuestionAsked evt)
        {
            BeginInspectorQuestion(evt);
        }

        private void BeginInspectorQuestion(InspectorQuestionAsked evt)
        {
            var definition = session != null ? session.Investigation.Definition : null;
            var question = definition != null ? definition.FindQuestion(evt.QuestionId) : null;
            if (question == null)
            {
                return;
            }

            if (inspectorDialogueRunner != null && inspectorYarnPresenter != null && HasInspectorNode(question.Id))
            {
                pendingInspectorRun = evt;
                return;
            }

            if (inspectorView != null)
            {
                inspectorView.ShowQuestion(definition, question, evt.Index, evt.Total);
            }
            else
            {
                investigationView?.Show(session != null ? session.Investigation : null);
            }
        }

        private void AnswerInvestigation(string answerId)
        {
            if (session == null || !session.Investigation.Answer(answerId))
            {
                Debug.LogWarning("The selected investigation answer could not be applied.", this);
            }
        }

        private bool HasInspectorNode(string questionId)
        {
            return HasInspectorNodeName(InspectorNodeName(questionId));
        }

        private bool HasInspectorNodeName(string nodeName)
        {
            if (yarnProject == null || yarnProject.Program == null)
            {
                return false;
            }

            var names = yarnProject.NodeNames;
            for (var i = 0; i < names.Length; i++)
            {
                if (string.Equals(names[i], nodeName, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static string InspectorNodeName(string questionId)
        {
            return "Question_" + (questionId ?? string.Empty).Replace('.', '_');
        }

        private void OnInspectorAnswer(string answerId)
        {
            if (session == null || string.IsNullOrEmpty(answerId) || !string.IsNullOrEmpty(pendingInspectorAnswerId))
            {
                return;
            }

            if (inspectorYarnPresenter != null && inspectorYarnPresenter.IsAwaitingChoice)
            {
                if (inspectorYarnPresenter.TrySelect(answerId))
                {
                    pendingInspectorAnswerId = answerId;
                }

                return;
            }

            session.Investigation.Answer(answerId);
        }

        private void OnInspectorContinue()
        {
            inspectorYarnPresenter?.TryContinue();
        }

        private void BuildInspectorDialogue()
        {
            if (yarnProject == null || inspectorView == null)
            {
                return;
            }

            var definition = session != null ? session.Investigation.Definition : null;
            var runnerObject = new GameObject("InspectorDialogueRunner");
            runnerObject.SetActive(false);
            runnerObject.transform.SetParent(transform, false);

            inspectorYarnPresenter = runnerObject.AddComponent<InspectorYarnPresenter>();
            inspectorYarnPresenter.Bind(inspectorView, definition);

            inspectorDialogueRunner = runnerObject.AddComponent<DialogueRunner>();
            inspectorDialogueRunner.autoStart = false;
            inspectorDialogueRunner.SetProject(yarnProject);
            inspectorDialogueRunner.AddPresenter(inspectorYarnPresenter);

            runnerObject.SetActive(true);
        }

        private void TickInspectorDialogue()
        {
            if (inspectorDialogueRunner == null)
            {
                if (inspectorClosingPending)
                {
                    inspectorClosingPending = false;
                    ShowInspectorResult();
                }

                return;
            }

            if (!string.IsNullOrEmpty(pendingInspectorAnswerId))
            {
                if (inspectorDialogueRunner.IsDialogueRunning)
                {
                    return;
                }

                var answerId = pendingInspectorAnswerId;
                pendingInspectorAnswerId = null;
                session.Investigation.Answer(answerId);
                return;
            }

            if (inspectorIntroActive)
            {
                if (inspectorDialogueRunner.IsDialogueRunning)
                {
                    return;
                }

                inspectorIntroActive = false;
            }

            if (inspectorClosingPending && !inspectorClosingRunning)
            {
                if (inspectorDialogueRunner.IsDialogueRunning)
                {
                    return;
                }

                if (HasInspectorNodeName("Closing"))
                {
                    inspectorClosingPending = false;
                    inspectorClosingRunning = true;
                    inspectorYarnPresenter?.SetPhase(null);
                    inspectorDialogueRunner.RunDialogue("Closing").Forget();
                    return;
                }

                inspectorClosingPending = false;
                ShowInspectorResult();
                return;
            }

            if (inspectorClosingRunning)
            {
                if (inspectorDialogueRunner.IsDialogueRunning)
                {
                    return;
                }

                inspectorClosingRunning = false;
                ShowInspectorResult();
                return;
            }

            if (pendingInspectorRun.HasValue && inspectorReady)
            {
                if (inspectorDialogueRunner.IsDialogueRunning)
                {
                    return;
                }

                var evt = pendingInspectorRun.Value;
                pendingInspectorRun = null;
                StartInspectorQuestion(evt);
            }
        }

        private void StartInspectorIntro()
        {
            inspectorReady = true;
            if (inspectorDialogueRunner == null || inspectorYarnPresenter == null || !HasInspectorNodeName("Intro"))
            {
                return;
            }

            inspectorIntroActive = true;
            inspectorYarnPresenter.SetPhase("PEMERIKSAAN");
            inspectorDialogueRunner.RunDialogue("Intro").Forget();
        }

        private void StartInspectorQuestion(InspectorQuestionAsked evt)
        {
            if (inspectorYarnPresenter != null)
            {
                inspectorYarnPresenter.SetPhase(null);
                inspectorYarnPresenter.SetQuestion(evt.Index, evt.Total);
            }

            inspectorDialogueRunner.RunDialogue(InspectorNodeName(evt.QuestionId)).Forget();
        }

        private void OnInvestigationFinished(InvestigationFinished evt)
        {
            investigationView?.Hide();
            var definition = session != null ? session.Investigation.Definition : null;
            inspectorResultArrested = false;
            inspectorResultReason = null;
            inspectorResultAnswered = evt.QuestionsAnswered;
            inspectorResultTotal = definition != null && definition.Questions != null ? definition.Questions.Length : evt.QuestionsAnswered;
            inspectorClosingPending = true;
            inspectorClosingRunning = false;
        }

        private void OnPlayerArrested(PlayerArrested evt)
        {
            CloseAssistantDialog();
            inspectorArrestReason = evt.Reason;
            inspectorIntroActive = false;
            inspectorClosingPending = false;
            inspectorClosingRunning = false;

            if (inspectorDialogueRunner != null && inspectorDialogueRunner.IsDialogueRunning)
            {
                inspectorDialogueRunner.Stop();
            }

            var definition = session != null ? session.Investigation.Definition : null;
            inspectorResultArrested = true;
            inspectorResultReason = evt.Reason;
            inspectorResultAnswered = session != null ? Mathf.Max(1, session.Investigation.CurrentIndex + 1) : 1;
            inspectorResultTotal = definition != null && definition.Questions != null ? definition.Questions.Length : 0;
            ShowInspectorResult();
        }

        private void ShowInspectorResult()
        {
            inspectorView?.ShowResult(inspectorResultArrested, inspectorResultReason, inspectorResultAnswered, inspectorResultTotal);
        }

        private void OnInspectorClose()
        {
            inspectorView?.Hide();
            inspectorPresenter?.Leave();
            assistantPresenter?.SetNameTagVisible(true);
            investigationView?.Hide();
            pendingInspectorRun = null;
            pendingInspectorAnswerId = null;
            inspectorIntroActive = false;
            inspectorClosingPending = false;
            inspectorClosingRunning = false;
            inspectorResultArrested = false;
            inspectorResultReason = null;
            inspectorResultAnswered = 0;
            inspectorResultTotal = 0;

            if (session != null && session.Investigation.IsArrested)
            {
                meetingSuspendedByInspector = false;
                pendingDayEndedSummary = false;
                ShowArrestOverlay(inspectorArrestReason);
                return;
            }

            player?.RestoreFocus();
            SetDialogueHudVisible(true);

            if (pendingDayEndedSummary)
            {
                int deferredDay = pendingDayEndedDay;
                pendingDayEndedSummary = false;
                meetingSuspendedByInspector = false;
                if (session != null && session.Meetings.Current != null)
                {
                    session.Meetings.Close();
                }

                meetingView?.Hide();
                ShowDaySummaryModal(deferredDay);
                SyncModalOverlay();
                return;
            }

            if (meetingSuspendedByInspector && session != null && session.Meetings.Current != null)
            {
                meetingSuspendedByInspector = false;
                meetingView?.Resume();
                SyncModalOverlay();
                return;
            }

            meetingSuspendedByInspector = false;
            SyncModalOverlay();
        }

        private void OnAssistantTalkRequested()
        {
            OpenAssistantDialog();
        }

        private void OpenAssistantDialog()
        {
            if (session == null || assistantDialogOpen || assistantView == null || assistantPresenter == null)
            {
                return;
            }

            if (player != null && player.IsModalOverlayOpen)
            {
                return;
            }

            CloseOverlay();
            assistantDialogOpen = true;
            SetDialogueHudVisible(false);
            assistantPresenter.BeginTalk();
            player?.FocusOn(assistantPresenter.FocusTarget, 0.35f);
            player?.SetModalOverlay(true);
            ShowAssistantTopics();
        }

        public void CloseAssistantDialog()
        {
            if (!assistantDialogOpen)
            {
                return;
            }

            assistantDialogOpen = false;
            assistantMode = AssistantDialogueMode.None;
            assistantView?.Hide();
            assistantPresenter?.EndTalk();
            SyncModalOverlay();
            player?.RestoreFocus();
            SetDialogueHudVisible(true);
        }

        private void OnAssistantClose()
        {
            CloseAssistantDialog();
        }

        private void OnAssistantContinue()
        {
            if (!assistantDialogOpen)
            {
                return;
            }

            if (assistantMode == AssistantDialogueMode.Morning)
            {
                assistantMorningIndex++;
                if (assistantMorningLines != null && assistantMorningIndex < assistantMorningLines.Count)
                {
                    ShowAssistantLine(assistantMorningLines[assistantMorningIndex]);
                }
                else
                {
                    FinishMorningBriefing();
                }

                return;
            }

            if (assistantMode == AssistantDialogueMode.Response)
            {
                ShowAssistantTopics();
            }
        }

        private void OnAssistantTopicSelected(int index)
        {
            if (!assistantDialogOpen || assistantMode != AssistantDialogueMode.Topics)
            {
                return;
            }

            var topics = GetAssistantTopics();
            if (index < 0 || index >= topics.Count)
            {
                return;
            }

            var topic = topics[index];
            if (string.Equals(topic.Id, "exit", StringComparison.OrdinalIgnoreCase))
            {
                CloseAssistantDialog();
                return;
            }

            assistantMode = AssistantDialogueMode.Response;
            ShowAssistantResponse(BuildAssistantTopicResponse(topic.Id));
        }

        private void TryStartMorningBriefing()
        {
            if (session == null || assistantView == null || assistantPresenter == null || assistantDialogOpen || ottShown
                || session.CurrentEnding.HasValue || session.Clock.Day <= 0 || session.Investigation.IsActive
                || (inspectorView != null && inspectorView.IsVisible))
            {
                return;
            }

            var day = session.Clock.Day;
            if (assistantMorningShownDay == day)
            {
                return;
            }

            if (session.Clock.MinuteOfDay > session.Clock.Config.DayStartMinutes + 5f)
            {
                return;
            }

            CloseOverlay();
            assistantMorningShownDay = day;
            assistantDialogOpen = true;
            assistantMode = AssistantDialogueMode.Morning;
            SetDialogueHudVisible(false);
            assistantMorningLines = BuildMorningBriefingLines();
            assistantMorningIndex = 0;
            assistantPresenter.PrepareMorningBriefing();
            assistantPresenter.BeginTalk();
            player?.FocusOn(assistantPresenter.FocusTarget, 0.25f);
            player?.SetModalOverlay(true);
            ShowAssistantLine(assistantMorningLines[0]);
        }

        private void FinishMorningBriefing()
        {
            assistantMode = AssistantDialogueMode.None;
            assistantDialogOpen = false;
            assistantView?.Hide();
            assistantPresenter?.EndTalk();
            SyncModalOverlay();
            player?.RestoreFocus();
            SetDialogueHudVisible(true);
        }

        private void SetDialogueHudVisible(bool visible)
        {
            if (hud == null)
            {
                return;
            }

            if (!visible)
            {
                if (!hudHiddenForDialogue)
                {
                    hudWasActive = hud.gameObject.activeSelf;
                    hud.gameObject.SetActive(false);
                    hudHiddenForDialogue = true;
                }

                return;
            }

            if (hudHiddenForDialogue)
            {
                hud.gameObject.SetActive(hudWasActive);
                hudHiddenForDialogue = false;
            }
        }

        private void ShowAssistantLine(string line)
        {
            var assistantName = assistantDefinition != null ? assistantDefinition.AssistantName : "Bu Ratna";
            var assistantRole = assistantDefinition != null ? assistantDefinition.Role : "Asisten Pimpinan";
            assistantView.ShowLine(assistantName, assistantRole, line, assistantPresenter.PortraitTexture, "BR");
        }

        private void ShowAssistantResponse(string line)
        {
            var assistantName = assistantDefinition != null ? assistantDefinition.AssistantName : "Bu Ratna";
            var assistantRole = assistantDefinition != null ? assistantDefinition.Role : "Asisten Pimpinan";
            assistantView.ShowResponse(
                assistantName,
                assistantRole,
                line,
                assistantPresenter.PortraitTexture,
                "BR");
        }

        private void ShowAssistantTopics()
        {
            assistantMode = AssistantDialogueMode.Topics;
            var assistantName = assistantDefinition != null ? assistantDefinition.AssistantName : "Bu Ratna";
            var assistantRole = assistantDefinition != null ? assistantDefinition.Role : "Asisten Pimpinan";
            assistantView.ShowTopics(
                assistantName,
                assistantRole,
                "Silakan, Pak. Mau tanya apa?",
                GetAssistantTopicLabels(),
                assistantPresenter.PortraitTexture,
                "BR");
        }

        private List<string> GetAssistantTopicLabels()
        {
            var topics = GetAssistantTopics();
            var labels = new List<string>();
            for (var i = 0; i < topics.Count; i++)
            {
                labels.Add(topics[i].Label);
            }

            return labels;
        }

        private List<AssistantTopic> GetAssistantTopics()
        {
            if (assistantDefinition != null && assistantDefinition.Topics.Count > 0)
            {
                var configured = new List<AssistantTopic>();
                for (var i = 0; i < assistantDefinition.Topics.Count; i++)
                {
                    if (assistantDefinition.Topics[i] != null)
                    {
                        configured.Add(assistantDefinition.Topics[i]);
                    }
                }

                if (configured.Count > 0)
                {
                    return configured;
                }
            }

            return BuildDefaultAssistantTopics();
        }

        private static List<AssistantTopic> BuildDefaultAssistantTopics()
        {
            var topics = new List<AssistantTopic>();
            AddTopic(topics, "agenda", "Apa yang harus saya kerjakan sekarang?");
            AddTopic(topics, "document", "Berkas apa yang berikutnya?");
            AddTopic(topics, "time", "Jam berapa sekarang?");
            AddTopic(topics, "exit", "Tidak ada. Saya kembali bekerja.");
            return topics;
        }

        private static void AddTopic(List<AssistantTopic> topics, string id, string label)
        {
            var topic = new AssistantTopic();
            topic.Configure(id, label);
            topics.Add(topic);
        }

        private List<string> BuildMorningBriefingLines()
        {
            var lines = new List<string>();
            lines.Add(assistantDefinition != null
                ? assistantDefinition.Greeting(session.Clock.Day)
                : "Selamat pagi, Pak Arya.");

            var scheduled = new List<ObjectiveStatus>();
            var all = session.Objectives.All;
            for (var i = 0; i < all.Count; i++)
            {
                var status = all[i];
                if (status.IsHidden || status.State != ObjectiveState.Active)
                {
                    continue;
                }

                if (status.Definition.ScheduledMinute > 0)
                {
                    scheduled.Add(status);
                }
            }

            scheduled.Sort((left, right) =>
                left.Definition.ScheduledMinute.CompareTo(right.Definition.ScheduledMinute));

            if (scheduled.Count == 0)
            {
                lines.Add("Hari ini belum ada agenda yang tercatat, Pak.");
            }
            else
            {
                lines.Add("Agenda Bapak hari ini ada " + NumberWord(scheduled.Count) + ". Saya bacakan ringkasnya.");

                var morning = new List<ObjectiveStatus>();
                var afternoon = new List<ObjectiveStatus>();
                for (var i = 0; i < scheduled.Count; i++)
                {
                    if (scheduled[i].Definition.ScheduledMinute < 720)
                    {
                        morning.Add(scheduled[i]);
                    }
                    else
                    {
                        afternoon.Add(scheduled[i]);
                    }
                }

                if (morning.Count > 0)
                {
                    lines.Add("Pagi ini: " + FormatSchedule(morning) + ".");
                }

                if (afternoon.Count > 0)
                {
                    lines.Add("Siang ini: " + FormatSchedule(afternoon) + ".");
                }
            }

            lines.Add(assistantDefinition != null
                ? assistantDefinition.MorningClosing
                : "Kalau Bapak perlu sesuatu, tanya saja. Saya ke meja saya dulu.");
            return lines;
        }

        private static string FormatSchedule(List<ObjectiveStatus> objectives)
        {
            var parts = new List<string>();
            for (var i = 0; i < objectives.Count; i++)
            {
                var definition = objectives[i].Definition;
                parts.Add("pukul " + FormatDialogTime(definition.ScheduledMinute) + " Bapak " + LowerFirst(definition.Title));
            }

            return string.Join("; ", parts);
        }

        private string BuildAssistantTopicResponse(string topicId)
        {
            if (string.Equals(topicId, "agenda", StringComparison.OrdinalIgnoreCase))
            {
                ObjectiveStatus current = null;
                var currentOrder = int.MaxValue;
                var all = session.Objectives.All;
                for (var i = 0; i < all.Count; i++)
                {
                    var status = all[i];
                    if (status.IsHidden || status.State != ObjectiveState.Active || status.Definition.Order <= 0)
                    {
                        continue;
                    }

                    if (status.Definition.Order < currentOrder)
                    {
                        currentOrder = status.Definition.Order;
                        current = status;
                    }
                }

                if (current == null)
                {
                    return "Agenda Bapak hari ini sudah selesai. Tidak ada yang perlu dikejar lagi.";
                }

                var response = "Sekarang Bapak sebaiknya " + LowerFirst(current.Definition.Title) + ".";
                if (current.Definition.ScheduledMinute > 0)
                {
                    response += " Jadwalnya pukul " + FormatDialogTime(current.Definition.ScheduledMinute) + ".";
                }

                for (var i = 0; i < all.Count; i++)
                {
                    var next = all[i];
                    if (next.IsHidden || next.State != ObjectiveState.Active || next.Definition.Order <= currentOrder)
                    {
                        continue;
                    }

                    response += " Setelah itu, " + LowerFirst(next.Definition.Title);
                    if (next.Definition.ScheduledMinute > 0)
                    {
                        response += " pukul " + FormatDialogTime(next.Definition.ScheduledMinute);
                    }

                    response += ".";
                    break;
                }

                return response;
            }

            if (string.Equals(topicId, "document", StringComparison.OrdinalIgnoreCase))
            {
                var next = assistantSystem != null ? assistantSystem.NextDocument : null;
                if (next == null)
                {
                    return "Semua berkas hari ini sudah saya antar, Pak.";
                }

                return "Berkas berikutnya tiba pukul " + FormatDialogTime(next.AvailableMinute) + ": " + next.Title + ".";
            }

            if (string.Equals(topicId, "time", StringComparison.OrdinalIgnoreCase))
            {
                return "Sekarang pukul " + FormatDialogTime(session.Clock.Hour * 60 + session.Clock.Minute) + " WIB. Jam kantor tetap berjalan.";
            }

            return "Saya belum punya catatan untuk itu, Pak.";
        }

        private static string LowerFirst(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            return char.ToLowerInvariant(text[0]) + text.Substring(1);
        }

        private static string FormatDialogTime(int minuteOfDay)
        {
            return FormatTime(minuteOfDay).Replace(':', '.');
        }

        private static string NumberWord(int value)
        {
            switch (value)
            {
                case 1: return "satu";
                case 2: return "dua";
                case 3: return "tiga";
                case 4: return "empat";
                case 5: return "lima";
                case 6: return "enam";
                case 7: return "tujuh";
                case 8: return "delapan";
                case 9: return "sembilan";
                case 10: return "sepuluh";
                default: return value.ToString();
            }
        }

        private void ShowArrestOverlay(string reason)
        {
            BeginOtt(reason);
        }

        private void BeginOtt(string reason)
        {
            if (ottShown)
            {
                return;
            }

            ottShown = true;
            session?.Clock.Stop();
            investigationView?.Hide();
            CloseOverlay();
            ottView?.Show(reason, audioManager);
        }

        private void AdvanceAfterStamp()
        {
            Refresh();
            if (!ShowNextDocument() && documentSystem.NextAvailableMinute <= 0)
            {
                CloseOverlay();
            }
        }

        private void RenderDocument()
        {
            var document = documentSystem.Current;
            if (document == null)
            {
                documentView?.ShowEmpty();
                return;
            }

            var index = Mathf.Max(1, documentTotal - documentSystem.Queue.Count + 1);
            documentView?.Show(
                document,
                index,
                documentTotal,
                Preview(document.ApproveRuleId),
                Preview(document.RejectRuleId),
                session != null ? SipdDemoData.FormatCampaignDate(session.Clock.Day) : null);
        }

        private string Preview(string ruleId)
        {
            var rules = gameRoot != null ? gameRoot.MeterRules : null;
            if (rules == null || string.IsNullOrEmpty(ruleId) || !rules.TryGet(ruleId, out var rule))
            {
                return "Tanpa efek meter";
            }

            var parts = new List<string>();
            if (rule.corruptionDelta != 0f)
            {
                parts.Add("Korupsi " + Signed(rule.corruptionDelta));
            }

            if (rule.suspicionDelta != 0f)
            {
                parts.Add("Kecurigaan " + Signed(rule.suspicionDelta));
            }

            return parts.Count == 0 ? "Tanpa efek meter" : string.Join("  /  ", parts);
        }

        private static string Signed(float value)
        {
            return (value > 0f ? "+" : string.Empty) + Mathf.RoundToInt(value);
        }

        private void UpdateOverlays()
        {
            var documentVisible = documentCanvas != null && documentCanvas.activeSelf;
            if (documentVisible && !documentOpen)
            {
                documentOpen = true;
                ShowNextDocument();
            }
            else if (!documentVisible && documentOpen)
            {
                documentOpen = false;
            }

            var phoneVisible = phoneCanvas != null && phoneCanvas.activeSelf;
            if (phoneVisible && !phoneOpen)
            {
                phoneOpen = true;
                OpenPhone();
            }
            else if (!phoneVisible && phoneOpen)
            {
                phoneOpen = false;
            }
        }

        private void OpenPhone()
        {
            if (phone != null && phone.State == PhoneState.Ringing)
            {
                phone.Answer();
            }

            RenderPhone();
        }

        private void RenderPhone()
        {
            if (phoneView == null)
            {
                return;
            }

            var active = phone != null ? phone.Active : null;
            if (active != null)
            {
                phoneView.ShowCall(active);
            }
            else
            {
                phoneView.ShowIdle();
            }
        }

        private void Refresh()
        {
            if (session == null)
            {
                return;
            }

            hud?.Refresh(session.Clock, session.Meters, session.Fire);
            RefreshAgenda();
            var config = session.Objectives != null ? session.Objectives.Config : null;
            var hotspotCount = config != null ? config.HotspotCount : 12;
            audioManager?.SetFireSeverity(WindowAtmosphere.CalculateSeverity(
                hotspotCount,
                session.Fire.Containment,
                session.Fire.ApiTertangani));
            var investigation = session.Investigation;
            var threshold = investigation.Definition != null ? investigation.Definition.SuspicionThreshold : 70f;
            hud?.SetInvestigationWarning(
                session.Meters.Suspicion,
                threshold,
                investigation.IsActive || investigation.ScheduledDay > 0);

            if (monitorShell != null)
            {
                var clock = session.Clock;
                var dateLabel = SipdDemoData.FormatCampaignDate(clock.Day);
                monitorShell.SetStatus("Hari " + clock.Day + " (" + dateLabel + ")  \u2022  " + clock.Hour.ToString("00") + ":" + clock.Minute.ToString("00") + " WIB  \u2022  Anggaran Tahap 1: Rp " + session.Budget.TotalBudget.ToString("N0").Replace(',', '.'));
                monitorShell.SetClock(clock.Hour, clock.Minute);
            }
        }

        private void RefreshAgenda()
        {
            var objectives = session.Objectives;
            if (objectives == null || objectives.Version == lastObjectiveVersion)
            {
                return;
            }

            lastObjectiveVersion = objectives.Version;
            var lines = BuildAgenda(objectives);
            hud?.SetAgenda(string.Join("\n", lines), lines.Count);
        }

        private List<string> BuildAgenda(ObjectiveSystem objectives)
        {
            var lines = new List<string>();
            var all = objectives.All;
            var total = 0;
            var completed = 0;

            for (var i = 0; i < all.Count; i++)
            {
                if (!all[i].IsHidden)
                {
                    total++;
                    if (all[i].State == ObjectiveState.Completed)
                    {
                        completed++;
                    }
                }
            }

            lines.Add("Kegiatan selesai: " + completed + "/" + total);

            var currentOrder = int.MaxValue;
            for (var i = 0; i < all.Count; i++)
            {
                var status = all[i];
                if (!status.IsHidden &&
                    status.State == ObjectiveState.Active &&
                    status.Definition.Order > 0)
                {
                    currentOrder = Mathf.Min(currentOrder, status.Definition.Order);
                }
            }

            for (var i = 0; i < all.Count; i++)
            {
                var status = all[i];
                if (status.IsHidden)
                {
                    if (status.State == ObjectiveState.Active)
                    {
                        continue;
                    }
                }
                else if (status.State == ObjectiveState.Active)
                {
                    if (status.Definition.Order > 0)
                    {
                        if (status.Definition.Order != currentOrder)
                        {
                            continue;
                        }
                    }
                    else if (!IsUnlocked(all, status))
                    {
                        continue;
                    }
                }

                var marker = status.State == ObjectiveState.Completed
                    ? "[x]"
                    : status.State == ObjectiveState.Failed ? "[!]" : "[ ]";
                var line = status.Definition.ScheduledMinute > 0
                    ? marker + " " + FormatTime(status.Definition.ScheduledMinute) + "  " + status.Title
                    : marker + " " + status.Title;

                if (status.Definition.Kind == ObjectiveKind.DocumentCount)
                {
                    line += " (" + Mathf.Min(status.Progress, status.Target) + "/" + status.Target + ")";
                }
                else if (status.Definition.Kind == ObjectiveKind.BudgetMin)
                {
                    var allocated = status.State == ObjectiveState.Completed
                        ? status.Definition.TargetAmount
                        : session.Budget.Allocated(BudgetCategory.Damkar);
                    line += " (Rp " + FormatMillions(allocated) + " / " + FormatMillions(status.Definition.TargetAmount) + ")";
                }

                if (status.IsOptional)
                {
                    line += " \u2022 sekunder";
                }

                lines.Add(line);
            }

            if (objectives.HotspotCount > 0)
            {
                lines.Add("[i] " + objectives.HotspotCount + " titik panas \u2022 PM2.5 " + objectives.AirQuality);
            }

            return lines;
        }

        private static bool IsUnlocked(IReadOnlyList<ObjectiveStatus> all, ObjectiveStatus status)
        {
            switch (status.Definition.Kind)
            {
                case ObjectiveKind.TabOpened:
                    return true;
                case ObjectiveKind.BudgetMin:
                    return IsResolved(all, ObjectiveKind.TabOpened);
                case ObjectiveKind.DocumentCount:
                    return IsResolved(all, ObjectiveKind.BudgetMin);
                case ObjectiveKind.CallResolved:
                    return true;
                case ObjectiveKind.DocumentStamped:
                    return true;
                case ObjectiveKind.DocumentApproved:
                    return IsResolved(all, ObjectiveKind.DocumentCount);
                default:
                    return false;
            }
        }

        private static bool IsResolved(IReadOnlyList<ObjectiveStatus> all, ObjectiveKind kind)
        {
            for (var i = 0; i < all.Count; i++)
            {
                if (all[i].Definition.Kind == kind && all[i].State != ObjectiveState.Active)
                {
                    return true;
                }
            }

            return false;
        }

        private static string FormatMillions(long amount)
        {
            return (amount / 1_000_000L) + "jt";
        }

        private static string FormatTime(int minuteOfDay)
        {
            var hour = Mathf.Clamp(minuteOfDay / 60, 0, 23);
            var minute = Mathf.Clamp(minuteOfDay % 60, 0, 59);
            return hour.ToString("00") + ":" + minute.ToString("00");
        }

        private void CloseOverlay()
        {
            if (player != null)
            {
                player.CloseOverlay();
                return;
            }

            if (documentCanvas != null)
            {
                documentCanvas.SetActive(false);
            }

            if (phoneCanvas != null)
            {
                phoneCanvas.SetActive(false);
            }
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            InputSystemUIInputModule module = go.GetComponent<InputSystemUIInputModule>();
            module?.AssignDefaultActions();
        }

        private void OnDayStarted(DayStarted evt)
        {
            LoadCurrentDayContent();
        }

        private void LoadCurrentDayContent()
        {
            if (session == null)
            {
                return;
            }

            loadedDay = session.Clock.Day;
            var config = session.Objectives.Config;

            // Keep scene-wired Day 1 call order ([Budi, Dedi, Atasan]) when present so jumping straight to 15:13 rings Budi first.
            var preferSceneDay1Content = loadedDay <= 1;

            if ((!preferSceneDay1Content || documents == null || documents.Length == 0)
                && config != null && config.Documents != null && config.Documents.Count > 0)
            {
                documentSystem.LoadDay(config.Documents);
                documentTotal = config.Documents.Count;
            }
            else
            {
                documentSystem.LoadDay(documents);
                documentTotal = documents != null ? documents.Length : 0;
            }

            if ((!preferSceneDay1Content || calls == null || calls.Length == 0)
                && config != null && config.Calls != null && config.Calls.Count > 0)
            {
                phone.LoadDay(config.Calls);
            }
            else
            {
                phone.LoadDay(calls);
            }

            if (config != null)
            {
                session.Meetings.LoadDay(config.Meeting);
            }

            documentOpen = false;
            phoneOpen = false;
            lastObjectiveVersion = int.MinValue;
            CloseOverlay();
            assistantPresenter?.ResetForDay();
            assistantSystem?.DeliverDueNow();
            Refresh();
            sipdRevamp?.RefreshAll();
            if (session.Investigation.IsActive || (inspectorView != null && inspectorView.IsVisible))
            {
                player?.SetModalOverlay(true);
            }
            else
            {
                TryStartMorningBriefing();
            }
        }

        private void OnSummaryClosed()
        {
            SyncModalOverlay();
            if (session != null && !session.CurrentEnding.HasValue && session.Clock.IsShiftEnded && session.Clock.Day < 5 && !ottShown)
            {
                int nextDay = session.Clock.Day + 1;
                if (dayTransitionFade != null && isActiveAndEnabled)
                {
                    dayTransitionFade.Play(nextDay, () => gameRoot?.ContinueToNextDay());
                }
                else
                {
                    gameRoot?.ContinueToNextDay();
                }
            }
        }

        private void OnDayEnded(DayEnded evt)
        {
            CloseAssistantDialog();
            CloseOverlay();
            phone?.DismissAllPending();

            if (evt.Day >= 5 && session != null && session.CurrentEnding.HasValue)
            {
                return;
            }

            if (session != null &&
                (session.Investigation.IsActive || (inspectorView != null && inspectorView.IsVisible)))
            {
                pendingDayEndedSummary = true;
                pendingDayEndedDay = evt.Day;
                return;
            }

            meetingSuspendedByInspector = false;
            if (session != null && session.Meetings.IsActive)
            {
                session.Meetings.Close();
            }

            if (meetingView != null && meetingView.IsVisible)
            {
                meetingView.Hide();
            }

            ShowDaySummaryModal(evt.Day);
        }

        private void ShowDaySummaryModal(int day)
        {
            var buttonLabel = day < 5 ? "Lanjut ke Hari Berikutnya" : "Tutup Ringkasan";
            summaryView?.Show("RINGKASAN HARI " + day, BuildSummary(day), buttonLabel);
        }

        private void OnEndingResolved(EndingResolved evt)
        {
            CloseAssistantDialog();
            CloseOverlay();
            meetingSuspendedByInspector = false;
            pendingDayEndedSummary = false;
            if (meetingView != null && meetingView.IsVisible)
            {
                session?.Meetings.Close();
                meetingView.Hide();
            }

            if (summaryView != null && summaryView.IsVisible)
            {
                summaryView.Hide();
            }

            if (ottShown)
            {
                return;
            }

            var builder = new StringBuilder();
            AppendEpilogueVariants(builder);
            if (session != null)
            {
                if (builder.Length > 0)
                {
                    builder.AppendLine();
                }

                builder.AppendLine("Kecurigaan Akhir: " + Mathf.RoundToInt(session.Meters.Suspicion) + "%");
            }

            endingView?.Show(evt, builder.ToString());
        }

        private void AppendEpilogueVariants(StringBuilder builder)
        {
            if (session?.State == null)
            {
                return;
            }

            var state = session.State;
            var addedHeader = false;

            void AddNote(string flagId, string note)
            {
                if (!state.HasFlag(flagId))
                {
                    return;
                }

                if (!addedHeader)
                {
                    builder.AppendLine();
                    builder.AppendLine("Catatan Epilog:");
                    addedHeader = true;
                }

                builder.AppendLine("- " + note);
            }

            AddNote("MayaSekutu", "Maya Putri menerbitkan laporan khusus yang memposisikan Arya sebagai pelapor.");
            AddNote("RatnaSekutu", "Bu Ratna hadir sebagai saksi yang membela integritas administrasi Anda.");
            AddNote("KambingHitam", "CV Cahaya Logistik dijadikan terdakwa utama meski jejak lama mulai terendus.");
            AddNote("RSDiabaikan", "Daftar korban ISPA yang kekurangan oksigen dicatat dalam laporan kemanusiaan.");
            AddNote("PelarianDisiapkan", "Tiket sekali jalan di bandara menanti untuk pelarian malam ini.");
        }

        private static string DefaultEndingTitle(EndingKind kind)
        {
            switch (kind)
            {
                case EndingKind.Happy:
                    return "Sang Penjaga Rimba";
                case EndingKind.NegeriDalamKabut:
                    return "Negeri dalam Kabut";
                case EndingKind.Bad:
                    return "Tanggung & Rugi";
                default:
                    return "Wealthy but Paranoid";
            }
        }

        private void OnMeterMaxed(MeterMaxed evt)
        {
            if (evt.Type != MeterType.Suspicion)
            {
                return;
            }

            if (session != null && (session.Investigation.IsActive || session.Investigation.IsArrested))
            {
                return;
            }

            BeginOtt("Kecurigaan publik mencapai 100%. Inspektorat menemukan aliran dana yang tidak wajar di meja Anda. Operasi Tangkap Tangan dilakukan sore ini.");
        }

        private void OnInstantBusted(InstantBusted evt)
        {
            if (session == null || ottShown || session.CurrentEnding.HasValue)
            {
                return;
            }

            if (session.Investigation.IsActive || session.Investigation.IsArrested)
            {
                return;
            }

            BeginOtt("Kecurigaan publik mencapai 100%. Inspektorat menemukan aliran dana yang tidak wajar di meja Anda. Operasi Tangkap Tangan dilakukan sore ini.");
        }

        private string BuildSummary(int day)
        {
            var builder = new StringBuilder();
            var objectives = session.Objectives;
            var all = objectives.All;
            var completed = 0;
            var failed = 0;

            for (var i = 0; i < all.Count; i++)
            {
                var status = all[i];
                if (status.IsHidden && status.State == ObjectiveState.Active)
                {
                    continue;
                }

                var marker = status.State == ObjectiveState.Completed
                    ? "[x]"
                    : status.State == ObjectiveState.Failed ? "[!]" : "[ ]";
                builder.AppendLine(marker + " " + status.Title + (status.IsOptional ? " (sekunder)" : string.Empty));

                if (status.State == ObjectiveState.Completed)
                {
                    completed++;
                }
                else if (status.State == ObjectiveState.Failed)
                {
                    failed++;
                }
            }

            builder.AppendLine();
            builder.AppendLine("Kegiatan selesai: " + completed + "   Gagal: " + failed);
            builder.AppendLine("Korupsi: " + Mathf.RoundToInt(session.Meters.Corruption) + "%");
            builder.AppendLine("Kecurigaan: " + Mathf.RoundToInt(session.Meters.Suspicion) + "%");
            builder.AppendLine("Alokasi anggaran: " + FormatRupiah(session.Budget.TotalAllocated) + " dari " + FormatRupiah(session.Budget.TotalBudget));
            builder.AppendLine("Total pengajuan disetujui: " + FormatRupiah(documentSystem != null ? documentSystem.ApprovedAmount : 0L));
            builder.AppendLine("Dana efektif: " + FormatRupiah(session.Budget.EffectiveTotal) + " (potongan " + Mathf.RoundToInt(session.Budget.SkimPercent) + "%)");
            builder.AppendLine();
            builder.Append(day < 5
                ? "Hari " + day + " selesai pukul 17:00. Tekan tombol di bawah untuk melanjutkan ke hari berikutnya."
                : "Hari 5 selesai pukul 17:00. Evaluasi akhir masa krisis telah dicatat.");
            return builder.ToString();
        }

        private static string FormatRupiah(long amount)
        {
            return "Rp " + amount.ToString("N0").Replace(',', '.');
        }

        private void OnBudgetChanged(BudgetChanged evt)
        {
            lastObjectiveVersion = int.MinValue;
        }

        private void OnMeterChanged(MeterChanged evt)
        {
            if (evt.Type == MeterType.Suspicion)
            {
                audioManager?.SetSuspicion(evt.After);
            }
        }

        private void OnBudgetCommitted(BudgetCommitted evt)
        {
            if (session == null)
            {
                return;
            }

            var budget = session.Budget;
            if (budget.SkimPercent > 0f)
            {
                session.Meters.Add(MeterType.Corruption, budget.SkimPercent * budget.Settings.corruptionPerSkimPercent, "budget.skim");
            }

            var damkar = budget.Allocated(BudgetCategory.Damkar);
            var warningFloor = budget.TotalBudget * budget.Settings.damkarWarningShare;
            if (damkar < warningFloor && damkar < budget.Settings.damkar)
            {
                session.Meters.Apply("budget.imbalance");
            }
        }
    }
}
