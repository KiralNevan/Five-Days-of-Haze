using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    internal static class OfficePhoneTheme
    {
        public static readonly Color CasingDark = new Color(0.114f, 0.100f, 0.086f, 0.98f);
        public static readonly Color FaceplateDark = new Color(0.075f, 0.066f, 0.056f, 1f);
        public static readonly Color FooterDark = new Color(0.082f, 0.072f, 0.062f, 1f);
        public static readonly Color CasingBorder = new Color(0.320f, 0.270f, 0.210f, 0.95f);
        public static readonly Color BrassTrim = new Color(0.690f, 0.540f, 0.300f, 0.85f);
        public static readonly Color BrassMuted = new Color(0.450f, 0.370f, 0.260f, 0.55f);
        public static readonly Color LcdWell = new Color(0.040f, 0.036f, 0.028f, 1f);
        public static readonly Color LcdAmber = new Color(0.925f, 0.725f, 0.310f, 1f);
        public static readonly Color TextIvory = new Color(0.950f, 0.915f, 0.835f, 1f);
        public static readonly Color TextMuted = new Color(0.730f, 0.675f, 0.575f, 1f);
        public static readonly Color MemoPaper = new Color(0.790f, 0.736f, 0.630f, 1f);
        public static readonly Color MemoInk = new Color(0.105f, 0.086f, 0.068f, 1f);
        public static readonly Color KeySurface = new Color(0.155f, 0.138f, 0.118f, 1f);
        public static readonly Color KeyHover = new Color(0.215f, 0.190f, 0.160f, 1f);
        public static readonly Color KeyPressed = new Color(0.120f, 0.105f, 0.090f, 1f);
        public static readonly Color KeyBorder = new Color(0.350f, 0.295f, 0.230f, 0.90f);
        public static readonly Color ActiveDot = new Color(0.230f, 0.740f, 0.440f, 1f);
        public static readonly Color ActiveSub = new Color(0.470f, 0.840f, 0.610f, 1f);
        public static readonly Color IdleDot = new Color(0.840f, 0.630f, 0.240f, 1f);
        public static readonly Color IdleSub = new Color(0.780f, 0.700f, 0.550f, 1f);

        private const float PanelWidth = 764f;
        public const float ActiveHeight = 616f;
        public const float IdleHeight = 386f;

        private static readonly Color[] ChoiceAccents =
        {
            new Color(0.240f, 0.580f, 0.360f, 1f),
            new Color(0.780f, 0.520f, 0.160f, 1f),
            new Color(0.740f, 0.220f, 0.190f, 1f)
        };

        public static void Apply(
            Transform phoneCanvasRoot,
            Button[] choiceButtons,
            Text[] choiceLabels,
            Text[] choiceSubLabels,
            Text[] choiceNumberLabels)
        {
            if (phoneCanvasRoot == null)
            {
                return;
            }

            OfficeHudPaperTheme.ResolveFonts(phoneCanvasRoot, out var mono, out var monoBold, out var serifBold);
            var paperSprite = OfficeHudPaperTheme.GetOrCreateAgedPaperSprite();

            // Dark smoky desk backdrop
            var dim = phoneCanvasRoot.Find("Phone_Dim")?.GetComponent<Image>();
            if (dim != null)
            {
                dim.color = new Color(0.025f, 0.020f, 0.016f, 0.84f);
            }

            var shadow = phoneCanvasRoot.Find("Phone_Shadow") as RectTransform;
            if (shadow != null)
            {
                shadow.anchoredPosition = new Vector2(8f, -10f);
                shadow.sizeDelta = new Vector2(PanelWidth, ActiveHeight);
                var img = shadow.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = null;
                    img.color = new Color(0.01f, 0.008f, 0.006f, 0.68f);
                }
            }

            var panel = phoneCanvasRoot.Find("Phone_Panel") as RectTransform;
            if (panel == null)
            {
                return;
            }

            panel.anchoredPosition = Vector2.zero;
            panel.sizeDelta = new Vector2(PanelWidth, ActiveHeight);

            var panelImg = panel.GetComponent<Image>();
            if (panelImg != null)
            {
                panelImg.sprite = null;
                panelImg.type = Image.Type.Simple;
                panelImg.color = CasingDark;
            }

            ClearEffects(panel.gameObject);
            var panelOutline = panel.gameObject.AddComponent<Outline>();
            panelOutline.effectColor = CasingBorder;
            panelOutline.effectDistance = new Vector2(2f, -2f);
            panelOutline.useGraphicAlpha = true;

            // Hide legacy light paper grain & navy border bars
            HideChild(panel, "Phone_PaperGrain");
            HideChild(panel, "Phone_Top");
            HideChild(panel, "Phone_Bottom");
            HideChild(panel, "Phone_Left");
            HideChild(panel, "Phone_Right");

            // Top dark bakelite hardware faceplate + speaker grille + brass trim
            var headerBar = EnsureRect(panel, "Phone_HeaderBar");
            headerBar.anchorMin = new Vector2(0f, 1f);
            headerBar.anchorMax = new Vector2(1f, 1f);
            headerBar.pivot = new Vector2(0.5f, 1f);
            headerBar.anchoredPosition = Vector2.zero;
            headerBar.sizeDelta = new Vector2(0f, 56f);
            SetSolid(headerBar, FaceplateDark);
            headerBar.SetSiblingIndex(0);

            AddStrip(panel, "Intercom_BrassRule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(0f, 2f), BrassTrim);

            // Physical speaker-grille louvers on top-left of faceplate
            for (var i = 0; i < 4; i++)
            {
                AddStrip(
                    headerBar,
                    "Grille_" + i,
                    new Vector2(0f, 0.5f),
                    new Vector2(0f, 0.5f),
                    new Vector2(0f, 0.5f),
                    new Vector2(22f, 9f - i * 6f),
                    new Vector2(24f, 2f),
                    BrassMuted);
            }

            // Recessed amber LCD bezel for Call_Time
            var lcdBezel = AddStrip(headerBar, "Intercom_LcdBezel", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-22f, 0f), new Vector2(138f, 30f), LcdWell);
            ClearEffects(lcdBezel.gameObject);
            var lcdOutline = lcdBezel.gameObject.AddComponent<Outline>();
            lcdOutline.effectColor = BrassMuted;
            lcdOutline.effectDistance = new Vector2(1f, -1f);
            lcdOutline.useGraphicAlpha = true;

            var callLabel = panel.Find("Call_Label")?.GetComponent<Text>();
            if (callLabel != null)
            {
                var rt = callLabel.rectTransform;
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(58f, -14f);
                rt.sizeDelta = new Vector2(460f, 28f);
                StyleText(callLabel, monoBold, 13, TextIvory, TextAnchor.MiddleLeft, FontStyle.Bold);
                callLabel.transform.SetAsLastSibling();
            }

            var timeLabel = panel.Find("Call_Time")?.GetComponent<Text>();
            if (timeLabel != null)
            {
                var rt = timeLabel.rectTransform;
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-22f, -13f);
                rt.sizeDelta = new Vector2(138f, 30f);
                StyleText(timeLabel, monoBold, 14, LcdAmber, TextAnchor.MiddleCenter, FontStyle.Bold);
                timeLabel.transform.SetAsLastSibling();
            }

            // Caller nameplate & glowing LED status line
            var nameLabel = panel.Find("Call_Name")?.GetComponent<Text>();
            if (nameLabel != null)
            {
                var rt = nameLabel.rectTransform;
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(28f, -70f);
                rt.sizeDelta = new Vector2(-56f, 34f);
                StyleText(nameLabel, serifBold, 24, TextIvory, TextAnchor.MiddleLeft, FontStyle.Bold);
            }

            var callDot = panel.Find("Call_Dot") as RectTransform;
            if (callDot != null)
            {
                callDot.anchorMin = new Vector2(0f, 1f);
                callDot.anchorMax = new Vector2(0f, 1f);
                callDot.pivot = new Vector2(0f, 1f);
                callDot.anchoredPosition = new Vector2(28f, -112f);
                callDot.sizeDelta = new Vector2(10f, 10f);
            }

            var subLabel = panel.Find("Call_Sub")?.GetComponent<Text>();
            if (subLabel != null)
            {
                var rt = subLabel.rectTransform;
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(46f, -106f);
                rt.sizeDelta = new Vector2(-74f, 22f);
                StyleText(subLabel, monoBold, 12, IdleSub, TextAnchor.MiddleLeft, FontStyle.Bold);
            }

            var divider = panel.Find("Phone_Divider") as RectTransform;
            if (divider != null)
            {
                divider.anchorMin = new Vector2(0f, 1f);
                divider.anchorMax = new Vector2(1f, 1f);
                divider.pivot = new Vector2(0.5f, 1f);
                divider.anchoredPosition = new Vector2(0f, -136f);
                divider.sizeDelta = new Vector2(-56f, 1f);
                SetSolid(divider, BrassMuted);
            }

            // Pinned aged-paper Call-Log Memo inside the dark intercom console
            var transcriptBg = EnsureRect(panel, "Phone_TranscriptBg");
            transcriptBg.anchorMin = new Vector2(0f, 1f);
            transcriptBg.anchorMax = new Vector2(1f, 1f);
            transcriptBg.pivot = new Vector2(0.5f, 1f);
            transcriptBg.anchoredPosition = new Vector2(0f, -150f);
            transcriptBg.sizeDelta = new Vector2(-56f, 152f);
            var tImg = transcriptBg.GetComponent<Image>();
            tImg.sprite = paperSprite;
            tImg.type = Image.Type.Simple;
            tImg.color = MemoPaper;
            ClearEffects(transcriptBg.gameObject);
            var tOutline = transcriptBg.gameObject.AddComponent<Outline>();
            tOutline.effectColor = new Color(0.08f, 0.065f, 0.05f, 0.92f);
            tOutline.effectDistance = new Vector2(1.5f, -1.5f);
            tOutline.useGraphicAlpha = true;

            // Left crimson margin rule on the clipped call-log note
            AddStrip(transcriptBg, "Memo_Margin", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(2f, 0f), OfficeHudPaperTheme.MarginCrimson);

            var quoteLabel = panel.Find("Call_Quote")?.GetComponent<Text>();
            if (quoteLabel != null)
            {
                var rt = quoteLabel.rectTransform;
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(56f, -166f);
                rt.sizeDelta = new Vector2(-100f, 122f);
                StyleText(quoteLabel, mono, 15, MemoInk, TextAnchor.UpperLeft, FontStyle.Normal);
                quoteLabel.lineSpacing = 1.24f;
                quoteLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
                quoteLabel.verticalOverflow = VerticalWrapMode.Overflow;
                quoteLabel.transform.SetAsLastSibling();
            }

            // Style tactile dark bakelite intercom response buttons
            if (choiceButtons != null)
            {
                for (var i = 0; i < choiceButtons.Length; i++)
                {
                    var btn = choiceButtons[i];
                    if (btn == null)
                    {
                        continue;
                    }

                    var rowRect = (RectTransform)btn.transform;
                    rowRect.anchorMin = new Vector2(0f, 1f);
                    rowRect.anchorMax = new Vector2(1f, 1f);
                    rowRect.pivot = new Vector2(0.5f, 1f);
                    rowRect.anchoredPosition = new Vector2(0f, -318f - i * 74f);
                    rowRect.sizeDelta = new Vector2(-56f, 64f);

                    var img = btn.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = null;
                        img.type = Image.Type.Simple;
                        img.color = KeySurface;
                    }

                    var colors = btn.colors;
                    colors.normalColor = Color.white;
                    colors.highlightedColor = new Color(1.22f, 1.18f, 1.12f, 1f);
                    colors.pressedColor = new Color(0.82f, 0.78f, 0.74f, 1f);
                    colors.selectedColor = Color.white;
                    btn.colors = colors;

                    ClearEffects(btn.gameObject);
                    var outline = btn.gameObject.AddComponent<Outline>();
                    outline.effectColor = KeyBorder;
                    outline.effectDistance = new Vector2(1.25f, -1.25f);
                    outline.useGraphicAlpha = true;

                    var accent = i < ChoiceAccents.Length ? ChoiceAccents[i] : BrassTrim;
                    AddStrip(rowRect, "Key_Led", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(5f, 0f), accent);

                    var numLabel = choiceNumberLabels != null && i < choiceNumberLabels.Length ? choiceNumberLabels[i] : null;
                    if (numLabel != null)
                    {
                        var badge = numLabel.transform.parent as RectTransform;
                        if (badge != null && badge != rowRect)
                        {
                            badge.anchorMin = new Vector2(0f, 0.5f);
                            badge.anchorMax = new Vector2(0f, 0.5f);
                            badge.pivot = new Vector2(0f, 0.5f);
                            badge.anchoredPosition = new Vector2(16f, 0f);
                            badge.sizeDelta = new Vector2(30f, 30f);
                            var badgeImg = badge.GetComponent<Image>();
                            if (badgeImg != null)
                            {
                                badgeImg.sprite = null;
                                badgeImg.type = Image.Type.Simple;
                                badgeImg.color = LcdWell;
                            }

                            ClearEffects(badge.gameObject);
                            var bOut = badge.gameObject.AddComponent<Outline>();
                            bOut.effectColor = accent;
                            bOut.effectDistance = new Vector2(1f, -1f);
                            bOut.useGraphicAlpha = true;
                        }

                        StyleText(numLabel, monoBold, 14, LcdAmber, TextAnchor.MiddleCenter, FontStyle.Bold);
                    }

                    var mainLabel = choiceLabels != null && i < choiceLabels.Length ? choiceLabels[i] : null;
                    if (mainLabel != null)
                    {
                        var rt = mainLabel.rectTransform;
                        rt.anchorMin = new Vector2(0f, 1f);
                        rt.anchorMax = new Vector2(1f, 1f);
                        rt.pivot = new Vector2(0f, 1f);
                        rt.anchoredPosition = new Vector2(60f, -10f);
                        rt.sizeDelta = new Vector2(-78f, 24f);
                        StyleText(mainLabel, serifBold, 17, TextIvory, TextAnchor.MiddleLeft, FontStyle.Bold);
                    }

                    var subChoice = choiceSubLabels != null && i < choiceSubLabels.Length ? choiceSubLabels[i] : null;
                    if (subChoice != null)
                    {
                        var rt = subChoice.rectTransform;
                        rt.anchorMin = new Vector2(0f, 0f);
                        rt.anchorMax = new Vector2(1f, 0f);
                        rt.pivot = new Vector2(0f, 0f);
                        rt.anchoredPosition = new Vector2(60f, 9f);
                        rt.sizeDelta = new Vector2(-78f, 20f);
                        StyleText(subChoice, mono, 11, TextMuted, TextAnchor.MiddleLeft, FontStyle.Normal);
                    }
                }
            }

            // Recessed bottom console footer anchored to bottom edge so idle/active resize works seamlessly
            var footerBar = AddStrip(panel, "Intercom_FooterBar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 52f), FooterDark);
            footerBar.SetSiblingIndex(1);

            var footDiv = panel.Find("Phone_FootDiv") as RectTransform;
            if (footDiv != null)
            {
                footDiv.anchorMin = new Vector2(0f, 0f);
                footDiv.anchorMax = new Vector2(1f, 0f);
                footDiv.pivot = new Vector2(0.5f, 0f);
                footDiv.anchoredPosition = new Vector2(0f, 52f);
                footDiv.sizeDelta = new Vector2(0f, 1.5f);
                SetSolid(footDiv, BrassMuted);
            }

            var foot1 = panel.Find("Phone_Foot1")?.GetComponent<Text>();
            if (foot1 != null)
            {
                var rt = foot1.rectTransform;
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(28f, 15f);
                rt.sizeDelta = new Vector2(400f, 22f);
                StyleText(foot1, monoBold, 12, LcdAmber, TextAnchor.MiddleLeft, FontStyle.Bold);
                foot1.transform.SetAsLastSibling();
            }

            var foot2 = panel.Find("Phone_Foot2")?.GetComponent<Text>();
            if (foot2 != null)
            {
                var rt = foot2.rectTransform;
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(1f, 0f);
                rt.anchoredPosition = new Vector2(-28f, 15f);
                rt.sizeDelta = new Vector2(280f, 22f);
                foot2.text = "ESC  \u2022  Letakkan gagang telepon";
                StyleText(foot2, mono, 11, TextMuted, TextAnchor.MiddleRight, FontStyle.Normal);
                foot2.transform.SetAsLastSibling();
            }

            HideChild(panel, "Phone_Foot3");
        }

        public static void SetPanelHeight(Transform phoneCanvasRoot, bool hasActiveCall)
        {
            if (phoneCanvasRoot == null)
            {
                return;
            }

            var height = hasActiveCall ? ActiveHeight : IdleHeight;
            var panel = phoneCanvasRoot.Find("Phone_Panel") as RectTransform;
            if (panel != null)
            {
                panel.sizeDelta = new Vector2(PanelWidth, height);
            }

            var shadow = phoneCanvasRoot.Find("Phone_Shadow") as RectTransform;
            if (shadow != null)
            {
                shadow.sizeDelta = new Vector2(PanelWidth, height);
            }
        }

        private static RectTransform EnsureRect(Transform parent, string name)
        {
            var found = parent.Find(name) as RectTransform;
            if (found != null)
            {
                return found;
            }

            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().raycastTarget = false;
            return (RectTransform)go.transform;
        }

        private static RectTransform AddStrip(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 pos,
            Vector2 size,
            Color color)
        {
            var rt = EnsureRect(parent, name);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            SetSolid(rt, color);
            return rt;
        }

        private static void SetSolid(RectTransform rect, Color color)
        {
            var img = rect.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = null;
                img.type = Image.Type.Simple;
                img.color = color;
                img.raycastTarget = false;
            }
        }

        private static void StyleText(Text text, Font font, int size, Color color, TextAnchor anchor, FontStyle style)
        {
            if (text == null)
            {
                return;
            }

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
        }

        private static void HideChild(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
            {
                child.gameObject.SetActive(false);
            }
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
    }
}
