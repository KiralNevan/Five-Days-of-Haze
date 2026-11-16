using System;
using System.Text;
using FiveDaysOfHaze.Phone;
using UnityEngine;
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

        public event Action<int> ChoiceRequested;

        private void Awake()
        {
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

        public void ShowCall(PhoneCallDefinition call)
        {
            if (call == null)
            {
                ShowIdle();
                return;
            }

            if (callLabel != null)
            {
                callLabel.text = "LEMBAR DISPOSISI TELEPON DINAS";
            }

            if (nameLabel != null)
            {
                nameLabel.text = call.CallerName + " \u2014 " + call.CallerRole;
            }

            if (subLabel != null)
            {
                subLabel.text = "PESAWAT 02  \u2022  SALURAN TERHUBUNG";
            }

            if (timeLabel != null)
            {
                timeLabel.text = call.RingHour.ToString("00") + ":" + call.RingMinute.ToString("00") + " WIB";
            }

            if (quoteLabel != null)
            {
                quoteLabel.text = BuildQuote(call);
            }

            ShowChoices(call);
        }

        public void ShowIdle()
        {
            if (callLabel != null)
            {
                callLabel.text = "PESAWAT TELEPON DINAS";
            }

            if (nameLabel != null)
            {
                nameLabel.text = "TIDAK ADA PANGGILAN AKTIF";
            }

            if (subLabel != null)
            {
                subLabel.text = "PESAWAT 02  \u2022  STATUS STANDBY";
            }

            if (timeLabel != null)
            {
                timeLabel.text = "--:-- WIB";
            }

            if (quoteLabel != null)
            {
                quoteLabel.text = "Gagang telepon diletakkan di tempatnya. Tekan ESC untuk kembali ke meja kerja.";
            }

            HideChoices();
        }

        private static string BuildQuote(PhoneCallDefinition call)
        {
            var builder = new StringBuilder();
            if (!string.IsNullOrEmpty(call.OpeningLine))
            {
                builder.Append(call.OpeningLine);
            }

            if (call.DialogLines != null && call.DialogLines.Length > 0 && !string.IsNullOrEmpty(call.DialogLines[0]))
            {
                if (builder.Length > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(call.DialogLines[0]);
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
