using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class DecisionReasonPanel : MonoBehaviour
    {
        private static readonly Color Paper = new Color(0.968f, 0.958f, 0.925f, 1f);
        private static readonly Color Ink = new Color(0.075f, 0.095f, 0.130f, 1f);
        private static readonly Color Muted = new Color(0.360f, 0.400f, 0.460f, 1f);
        private static readonly Color Navy = new Color(0.059f, 0.153f, 0.267f, 1f);
        private static readonly Color NavyButton = new Color(0.086f, 0.227f, 0.388f, 1f);
        private static readonly Color Line = new Color(0.820f, 0.840f, 0.875f, 1f);
        private static readonly Color Danger = new Color(0.760f, 0.220f, 0.160f, 1f);
        private static readonly Color Option = new Color(0.900f, 0.930f, 0.970f, 1f);

        private static readonly string[] ApproveReasons =
        {
            "Mendesak dan sesuai RAB",
            "Didukung data hotspot",
            "Perintah pimpinan",
            "Tekanan rekan kerja"
        };

        private static readonly string[] RejectReasons =
        {
            "Dokumen tidak lengkap",
            "Harga di atas benchmark",
            "Tidak ada hotspot pendukung",
            "Menunggu verifikasi lanjutan"
        };

        private Font _font;
        private Font _bold;
        private GameObject _root;
        private Text _title;
        private Text _hint;
        private Button _confirm;
        private Text _confirmLabel;
        private readonly List<Button> _reasonButtons = new List<Button>();
        private readonly List<Text> _reasonLabels = new List<Text>();
        private readonly List<Image> _reasonImages = new List<Image>();
        private string _selected;
        private bool _approve;
        private Action<string> _confirmAction;

        public static DecisionReasonPanel Attach(Transform parent, Font font, Font bold)
        {
            var go = new GameObject("Decision_Reason_Panel", typeof(RectTransform), typeof(DecisionReasonPanel));
            go.transform.SetParent(parent, false);
            var panel = go.GetComponent<DecisionReasonPanel>();
            panel.Build(font, bold);
            return panel;
        }

        private void Build(Font font, Font bold)
        {
            _font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _bold = bold != null ? bold : _font;

            var rootRect = (RectTransform)transform;
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            _root = NewImage(transform, "Dim", new Color(0.015f, 0.020f, 0.030f, 0.68f)).gameObject;
            Stretch((RectTransform)_root.transform);

            var card = NewImage(_root.transform, "Card", Paper);
            var cardRect = card.rectTransform;
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.sizeDelta = new Vector2(620f, 460f);
            var outline = card.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.08f, 0.12f, 0.18f, 0.35f);
            outline.effectDistance = new Vector2(2f, -2f);

            _title = NewText(card.transform, "Title", string.Empty, 22, Ink, TextAnchor.MiddleCenter, true);
            TopLeft(_title.rectTransform, 20f, -22f, 580f, 32f);

            var sub = NewText(card.transform, "Subtitle", "Setiap keputusan wajib memiliki alasan tertulis.", 12, Muted, TextAnchor.MiddleCenter, false);
            TopLeft(sub.rectTransform, 20f, -58f, 580f, 20f);

            for (var i = 0; i < 4; i++)
            {
                var index = i;
                var button = NewButton(card.transform, "Reason_" + i, string.Empty, Option, Navy, () => SelectReason(index));
                TopLeft((RectTransform)button.transform, 30f, -98f - i * 54f, 560f, 44f);
                var buttonOutline = button.gameObject.AddComponent<Outline>();
                buttonOutline.effectColor = Line;
                buttonOutline.effectDistance = new Vector2(1f, -1f);
                _reasonButtons.Add(button);
                _reasonLabels.Add(button.GetComponentInChildren<Text>());
                _reasonImages.Add(button.GetComponent<Image>());
            }

            _hint = NewText(card.transform, "Hint", "Pilih satu alasan untuk melanjutkan.", 11, Muted, TextAnchor.MiddleLeft, false);
            TopLeft(_hint.rectTransform, 30f, -316f, 560f, 24f);

            var cancel = NewButton(card.transform, "Cancel", "BATAL", Option, Ink, Hide);
            TopLeft((RectTransform)cancel.transform, 30f, -388f, 270f, 40f);
            var cancelOutline = cancel.gameObject.AddComponent<Outline>();
            cancelOutline.effectColor = Line;
            cancelOutline.effectDistance = new Vector2(1f, -1f);

            _confirm = NewButton(card.transform, "Confirm", "SETUJUI", NavyButton, Color.white, Confirm);
            TopLeft((RectTransform)_confirm.transform, 320f, -388f, 270f, 40f);
            _confirmLabel = _confirm.GetComponentInChildren<Text>();

            _root.SetActive(false);
        }

        public void Show(bool approve, Action<string> confirmAction)
        {
            _approve = approve;
            _selected = null;
            _confirmAction = confirmAction;
            _title.text = approve ? "ALASAN PERSETUJUAN" : "ALASAN PENOLAKAN";
            _confirmLabel.text = approve ? "SETUJUI BERKAS" : "TOLAK BERKAS";
            _confirm.GetComponent<Image>().color = approve ? NavyButton : Danger;
            _confirm.interactable = false;
            _hint.text = "Pilih satu alasan untuk melanjutkan.";
            _hint.color = Muted;

            var reasons = approve ? ApproveReasons : RejectReasons;
            for (var i = 0; i < _reasonButtons.Count; i++)
            {
                _reasonButtons[i].gameObject.SetActive(i < reasons.Length);
                _reasonButtons[i].interactable = true;
                if (_reasonLabels[i] != null)
                {
                    _reasonLabels[i].text = reasons[i];
                    _reasonLabels[i].color = Navy;
                }

                if (_reasonImages[i] != null)
                {
                    _reasonImages[i].color = Option;
                }
            }

            _root.SetActive(true);
        }

        public void Hide()
        {
            _root?.SetActive(false);
            _selected = null;
            _confirmAction = null;
        }

        private void SelectReason(int index)
        {
            var reasons = _approve ? ApproveReasons : RejectReasons;
            if (index < 0 || index >= reasons.Length)
            {
                return;
            }

            _selected = reasons[index];
            _confirm.interactable = true;
            _hint.text = "Alasan dipilih: " + _selected;
            _hint.color = Navy;

            for (var i = 0; i < _reasonImages.Count; i++)
            {
                var selected = i == index;
                _reasonImages[i].color = selected ? NavyButton : Option;
                if (_reasonLabels[i] != null)
                {
                    _reasonLabels[i].color = selected ? Color.white : Navy;
                }
            }
        }

        private void Confirm()
        {
            if (string.IsNullOrEmpty(_selected))
            {
                return;
            }

            var action = _confirmAction;
            var reason = _selected;
            Hide();
            action?.Invoke(reason);
        }

        private Text NewText(Transform parent, string name, string value, int size, Color color, TextAnchor anchor, bool bold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = bold ? _bold : _font;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.fontSize = size;
            text.color = color;
            text.text = value;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private Image NewImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = true;
            return image;
        }

        private Button NewButton(Transform parent, string name, string label, Color background, Color foreground, Action onClick)
        {
            var image = NewImage(parent, name, background);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            if (onClick != null)
            {
                button.onClick.AddListener(() => onClick());
            }

            var text = NewText(image.transform, "Label", label, 12, foreground, TextAnchor.MiddleCenter, true);
            Stretch(text.rectTransform);
            return button;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
