using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class OfficeHud : MonoBehaviour
    {
        [SerializeField] private Text dateLabel;
        [SerializeField] private Text timeLabel;
        [SerializeField] private Text objectiveDay;
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text corruptionValue;
        [SerializeField] private Text suspicionValue;
        [SerializeField] private RectTransform corruptionFill;
        [SerializeField] private RectTransform suspicionFill;

        private static readonly string[] DayNames = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu" };
        private static readonly string[] MonthNames =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        private static readonly DateTime FirstDay = new DateTime(2025, 7, 14);

        private float corruptionWidth;
        private float suspicionWidth;
        private int lastMinuteOfDay = int.MinValue;
        private int lastDay = int.MinValue;
        private int lastCorruption = int.MinValue;
        private int lastSuspicion = int.MinValue;

        private void Awake()
        {
            corruptionWidth = ResolveTrackWidth(corruptionFill);
            suspicionWidth = ResolveTrackWidth(suspicionFill);
        }

        private static float ResolveTrackWidth(RectTransform fill)
        {
            if (fill == null)
            {
                return 0f;
            }

            if (fill.parent is RectTransform track && track.sizeDelta.x > 0f)
            {
                return track.sizeDelta.x;
            }

            return fill.sizeDelta.x;
        }

        public void Refresh(GameClock clock, MeterSystem meters)
        {
            if (clock == null || meters == null)
            {
                return;
            }

            var minuteOfDay = clock.Hour * 60 + clock.Minute;
            if (minuteOfDay != lastMinuteOfDay)
            {
                lastMinuteOfDay = minuteOfDay;
                if (timeLabel != null)
                {
                    timeLabel.text = (minuteOfDay / 60).ToString("00") + ":" + (minuteOfDay % 60).ToString("00");
                }
            }

            if (clock.Day != lastDay)
            {
                lastDay = clock.Day;
                if (dateLabel != null)
                {
                    dateLabel.text = FormatDate(clock.Day);
                }

                if (objectiveDay != null)
                {
                    objectiveDay.text = "HARI " + clock.Day + " DARI 5";
                }
            }

            var corruption = Mathf.RoundToInt(Mathf.Clamp(meters.Corruption, 0f, MeterSystem.MaxValue));
            if (corruption != lastCorruption)
            {
                lastCorruption = corruption;
                SetMeter(corruption, corruptionValue, corruptionFill, corruptionWidth);
            }

            var suspicion = Mathf.RoundToInt(Mathf.Clamp(meters.Suspicion, 0f, MeterSystem.MaxValue));
            if (suspicion != lastSuspicion)
            {
                lastSuspicion = suspicion;
                SetMeter(suspicion, suspicionValue, suspicionFill, suspicionWidth);
            }
        }

        public void SetObjective(string text)
        {
            if (objectiveText != null && !string.IsNullOrEmpty(text))
            {
                objectiveText.text = text;
            }
        }

        public static string FormatDate(int day)
        {
            DateTime date = FirstDay.AddDays(Math.Max(0, day - 1));
            return DayNames[(int)date.DayOfWeek] + ", " + date.Day + " " + MonthNames[date.Month - 1] + " " + date.Year;
        }

        private static void SetMeter(int value, Text label, RectTransform fill, float maxWidth)
        {
            if (label != null)
            {
                label.text = value + "%";
            }

            if (fill != null && maxWidth > 0f)
            {
                Vector2 size = fill.sizeDelta;
                size.x = maxWidth * (value / MeterSystem.MaxValue);
                fill.sizeDelta = size;
            }
        }
    }
}
