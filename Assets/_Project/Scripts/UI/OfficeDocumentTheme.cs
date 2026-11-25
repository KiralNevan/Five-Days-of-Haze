using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    internal static class OfficeDocumentTheme
    {
        public static readonly Color BondPaper = new Color(0.922f, 0.894f, 0.828f, 1f);
        public static readonly Color InkBlack = new Color(0.085f, 0.075f, 0.062f, 1f);
        public static readonly Color InkBody = new Color(0.115f, 0.102f, 0.086f, 1f);
        public static readonly Color InkMuted = new Color(0.320f, 0.285f, 0.235f, 1f);
        public static readonly Color RuleSoft = new Color(0.160f, 0.140f, 0.110f, 0.28f);
        public static readonly Color BtnApprove = new Color(0.102f, 0.212f, 0.345f, 1f);
        public static readonly Color BtnReject = new Color(0.490f, 0.102f, 0.094f, 1f);
        public static readonly Color BtnClose = new Color(0.165f, 0.148f, 0.128f, 1f);
        public static readonly Color BtnText = new Color(0.955f, 0.925f, 0.860f, 1f);

        private static Font _timesRegular;
        private static Font _timesBold;

        public static void Apply(Transform documentCanvasRoot, Button approveButton, Button rejectButton, Button closeButton)
        {
            if (documentCanvasRoot == null)
            {
                return;
            }

            ResolveTimesNewRoman(documentCanvasRoot, out var times, out var timesBold);
            var paperSprite = OfficeHudPaperTheme.GetOrCreateAgedPaperSprite();

            // Warm dark wooden-desk dim backdrop
            var dim = documentCanvasRoot.Find("Document_Dim")?.GetComponent<Image>();
            if (dim != null)
            {
                dim.color = new Color(0.025f, 0.020f, 0.015f, 0.84f);
            }

            var shadow = documentCanvasRoot.Find("Paper_Shadow") as RectTransform;
            if (shadow != null)
            {
                shadow.anchoredPosition = new Vector2(10f, -12f);
                shadow.sizeDelta = new Vector2(680f, 960f);
                var sImg = shadow.GetComponent<Image>();
                if (sImg != null)
                {
                    sImg.sprite = null;
                    sImg.color = new Color(0.010f, 0.008f, 0.006f, 0.62f);
                }
            }

            var paper = documentCanvasRoot.Find("Document_Paper") as RectTransform;
            if (paper == null)
            {
                return;
            }

            // Warm archival bond/HVS paper surface
            var paperImg = paper.GetComponent<Image>();
            if (paperImg != null)
            {
                paperImg.sprite = paperSprite;
                paperImg.type = Image.Type.Simple;
                paperImg.color = BondPaper;
            }

            ClearEffects(paper.gameObject);
            var paperOutline = paper.gameObject.AddComponent<Outline>();
            paperOutline.effectColor = new Color(0.18f, 0.15f, 0.11f, 0.72f);
            paperOutline.effectDistance = new Vector2(1.25f, -1.25f);
            paperOutline.useGraphicAlpha = true;

            // Remove seamless white letterhead band so archival paper texture flows cleanly
            var band = paper.Find("Letterhead_Band")?.GetComponent<Image>();
            if (band != null)
            {
                band.color = Color.clear;
            }

            // Official Garuda Pancasila crest at top center of Kop Surat
            var crest = paper.Find("Doc_GarudaCrest") as RectTransform;
            if (crest != null)
            {
                crest.anchorMin = new Vector2(0.5f, 1f);
                crest.anchorMax = new Vector2(0.5f, 1f);
                crest.pivot = new Vector2(0.5f, 1f);
                crest.anchoredPosition = new Vector2(0f, -18f);
                crest.sizeDelta = new Vector2(74f, 74f);
                var crestImg = crest.GetComponent<Image>();
                if (crestImg != null)
                {
                    crestImg.preserveAspect = true;
                    crestImg.color = Color.white;
                }

                crest.SetAsLastSibling();
            }

            // Official Indonesian Kop Surat typography in Times New Roman
            var lhTitle = FindText(paper, "Letterhead_Title");
            if (lhTitle != null)
            {
                lhTitle.text = "PEMERINTAH PROVINSI KALIMANTAN TENGAH\nBADAN PENANGGULANGAN BENCANA DAERAH";
                SetTopLeft(lhTitle.rectTransform, 48f, -96f, 584f, 44f);
                StyleText(lhTitle, timesBold, 16, InkBlack, TextAnchor.MiddleCenter, FontStyle.Bold, 1.15f);
            }

            var lhMeta = FindText(paper, "Letterhead_Meta");
            if (lhMeta != null)
            {
                lhMeta.text = "Jl. Tjilik Riwut Km. 2,5 Palangka Raya \u2014 Kalimantan Tengah  \u2022  Posko Tanggap Darurat Karhutla";
                SetTopLeft(lhMeta.rectTransform, 48f, -142f, 584f, 18f);
                StyleText(lhMeta, times, 11, InkMuted, TextAnchor.MiddleCenter, FontStyle.Italic, 1.0f);
            }

            // Authentic Indonesian Kop Surat Double Black Line (3px thick + 2px gap + 1px thin)
            var ruleThick = EnsureStrip(paper, "Letterhead_Rule", 56f, -166f, 568f, 3f, InkBlack);
            ruleThick.gameObject.SetActive(true);
            EnsureStrip(paper, "Kop_Rule_Thin", 56f, -171f, 568f, 1f, InkBlack);

            // Formal letter header metadata (Nomor / Status, Jadwal, Perihal) in Times New Roman
            var meta1 = FindText(paper, "Doc_Meta1");
            if (meta1 != null)
            {
                SetTopLeft(meta1.rectTransform, 64f, -184f, 552f, 22f);
                StyleText(meta1, times, 14, InkBlack, TextAnchor.MiddleLeft, FontStyle.Normal, 1.05f);
            }

            var meta2 = FindText(paper, "Doc_Meta2");
            if (meta2 != null)
            {
                SetTopLeft(meta2.rectTransform, 64f, -206f, 552f, 22f);
                StyleText(meta2, times, 14, InkBlack, TextAnchor.MiddleLeft, FontStyle.Normal, 1.05f);
            }

            var docTitle = FindText(paper, "Doc_Title");
            if (docTitle != null)
            {
                SetTopLeft(docTitle.rectTransform, 64f, -228f, 552f, 42f);
                StyleText(docTitle, timesBold, 14, InkBlack, TextAnchor.UpperLeft, FontStyle.Bold, 1.15f);
                docTitle.horizontalOverflow = HorizontalWrapMode.Wrap;
                docTitle.verticalOverflow = VerticalWrapMode.Overflow;
            }

            var divider = paper.Find("Doc_Divider") as RectTransform;
            if (divider != null)
            {
                SetTopLeft(divider, 64f, -274f, 552f, 1f);
                var divImg = divider.GetComponent<Image>();
                if (divImg != null)
                {
                    divImg.sprite = null;
                    divImg.color = RuleSoft;
                }
            }

            // Recipient block (Kepada Yth.)
            var recipient = FindText(paper, "Doc_Recipient");
            if (recipient != null)
            {
                SetTopLeft(recipient.rectTransform, 64f, -284f, 480f, 76f);
                StyleText(recipient, times, 13, InkBody, TextAnchor.UpperLeft, FontStyle.Normal, 1.18f);
            }

            // Letter body in crisp Times New Roman 14pt
            var body = FindText(paper, "Doc_Body");
            if (body != null)
            {
                SetTopLeft(body.rectTransform, 64f, -366f, 552f, 228f);
                StyleText(body, times, 14, InkBody, TextAnchor.UpperLeft, FontStyle.Normal, 1.24f);
                body.horizontalOverflow = HorizontalWrapMode.Wrap;
                body.verticalOverflow = VerticalWrapMode.Overflow;
            }

            // Signature block & Tembusan in Times New Roman
            var sign1 = FindText(paper, "Doc_Sign1");
            if (sign1 != null)
            {
                SetTopLeft(sign1.rectTransform, 348f, -604f, 276f, 40f);
                StyleText(sign1, times, 13, InkBlack, TextAnchor.UpperLeft, FontStyle.Normal, 1.15f);
            }

            var signName = FindText(paper, "Doc_SignName");
            if (signName != null)
            {
                SetTopLeft(signName.rectTransform, 348f, -682f, 276f, 58f);
                StyleText(signName, timesBold, 13, InkBlack, TextAnchor.UpperLeft, FontStyle.Bold, 1.15f);
            }

            var signLine = paper.Find("Doc_SignLine") as RectTransform;
            if (signLine != null)
            {
                SetTopLeft(signLine, 348f, -699f, 184f, 1.2f);
                var slImg = signLine.GetComponent<Image>();
                if (slImg != null)
                {
                    slImg.color = InkBlack;
                }
            }

            var tembusan = FindText(paper, "Doc_Tembusan");
            if (tembusan != null)
            {
                SetTopLeft(tembusan.rectTransform, 64f, -740f, 356f, 92f);
                StyleText(tembusan, times, 11, InkMuted, TextAnchor.UpperLeft, FontStyle.Normal, 1.16f);
            }

            var tembusanLine = paper.Find("Doc_TembusanLine") as RectTransform;
            if (tembusanLine != null)
            {
                SetTopLeft(tembusanLine, 64f, -756f, 58f, 1f);
                var tlImg = tembusanLine.GetComponent<Image>();
                if (tlImg != null)
                {
                    tlImg.color = InkMuted;
                }
            }

            // Stamp text in serif bold for authentic wet-stamp look
            var stampText = FindText(paper, "Stamp_Text");
            if (stampText != null)
            {
                stampText.font = timesBold;
                stampText.fontStyle = FontStyle.Bold;
            }

            // Sharp formal bureaucracy action buttons (zero rounded Tailwind pills!)
            var btnSep = paper.Find("Doc_ButtonSep") as RectTransform;
            if (btnSep != null)
            {
                SetTopLeft(btnSep, 56f, -846f, 568f, 1.25f);
                var sepImg = btnSep.GetComponent<Image>();
                if (sepImg != null)
                {
                    sepImg.sprite = null;
                    sepImg.color = RuleSoft;
                }
            }

            StyleFormalButton(approveButton, BtnApprove, timesBold, 14);
            StyleFormalButton(rejectButton, BtnReject, timesBold, 14);
            StyleFormalButton(closeButton, BtnClose, timesBold, 13);

            var approveCons = FindText(paper, "Btn_Setuju_Consequence");
            if (approveCons != null)
            {
                StyleText(approveCons, times, 11, InkMuted, TextAnchor.MiddleCenter, FontStyle.Italic, 1f);
            }

            var rejectCons = FindText(paper, "Btn_Tolak_Consequence");
            if (rejectCons != null)
            {
                StyleText(rejectCons, times, 11, InkMuted, TextAnchor.MiddleCenter, FontStyle.Italic, 1f);
            }

            var foot = FindText(paper, "Doc_Foot");
            if (foot != null)
            {
                SetTopLeft(foot.rectTransform, 56f, -930f, 568f, 20f);
                StyleText(foot, times, 11, InkMuted, TextAnchor.MiddleLeft, FontStyle.Italic, 1f);
            }
        }

        public static void SetBodyLayout(Transform documentCanvasRoot, bool hasRecipientBlock)
        {
            if (documentCanvasRoot == null)
            {
                return;
            }

            var paper = documentCanvasRoot.Find("Document_Paper");
            if (paper == null)
            {
                return;
            }

            var body = FindText(paper, "Doc_Body");
            if (body != null)
            {
                if (hasRecipientBlock)
                {
                    SetTopLeft(body.rectTransform, 64f, -366f, 552f, 228f);
                }
                else
                {
                    SetTopLeft(body.rectTransform, 64f, -296f, 552f, 260f);
                }
            }
        }

        public static Font GetTimesRegular(Transform root)
        {
            ResolveTimesNewRoman(root, out var regular, out _);
            return regular;
        }

        public static Font GetTimesBold(Transform root)
        {
            ResolveTimesNewRoman(root, out _, out var bold);
            return bold;
        }

        private static void ResolveTimesNewRoman(Transform root, out Font regular, out Font bold)
        {
            if (_timesRegular == null)
            {
                var installed = Font.GetOSInstalledFontNames();
                string matched = null;
                if (installed != null)
                {
                    for (var i = 0; i < installed.Length; i++)
                    {
                        if (string.Equals(installed[i], "Times New Roman", System.StringComparison.OrdinalIgnoreCase))
                        {
                            matched = installed[i];
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(matched))
                {
                    _timesRegular = Font.CreateDynamicFontFromOSFont(matched, 16);
                    _timesBold = _timesRegular;
                }
            }

            regular = _timesRegular;
            bold = _timesBold ?? _timesRegular;

            if (regular == null || bold == null)
            {
                OfficeHudPaperTheme.ResolveFonts(root, out _, out var monoBold, out var serifBold);
                regular = regular ?? serifBold ?? monoBold;
                bold = bold ?? serifBold ?? regular;
            }
        }

        private static void StyleFormalButton(Button button, Color background, Font font, int fontSize)
        {
            if (button == null)
            {
                return;
            }

            var img = button.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = null;
                img.type = Image.Type.Simple;
                img.color = background;
            }

            ClearEffects(button.gameObject);
            var outline = button.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.06f, 0.05f, 0.04f, 0.85f);
            outline.effectDistance = new Vector2(1.25f, -1.25f);
            outline.useGraphicAlpha = true;

            var shadow = button.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.04f, 0.03f, 0.02f, 0.32f);
            shadow.effectDistance = new Vector2(2f, -3f);
            shadow.useGraphicAlpha = false;

            var label = button.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                StyleText(label, font, fontSize, BtnText, TextAnchor.MiddleCenter, FontStyle.Bold, 1f);
            }
        }

        private static RectTransform EnsureStrip(Transform parent, string name, float x, float y, float width, float height, Color color)
        {
            var rt = parent.Find(name) as RectTransform;
            if (rt == null)
            {
                var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(parent, false);
                rt = (RectTransform)go.transform;
            }

            SetTopLeft(rt, x, y, width, height);
            var img = rt.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = null;
                img.type = Image.Type.Simple;
                img.color = color;
                img.raycastTarget = false;
            }

            return rt;
        }

        private static void SetTopLeft(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void StyleText(Text text, Font font, int size, Color color, TextAnchor anchor, FontStyle style, float lineSpacing)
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
            text.lineSpacing = lineSpacing;
            text.resizeTextForBestFit = false;
            text.raycastTarget = false;
        }

        private static Text FindText(Transform parent, string name)
        {
            var found = FindDeep(parent, name);
            return found != null ? found.GetComponent<Text>() : null;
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
