using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    internal sealed class OfficeHudStampBadge
    {
        private readonly Image _fill;
        private readonly Outline _outline;
        private readonly Text _label;

        public OfficeHudStampBadge(Image fill, Outline outline, Text label)
        {
            _fill = fill;
            _outline = outline;
            _label = label;
        }

        public void Set(string text, Color color)
        {
            if (_label != null)
            {
                _label.text = text;
                _label.color = color;
            }

            if (_fill != null)
            {
                _fill.color = new Color(color.r, color.g, color.b, 0.14f);
            }

            if (_outline != null)
            {
                _outline.effectColor = new Color(color.r, color.g, color.b, 0.94f);
            }
        }
    }

    internal sealed class OfficeHudPaperRefs
    {
        public Text DateLabel;
        public Text DayBadge;
        public Text TimeLabel;
        public Text CorruptionValue;
        public RectTransform CorruptionFill;
        public OfficeHudStampBadge CorruptionStamp;
        public Text SuspicionValue;
        public RectTransform SuspicionFill;
        public OfficeHudStampBadge SuspicionStamp;
        public Text InvestigationWarning;
        public Text BudgetValue;
        public GameObject SeatedControlsBar;
        public GameObject StandingControlsBar;
        public float MeterTrackWidth;
    }

    internal static class OfficeHudPaperTheme
    {
        // Warm smoked aged-paper palette harmonized with the dim amber-lit office
        public static readonly Color PaperAgedMemo = new Color(0.768f, 0.714f, 0.612f, 0.95f);
        public static readonly Color PaperAgedManila = new Color(0.730f, 0.668f, 0.556f, 0.95f);
        public static readonly Color PaperAgedStub = new Color(0.706f, 0.643f, 0.533f, 0.95f);
        public static readonly Color PaperWell = new Color(0.565f, 0.510f, 0.416f, 1f);
        public static readonly Color ClipMetal = new Color(0.135f, 0.122f, 0.106f, 1f);
        public static readonly Color ClipHighlight = new Color(0.355f, 0.325f, 0.278f, 1f);
        public static readonly Color InkDark = new Color(0.095f, 0.078f, 0.062f, 1f);
        public static readonly Color InkMuted = new Color(0.275f, 0.235f, 0.184f, 1f);
        public static readonly Color InkBorder = new Color(0.145f, 0.118f, 0.086f, 0.92f);
        public static readonly Color InkRule = new Color(0.165f, 0.135f, 0.098f, 0.56f);
        public static readonly Color PaperShadow = new Color(0.025f, 0.018f, 0.012f, 0.62f);
        public static readonly Color MarginCrimson = new Color(0.610f, 0.145f, 0.118f, 0.52f);
        public static readonly Color StampNavy = new Color(0.095f, 0.200f, 0.325f, 1f);
        public static readonly Color StampGreen = new Color(0.090f, 0.305f, 0.175f, 1f);
        public static readonly Color StampOchre = new Color(0.590f, 0.305f, 0.020f, 1f);
        public static readonly Color StampRed = new Color(0.590f, 0.095f, 0.082f, 1f);
        public static readonly Color FillOchre = new Color(0.645f, 0.345f, 0.035f, 1f);
        public static readonly Color FillRed = new Color(0.625f, 0.115f, 0.095f, 1f);
        public static readonly Color ClockCream = new Color(0.910f, 0.865f, 0.770f, 1f);
        public static readonly Color FloatingIvory = new Color(0.945f, 0.905f, 0.825f, 0.96f);
        public static readonly Color FloatingMuted = new Color(0.835f, 0.785f, 0.690f, 0.94f);
        public static readonly Color PromptBrass = new Color(0.840f, 0.675f, 0.380f, 0.90f);
        public static readonly Color KeycapBg = new Color(0.105f, 0.092f, 0.076f, 0.93f);

        private const float AuditTrackWidth = 266f;
        private const float AuditTrackHeight = 12f;
        private const int AuditSegments = 10;

        private static readonly string[] LegacyPanels =
        {
            "Date_Time_Panel",
            "Objective_Panel",
            "Corruption_Panel",
            "Suspicion_Panel",
            "Budget_Panel",
            "Controls_Panel"
        };

        private static Texture2D _paperTexture;
        private static Sprite _paperSprite;

        public static OfficeHudPaperRefs ResetAndBuild(Transform hudRoot)
        {
            var refs = new OfficeHudPaperRefs
            {
                MeterTrackWidth = AuditTrackWidth
            };

            if (hudRoot == null)
            {
                return refs;
            }

            var initialBudget = ReadLegacyText(hudRoot, "Budget_Value", "Rp 310.000.000");
            ResolveFonts(hudRoot, out var mono, out var monoBold, out var serifBold);

            // Hide all 6 legacy corner cards cleanly
            for (var i = 0; i < LegacyPanels.Length; i++)
            {
                var legacy = FindDeep(hudRoot, LegacyPanels[i]);
                if (legacy != null)
                {
                    legacy.gameObject.SetActive(false);
                }
            }

            var oldRoot = hudRoot.Find("Hud_PaperRoot");
            if (oldRoot != null)
            {
                oldRoot.gameObject.SetActive(false);
                Object.Destroy(oldRoot.gameObject);
            }

            var paperSprite = GetOrCreateAgedPaperSprite();

            var paperRoot = new GameObject("Hud_PaperRoot", typeof(RectTransform));
            var rootRect = (RectTransform)paperRoot.transform;
            rootRect.SetParent(hudRoot, false);
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.pivot = new Vector2(0.5f, 0.5f);
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
            rootRect.SetAsFirstSibling();

            // 1) Top-Left: Compact Aged Desk Calendar / Punch-Clock Slip (clean & spacious; briefing is via Bu Ratna)
            BuildDateClockCard(rootRect, paperSprite, monoBold, serifBold, refs);

            // 2) Top-Right: Compact Aged Manila Audit & Inspector Slip
            BuildAuditDossierSlip(rootRect, paperSprite, monoBold, refs);

            // 3) Bottom-Left: Aged Perforated Treasury Cash Stub
            BuildCashVoucherStub(rootRect, paperSprite, monoBold, initialBudget, refs);

            // 4) Bottom-Right: Dynamic Zero-Box Floating Keycaps (Seated shows [C] Berdiri; Standing shows [WASD] Jalan & [E] Duduk)
            BuildDynamicFloatingControls(rootRect, mono, monoBold, refs);

            // 5) Center-Bottom: Borderless Floating Interact Prompt
            RestyleInteractPrompt(hudRoot, monoBold);

            UpdateCorruptionStamp(refs.CorruptionStamp, 0);
            UpdateSuspicionStamp(refs.SuspicionStamp, 0);
            SetPostureHints(refs, true);

            return refs;
        }

        public static void SetPostureHints(OfficeHudPaperRefs refs, bool seated)
        {
            if (refs == null)
            {
                return;
            }

            if (refs.SeatedControlsBar != null)
            {
                refs.SeatedControlsBar.SetActive(seated);
            }

            if (refs.StandingControlsBar != null)
            {
                refs.StandingControlsBar.SetActive(!seated);
            }
        }

        public static void UpdateCorruptionStamp(OfficeHudStampBadge badge, int corruption)
        {
            if (badge == null)
            {
                return;
            }

            if (corruption >= 60)
            {
                badge.Set("TEMUAN", StampRed);
            }
            else if (corruption >= 30)
            {
                badge.Set("RAWAN", StampOchre);
            }
            else
            {
                badge.Set("TERTIB", StampNavy);
            }
        }

        public static void UpdateSuspicionStamp(OfficeHudStampBadge badge, int suspicion)
        {
            if (badge == null)
            {
                return;
            }

            if (suspicion >= 70)
            {
                badge.Set("SIAGA", StampRed);
            }
            else if (suspicion >= 35)
            {
                badge.Set("WASPADA", StampOchre);
            }
            else
            {
                badge.Set("AMAN", StampGreen);
            }
        }

        public static Sprite GetOrCreateAgedPaperSprite()
        {
            if (_paperSprite != null)
            {
                return _paperSprite;
            }

            const int size = 256;
            _paperTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            _paperTexture.name = "Hud_AgedPaper";
            _paperTexture.wrapMode = TextureWrapMode.Clamp;
            _paperTexture.filterMode = FilterMode.Bilinear;

            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                var ny = (y / (float)(size - 1)) * 2f - 1f;
                var laid = (y % 5 == 0) ? -4 : 0;
                for (var x = 0; x < size; x++)
                {
                    var nx = (x / (float)(size - 1)) * 2f - 1f;

                    var edgeDist = Mathf.Max(Mathf.Abs(nx), Mathf.Abs(ny));
                    var vignette = Mathf.Pow(Mathf.Clamp01((edgeDist - 0.52f) / 0.48f), 1.6f) * 34f;
                    var blotch = Mathf.Sin(nx * 4.3f + ny * 2.1f) * Mathf.Cos(ny * 3.7f - nx * 1.9f) * 6f;

                    var hash = (uint)(x * 374761393 + y * 668265263);
                    hash = (hash ^ (hash >> 13)) * 1274126177u;
                    var grain = (int)((hash >> 24) & 15) - 7;

                    var rim = (x == 0 || y == 0 || x == size - 1 || y == size - 1) ? -22 : 0;
                    var baseShade = 248f - vignette + blotch + laid + grain * 0.55f + rim;

                    var r = (byte)Mathf.Clamp(Mathf.RoundToInt(baseShade), 175, 255);
                    var g = (byte)Mathf.Clamp(Mathf.RoundToInt(baseShade - 4f - vignette * 0.12f), 165, 252);
                    var b = (byte)Mathf.Clamp(Mathf.RoundToInt(baseShade - 11f - vignette * 0.24f), 148, 244);
                    pixels[y * size + x] = new Color32(r, g, b, 255);
                }
            }

            _paperTexture.SetPixels32(pixels);
            _paperTexture.Apply(false, false);
            _paperSprite = Sprite.Create(_paperTexture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _paperSprite;
        }

        private static void BuildDateClockCard(
            RectTransform root,
            Sprite paperSprite,
            Font monoBold,
            Font serifBold,
            OfficeHudPaperRefs refs)
        {
            var card = CreatePaperCard(
                root,
                "Paper_DateCard",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(26f, -26f),
                new Vector2(364f, 68f),
                PaperAgedMemo,
                paperSprite,
                -0.7f);

            // Metallic binder clip gripping top edge
            var clipBase = AddSolid(card, "Clip_Base", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(72f, 11f), ClipMetal);
            AddSolid(clipBase, "Clip_Highlight", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -2f), new Vector2(-10f, 2f), ClipHighlight);
            AddSolid(card, "Clip_TopLip", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, 5f), new Vector2(34f, 5f), ClipMetal);

            // Left crimson margin rule
            AddSolid(card, "Margin_Crimson", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(2f, 0f), MarginCrimson);

            // Day + Date (left) & Recessed Ink Clock Block (right)
            refs.DayBadge = AddText(card, "Day_Badge", "HARI 1 / 5  \u2022  POSKO BTT", monoBold, 11, StampNavy, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -12f), new Vector2(226f, 16f));
            refs.DateLabel = AddText(card, "Date_Label", "Senin, 14 Juli 2025", serifBold, 19, InkDark, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -29f), new Vector2(236f, 26f));

            var clockBox = AddSolid(card, "Clock_StampBox", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(86f, 34f), InkDark);
            refs.TimeLabel = AddText(clockBox, "Time_Label", "09:00", monoBold, 17, ClockCream, TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            // Bottom double letterhead rule
            AddSolid(card, "Kop_RuleThick", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(4f, 6f), new Vector2(-28f, 2f), InkDark);
            AddSolid(card, "Kop_RuleThin", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(4f, 3f), new Vector2(-28f, 1f), InkRule);
        }

        private static void BuildAuditDossierSlip(
            RectTransform root,
            Sprite paperSprite,
            Font monoBold,
            OfficeHudPaperRefs refs)
        {
            var card = CreatePaperCard(
                root,
                "Paper_AuditSlip",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-26f, -26f),
                new Vector2(304f, 138f),
                PaperAgedManila,
                paperSprite,
                0.7f);

            AddSolid(card, "Spine_Bpk", new Vector2(0f, 0.5f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(6f, 0f), FillOchre);
            AddSolid(card, "Spine_Insp", new Vector2(0f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(6f, 0f), FillRed);

            AddText(card, "Bpk_Label", "AUDIT BPK", monoBold, 12, InkDark, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -12f), new Vector2(124f, 20f));
            refs.CorruptionStamp = CreateStampBadge(card, "Bpk_Stamp", new Vector2(-64f, -12f), new Vector2(66f, 19f), -3.2f, monoBold, 10);
            refs.CorruptionValue = AddText(card, "Bpk_Value", "0%", monoBold, 16, InkDark, TextAnchor.MiddleRight, FontStyle.Bold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -11f), new Vector2(44f, 22f));
            refs.CorruptionFill = BuildSegmentedBar(card, "Bpk", 20f, -38f, FillOchre, false);

            AddSolid(card, "Audit_MidRule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(2f, -58f), new Vector2(-34f, 1f), InkRule);

            AddText(card, "Insp_Label", "INSPEKTORAT", monoBold, 12, InkDark, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -66f), new Vector2(124f, 20f));
            refs.SuspicionStamp = CreateStampBadge(card, "Insp_Stamp", new Vector2(-64f, -66f), new Vector2(66f, 19f), -2.2f, monoBold, 10);
            refs.SuspicionValue = AddText(card, "Insp_Value", "0%", monoBold, 16, InkDark, TextAnchor.MiddleRight, FontStyle.Bold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -65f), new Vector2(44f, 22f));
            refs.SuspicionFill = BuildSegmentedBar(card, "Insp", 20f, -92f, FillRed, true);

            refs.InvestigationWarning = AddText(card, "Insp_Warning", "AMBANG PENYELIDIKAN  |  70%", monoBold, 11, InkMuted, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(20f, 9f), new Vector2(-34f, 18f));
        }

        private static RectTransform BuildSegmentedBar(
            RectTransform parent,
            string prefix,
            float leftX,
            float topY,
            Color fillColor,
            bool withThresholdPin)
        {
            var well = AddSolid(parent, prefix + "_Well", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(leftX, topY), new Vector2(AuditTrackWidth, AuditTrackHeight), PaperWell);
            var wellOutline = well.gameObject.AddComponent<Outline>();
            wellOutline.effectColor = new Color(InkBorder.r, InkBorder.g, InkBorder.b, 0.58f);
            wellOutline.effectDistance = new Vector2(1f, -1f);
            wellOutline.useGraphicAlpha = true;

            var fill = AddSolid(parent, prefix + "_Fill", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(leftX, topY), new Vector2(0f, AuditTrackHeight), fillColor);

            for (var i = 1; i < AuditSegments; i++)
            {
                var x = leftX + AuditTrackWidth * (i / (float)AuditSegments);
                AddSolid(parent, prefix + "_Cut_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(x, topY), new Vector2(2f, AuditTrackHeight), PaperAgedManila);
            }

            if (withThresholdPin)
            {
                var pinX = leftX + AuditTrackWidth * 0.70f;
                AddSolid(parent, prefix + "_Pin", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(pinX, topY + 3f), new Vector2(2.5f, AuditTrackHeight + 6f), StampRed);
            }

            return fill;
        }

        private static void BuildCashVoucherStub(
            RectTransform root,
            Sprite paperSprite,
            Font monoBold,
            string initialBudget,
            OfficeHudPaperRefs refs)
        {
            var card = CreatePaperCard(
                root,
                "Paper_CashStub",
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(26f, 24f),
                new Vector2(280f, 60f),
                PaperAgedStub,
                paperSprite,
                -0.9f);

            AddSolid(card, "Stub_Spine", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(6f, 0f), StampGreen);
            AddDashedLine(card, "Stub_Perf", 16f, -22f, 250f, 22, InkRule);

            AddText(card, "Stub_Label", "KAS BTT  \u2022  TAHAP 1", monoBold, 11, InkMuted, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -4f), new Vector2(236f, 16f));
            refs.BudgetValue = AddText(card, "Stub_Value", initialBudget, monoBold, 19, InkDark, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 7f), new Vector2(204f, 26f));

            var stamp = CreateStampBadge(card, "Stub_Stamp", new Vector2(-10f, -28f), new Vector2(54f, 19f), -7f, monoBold, 10);
            stamp.Set("BTT-1", new Color(StampNavy.r, StampNavy.g, StampNavy.b, 0.85f));
        }

        private static void BuildDynamicFloatingControls(
            RectTransform root,
            Font mono,
            Font monoBold,
            OfficeHudPaperRefs refs)
        {
            // Seated bar: prominently includes [C] Berdiri so the player knows how to stand up
            var seatedGo = new GameObject("Paper_ControlsSeated", typeof(RectTransform));
            var seatedRect = (RectTransform)seatedGo.transform;
            seatedRect.SetParent(root, false);
            seatedRect.anchorMin = new Vector2(1f, 0f);
            seatedRect.anchorMax = new Vector2(1f, 0f);
            seatedRect.pivot = new Vector2(1f, 0f);
            seatedRect.anchoredPosition = new Vector2(-26f, 24f);
            seatedRect.sizeDelta = new Vector2(640f, 28f);

            var c = 0f;
            c = AddFloatingHintItem(seatedRect, "S_Close", "TAB/ESC", "Tutup", c, 70f, 48f, mono, monoBold, false);
            c = AddFloatingHintItem(seatedRect, "S_Use", "E", "Periksa", c + 14f, 24f, 60f, mono, monoBold, false);
            c = AddFloatingHintItem(seatedRect, "S_Look", "MOUSE", "Lihat", c + 14f, 52f, 44f, mono, monoBold, false);
            AddFloatingHintItem(seatedRect, "S_Stand", "C", "Berdiri (lihat kursi)", c + 16f, 24f, 152f, mono, monoBold, true);
            refs.SeatedControlsBar = seatedGo;

            // Standing bar: shows [WASD] Jalan & [E] Duduk / Bicara
            var standGo = new GameObject("Paper_ControlsStanding", typeof(RectTransform));
            var standRect = (RectTransform)standGo.transform;
            standRect.SetParent(root, false);
            standRect.anchorMin = new Vector2(1f, 0f);
            standRect.anchorMax = new Vector2(1f, 0f);
            standRect.pivot = new Vector2(1f, 0f);
            standRect.anchoredPosition = new Vector2(-26f, 24f);
            standRect.sizeDelta = new Vector2(560f, 28f);

            var s = 0f;
            s = AddFloatingHintItem(standRect, "W_Close", "ESC", "Tutup", s, 40f, 48f, mono, monoBold, false);
            s = AddFloatingHintItem(standRect, "W_Sit", "E", "Duduk / Bicara", s + 14f, 24f, 114f, mono, monoBold, true);
            s = AddFloatingHintItem(standRect, "W_Look", "MOUSE", "Lihat", s + 14f, 52f, 44f, mono, monoBold, false);
            AddFloatingHintItem(standRect, "W_Walk", "WASD", "Jalan", s + 16f, 46f, 46f, mono, monoBold, false);
            refs.StandingControlsBar = standGo;
        }

        private static float AddFloatingHintItem(
            RectTransform parent,
            string prefix,
            string keyLabel,
            string verbLabel,
            float rightOffset,
            float keyWidth,
            float verbWidth,
            Font mono,
            Font monoBold,
            bool highlightKey)
        {
            var verb = AddText(
                parent,
                prefix + "_Verb",
                verbLabel,
                mono,
                12,
                highlightKey ? FloatingIvory : FloatingMuted,
                TextAnchor.MiddleLeft,
                highlightKey ? FontStyle.Bold : FontStyle.Normal,
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(-rightOffset, 0f),
                new Vector2(verbWidth, 22f));
            AddReadabilityShadow(verb.gameObject);

            var keyRight = rightOffset + verbWidth + 6f;
            var keyBox = AddSolid(
                parent,
                prefix + "_Key",
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(-keyRight, 0f),
                new Vector2(keyWidth, 22f),
                KeycapBg);
            var outline = keyBox.gameObject.AddComponent<Outline>();
            outline.effectColor = highlightKey
                ? PromptBrass
                : new Color(FloatingIvory.r, FloatingIvory.g, FloatingIvory.b, 0.72f);
            outline.effectDistance = new Vector2(1.25f, -1.25f);
            outline.useGraphicAlpha = true;

            AddText(
                keyBox,
                "Label",
                keyLabel,
                monoBold,
                11,
                highlightKey ? PromptBrass : FloatingIvory,
                TextAnchor.MiddleCenter,
                FontStyle.Bold,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);

            return keyRight + keyWidth;
        }

        private static void RestyleInteractPrompt(Transform hudRoot, Font monoBold)
        {
            var prompt = FindDeep(hudRoot, "Interact_Prompt") as RectTransform;
            if (prompt == null)
            {
                return;
            }

            prompt.anchoredPosition = new Vector2(0f, 88f);
            prompt.sizeDelta = new Vector2(300f, 32f);

            var img = prompt.GetComponent<Image>();
            if (img != null)
            {
                img.enabled = false;
            }

            ClearEffects(prompt.gameObject);

            var oldAccent = prompt.Find("Prompt_Accent");
            if (oldAccent != null)
            {
                oldAccent.gameObject.SetActive(false);
            }

            var rule = prompt.Find("Prompt_Underline") as RectTransform;
            if (rule == null)
            {
                rule = AddSolid(prompt, "Prompt_Underline", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 1f), new Vector2(148f, 1.5f), PromptBrass);
            }

            rule.gameObject.SetActive(true);

            var promptText = FindDeep(prompt, "Prompt_Text")?.GetComponent<Text>();
            if (promptText != null)
            {
                promptText.font = monoBold;
                promptText.fontSize = 15;
                promptText.fontStyle = FontStyle.Bold;
                promptText.color = FloatingIvory;
                promptText.alignment = TextAnchor.MiddleCenter;
                promptText.resizeTextForBestFit = false;
                ClearEffects(promptText.gameObject);
                var outline = promptText.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.03f, 0.025f, 0.02f, 0.85f);
                outline.effectDistance = new Vector2(1f, -1f);
                outline.useGraphicAlpha = true;
                AddReadabilityShadow(promptText.gameObject);
            }
        }

        private static RectTransform CreatePaperCard(
            RectTransform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 pos,
            Vector2 size,
            Color paperColor,
            Sprite paperSprite,
            float rotationZ)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            rect.localRotation = Quaternion.Euler(0f, 0f, rotationZ);

            var img = go.GetComponent<Image>();
            img.sprite = paperSprite;
            img.type = Image.Type.Simple;
            img.color = paperColor;
            img.raycastTarget = false;

            var outline = go.AddComponent<Outline>();
            outline.effectColor = InkBorder;
            outline.effectDistance = new Vector2(1.25f, -1.25f);
            outline.useGraphicAlpha = true;

            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = PaperShadow;
            shadow.effectDistance = new Vector2(4f, -5f);
            shadow.useGraphicAlpha = false;

            return rect;
        }

        private static OfficeHudStampBadge CreateStampBadge(
            RectTransform parent,
            string name,
            Vector2 topRightOffset,
            Vector2 size,
            float rotationZ,
            Font font,
            int fontSize)
        {
            var rect = AddSolid(parent, name, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), topRightOffset, size, new Color(StampNavy.r, StampNavy.g, StampNavy.b, 0.14f));
            rect.localRotation = Quaternion.Euler(0f, 0f, rotationZ);

            var outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = StampNavy;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;

            var label = AddText(rect, "Label", string.Empty, font, fontSize, StampNavy, TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            return new OfficeHudStampBadge(rect.GetComponent<Image>(), outline, label);
        }

        private static void AddDashedLine(RectTransform parent, string prefix, float startX, float topY, float width, int dashes, Color color)
        {
            var stride = width / dashes;
            var dashWidth = Mathf.Max(2f, stride * 0.50f);
            for (var i = 0; i < dashes; i++)
            {
                AddSolid(parent, prefix + "_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(startX + i * stride, topY), new Vector2(dashWidth, 1f), color);
            }
        }

        private static RectTransform AddSolid(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 pos,
            Vector2 size,
            Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            var img = go.GetComponent<Image>();
            img.sprite = null;
            img.type = Image.Type.Simple;
            img.color = color;
            img.raycastTarget = false;
            return rect;
        }

        private static Text AddText(
            Transform parent,
            string name,
            string content,
            Font font,
            int size,
            Color color,
            TextAnchor anchor,
            FontStyle style,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 pos,
            Vector2 rectSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = rectSize;

            var text = go.GetComponent<Text>();
            text.text = content;
            if (font != null)
            {
                text.font = font;
            }

            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = anchor;
            text.resizeTextForBestFit = false;
            text.raycastTarget = false;
            return text;
        }

        private static void AddReadabilityShadow(GameObject go)
        {
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.02f, 0.015f, 0.01f, 0.95f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            shadow.useGraphicAlpha = true;
        }

        private static void ClearEffects(GameObject target)
        {
            var effects = target.GetComponents<Shadow>();
            for (var i = 0; i < effects.Length; i++)
            {
                effects[i].enabled = false;
                Object.Destroy(effects[i]);
            }
        }

        private static string ReadLegacyText(Transform root, string objectName, string fallback)
        {
            var found = FindDeep(root, objectName)?.GetComponent<Text>();
            return found != null && !string.IsNullOrWhiteSpace(found.text) ? found.text : fallback;
        }

        public static void ResolveFonts(Transform root, out Font mono, out Font monoBold, out Font serifBold)
        {
            mono = null;
            monoBold = null;
            serifBold = null;

            var loaded = Resources.FindObjectsOfTypeAll<Font>();
            for (var i = 0; i < loaded.Length; i++)
            {
                var font = loaded[i];
                if (font == null)
                {
                    continue;
                }

                if (font.name == "CourierPrime-Regular")
                {
                    mono = font;
                }
                else if (font.name == "CourierPrime-Bold")
                {
                    monoBold = font;
                }
                else if (font.name == "CrimsonText-SemiBold")
                {
                    serifBold = font;
                }
                else if (serifBold == null && font.name == "CrimsonText-Regular")
                {
                    serifBold = font;
                }
            }

            var existingTime = root != null ? FindDeep(root, "Time_Label")?.GetComponent<Text>() : null;
            var existingDate = root != null ? FindDeep(root, "Date_Label")?.GetComponent<Text>() : null;
            var fallback = existingTime != null && existingTime.font != null
                ? existingTime.font
                : existingDate != null && existingDate.font != null
                    ? existingDate.font
                    : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (monoBold == null)
            {
                monoBold = existingTime != null && existingTime.font != null ? existingTime.font : fallback;
            }

            if (mono == null)
            {
                mono = monoBold;
            }

            if (serifBold == null)
            {
                serifBold = existingDate != null && existingDate.font != null ? existingDate.font : monoBold;
            }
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
    }
}
