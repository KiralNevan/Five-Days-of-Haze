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
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using FiveDaysOfHaze.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class OfficeSession : MonoBehaviour
    {
        [SerializeField] private GameRoot gameRoot;
        [SerializeField] private DocumentDefinition[] documents = Array.Empty<DocumentDefinition>();
        [SerializeField] private PhoneCallDefinition[] calls = Array.Empty<PhoneCallDefinition>();
        [SerializeField] private OfficeHud hud;
        [SerializeField] private DocumentView documentView;
        [SerializeField] private PhoneView phoneView;
        [SerializeField] private MonitorShell monitorShell;
        [SerializeField] private FirstPersonController player;
        [SerializeField] private GameObject documentCanvas;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private OverlaySkin overlaySkin = new OverlaySkin();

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
        private OttOverlayView ottView;
        private InvestigationOverlayView investigationView;
        private EndingPresentationView endingView;
        private AudioManager audioManager;
        private SipdRevampView sipdRevamp;
        private MeetingView meetingView;
        private bool ottShown;

        public GameSession Session => session;

        public DocumentSystem Documents => documentSystem;

        public PhoneSystem Phone => phone;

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
            audioManager = AudioManager.Attach(transform, Resources.Load<AudioProfile>("OfficeAudioProfile"));
            WindowAtmosphere.Attach(transform, session);
            documentSystem = new DocumentSystem(session.Bus, session.Meters, session.Clock);
            phone = new PhoneSystem(session.Bus, session.Meters, session.Clock, session.State);

            documentController = gameObject.AddComponent<DocumentDeskController>();
            documentController.Initialize(session.Bus, documentSystem);

            phoneController = gameObject.AddComponent<PhoneDeskController>();
            phoneController.Initialize(session.Bus, phone);

            session.Bus.Subscribe<DayEnded>(OnDayEnded);
            session.Bus.Subscribe<DayStarted>(OnDayStarted);
            session.Bus.Subscribe<PlayerArrested>(OnPlayerArrested);
            session.Bus.Subscribe<InspectorArrived>(OnInspectorArrived);
            session.Bus.Subscribe<InspectorQuestionAsked>(OnInspectorQuestionAsked);
            session.Bus.Subscribe<InvestigationFinished>(OnInvestigationFinished);
            session.Bus.Subscribe<EndingResolved>(OnEndingResolved);
            session.Bus.Subscribe<BudgetCommitted>(OnBudgetCommitted);
            session.Bus.Subscribe<BudgetChanged>(OnBudgetChanged);
            session.Bus.Subscribe<MeterMaxed>(OnMeterMaxed);
            session.Bus.Subscribe<MeetingStarted>(OnMeetingStarted);
            monitorShell?.BindBudget(session.Budget);
            monitorShell?.BindBus(session.Bus);
            sipdRevamp = SipdRevampView.Attach(monitorShell, session, overlaySkin, documentSystem, gameRoot);

            summaryView = DaySummaryView.Attach(transform, overlaySkin);
            ottView = OttOverlayView.Attach(transform, overlaySkin);
            investigationView = InvestigationOverlayView.Attach(transform, overlaySkin, AnswerInvestigation);
            endingView = EndingPresentationView.Attach(transform, overlaySkin, gameRoot, player);
            meetingView = MeetingView.Attach(transform, overlaySkin);
            meetingView.ChoiceRequested += OnMeetingChoice;
            meetingView.CloseRequested += OnMeetingClose;

            if (documentView != null)
            {
                documentView.ApproveRequested += ApproveDocument;
                documentView.RejectRequested += RejectDocument;
                documentView.CloseRequested += CloseOverlay;
            }

            if (phoneView != null)
            {
                phoneView.ChoiceRequested += OnChoiceRequested;
            }
        }

        private void Start()
        {
            LoadDayContent(session.Objectives.Config);
            if (session.Objectives.Config != null)
            {
                session.Meetings.LoadDay(session.Objectives.Config.Meeting);
            }

            Refresh();
            sipdRevamp?.RefreshAll();
        }

        private void Update()
        {
            if (session == null)
            {
                return;
            }

            session.Meetings.Tick();
            audioManager?.SetPhoneRinging(phone != null && phone.State == PhoneState.Ringing);
            Refresh();
            UpdateOverlays();
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.Bus.Unsubscribe<DayEnded>(OnDayEnded);
                session.Bus.Unsubscribe<DayStarted>(OnDayStarted);
                session.Bus.Unsubscribe<PlayerArrested>(OnPlayerArrested);
                session.Bus.Unsubscribe<InspectorArrived>(OnInspectorArrived);
                session.Bus.Unsubscribe<InspectorQuestionAsked>(OnInspectorQuestionAsked);
                session.Bus.Unsubscribe<InvestigationFinished>(OnInvestigationFinished);
                session.Bus.Unsubscribe<EndingResolved>(OnEndingResolved);
                session.Bus.Unsubscribe<BudgetCommitted>(OnBudgetCommitted);
                session.Bus.Unsubscribe<BudgetChanged>(OnBudgetChanged);
                session.Bus.Unsubscribe<MeterMaxed>(OnMeterMaxed);
                session.Bus.Unsubscribe<MeetingStarted>(OnMeetingStarted);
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
            audioManager?.PlayStamp();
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
            audioManager?.PlayStamp();
            AdvanceAfterStamp();
            return true;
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

        private void OnMeetingClose()
        {
            session?.Meetings.Close();
            meetingView?.Hide();
            player?.SetModalOverlay(false);
        }

        private void OnInspectorArrived(InspectorArrived evt)
        {
            if (session == null)
            {
                return;
            }

            CloseOverlay();
            investigationView?.Show(session.Investigation);
            player?.SetModalOverlay(true);
        }

        private void OnInspectorQuestionAsked(InspectorQuestionAsked evt)
        {
            investigationView?.Show(session != null ? session.Investigation : null);
            player?.SetModalOverlay(true);
        }

        private void OnInvestigationFinished(InvestigationFinished evt)
        {
            investigationView?.Hide();
            player?.SetModalOverlay(false);
        }

        private void AnswerInvestigation(string answerId)
        {
            if (session == null || !session.Investigation.Answer(answerId))
            {
                Debug.LogWarning("The selected investigation answer could not be applied.", this);
            }
        }

        private void OnPlayerArrested(PlayerArrested evt)
        {
            BeginOtt(evt.Reason);
        }

        private void OnEndingResolved(EndingResolved evt)
        {
            if (ottShown)
            {
                return;
            }

            investigationView?.Hide();
            CloseOverlay();
            endingView?.Show(evt);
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
            documentView?.Show(document, index, documentTotal, Preview(document.ApproveRuleId), Preview(document.RejectRuleId));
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
                monitorShell.SetStatus("Hari " + clock.Day + "  \u2022  " + clock.Hour.ToString("00") + ":" + clock.Minute.ToString("00") + " WIB  \u2022  Anggaran Tahap 1: Rp " + session.Budget.TotalBudget.ToString("N0").Replace(',', '.'));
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

        private void OnDayEnded(DayEnded evt)
        {
            if (phone != null && phone.State == PhoneState.Ringing)
            {
                phone.DismissMissed();
            }

            summaryView?.Show("RINGKASAN HARI " + evt.Day, BuildSummary(evt.Day));
        }

        private void OnDayStarted(DayStarted evt)
        {
            if (session == null)
            {
                return;
            }

            var config = session.Objectives.Config;
            LoadDayContent(config);
            CloseOverlay();
            documentOpen = false;
            phoneOpen = false;
            if (session.Investigation.IsActive)
            {
                investigationView?.Show(session.Investigation);
                player?.SetModalOverlay(true);
            }

            sipdRevamp?.RefreshAll();
            Refresh();
        }

        private void LoadDayContent(DayConfig config)
        {
            var dayDocuments = config != null ? ToArray(config.Documents) : documents;
            var dayCalls = config != null ? ToArray(config.Calls) : calls;

            if (config != null && config.Day == 1 && dayDocuments.Length == 0)
            {
                dayDocuments = documents;
            }

            if (config != null && config.Day == 1 && dayCalls.Length == 0)
            {
                dayCalls = calls;
            }

            documentSystem.LoadDay(dayDocuments ?? Array.Empty<DocumentDefinition>());
            phone.LoadDay(dayCalls ?? Array.Empty<PhoneCallDefinition>());
            documentTotal = dayDocuments != null ? dayDocuments.Length : 0;
        }

        private static T[] ToArray<T>(IReadOnlyList<T> items)
        {
            if (items == null || items.Count == 0)
            {
                return Array.Empty<T>();
            }

            var result = new T[items.Count];
            for (var i = 0; i < items.Count; i++)
            {
                result[i] = items[i];
            }

            return result;
        }

        private void OnMeterMaxed(MeterMaxed evt)
        {
            if (evt.Type != MeterType.Suspicion)
            {
                return;
            }

            BeginOtt("Kecurigaan publik mencapai 100%. Inspektorat menemukan aliran dana yang tidak wajar dan memulai Operasi Tangkap Tangan.");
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
            builder.AppendLine("Anggaran tersalur: " + FormatRupiah(session.Budget.TotalAllocated) + " dari " + FormatRupiah(session.Budget.TotalBudget));
            builder.AppendLine("Dana efektif: " + FormatRupiah(session.Budget.EffectiveTotal) + " (potongan " + Mathf.RoundToInt(session.Budget.SkimPercent) + "%)");
            builder.AppendLine();
            builder.Append("Hari " + day + " selesai pukul 17:00. Demo Day 1 berakhir di sini.");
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
