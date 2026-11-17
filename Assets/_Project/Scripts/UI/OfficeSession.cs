using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Gameplay;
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

        private GameSession session;
        private DocumentSystem documentSystem;
        private PhoneSystem phone;
        private DocumentDeskController documentController;
        private PhoneDeskController phoneController;
        private bool documentOpen;
        private bool phoneOpen;
        private int documentTotal;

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
            documentSystem = new DocumentSystem(session.Bus, session.Meters);
            phone = new PhoneSystem(session.Bus, session.Meters, session.Clock);

            documentController = gameObject.AddComponent<DocumentDeskController>();
            documentController.Initialize(session.Bus, documentSystem);

            phoneController = gameObject.AddComponent<PhoneDeskController>();
            phoneController.Initialize(session.Bus, phone);

            session.Bus.Subscribe<DayEnded>(OnDayEnded);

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
            documentSystem.LoadDay(documents);
            phone.LoadDay(calls);
            documentTotal = documents != null ? documents.Length : 0;
            Refresh();
        }

        private void Update()
        {
            if (session == null)
            {
                return;
            }

            Refresh();
            UpdateOverlays();
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.Bus.Unsubscribe<DayEnded>(OnDayEnded);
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
                documentView?.ShowEmpty();
                return false;
            }

            RenderDocument();
            return true;
        }

        public bool ApproveCurrentDocument()
        {
            if (documentSystem == null || documentSystem.Current == null)
            {
                return false;
            }

            documentController.StampApprove();
            AdvanceAfterStamp();
            return true;
        }

        public bool RejectCurrentDocument()
        {
            if (documentSystem == null || documentSystem.Current == null)
            {
                return false;
            }

            documentController.StampReject();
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

        private void AdvanceAfterStamp()
        {
            Refresh();
            if (!ShowNextDocument())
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

            hud?.Refresh(session.Clock, session.Meters);

            if (monitorShell != null)
            {
                var clock = session.Clock;
                monitorShell.SetStatus("Hari " + clock.Day + "  \u2022  " + clock.Hour.ToString("00") + ":" + clock.Minute.ToString("00") + " WIB  \u2022  Pagu Tahap 1: Rp 310.000.000");
                monitorShell.SetClock(clock.Hour, clock.Minute);
            }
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

            hud?.SetObjective("Shift selesai. Tekan TAB untuk melihat terminal.");
        }
    }
}
