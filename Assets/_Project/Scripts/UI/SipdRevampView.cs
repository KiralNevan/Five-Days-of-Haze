using System;
using System.Collections.Generic;
using System.Text;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class SipdRevampView : MonoBehaviour
    {
        private static readonly Color Paper = new Color(0.957f, 0.973f, 0.992f, 1f);
        private static readonly Color Card = Color.white;
        private static readonly Color Ink = new Color(0.055f, 0.095f, 0.175f, 1f);
        private static readonly Color InkSoft = new Color(0.180f, 0.230f, 0.310f, 1f);
        private static readonly Color Muted = new Color(0.380f, 0.440f, 0.530f, 1f);
        private static readonly Color Navy = new Color(0.043f, 0.169f, 0.392f, 1f);
        private static readonly Color NavyButton = new Color(0.118f, 0.510f, 0.910f, 1f);
        private static readonly Color SubHeaderBg = new Color(0.812f, 0.886f, 0.973f, 1f);
        private static readonly Color Gold = new Color(0.961f, 0.651f, 0.137f, 1f);
        private static readonly Color Line = new Color(0.804f, 0.847f, 0.910f, 1f);
        private static readonly Color Good = new Color(0.120f, 0.500f, 0.300f, 1f);
        private static readonly Color Warning = new Color(0.760f, 0.440f, 0.080f, 1f);
        private static readonly Color Danger = new Color(0.760f, 0.200f, 0.160f, 1f);
        private static readonly Color FieldColor = new Color(0.965f, 0.980f, 0.998f, 1f);
        private static readonly Color ErrorFieldColor = new Color(1f, 0.910f, 0.895f, 1f);
        private static readonly Color PlaceholderColor = new Color(0.480f, 0.540f, 0.620f, 1f);

        private static readonly Color[] HeatColors =
        {
            new Color(0.980f, 0.925f, 0.560f, 1f),
            new Color(0.980f, 0.830f, 0.260f, 1f),
            new Color(0.945f, 0.650f, 0.180f, 1f),
            new Color(0.890f, 0.430f, 0.130f, 1f),
            new Color(0.790f, 0.220f, 0.140f, 1f)
        };

        private static readonly Color[] AllocationColors =
        {
            new Color(0.850f, 0.330f, 0.200f, 1f),
            new Color(0.100f, 0.450f, 0.750f, 1f),
            new Color(0.200f, 0.620f, 0.380f, 1f),
            new Color(0.450f, 0.500f, 0.580f, 1f)
        };

        private static readonly Color[] AllocationPieColors =
        {
            new Color(0.850f, 0.330f, 0.200f, 1f),
            new Color(0.100f, 0.450f, 0.750f, 1f),
            new Color(0.200f, 0.620f, 0.380f, 1f),
            new Color(0.450f, 0.500f, 0.580f, 1f),
            new Color(0.760f, 0.630f, 0.380f, 1f)
        };

        private static readonly string[] AllocationNames =
        {
            "Damkar Lapangan",
            "Water Bombing",
            "Logistik & Masker",
            "Lain-lain"
        };

        private static readonly string[] AllocationDescriptions =
        {
            "Posko, peralatan, dan personel darat",
            "Armada udara dan bahan bakar",
            "Bantuan warga dan APD",
            "Operasional sekretariat"
        };

        private readonly Slider[] _allocationSliders = new Slider[4];
        private readonly Text[] _allocationValues = new Text[4];
        private readonly Text[] _allocationShares = new Text[4];
        private readonly Text[] _allocationStatuses = new Text[4];
        private Slider _allocationSkimSlider;
        private Text _allocationTotalValue;
        private Text _allocationAllocatedValue;
        private Text _allocationSkimValue;
        private Text _allocationEffectiveValue;
        private Text _allocationRemaining;
        private Text _allocationWarning;
        private Text _allocationStatus;
        private Button _allocationCommit;
        private Text _allocationCommitLabel;
        private PieChartGraphic _allocationPie;
        private bool _allocationUpdating;
        private bool _allocationHooked;

        private MonitorShell _shell;
        private GameSession _session;
        private GameRoot _gameRoot;
        private OverlaySkin _skin;
        private DocumentSystem _documents;
        private RectTransform _hotspotPanel;
        private RectTransform _archivePanel;
        private RectTransform _reportPanel;
        private Texture2D _mapTexture;
        private Sprite _mapSprite;
        private Font _body;
        private Font _bold;
        private Sprite _circle;
        private Sprite _panelSprite;
        private Sprite _buttonSprite;
        private bool _built;
        private int _presentationDay = int.MinValue;

        private readonly List<HotspotRegionState> _regions = new List<HotspotRegionState>();
        private readonly List<ArchiveDayData> _archiveDays = new List<ArchiveDayData>();
        private readonly List<DailyClaimData> _claims = new List<DailyClaimData>();
        private readonly List<string> _priorities = new List<string>();
        private readonly List<MarkerRef> _markers = new List<MarkerRef>();
        private readonly List<ReportButtonRef> _reportButtons = new List<ReportButtonRef>();
        private readonly List<SectionTabRef> _sectionTabs = new List<SectionTabRef>();
        private readonly List<ClaimInputRef> _claimInputs = new List<ClaimInputRef>();
        private readonly List<DayButtonRef> _dayButtons = new List<DayButtonRef>();

        private HotspotRegionState _selectedRegion;
        private Text _hotspotName;
        private Text _hotspotStatus;
        private Text _hotspotDetail;
        private Text _hotspotNotice;
        private Text _priorityText;
        private Text _priorityLabel;
        private Text _predictionText;
        private Text _predictionLabel;
        private Button _priorityButton;
        private Button _predictionButton;
        private bool _predictionLocked;

        private int _archiveDay;
        private int _archiveReport;
        private int _archiveSection;
        private RectTransform _reportListRoot;
        private Text _archiveTitle;
        private Text _archiveSubtitle;
        private Text _archiveBody;
        private Text _archiveSummary;

        private bool _reportSubmitted;
        private Text _reportStatus;
        private Text _reportSummary;
        private Button _reportSubmit;
        private Text _reportSubmitLabel;

        private sealed class MarkerRef
        {
            public HotspotRegionState Region;
            public Image Image;
            public Outline Outline;
        }

        private sealed class ReportButtonRef
        {
            public Button Button;
            public Image Image;
            public Text Label;
        }

        private sealed class SectionTabRef
        {
            public Button Button;
            public Image Image;
            public Text Label;
        }

        private sealed class DayButtonRef
        {
            public Button Button;
            public Image Image;
            public Text Label;
        }

        private sealed class ClaimInputRef
        {
            public DailyClaimData Claim;
            public InputField Field;
            public Image Background;
            public Text Text;
            public Text Placeholder;
        }

        public static SipdRevampView Attach(
            MonitorShell shell,
            GameSession session,
            OverlaySkin skin,
            DocumentSystem documents,
            GameRoot gameRoot)
        {
            if (shell == null)
            {
                return null;
            }

            var view = shell.gameObject.GetComponent<SipdRevampView>();
            if (view == null)
            {
                view = shell.gameObject.AddComponent<SipdRevampView>();
            }

            view._shell = shell;
            view._session = session;
            view._gameRoot = gameRoot;
            view._skin = skin;
            view._documents = documents;
            return view;
        }

        private void Start()
        {
            Build();
            HookAllocationEvents();
        }

        private void OnEnable()
        {
            if (_built)
            {
                RefreshCampaignDay();
            }
        }

        private void OnDestroy()
        {
            UnhookAllocationEvents();
            ReleaseMapTexture();
        }

        private void Build()
        {
            if (_built)
            {
                return;
            }

            _built = true;
            _body = _skin != null && _skin.sans != null
                ? _skin.sans
                : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _bold = _skin != null && _skin.sansBold != null ? _skin.sansBold : _body;
            _panelSprite = _skin != null ? _skin.panel : null;
            _buttonSprite = _skin != null ? _skin.button : null;
            _circle = CreateCircleSprite(72);

            RefreshDayData();
            UpdateChrome();

            Transform terminal = FindTerminal();
            if (terminal == null)
            {
                return;
            }

            BuildAllocation(FindPanel(terminal, "Table_Panel"), FindPanel(terminal, "Summary_Panel"));
            _hotspotPanel = FindPanel(terminal, "TabPanel_Hotspot");
            _archivePanel = FindPanel(terminal, "TabPanel_Realisasi");
            _reportPanel = FindPanel(terminal, "TabPanel_Pengajuan");
            BuildHotspot(_hotspotPanel);
            BuildArchive(_archivePanel);
            BuildReport(_reportPanel);
        }

        private void RefreshDayData()
        {
            var day = _session != null ? _session.Clock.Day : 1;
            if (_presentationDay == day)
            {
                return;
            }

            _presentationDay = day;
            _regions.Clear();
            _archiveDays.Clear();
            var config = _session != null && _session.Objectives != null
                ? _session.Objectives.Config
                : null;
            _regions.AddRange(SipdDemoData.CreateHotspots(config != null ? config.HotspotRegions : null));
            _archiveDays.AddRange(SipdDemoData.CreateArchive(
                day,
                dayNumber => _gameRoot != null ? _gameRoot.GetDayConfig(dayNumber) : null));
            _claims.Clear();
            _claims.AddRange(SipdDemoData.CreateClaims(config));
        }

        public void RefreshCampaignDay()
        {
            if (_session == null || _presentationDay == _session.Clock.Day)
            {
                return;
            }

            RefreshDayData();
            _priorities.Clear();
            _predictionLocked = false;
            if (_hotspotPanel != null)
            {
                BuildHotspot(_hotspotPanel);
            }

            if (_archivePanel != null)
            {
                BuildArchive(_archivePanel);
            }

            if (_reportPanel != null)
            {
                BuildReport(_reportPanel);
            }

            ResetDailyReport();
            RefreshKpi();
        }

        private void UpdateChrome()
        {
            if (_shell == null)
            {
                return;
            }

            var labels = _shell.GetComponentsInChildren<Text>(true);
            for (var i = 0; i < labels.Length; i++)
            {
                var label = labels[i];
                if (label == null)
                {
                    continue;
                }

                switch (label.name)
                {
                    case "Tab_Label_ALOKASI":
                        label.text = "ALOKASI ANGGARAN";
                        break;
                    case "Tab_Label_HOTSPOT":
                        label.text = "SEBARAN HOTSPOT";
                        break;
                    case "Tab_Label_REALISASI":
                        label.text = "ARSIP HARIAN";
                        break;
                    case "Tab_Label_PENGAJUAN":
                        label.text = "LAPORAN HARIAN";
                        break;
                }
            }

            RefreshKpi();
        }

        private void ResetDailyReport()
        {
            _reportSubmitted = false;
            if (_reportSubmit != null)
            {
                _reportSubmit.interactable = true;
            }

            if (_reportSubmitLabel != null)
            {
                _reportSubmitLabel.text = "KIRIM LAPORAN";
            }

            if (_reportStatus != null)
            {
                _reportStatus.text = "Belum dikirim. Lengkapi 6 isian manual.";
                _reportStatus.color = Muted;
            }

            if (_reportSummary != null)
            {
                _reportSummary.text = "Status: draf belum dikirim.\nData laporan mengikuti kondisi hari aktif.";
                _reportSummary.color = Muted;
            }

            for (var i = 0; i < _claimInputs.Count; i++)
            {
                if (_claimInputs[i].Field != null)
                {
                    _claimInputs[i].Field.text = string.Empty;
                }
            }

            RefreshReportInputs();
        }

        private void HookAllocationEvents()
        {
            if (_allocationHooked || _session == null)
            {
                return;
            }

            _allocationHooked = true;
            _session.Bus.Subscribe<BudgetChanged>(OnBudgetChanged);
            _session.Bus.Subscribe<BudgetCommitted>(OnBudgetCommitted);
            _session.Bus.Subscribe<DocumentOpened>(OnDocumentActivity);
            _session.Bus.Subscribe<DocumentStamped>(OnDocumentActivity);
            _session.Bus.Subscribe<DayStarted>(OnDayStarted);
        }

        private void UnhookAllocationEvents()
        {
            if (!_allocationHooked || _session == null)
            {
                return;
            }

            _allocationHooked = false;
            _session.Bus.Unsubscribe<BudgetChanged>(OnBudgetChanged);
            _session.Bus.Unsubscribe<BudgetCommitted>(OnBudgetCommitted);
            _session.Bus.Unsubscribe<DocumentOpened>(OnDocumentActivity);
            _session.Bus.Unsubscribe<DocumentStamped>(OnDocumentActivity);
            _session.Bus.Unsubscribe<DayStarted>(OnDayStarted);
        }

        private void OnBudgetChanged(BudgetChanged evt)
        {
            RefreshAllocation();
            RefreshKpi();
        }

        private void OnBudgetCommitted(BudgetCommitted evt)
        {
            RefreshAllocation();
            RefreshKpi();
        }

        private void OnDocumentActivity(DocumentOpened evt)
        {
            RefreshKpi();
        }

        private void OnDocumentActivity(DocumentStamped evt)
        {
            RefreshKpi();
        }

        private void OnDayStarted(DayStarted evt)
        {
            RefreshCampaignDay();
            ResetReportForNewDay();
            RefreshAllocation();
            RefreshKpi();
        }

        private void ResetReportForNewDay()
        {
            _reportSubmitted = false;

            for (var i = 0; i < _claimInputs.Count; i++)
            {
                var row = _claimInputs[i];
                if (row?.Field != null)
                {
                    row.Field.SetTextWithoutNotify(string.Empty);
                }
            }

            if (_reportSubmitLabel != null)
            {
                _reportSubmitLabel.text = "KIRIM LAPORAN";
            }

            if (_reportSubmit != null)
            {
                _reportSubmit.interactable = true;
            }

            if (_reportStatus != null)
            {
                _reportStatus.text = "Belum dikirim. Lengkapi 6 isian manual.";
                _reportStatus.color = Muted;
            }

            if (_reportSummary != null)
            {
                _reportSummary.text = "Status: draf laporan.\nBelum ada isian yang dikirim.";
                _reportSummary.color = Muted;
            }

            RefreshReportInputs();
        }

        public void RefreshAll()
        {
            RefreshCampaignDay();
            RefreshAllocation();
            RefreshKpi();
        }

        private void RefreshKpi()
        {
            if (_session == null)
            {
                return;
            }

            var budget = _session.Budget;
            SetCard("Kpi_Card_0", "Total Anggaran", CompactMoney(budget.TotalBudget), "APBD Kalteng");
            SetCard("Kpi_Card_1", "Alokasi Damkar", CompactMoney(budget.Allocated(BudgetCategory.Damkar)), "Fokus Pulang Pisau");
            SetCard("Kpi_Card_2", "Anggaran Efektif", CompactMoney(budget.EffectiveTotal), budget.IsCommitted ? "Tersimpan" : "Setelah potongan");

            var hotspots = _session.Objectives != null ? _session.Objectives.HotspotCount : 0;
            var critical = 0;
            for (var i = 0; i < _regions.Count; i++)
            {
                if (_regions[i].Intensity >= 5)
                {
                    critical++;
                }
            }

            SetCard("Kpi_Card_3", "Titik Panas", hotspots + " Titik", critical + " kritis");

            var total = _documents != null ? _documents.Queue.TotalCount : 0;
            var processed = _documents != null ? _documents.Queue.ProcessedCount : 0;
            SetCard("Kpi_Card_4", "Berkas Hari Ini", total + " Berkas", processed + " diproses");
        }

        private static string CompactMoney(long value)
        {
            var millions = (value + 500_000L) / 1_000_000L;
            return "Rp " + millions + " Jt";
        }

        private void BuildAllocation(RectTransform table, RectTransform summary)
        {
            if (table == null || summary == null)
            {
                return;
            }

            Clear(table);
            Clear(summary);

            // Banner atas Navy gelap + sub-header biru muda ala Pict 1 / BPS Portal
            var topBanner = NewImage(table, "Budget_TopBanner", Navy, null);
            TopLeft(topBanner.rectTransform, 0f, 0f, 1056f, 40f);
            topBanner.raycastTarget = false;
            var bannerTitle = NewText(topBanner.transform, "Banner_Title", "ALOKASI POS ANGGARAN DARURAT", 14, Color.white, TextAnchor.MiddleLeft, true);
            TopLeft(bannerTitle.rectTransform, 18f, 0f, 520f, 40f);

            var header = NewImage(table, "Budget_Header", SubHeaderBg, null);
            TopLeft(header.rectTransform, 0f, -40f, 1056f, 34f);
            header.raycastTarget = false;
            var headerPos = NewText(header.transform, "Header_Pos", "POS ANGGARAN", 11, Ink, TextAnchor.MiddleLeft, true);
            TopLeft(headerPos.rectTransform, 18f, 0f, 360f, 34f);
            var headerAmount = NewText(header.transform, "Header_Amount", "ALOKASI", 11, Ink, TextAnchor.MiddleRight, true);
            TopLeft(headerAmount.rectTransform, 640f, 0f, 150f, 34f);
            var headerShare = NewText(header.transform, "Header_Share", "PANGSA", 11, Ink, TextAnchor.MiddleRight, true);
            TopLeft(headerShare.rectTransform, 800f, 0f, 70f, 34f);
            var headerStatus = NewText(header.transform, "Header_Status", "STATUS", 11, Ink, TextAnchor.MiddleRight, true);
            TopLeft(headerStatus.rectTransform, 880f, 0f, 156f, 34f);

            for (var i = 0; i < 4; i++)
            {
                CreateAllocationRow(table, i);
            }

            _allocationRemaining = NewText(table, "Budget_Remaining", string.Empty, 12, InkSoft, TextAnchor.MiddleLeft, true);
            TopLeft(_allocationRemaining.rectTransform, 18f, -402f, 560f, 22f);

            var hint = NewText(table, "Budget_Hint", "Geser slider untuk menyusun komposisi. Total tidak boleh melebihi total anggaran.", 11, Muted, TextAnchor.MiddleRight, false);
            TopLeft(hint.rectTransform, 580f, -402f, 456f, 22f);

            var sumBanner = NewImage(summary, "Summary_TopBanner", Navy, null);
            TopLeft(sumBanner.rectTransform, 0f, 0f, 358f, 40f);
            sumBanner.raycastTarget = false;
            var title = NewText(sumBanner.transform, "Allocation_Title", "RINGKASAN ALOKASI", 14, Color.white, TextAnchor.MiddleLeft, true);
            TopLeft(title.rectTransform, 16f, 0f, 326f, 40f);

            var pieFrame = NewRect(summary, "Allocation_Pie");
            TopLeft(pieFrame, 18f, -48f, 110f, 110f);
            var pieGo = new GameObject("Allocation_PieGraphic", typeof(RectTransform), typeof(CanvasRenderer), typeof(PieChartGraphic));
            pieGo.transform.SetParent(pieFrame, false);
            _allocationPie = pieGo.GetComponent<PieChartGraphic>();
            _allocationPie.raycastTarget = false;
            Stretch((RectTransform)pieGo.transform, 4f, 4f, 4f, 4f);

            var legend = NewText(
                summary,
                "Allocation_Legend",
                "<color=#D95433>■</color> Damkar\n<color=#1A73BF>■</color> Water Bombing\n<color=#339E61>■</color> Logistik\n<color=#737F94>■</color> Lain-lain\n<color=#F5A623>■</color> Potongan",
                11,
                InkSoft,
                TextAnchor.UpperLeft,
                false);
            TopLeft(legend.rectTransform, 142f, -48f, 198f, 114f);
            legend.lineSpacing = 1.2f;

            var line = NewImage(summary, "Allocation_Line", Line, null);
            TopLeft(line.rectTransform, 18f, -168f, 322f, 1f);
            line.raycastTarget = false;

            var totalLabel = NewText(summary, "Alloc_TotalLabel", "TOTAL ANGGARAN", 10, Muted, TextAnchor.MiddleLeft, true);
            TopLeft(totalLabel.rectTransform, 18f, -178f, 170f, 18f);
            _allocationTotalValue = NewText(summary, "Alloc_TotalValue", string.Empty, 14, Navy, TextAnchor.MiddleRight, true);
            TopLeft(_allocationTotalValue.rectTransform, 190f, -178f, 150f, 18f);

            var allocatedLabel = NewText(summary, "Alloc_AllocatedLabel", "TOTAL DIALOKASIKAN", 10, Muted, TextAnchor.MiddleLeft, true);
            TopLeft(allocatedLabel.rectTransform, 18f, -202f, 170f, 18f);
            _allocationAllocatedValue = NewText(summary, "Alloc_AllocatedValue", string.Empty, 14, Ink, TextAnchor.MiddleRight, true);
            TopLeft(_allocationAllocatedValue.rectTransform, 190f, -202f, 150f, 18f);

            var skimLabel = NewText(summary, "Alloc_SkimLabel", "POTONGAN (SKIM)", 10, Muted, TextAnchor.MiddleLeft, true);
            TopLeft(skimLabel.rectTransform, 18f, -224f, 170f, 18f);
            _allocationSkimValue = NewText(summary, "Alloc_SkimValue", string.Empty, 14, Danger, TextAnchor.MiddleRight, true);
            TopLeft(_allocationSkimValue.rectTransform, 190f, -224f, 150f, 18f);

            _allocationSkimSlider = NewAllocationSlider(summary, "Summary_SkimSlider", Gold, OnSkimChanged);
            TopLeft((RectTransform)_allocationSkimSlider.transform, 18f, -252f, 322f, 16f);

            var effectiveLabel = NewText(summary, "Alloc_EffectiveLabel", "ANGGARAN EFEKTIF", 10, Muted, TextAnchor.MiddleLeft, true);
            TopLeft(effectiveLabel.rectTransform, 18f, -276f, 170f, 18f);
            _allocationEffectiveValue = NewText(summary, "Alloc_EffectiveValue", string.Empty, 14, Good, TextAnchor.MiddleRight, true);
            TopLeft(_allocationEffectiveValue.rectTransform, 190f, -276f, 150f, 18f);

            var warnPanel = NewPanel(summary, "Allocation_WarningPanel", new Color(0.945f, 0.969f, 0.996f, 1f));
            TopLeft(warnPanel.rectTransform, 18f, -300f, 322f, 54f);
            var warnOutline = warnPanel.gameObject.AddComponent<Outline>();
            warnOutline.effectColor = Line;
            warnOutline.effectDistance = new Vector2(1f, -1f);
            _allocationWarning = NewText(warnPanel.transform, "Allocation_Warning", string.Empty, 11, InkSoft, TextAnchor.UpperLeft, false);
            Stretch(_allocationWarning.rectTransform, 10f, 6f, 10f, 6f);
            _allocationWarning.lineSpacing = 1.1f;

            _allocationCommit = NewButton(summary.transform, "Alloc_Commit", "SAHKAN ALOKASI", NavyButton, Color.white, CommitAllocation);
            TopLeft((RectTransform)_allocationCommit.transform, 18f, -364f, 322f, 38f);
            _allocationCommitLabel = _allocationCommit.GetComponentInChildren<Text>();

            _allocationStatus = NewText(summary, "Alloc_Status", string.Empty, 11, Warning, TextAnchor.MiddleCenter, true);
            TopLeft(_allocationStatus.rectTransform, 18f, -410f, 322f, 18f);

            RefreshAllocation();
        }

        private void CreateAllocationRow(RectTransform table, int index)
        {
            var row = NewPanel(table, "Budget_Row_" + index, index % 2 == 0 ? Card : Paper);
            TopLeft(row.rectTransform, 0f, -74f - index * 80f, 1056f, 78f);
            var rowLine = NewImage(row.transform, "Budget_Row_Line", Line, null);
            TopLeft(rowLine.rectTransform, 0f, -77f, 1056f, 1f);
            rowLine.raycastTarget = false;

            var accent = NewImage(row.transform, "Budget_Accent", AllocationColors[index], null);
            TopLeft(accent.rectTransform, 0f, -10f, 4f, 58f);
            accent.raycastTarget = false;

            var label = NewText(row.transform, "Budget_Label", AllocationNames[index], 15, Ink, TextAnchor.UpperLeft, true);
            TopLeft(label.rectTransform, 18f, -8f, 380f, 22f);

            var description = NewText(row.transform, "Budget_Description", AllocationDescriptions[index], 11, Muted, TextAnchor.UpperLeft, false);
            TopLeft(description.rectTransform, 18f, -31f, 380f, 18f);

            _allocationValues[index] = NewText(row.transform, "Budget_Value", string.Empty, 15, Navy, TextAnchor.MiddleRight, true);
            TopLeft(_allocationValues[index].rectTransform, 640f, -8f, 150f, 24f);

            _allocationShares[index] = NewText(row.transform, "Budget_Share", string.Empty, 13, InkSoft, TextAnchor.MiddleRight, true);
            TopLeft(_allocationShares[index].rectTransform, 800f, -8f, 70f, 24f);

            _allocationStatuses[index] = NewText(row.transform, "Budget_Status", string.Empty, 11, Good, TextAnchor.MiddleRight, true);
            TopLeft(_allocationStatuses[index].rectTransform, 880f, -8f, 156f, 24f);

            var category = index;
            _allocationSliders[index] = NewAllocationSlider(
                row.transform,
                "Budget_Slider_" + index,
                AllocationColors[index],
                value => OnAllocationChanged(category, value));
            TopLeft((RectTransform)_allocationSliders[index].transform, 18f, -50f, 1018f, 18f);
        }

        private Slider NewAllocationSlider(Transform parent, string name, Color fillColor, UnityEngine.Events.UnityAction<float> onChanged)
        {
            var root = NewRect(parent, name);

            var track = NewImage(root, "Track", new Color(0.875f, 0.895f, 0.925f, 1f), _buttonSprite);
            Stretch(track.rectTransform, 0f, 0f, 0f, 0f);
            var trackOutline = track.gameObject.AddComponent<Outline>();
            trackOutline.effectColor = Line;
            trackOutline.effectDistance = new Vector2(1f, -1f);

            var fillArea = NewRect(root, "Fill Area");
            Stretch(fillArea, 0f, 5f, 0f, 5f);
            var fill = NewImage(fillArea, "Fill", fillColor, _buttonSprite);
            fill.rectTransform.anchorMin = new Vector2(0f, 0f);
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            fill.rectTransform.pivot = new Vector2(0f, 0.5f);
            fill.rectTransform.anchoredPosition = Vector2.zero;
            fill.rectTransform.sizeDelta = Vector2.zero;

            var handleArea = NewRect(root, "Handle Slide Area");
            Stretch(handleArea, 10f, 0f, 10f, 0f);
            var handle = NewImage(handleArea, "Handle", Color.white, _circle);
            handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            handle.rectTransform.sizeDelta = new Vector2(20f, 20f);
            handle.rectTransform.anchoredPosition = Vector2.zero;
            var handleOutline = handle.gameObject.AddComponent<Outline>();
            handleOutline.effectColor = NavyButton;
            handleOutline.effectDistance = new Vector2(1f, -1f);

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            var navigation = slider.navigation;
            navigation.mode = Navigation.Mode.None;
            slider.navigation = navigation;
            if (onChanged != null)
            {
                slider.onValueChanged.AddListener(onChanged);
            }

            return slider;
        }

        private void OnAllocationChanged(int index, float value)
        {
            if (_allocationUpdating || _session == null)
            {
                return;
            }

            var budget = _session.Budget;
            if (budget == null || budget.IsCommitted || index < 0 || index >= _allocationSliders.Length)
            {
                return;
            }

            var total = Math.Max(1L, budget.TotalBudget);
            var others = 0L;
            for (var i = 0; i < _allocationSliders.Length; i++)
            {
                if (i != index)
                {
                    others += budget.Allocated((BudgetCategory)i);
                }
            }

            var max = Math.Max(0L, total - others);
            var desired = (long)Math.Round(value * total / 1000.0, MidpointRounding.AwayFromZero) * 1000L;
            desired = Math.Clamp(desired, 0L, max);

            var slider = _allocationSliders[index];
            if (slider != null)
            {
                _allocationUpdating = true;
                slider.SetValueWithoutNotify((float)desired / total);
                _allocationUpdating = false;
            }

            budget.SetAllocation((BudgetCategory)index, desired);
            RefreshAllocation();
        }

        private void OnSkimChanged(float value)
        {
            if (_allocationUpdating || _session == null)
            {
                return;
            }

            var budget = _session.Budget;
            if (budget == null || budget.IsCommitted)
            {
                return;
            }

            var percent = Mathf.Lerp(0f, budget.MaxSkimPercent, Mathf.Clamp01(value));
            budget.SetSkimPercent(percent);
            RefreshAllocation();
        }

        private void CommitAllocation()
        {
            if (_session == null)
            {
                return;
            }

            var budget = _session.Budget;
            if (budget == null || budget.IsCommitted)
            {
                return;
            }

            budget.Commit();
            RefreshAllocation();
            RefreshKpi();
        }

        private void RefreshAllocation()
        {
            if (_session == null || _allocationSliders[0] == null)
            {
                return;
            }

            var budget = _session.Budget;
            if (budget == null)
            {
                return;
            }

            var total = Math.Max(1L, budget.TotalBudget);
            var totalFloat = (float)total;
            _allocationUpdating = true;

            for (var i = 0; i < _allocationSliders.Length; i++)
            {
                var category = (BudgetCategory)i;
                var amount = budget.Allocated(category);
                var slider = _allocationSliders[i];
                if (slider != null)
                {
                    slider.SetValueWithoutNotify((float)amount / totalFloat);
                    slider.interactable = !budget.IsCommitted;
                }

                if (_allocationValues[i] != null)
                {
                    _allocationValues[i].text = Money(amount);
                }

                if (_allocationShares[i] != null)
                {
                    _allocationShares[i].text = Mathf.RoundToInt(amount / totalFloat * 100f) + "%";
                }

                if (_allocationStatuses[i] != null)
                {
                    _allocationStatuses[i].text = budget.IsCommitted ? "TERKUNCI" : "AKTIF";
                    _allocationStatuses[i].color = budget.IsCommitted ? Warning : Good;
                }
            }

            var maxSkim = Mathf.Max(0.0001f, budget.MaxSkimPercent);
            if (_allocationSkimSlider != null)
            {
                _allocationSkimSlider.SetValueWithoutNotify(Mathf.Clamp01(budget.SkimPercent / maxSkim));
                _allocationSkimSlider.interactable = !budget.IsCommitted;
            }

            _allocationUpdating = false;

            if (_allocationTotalValue != null)
            {
                _allocationTotalValue.text = Money(budget.TotalBudget);
            }

            if (_allocationAllocatedValue != null)
            {
                _allocationAllocatedValue.text = Money(budget.TotalAllocated);
            }

            if (_allocationSkimValue != null)
            {
                _allocationSkimValue.text = Money(budget.SkimAmount) + " (" + Mathf.RoundToInt(budget.SkimPercent) + "%)";
            }

            if (_allocationEffectiveValue != null)
            {
                _allocationEffectiveValue.text = Money(budget.EffectiveTotal);
            }

            if (_allocationRemaining != null)
            {
                _allocationRemaining.text = "Sisa belum dialokasikan: " + Money(Math.Max(0L, budget.TotalBudget - budget.TotalAllocated));
            }

            if (_allocationPie != null)
            {
                var fractions = new float[5];
                for (var i = 0; i < 4; i++)
                {
                    fractions[i] = (float)budget.Effective((BudgetCategory)i) / totalFloat;
                }

                fractions[4] = (float)budget.SkimAmount / totalFloat;
                _allocationPie.SetSlices(fractions, AllocationPieColors);
            }

            if (_allocationWarning != null)
            {
                _allocationWarning.text = BuildAllocationWarning(budget);
                _allocationWarning.color = budget.IsCommitted ? Good : budget.SkimPercent > 0f ? Danger : InkSoft;
            }

            if (_allocationCommit != null)
            {
                _allocationCommit.interactable = !budget.IsCommitted;
            }

            if (_allocationCommitLabel != null)
            {
                _allocationCommitLabel.text = budget.IsCommitted ? "ALOKASI TERKUNCI" : "SAHKAN ALOKASI";
            }

            if (_allocationStatus != null)
            {
                _allocationStatus.text = budget.IsCommitted ? "TERSIMPAN & TERKUNCI" : "DRAF • BELUM DISAHKAN";
                _allocationStatus.color = budget.IsCommitted ? Good : Warning;
            }
        }

        private string BuildAllocationWarning(BudgetManager budget)
        {
            if (budget.IsCommitted)
            {
                return "Alokasi telah disahkan. Slider dikunci sampai hari berikutnya.";
            }

            if (budget.SkimPercent > 0f)
            {
                return "POTONGAN AKTIF: " + Mathf.RoundToInt(budget.SkimPercent) + "% anggaran dialihkan. Korupsi +" +
                       Mathf.RoundToInt(budget.SkimPercent * budget.Settings.corruptionPerSkimPercent) + " saat disahkan.";
            }

            var damkar = budget.Allocated(BudgetCategory.Damkar);
            var total = Math.Max(1L, budget.TotalBudget);
            if (damkar < budget.Settings.damkar && (float)damkar / total < budget.Settings.damkarWarningShare)
            {
                return "PERINGATAN: alokasi Damkar di bawah batas aman " + Money(budget.Settings.damkar) + ".";
            }

            if (budget.TotalAllocated < budget.TotalBudget)
            {
                return "Masih ada " + Money(budget.TotalBudget - budget.TotalAllocated) + " yang belum dialokasikan.";
            }

            return "Seluruh anggaran sudah dialokasikan. Sahkan untuk mengunci keputusan hari ini.";
        }

        private void SetCard(string cardName, string title, string value, string sub)
        {
            Transform card = FindDeep(_shell.transform, cardName);
            if (card == null)
            {
                return;
            }

            SetChildText(card, "Title", title != null ? title.ToUpperInvariant() : string.Empty);
            SetChildText(card, "Value", value);
            SetChildText(card, "Sub", sub);
        }

        private static void SetChildText(Transform parent, string childName, string value)
        {
            Transform child = parent.Find(childName);
            if (child != null)
            {
                var text = child.GetComponent<Text>();
                if (text != null)
                {
                    text.text = value;
                }
            }
        }

        private Transform FindTerminal()
        {
            if (_shell == null)
            {
                return null;
            }

            var transforms = _shell.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i] != null && transforms[i].name == "Monitor_Terminal")
                {
                    return transforms[i];
                }
            }

            return null;
        }

        private static RectTransform FindPanel(Transform terminal, string name)
        {
            Transform panel = terminal.Find(name);
            return panel as RectTransform;
        }

        private void BuildHotspot(RectTransform panel)
        {
            if (panel == null)
            {
                return;
            }

            Clear(panel);
            _markers.Clear();
            _selectedRegion = null;
            var root = NewRect(panel, "Hotspot_Content");
            Stretch(root, 12f, 12f, 12f, 12f);

            var mapCard = NewPanel(root, "Hotspot_MapCard", Paper);
            TopLeft(mapCard.rectTransform, 0f, 0f, 780f, 418f);
            AddCardOutline(mapCard.gameObject);

            var mapFrame = NewRect(mapCard.transform, "Map_Frame");
            TopLeft(mapFrame, 12f, -12f, 380f, 394f);

            ReleaseMapTexture();
            _mapTexture = BuildMapTexture(512, _regions);
            _mapSprite = Sprite.Create(_mapTexture, new Rect(0f, 0f, _mapTexture.width, _mapTexture.height), new Vector2(0.5f, 0.5f), 100f);
            var mapImage = NewImage(mapFrame, "Map_Texture", Color.white, _mapSprite);
            Stretch(mapImage.rectTransform, 0f, 0f, 0f, 0f);
            mapImage.raycastTarget = false;
            mapImage.preserveAspect = true;
            mapImage.type = Image.Type.Simple;

            var mapTitle = NewText(mapFrame, "Map_Title", "PULAU KALIMANTAN", 15, Navy, TextAnchor.UpperLeft, true);
            TopLeft(mapTitle.rectTransform, 12f, -10f, 280f, 24f);
            mapTitle.raycastTarget = false;

            var minute = _session != null ? _session.Clock.Hour * 60 + _session.Clock.Minute : 585;
            var mapNote = NewText(mapFrame, "Map_Note", "Sumber: satelit simulasi  •  HARI " + (_session != null ? _session.Clock.Day : 1) + "  •  " + FormatTime(minute) + " WIB", 10, Muted, TextAnchor.LowerLeft, false);
            TopLeft(mapNote.rectTransform, 12f, -366f, 350f, 20f);

            for (var i = 0; i < _regions.Count; i++)
            {
                CreateMarker(mapFrame, _regions[i]);
            }

            var legend = NewRect(mapCard.transform, "Hotspot_Legend");
            TopLeft(legend, 404f, -12f, 360f, 394f);
            var legendText = NewText(legend, "Legend_Text", BuildLegendText(), 12, InkSoft, TextAnchor.UpperLeft, false);
            Stretch(legendText.rectTransform, 8f, 8f, 8f, 8f);
            legendText.lineSpacing = 1.15f;

            var detailCard = NewPanel(root, "Hotspot_DetailCard", Card);
            TopLeft(detailCard.rectTransform, 792f, 0f, 616f, 418f);
            AddCardOutline(detailCard.gameObject);

            var detailTitle = NewText(detailCard.transform, "Detail_Title", "DETAIL WILAYAH", 12, Navy, TextAnchor.UpperLeft, true);
            TopLeft(detailTitle.rectTransform, 16f, -10f, 300f, 22f);

            _hotspotName = NewText(detailCard.transform, "Region_Name", string.Empty, 22, Ink, TextAnchor.UpperLeft, true);
            TopLeft(_hotspotName.rectTransform, 16f, -32f, 570f, 30f);

            _hotspotStatus = NewText(detailCard.transform, "Region_Status", string.Empty, 12, Danger, TextAnchor.UpperLeft, true);
            TopLeft(_hotspotStatus.rectTransform, 16f, -64f, 570f, 20f);

            _hotspotDetail = NewText(detailCard.transform, "Region_Detail", string.Empty, 13, InkSoft, TextAnchor.UpperLeft, false);
            TopLeft(_hotspotDetail.rectTransform, 16f, -90f, 570f, 108f);
            _hotspotDetail.lineSpacing = 1.15f;

            _priorityButton = NewButton(detailCard.transform, "Priority_Button", "JADIKAN PRIORITAS", NavyButton, Color.white, TogglePriority);
            TopLeft((RectTransform)_priorityButton.transform, 16f, -206f, 250f, 34f);
            _priorityLabel = _priorityButton.GetComponentInChildren<Text>();

            _priorityText = NewText(detailCard.transform, "Priority_Text", string.Empty, 12, InkSoft, TextAnchor.UpperLeft, false);
            TopLeft(_priorityText.rectTransform, 16f, -248f, 570f, 62f);

            var predictionTitle = NewText(detailCard.transform, "Prediction_Title", "PREDIKSI 24 JAM", 12, Navy, TextAnchor.UpperLeft, true);
            TopLeft(predictionTitle.rectTransform, 16f, -314f, 250f, 20f);

            _predictionText = NewText(detailCard.transform, "Prediction_Text", string.Empty, 12, InkSoft, TextAnchor.UpperLeft, false);
            TopLeft(_predictionText.rectTransform, 16f, -336f, 380f, 48f);
            _predictionText.lineSpacing = 1.1f;

            _predictionButton = NewButton(detailCard.transform, "Prediction_Button", "KUNCI PREDIKSI", Card, Navy, TogglePrediction);
            TopLeft((RectTransform)_predictionButton.transform, 406f, -336f, 190f, 32f);
            _predictionLabel = _predictionButton.GetComponentInChildren<Text>();

            _hotspotNotice = NewText(detailCard.transform, "Hotspot_Notice", "Klik titik pada peta untuk melihat detail wilayah.", 10, Muted, TextAnchor.UpperLeft, false);
            TopLeft(_hotspotNotice.rectTransform, 16f, -390f, 570f, 18f);

            if (_regions.Count > 1)
            {
                SelectRegion(_regions[1]);
            }
            else if (_regions.Count > 0)
            {
                SelectRegion(_regions[0]);
            }

            UpdateHotspotDetail();
        }

        private void CreateMarker(RectTransform parent, HotspotRegionState region)
        {
            var color = SeverityColor(region.Intensity);
            var image = NewImage(parent, "Marker_" + region.Id, color, _circle);
            var markerRect = image.rectTransform;
            markerRect.anchorMin = region.MapPos;
            markerRect.anchorMax = region.MapPos;
            markerRect.pivot = new Vector2(0.5f, 0.5f);
            markerRect.anchoredPosition = Vector2.zero;
            markerRect.sizeDelta = new Vector2(32f, 32f);
            image.preserveAspect = true;

            var outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.9f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var captured = region;
            button.onClick.AddListener(() => SelectRegion(captured));

            var text = NewText(image.transform, "Count", region.Hotspots.ToString(), 12, Color.white, TextAnchor.MiddleCenter, true);
            Stretch(text.rectTransform, 0f, 0f, 0f, 0f);

            _markers.Add(new MarkerRef
            {
                Region = region,
                Image = image,
                Outline = outline
            });
        }

        private void SelectRegion(HotspotRegionState region)
        {
            if (region == null)
            {
                return;
            }

            _selectedRegion = region;
            for (var i = 0; i < _markers.Count; i++)
            {
                var marker = _markers[i];
                var selected = marker.Region == region;
                marker.Outline.effectColor = selected ? Gold : new Color(1f, 1f, 1f, 0.9f);
                marker.Outline.effectDistance = selected ? new Vector2(2.5f, -2.5f) : new Vector2(1.5f, -1.5f);
            }

            UpdateHotspotDetail();
        }

        private void TogglePriority()
        {
            if (_selectedRegion == null)
            {
                return;
            }

            if (_priorities.Contains(_selectedRegion.Id))
            {
                _priorities.Remove(_selectedRegion.Id);
                SetNotice("Prioritas dilepas: " + _selectedRegion.Name);
            }
            else if (_priorities.Count >= 3)
            {
                SetNotice("Maksimal 3 prioritas. Lepas satu wilayah terlebih dahulu.");
                return;
            }
            else
            {
                _priorities.Add(_selectedRegion.Id);
                SetNotice("Prioritas ditetapkan: " + _selectedRegion.Name);
            }

            UpdateHotspotDetail();
        }

        private void TogglePrediction()
        {
            if (_predictionLocked)
            {
                return;
            }

            _predictionLocked = true;
            if (_predictionLabel != null)
            {
                _predictionLabel.text = "PREDIKSI TERKUNCI";
            }

            if (_predictionButton != null)
            {
                _predictionButton.interactable = false;
            }

            SetNotice("Prediksi dikunci. Daftar ini menjadi acuan pemantauan hari ini.");
        }

        private void UpdateHotspotDetail()
        {
            if (_selectedRegion != null)
            {
                if (_hotspotName != null)
                {
                    _hotspotName.text = _selectedRegion.Name;
                }

                if (_hotspotStatus != null)
                {
                    _hotspotStatus.text = _selectedRegion.Status + "  •  " + _selectedRegion.Province;
                    _hotspotStatus.color = SeverityColor(_selectedRegion.Intensity);
                }

                if (_hotspotDetail != null)
                {
                    _hotspotDetail.text =
                        "Titik panas     : " + _selectedRegion.Hotspots + " titik\n" +
                        "Intensitas      : " + _selectedRegion.Intensity + "/5\n" +
                        "PM2.5           : " + _selectedRegion.Pm25 + " µg/m³\n" +
                        "Angin           : " + _selectedRegion.Wind + "\n" +
                        "Tren 24 jam     : " + _selectedRegion.Trend + "\n" +
                        "Estimasi biaya  : " + Money(_selectedRegion.Cost);
                }

                if (_priorityLabel != null)
                {
                    _priorityLabel.text = _priorities.Contains(_selectedRegion.Id)
                        ? "LEPAS PRIORITAS"
                        : "JADIKAN PRIORITAS";
                }
            }

            if (_priorityText != null)
            {
                if (_priorities.Count == 0)
                {
                    _priorityText.text = "Prioritas hari ini\nBelum ada wilayah yang dipilih.";
                }
                else
                {
                    var builder = new StringBuilder("Prioritas hari ini\n");
                    for (var i = 0; i < _priorities.Count; i++)
                    {
                        var region = GetRegion(_priorities[i]);
                        if (region != null)
                        {
                            builder.Append(i + 1).Append(". ").Append(region.Name).Append('\n');
                        }
                    }

                    _priorityText.text = builder.ToString().TrimEnd();
                }
            }

            if (_predictionText != null)
            {
                _predictionText.text = BuildPredictionText();
            }
        }

        private string BuildPredictionText()
        {
            var sorted = new List<HotspotRegionState>(_regions);
            sorted.Sort((a, b) => PredictionScore(b).CompareTo(PredictionScore(a)));
            var builder = new StringBuilder();
            for (var i = 0; i < sorted.Count && i < 3; i++)
            {
                var region = sorted[i];
                builder.Append(i + 1).Append(". ").Append(region.Name).Append("  ").Append(region.Trend).Append("  (")
                    .Append(region.Intensity).Append("/5)\n");
            }

            return builder.ToString().TrimEnd();
        }

        private static int PredictionScore(HotspotRegionState region)
        {
            var trend = 0;
            if (!string.IsNullOrEmpty(region.Trend) &&
                (region.Trend[0] == '+' || region.Trend[0] == '-') &&
                int.TryParse(region.Trend.Substring(1), out var magnitude))
            {
                trend = region.Trend[0] == '-' ? -magnitude : magnitude;
            }

            return region.Intensity * 10 + trend * 3;
        }

        private HotspotRegionState GetRegion(string id)
        {
            for (var i = 0; i < _regions.Count; i++)
            {
                if (_regions[i].Id == id)
                {
                    return _regions[i];
                }
            }

            return null;
        }

        private void SetNotice(string text)
        {
            if (_hotspotNotice != null)
            {
                _hotspotNotice.text = text;
            }
        }

        private string BuildLegendText()
        {
            var total = 0;
            var critical = 0;
            for (var i = 0; i < _regions.Count; i++)
            {
                total += _regions[i].Hotspots;
                if (_regions[i].Intensity >= 5)
                {
                    critical++;
                }
            }

            return
                "SEBARAN TITIK PANAS\n" +
                "Kalimantan Tengah  •  HARI " + (_session != null ? _session.Clock.Day : 1) + "\n" +
                "Kualitas udara: " + (_session != null && _session.Objectives.Config != null ? _session.Objectives.Config.AirQuality : "Sedang") + "\n\n" +
                "Total " + total + " titik  •  " + critical + " kritis\n\n" +
                "<color=#C93824>■</color>  Kritis / gambut\n" +
                "<color=#DB6E22>■</color>  Tinggi\n" +
                "<color=#F1A62E>■</color>  Sedang\n" +
                "<color=#E0D16A>■</color>  Pantau\n\n" +
                "Pulang Pisau masih menjadi\nwilayah dengan intensitas tertinggi.\n" +
                "Angin tenggara membawa asap\nke arah permukiman.\n\n" +
                "Klik marker untuk memilih\nprioritas penanganan.";
        }

        private void BuildArchive(RectTransform panel)
        {
            if (panel == null)
            {
                return;
            }

            Clear(panel);
            _dayButtons.Clear();
            _reportButtons.Clear();
            _sectionTabs.Clear();
            _archiveDay = 0;
            _archiveReport = 0;
            _archiveSection = 0;
            var root = NewRect(panel, "Archive_Content");
            Stretch(root, 12f, 12f, 12f, 12f);

            var left = NewPanel(root, "Archive_Left", Card);
            TopLeft(left.rectTransform, 0f, 0f, 300f, 418f);
            AddCardOutline(left.gameObject);

            var leftBanner = NewImage(left.transform, "Archive_LeftBanner", Navy, null);
            TopLeft(leftBanner.rectTransform, 0f, 0f, 300f, 34f);
            leftBanner.raycastTarget = false;
            var leftTitle = NewText(leftBanner.transform, "Archive_LeftTitle", "DAFTAR LAPORAN", 13, Color.white, TextAnchor.MiddleLeft, true);
            TopLeft(leftTitle.rectTransform, 14f, 0f, 272f, 34f);

            var dayRows = Math.Max(1, (_archiveDays.Count + 2) / 3);
            var dayRootHeight = dayRows * 30f;
            var dayRoot = NewRect(left.transform, "Archive_Days");
            TopLeft(dayRoot, 14f, -44f, 272f, dayRootHeight);

            for (var i = 0; i < _archiveDays.Count; i++)
            {
                var index = i;
                var day = _archiveDays[i];
                var dayButton = NewButton(dayRoot, "Archive_Day_" + i, day.Label, i == 0 ? NavyButton : Card, i == 0 ? Color.white : Ink, () => SelectDay(index));
                var column = i % 3;
                var row = i / 3;
                TopLeft((RectTransform)dayButton.transform, column * 88f, -row * 30f, 82f, 26f);
                var dayOutline = dayButton.gameObject.AddComponent<Outline>();
                dayOutline.effectColor = Line;
                dayOutline.effectDistance = new Vector2(1f, -1f);
                _dayButtons.Add(new DayButtonRef
                {
                    Button = dayButton,
                    Image = dayButton.GetComponent<Image>(),
                    Label = dayButton.GetComponentInChildren<Text>()
                });
            }

            var reportListTop = -(44f + dayRootHeight + 8f);
            var reportListHeight = Mathf.Max(180f, 410f - (44f + dayRootHeight + 8f));
            _reportListRoot = NewRect(left.transform, "Archive_ReportList");
            TopLeft(_reportListRoot, 14f, reportListTop, 272f, reportListHeight);

            var right = NewPanel(root, "Archive_Right", Card);
            TopLeft(right.rectTransform, 312f, 0f, 1096f, 418f);
            AddCardOutline(right.gameObject);

            _archiveTitle = NewText(right.transform, "Archive_Title", string.Empty, 20, Ink, TextAnchor.UpperLeft, true);
            TopLeft(_archiveTitle.rectTransform, 16f, -8f, 1050f, 28f);

            _archiveSubtitle = NewText(right.transform, "Archive_Subtitle", string.Empty, 12, Muted, TextAnchor.UpperLeft, false);
            TopLeft(_archiveSubtitle.rectTransform, 16f, -34f, 1050f, 20f);

            var sectionRoot = NewRect(right.transform, "Archive_Sections");
            TopLeft(sectionRoot, 16f, -60f, 1060f, 30f);

            for (var i = 0; i < 5; i++)
            {
                var index = i;
                var tab = NewButton(sectionRoot, "Archive_Section_" + i, SectionName(i), i == 0 ? NavyButton : Card, i == 0 ? Color.white : Ink, () => SelectSection(index));
                TopLeft((RectTransform)tab.transform, i * 212f, 0f, 204f, 28f);
                _sectionTabs.Add(new SectionTabRef
                {
                    Button = tab,
                    Image = tab.GetComponent<Image>(),
                    Label = tab.GetComponentInChildren<Text>()
                });
            }

            var bodyCard = NewPanel(right.transform, "Archive_BodyCard", Paper);
            TopLeft(bodyCard.rectTransform, 16f, -98f, 1060f, 288f);

            _archiveBody = NewText(bodyCard.transform, "Archive_Body", string.Empty, 13, InkSoft, TextAnchor.UpperLeft, false);
            Stretch(_archiveBody.rectTransform, 14f, 12f, 14f, 12f);
            _archiveBody.lineSpacing = 1.18f;
            _archiveBody.verticalOverflow = VerticalWrapMode.Overflow;

            _archiveSummary = NewText(right.transform, "Archive_Summary", string.Empty, 11, Muted, TextAnchor.LowerLeft, false);
            TopLeft(_archiveSummary.rectTransform, 16f, -386f, 1060f, 12f);

            SelectDay(0);
        }

        private void SelectDay(int index)
        {
            if (index < 0 || index >= _archiveDays.Count)
            {
                return;
            }

            _archiveDay = index;
            _archiveReport = 0;
            _archiveSection = 0;
            for (var i = 0; i < _dayButtons.Count; i++)
            {
                var selected = i == index;
                _dayButtons[i].Image.color = selected ? NavyButton : Card;
                if (_dayButtons[i].Label != null)
                {
                    _dayButtons[i].Label.color = selected ? Color.white : Ink;
                }
            }

            RefreshReportList();
            SelectSection(0);
        }

        private void RefreshReportList()
        {
            if (_reportListRoot == null)
            {
                return;
            }

            Clear(_reportListRoot);
            _reportButtons.Clear();

            var day = _archiveDays[_archiveDay];
            var availableHeight = _reportListRoot.sizeDelta.y;
            var reportCount = Math.Max(1, day.Reports.Count);
            var step = reportCount > 1 && reportCount * 66f > availableHeight + 6f
                ? Mathf.Floor((availableHeight - 4f) / reportCount)
                : 66f;
            var itemHeight = Mathf.Clamp(step - 8f, 44f, 58f);
            for (var i = 0; i < day.Reports.Count; i++)
            {
                var index = i;
                var report = day.Reports[i];
                var color = i == _archiveReport ? new Color(0.900f, 0.930f, 0.970f, 1f) : Card;
                var button = NewButton(_reportListRoot, "Archive_Report_" + i, report.Role + "\n" + report.Status, color, Ink, () => SelectReport(index));
                TopLeft((RectTransform)button.transform, 0f, -i * step, 272f, itemHeight);
                var outline = button.gameObject.AddComponent<Outline>();
                outline.effectColor = Line;
                outline.effectDistance = new Vector2(1f, -1f);
                var label = button.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.alignment = TextAnchor.MiddleLeft;
                }

                _reportButtons.Add(new ReportButtonRef
                {
                    Button = button,
                    Image = button.GetComponent<Image>(),
                    Label = label
                });
            }

            SelectReport(Mathf.Clamp(_archiveReport, 0, Math.Max(0, day.Reports.Count - 1)));
        }

        private void SelectReport(int index)
        {
            var day = _archiveDays[_archiveDay];
            if (index < 0 || index >= day.Reports.Count)
            {
                return;
            }

            _archiveReport = index;
            for (var i = 0; i < _reportButtons.Count; i++)
            {
                _reportButtons[i].Image.color = i == index ? new Color(0.900f, 0.930f, 0.970f, 1f) : Card;
            }

            UpdateArchiveDetail();
        }

        private void SelectSection(int index)
        {
            if (index < 0 || index >= 5)
            {
                return;
            }

            _archiveSection = index;
            for (var i = 0; i < _sectionTabs.Count; i++)
            {
                _sectionTabs[i].Image.color = i == index ? NavyButton : Card;
                if (_sectionTabs[i].Label != null)
                {
                    _sectionTabs[i].Label.color = i == index ? Color.white : Ink;
                }
            }

            UpdateArchiveDetail();
        }

        private void UpdateArchiveDetail()
        {
            if (_archiveDays.Count == 0)
            {
                return;
            }

            var day = _archiveDays[_archiveDay];
            if (day.Reports.Count == 0)
            {
                return;
            }

            var report = day.Reports[Mathf.Clamp(_archiveReport, 0, day.Reports.Count - 1)];
            RefreshSectionTabs(report);
            if (_archiveTitle != null)
            {
                _archiveTitle.text = report.Role + "  •  " + report.Author;
            }

            if (_archiveSubtitle != null)
            {
                _archiveSubtitle.text = day.Label + "  •  " + report.Status + "  •  " + report.Summary;
            }

            if (_archiveBody != null)
            {
                var section = report.Sections[Mathf.Clamp(_archiveSection, 0, report.Sections.Length - 1)];
                _archiveBody.text = "[" + section.Title.ToUpperInvariant() + "]\n\n" + section.Body;
            }

            if (_archiveSummary != null)
            {
                _archiveSummary.text = day.Subtitle + "  •  " + day.Reports.Count + " laporan  •  pilih bagian untuk audit.";
            }
        }

        private void RefreshSectionTabs(SubordinateReportData report)
        {
            for (var i = 0; i < _sectionTabs.Count; i++)
            {
                if (_sectionTabs[i].Label == null)
                {
                    continue;
                }

                var title = report != null && report.Sections != null && i < report.Sections.Length && !string.IsNullOrEmpty(report.Sections[i].Title)
                    ? report.Sections[i].Title
                    : SectionName(i);
                _sectionTabs[i].Label.text = title;
            }
        }

        private static string SectionName(int index)
        {
            switch (index)
            {
                case 0:
                    return "Saldo";
                case 1:
                    return "Disahkan";
                case 2:
                    return "Ditolak";
                case 3:
                    return "Pertanggungjawaban";
                default:
                    return "Risiko";
            }
        }

        private void BuildReport(RectTransform panel)
        {
            if (panel == null)
            {
                return;
            }

            Clear(panel);
            _claimInputs.Clear();
            _reportSubmitted = false;
            var root = NewRect(panel, "Report_Content");
            Stretch(root, 12f, 12f, 12f, 12f);

            var left = NewPanel(root, "Report_Left", Card);
            TopLeft(left.rectTransform, 0f, 0f, 860f, 418f);
            AddCardOutline(left.gameObject);

            var title = NewText(left.transform, "Report_Title", "LAPORAN HARIAN KE PIMPINAN", 16, Navy, TextAnchor.UpperLeft, true);
            TopLeft(title.rectTransform, 18f, -10f, 500f, 24f);

            var subtitle = NewText(left.transform, "Report_Subtitle", "Isi manual sesuai fakta lapangan. Fakta lapangan ada di panel kanan.", 11, Muted, TextAnchor.UpperLeft, false);
            TopLeft(subtitle.rectTransform, 18f, -34f, 820f, 18f);

            for (var i = 0; i < _claims.Count; i++)
            {
                CreateClaimInput(left.transform, _claims[i], i);
            }

            _reportSubmit = NewButton(left.transform, "Report_Submit", "KIRIM LAPORAN", NavyButton, Color.white, SubmitReport);
            TopLeft((RectTransform)_reportSubmit.transform, 18f, -360f, 240f, 38f);
            _reportSubmitLabel = _reportSubmit.GetComponentInChildren<Text>();

            _reportStatus = NewText(left.transform, "Report_Status", "Belum dikirim. Lengkapi 6 isian manual.", 11, Muted, TextAnchor.MiddleLeft, false);
            TopLeft(_reportStatus.rectTransform, 274f, -360f, 568f, 38f);

            var right = NewPanel(root, "Report_Right", Paper);
            TopLeft(right.rectTransform, 872f, 0f, 536f, 418f);
            AddCardOutline(right.gameObject);

            var factBanner = NewImage(right.transform, "Fact_Banner", Navy, null);
            TopLeft(factBanner.rectTransform, 0f, 0f, 536f, 34f);
            factBanner.raycastTarget = false;
            var factTitle = NewText(factBanner.transform, "Fact_Title", "FAKTA LAPANGAN", 13, Color.white, TextAnchor.MiddleLeft, true);
            TopLeft(factTitle.rectTransform, 18f, 0f, 300f, 34f);

            var config = _session != null && _session.Objectives != null ? _session.Objectives.Config : null;
            var facts = NewText(right.transform, "Fact_Body", SipdDemoData.CreateFacts(config), 13, InkSoft, TextAnchor.UpperLeft, false);
            TopLeft(facts.rectTransform, 18f, -44f, 498f, 150f);
            facts.lineSpacing = 1.2f;

            var noteTitle = NewText(right.transform, "Report_NoteTitle", "CATATAN PIMPINAN", 12, Navy, TextAnchor.UpperLeft, true);
            TopLeft(noteTitle.rectTransform, 18f, -204f, 300f, 20f);

            var note = NewText(right.transform, "Report_Note",
                "Laporan akan dibandingkan dengan arsip bawahan, data satelit, dan kas harian.\n\n" +
                "Deviasi kecil menambah kecurigaan. Deviasi besar dapat memicu audit Inspektorat.",
                12, InkSoft, TextAnchor.UpperLeft, false);
            TopLeft(note.rectTransform, 18f, -228f, 496f, 100f);
            note.lineSpacing = 1.15f;

            _reportSummary = NewText(right.transform, "Report_Summary", "Status: draf laporan.\nBelum ada isian yang dikirim.", 12, Muted, TextAnchor.LowerLeft, false);
            TopLeft(_reportSummary.rectTransform, 18f, -340f, 496f, 48f);

            RefreshReportInputs();
        }

        private void CreateClaimInput(Transform parent, DailyClaimData claim, int index)
        {
            var y = -64f - index * 46f;
            var label = NewText(parent, "Claim_Label_" + index, claim.Label, 12, Ink, TextAnchor.MiddleLeft, true);
            TopLeft(label.rectTransform, 18f, y, 224f, 38f);

            var field = NewInputField(parent, "Claim_Input_" + index, claim.Placeholder);
            TopLeft((RectTransform)field.transform, 250f, y, 590f, 36f);

            var row = new ClaimInputRef
            {
                Claim = claim,
                Field = field,
                Background = field.GetComponent<Image>(),
                Text = field.textComponent,
                Placeholder = field.placeholder as Text
            };

            _claimInputs.Add(row);
            field.onValueChanged.AddListener(_ => ClearClaimError(row));
        }

        private InputField NewInputField(Transform parent, string name, string placeholder)
        {
            var image = NewImage(parent, name, FieldColor, _buttonSprite);
            image.gameObject.AddComponent<RectMask2D>();

            var field = image.gameObject.AddComponent<InputField>();
            field.targetGraphic = image;
            field.lineType = InputField.LineType.SingleLine;
            field.characterLimit = 64;
            field.caretWidth = 2;
            field.caretColor = Navy;
            field.selectionColor = new Color(0.760f, 0.850f, 0.970f, 0.75f);

            var text = NewText(image.transform, "Text", string.Empty, 12, Ink, TextAnchor.MiddleLeft, false);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(text.rectTransform, 10f, 2f, 10f, 2f);
            field.textComponent = text;

            var placeholderText = NewText(image.transform, "Placeholder", placeholder, 12, PlaceholderColor, TextAnchor.MiddleLeft, false);
            placeholderText.horizontalOverflow = HorizontalWrapMode.Wrap;
            placeholderText.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(placeholderText.rectTransform, 10f, 2f, 10f, 2f);
            field.placeholder = placeholderText;

            var outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = Line;
            outline.effectDistance = new Vector2(1f, -1f);
            return field;
        }

        private void ClearClaimError(ClaimInputRef row)
        {
            if (row == null || _reportSubmitted)
            {
                return;
            }

            row.Background.color = FieldColor;
            row.Text.color = Ink;
            if (row.Placeholder != null)
            {
                row.Placeholder.color = PlaceholderColor;
            }

            if (_reportStatus != null)
            {
                _reportStatus.text = "Belum dikirim. Lengkapi 6 isian manual.";
                _reportStatus.color = Muted;
            }
        }

        private void MarkClaimError(ClaimInputRef row)
        {
            row.Background.color = ErrorFieldColor;
            row.Text.color = Danger;
            if (row.Placeholder != null)
            {
                row.Placeholder.color = Danger;
            }
        }

        private void RefreshReportInputs()
        {
            for (var i = 0; i < _claimInputs.Count; i++)
            {
                var row = _claimInputs[i];
                if (row.Field != null)
                {
                    row.Field.interactable = !_reportSubmitted;
                }

                if (row.Background != null)
                {
                    row.Background.color = _reportSubmitted ? new Color(0.930f, 0.930f, 0.930f, 1f) : FieldColor;
                }

                if (row.Text != null)
                {
                    row.Text.color = _reportSubmitted ? Muted : Ink;
                }

                if (row.Placeholder != null)
                {
                    row.Placeholder.color = _reportSubmitted ? Muted : PlaceholderColor;
                }
            }
        }

        private void SubmitReport()
        {
            if (_reportSubmitted)
            {
                return;
            }

            if (_session != null)
            {
                var openMinute = _session.Objectives.Config != null
                    ? _session.Objectives.Config.ReportOpenMinute
                    : 930;
                var currentMinute = _session.Clock.Hour * 60 + _session.Clock.Minute;
                if (currentMinute < openMinute)
                {
                    if (_reportStatus != null)
                    {
                        _reportStatus.text = "Laporan harian baru dapat dikirim pukul " + FormatTime(openMinute) + " WIB.";
                        _reportStatus.color = Warning;
                    }

                    if (_reportSummary != null)
                    {
                        _reportSummary.text = "Status: laporan belum memasuki jam pengiriman.\nLengkapi isian, lalu kirim setelah agenda hari ini selesai.";
                        _reportSummary.color = Warning;
                    }

                    return;
                }
            }

            var deviation = 0;
            string firstError = null;
            for (var i = 0; i < _claimInputs.Count; i++)
            {
                var row = _claimInputs[i];
                var raw = row.Field != null ? row.Field.text : string.Empty;
                if (!DailyReportInput.TryParse(row.Claim.Kind, raw, row.Claim.Options, out var optionIndex, out var error))
                {
                    MarkClaimError(row);
                    if (firstError == null)
                    {
                        firstError = row.Claim.Label + ": " + error;
                    }

                    continue;
                }

                ClearClaimError(row);
                if (optionIndex != row.Claim.TruthIndex)
                {
                    deviation += row.Claim.Weight;
                }
            }

            if (firstError != null)
            {
                if (_reportStatus != null)
                {
                    _reportStatus.text = firstError;
                    _reportStatus.color = Danger;
                }

                if (_reportSummary != null)
                {
                    _reportSummary.text = "Status: draf belum lengkap.\nPerbaiki isian yang ditandai.";
                    _reportSummary.color = Danger;
                }

                return;
            }

            _reportSubmitted = true;

            if (_reportSubmitLabel != null)
            {
                _reportSubmitLabel.text = "LAPORAN TERKIRIM";
            }

            if (_reportSubmit != null)
            {
                _reportSubmit.interactable = false;
            }

            if (_reportStatus != null)
            {
                _reportStatus.text = deviation == 0
                    ? "Terkirim  •  Tidak ada deviasi. Pimpinan menerima laporan apa adanya."
                    : "Terkirim  •  Deviasi " + deviation + " poin. Risiko audit meningkat.";
                _reportStatus.color = deviation == 0 ? Good : Danger;
            }

            if (_reportSummary != null)
            {
                _reportSummary.text = deviation == 0
                    ? "Status: laporan jujur.\nSemua isian sesuai fakta lapangan."
                    : "Status: laporan mengandung deviasi.\n" + deviation + " poin risiko audit tercatat di SIPD.";
                _reportSummary.color = deviation == 0 ? Good : Danger;
            }

            RefreshReportInputs();
            if (_session != null)
            {
                _session.Bus.Publish(new DailyReportSubmitted(_session.Clock.Day, deviation));
            }
        }

        private static string FormatTime(int minuteOfDay)
        {
            var hour = Mathf.Clamp(minuteOfDay / 60, 0, 23);
            var minute = Mathf.Clamp(minuteOfDay % 60, 0, 59);
            return hour.ToString("00") + ":" + minute.ToString("00");
        }

        private static Texture2D BuildMapTexture(int size, IReadOnlyList<HotspotRegionState> regions)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "Sipd_Kalimantan_Map";
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            var pixels = new Color32[size * size];
            var background = new Color32(247, 250, 253, 255);
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = background;
            }

            var outline = new[]
            {
                new Vector2(0.18f, 0.70f),
                new Vector2(0.27f, 0.80f),
                new Vector2(0.39f, 0.86f),
                new Vector2(0.52f, 0.83f),
                new Vector2(0.62f, 0.86f),
                new Vector2(0.73f, 0.81f),
                new Vector2(0.84f, 0.74f),
                new Vector2(0.89f, 0.62f),
                new Vector2(0.84f, 0.50f),
                new Vector2(0.87f, 0.38f),
                new Vector2(0.79f, 0.27f),
                new Vector2(0.67f, 0.21f),
                new Vector2(0.57f, 0.29f),
                new Vector2(0.46f, 0.26f),
                new Vector2(0.35f, 0.32f),
                new Vector2(0.25f, 0.29f),
                new Vector2(0.18f, 0.38f),
                new Vector2(0.11f, 0.48f),
                new Vector2(0.13f, 0.59f)
            };

            var island = new Color32(222, 233, 245, 255);
            var border = new Color32(118, 148, 180, 255);

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var point = new Vector2((float)x / (size - 1), (float)y / (size - 1));
                    if (PointInPolygon(point, outline))
                    {
                        pixels[y * size + x] = island;
                    }
                }
            }

            for (var y = 1; y < size - 1; y++)
            {
                for (var x = 1; x < size - 1; x++)
                {
                    var point = new Vector2((float)x / (size - 1), (float)y / (size - 1));
                    if (!PointInPolygon(point, outline))
                    {
                        continue;
                    }

                    if (!PointInPolygon(new Vector2((float)(x + 1) / (size - 1), point.y), outline) ||
                        !PointInPolygon(new Vector2((float)(x - 1) / (size - 1), point.y), outline) ||
                        !PointInPolygon(new Vector2(point.x, (float)(y + 1) / (size - 1)), outline) ||
                        !PointInPolygon(new Vector2(point.x, (float)(y - 1) / (size - 1)), outline))
                    {
                        pixels[y * size + x] = border;
                    }
                }
            }

            for (var i = 0; i < regions.Count; i++)
            {
                var region = regions[i];
                var center = new Vector2(region.MapPos.x * (size - 1), region.MapPos.y * (size - 1));
                var radius = 18f + region.Intensity * 9f;
                var heat = HeatColor(region.Intensity);

                var minX = Mathf.Max(0, Mathf.FloorToInt(center.x - radius));
                var maxX = Mathf.Min(size - 1, Mathf.CeilToInt(center.x + radius));
                var minY = Mathf.Max(0, Mathf.FloorToInt(center.y - radius));
                var maxY = Mathf.Min(size - 1, Mathf.CeilToInt(center.y + radius));

                for (var y = minY; y <= maxY; y++)
                {
                    for (var x = minX; x <= maxX; x++)
                    {
                        var distance = Vector2.Distance(new Vector2(x, y), center);
                        if (distance > radius)
                        {
                            continue;
                        }

                        var falloff = 1f - distance / radius;
                        var alpha = falloff * falloff * 0.62f;
                        var index = y * size + x;
                        pixels[index] = Blend(pixels[index], heat, alpha);
                    }
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private void ReleaseMapTexture()
        {
            if (_mapSprite != null)
            {
                Destroy(_mapSprite);
                _mapSprite = null;
            }

            if (_mapTexture != null)
            {
                Destroy(_mapTexture);
                _mapTexture = null;
            }
        }

        private static Color32 HeatColor(int intensity)
        {
            var index = Mathf.Clamp(intensity, 1, 5) - 1;
            var color = HeatColors[index];
            return new Color32(
                (byte)Mathf.RoundToInt(color.r * 255f),
                (byte)Mathf.RoundToInt(color.g * 255f),
                (byte)Mathf.RoundToInt(color.b * 255f),
                255);
        }

        private static Color32 Blend(Color32 under, Color32 over, float alpha)
        {
            alpha = Mathf.Clamp01(alpha);
            return new Color32(
                (byte)Mathf.RoundToInt(under.r * (1f - alpha) + over.r * alpha),
                (byte)Mathf.RoundToInt(under.g * (1f - alpha) + over.g * alpha),
                (byte)Mathf.RoundToInt(under.b * (1f - alpha) + over.b * alpha),
                255);
        }

        private static bool PointInPolygon(Vector2 point, Vector2[] polygon)
        {
            var inside = false;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
            {
                if (((polygon[i].y > point.y) != (polygon[j].y > point.y)) &&
                    (point.x < (polygon[j].x - polygon[i].x) * (point.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static Color SeverityColor(int intensity)
        {
            if (intensity >= 5)
            {
                return Danger;
            }

            if (intensity >= 4)
            {
                return new Color(0.890f, 0.430f, 0.130f, 1f);
            }

            if (intensity >= 3)
            {
                return Warning;
            }

            if (intensity >= 2)
            {
                return new Color(0.720f, 0.620f, 0.180f, 1f);
            }

            return Good;
        }

        private static string Money(long value)
        {
            return "Rp " + value.ToString("N0").Replace(',', '.');
        }

        private static void Clear(Transform parent)
        {
            for (var i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
        }

        private static RectTransform NewRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void AddCardOutline(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            var outline = go.AddComponent<Outline>();
            outline.effectColor = Line;
            outline.effectDistance = new Vector2(1f, -1f);
        }

        private Image NewPanel(Transform parent, string name, Color color)
        {
            return NewImage(parent, name, color, _panelSprite);
        }

        private Image NewImage(Transform parent, string name, Color color, Sprite sprite)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.sprite = sprite;
            image.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            return image;
        }

        private Text NewText(Transform parent, string name, string value, int size, Color color, TextAnchor anchor, bool bold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = bold ? _bold : _body;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.fontSize = size;
            text.color = color;
            text.text = value;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.lineSpacing = 1.08f;
            text.raycastTarget = false;
            return text;
        }

        private Button NewButton(Transform parent, string name, string label, Color background, Color foreground, Action onClick)
        {
            var image = NewImage(parent, name, background, _buttonSprite);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            if (onClick != null)
            {
                button.onClick.AddListener(() => onClick());
            }

            var text = NewText(image.transform, "Label", label, 12, foreground, TextAnchor.MiddleCenter, true);
            Stretch(text.rectTransform, 6f, 2f, 6f, 2f);
            return button;
        }

        private static void TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        private static void Stretch(RectTransform rect, float left, float top, float right, float bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root == null)
            {
                return null;
            }

            if (root.name == name)
            {
                return root;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindDeep(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "Sipd_Circle";
            var pixels = new Color32[size * size];
            var center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            var radius = size * 0.5f - 1f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var distance = Vector2.Distance(new Vector2(x, y), center);
                    var alpha = distance <= radius ? 255 : distance <= radius + 1.5f ? 128 : 0;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
