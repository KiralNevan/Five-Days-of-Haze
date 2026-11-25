using System;
using System.Text;
using FiveDaysOfHaze.Phone;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class PhoneView : MonoBehaviour
    {
        [SerializeField] private Text callLabel;
        [SerializeField] private Text nameLabel;
        [SerializeField] private Text subLabel;
        [SerializeField] private Text timeLabel;
        [SerializeField] private Text quoteLabel;
        [SerializeField] private Button[] choiceButtons;
        [SerializeField] private Text[] choiceLabels;
        [SerializeField] private Text[] choiceSubLabels;
        [SerializeField] private Text[] choiceNumberLabels;

        private static readonly Color ActiveDotColor = OfficePhoneTheme.ActiveDot;
        private static readonly Color ActiveSubColor = OfficePhoneTheme.ActiveSub;
        private static readonly Color IdleDotColor = OfficePhoneTheme.IdleDot;
        private static readonly Color IdleSubColor = OfficePhoneTheme.IdleSub;

        private Image callDot;
        private Text footHint;

        public event Action<int> ChoiceRequested;

        private void Awake()
        {
            OfficePhoneTheme.Apply(transform, choiceButtons, choiceLabels, choiceSubLabels, choiceNumberLabels);
            CacheExtraVisuals();

            if (choiceButtons != null)
            {
                for (var i = 0; i < choiceButtons.Length; i++)
                {
                    if (choiceButtons[i] == null)
                    {
                        continue;
                    }

                    var index = i;
                    choiceButtons[i].onClick.AddListener(() => ChoiceRequested?.Invoke(index));
                }
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            for (var i = 0; i < 3; i++)
            {
                if (!IsChoiceActive(i))
                {
                    continue;
                }

                if (DigitPressed(keyboard, i))
                {
                    ChoiceRequested?.Invoke(i);
                    return;
                }
            }
        }

        private bool IsChoiceActive(int index)
        {
            var button = GetAt(choiceButtons, index);
            return button != null && button.gameObject.activeSelf;
        }

        private static bool DigitPressed(Keyboard keyboard, int index)
        {
            switch (index)
            {
                case 0:
                    return keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame;
                case 1:
                    return keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame;
                case 2:
                    return keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame;
                default:
                    return false;
            }
        }

        public void ShowCall(PhoneCallDefinition call)
        {
            if (call == null)
            {
                ShowIdle();
                return;
            }

            if (callLabel != null)
            {
                callLabel.text = "INTERKOM DINAS  \u2022  SAMBUNGAN AKTIF";
            }

            if (nameLabel != null)
            {
                nameLabel.text = call.CallerName + " \u2014 " + call.CallerRole;
            }

            if (subLabel != null)
            {
                subLabel.text = "Pesawat 02  \u2022  Saluran Terhubung";
                subLabel.color = ActiveSubColor;
            }

            if (callDot != null)
            {
                callDot.color = ActiveDotColor;
            }

            if (timeLabel != null)
            {
                timeLabel.text = call.RingHour.ToString("00") + ":" + call.RingMinute.ToString("00") + " WIB";
            }

            if (quoteLabel != null)
            {
                quoteLabel.text = BuildQuote(call);
            }

            if (footHint != null)
            {
                footHint.text = "Tekan angka 1, 2, atau 3 untuk merespons";
            }

            OfficePhoneTheme.SetPanelHeight(transform, true);
            ShowChoices(call);
        }

        public void ShowIdle()
        {
            if (callLabel != null)
            {
                callLabel.text = "INTERKOM DINAS  \u2022  PESAWAT 02";
            }

            if (nameLabel != null)
            {
                nameLabel.text = "Tidak Ada Panggilan Masuk";
            }

            if (subLabel != null)
            {
                subLabel.text = "Pesawat 02  \u2022  Saluran Siaga (Standby)";
                subLabel.color = IdleSubColor;
            }

            if (callDot != null)
            {
                callDot.color = IdleDotColor;
            }

            if (timeLabel != null)
            {
                timeLabel.text = "--:-- WIB";
            }

            if (quoteLabel != null)
            {
                quoteLabel.text = "Gagang telepon terpasang di tempatnya. Saluran internal Posko Tanggap Darurat BTT siap menerima sambungan.\n\nTekan Esc untuk kembali ke meja kerja.";
            }

            if (footHint != null)
            {
                footHint.text = "Menunggu panggilan masuk";
            }

            OfficePhoneTheme.SetPanelHeight(transform, false);
            HideChoices();
        }

        private void CacheExtraVisuals()
        {
            Transform panel = transform.Find("Phone_Panel");
            if (panel == null)
            {
                return;
            }

            Transform dotTransform = panel.Find("Call_Dot");
            if (dotTransform != null)
            {
                callDot = dotTransform.GetComponent<Image>();
            }

            Transform footTransform = panel.Find("Phone_Foot1");
            if (footTransform != null)
            {
                footHint = footTransform.GetComponent<Text>();
            }
        }

        private static string BuildQuote(PhoneCallDefinition call)
        {
            var builder = new StringBuilder();
            if (!string.IsNullOrEmpty(call.OpeningLine))
            {
                builder.Append('"').Append(call.OpeningLine);
            }

            if (call.DialogLines != null)
            {
                for (var i = 0; i < call.DialogLines.Length; i++)
                {
                    if (string.IsNullOrEmpty(call.DialogLines[i]))
                    {
                        continue;
                    }

                    if (builder.Length > 0)
                    {
                        builder.Append("\n\n");
                    }

                    builder.Append(call.DialogLines[i]);
                }
            }

            if (builder.Length > 0 && builder[0] == '"')
            {
                builder.Append('"');
            }

            return builder.ToString();
        }

        private void ShowChoices(PhoneCallDefinition call)
        {
            var choices = call.Choices;
            var count = choices != null ? choices.Length : 0;

            for (var i = 0; i < GetRowCount(); i++)
            {
                var row = GetRow(i);
                var used = i < count && choices[i] != null;

                if (row != null)
                {
                    row.gameObject.SetActive(used);
                }

                if (!used)
                {
                    continue;
                }

                if (GetAt(choiceLabels, i) != null)
                {
                    choiceLabels[i].text = choices[i].label;
                }

                if (GetAt(choiceSubLabels, i) != null)
                {
                    choiceSubLabels[i].text = choices[i].responseText;
                }

                if (GetAt(choiceNumberLabels, i) != null)
                {
                    choiceNumberLabels[i].text = (i + 1).ToString();
                }
            }
        }

        private void HideChoices()
        {
            for (var i = 0; i < GetRowCount(); i++)
            {
                var row = GetRow(i);
                if (row != null)
                {
                    row.gameObject.SetActive(false);
                }
            }
        }

        private int GetRowCount()
        {
            return choiceButtons != null ? choiceButtons.Length : 0;
        }

        private Button GetRow(int index)
        {
            return GetAt(choiceButtons, index);
        }

        private static T GetAt<T>(T[] items, int index) where T : class
        {
            return items != null && index >= 0 && index < items.Length ? items[index] : null;
        }
    }
}
