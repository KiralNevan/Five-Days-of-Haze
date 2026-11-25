using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Player;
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
        [SerializeField] private Text fireValue;
        [SerializeField] private Text fireStatus;
        [SerializeField] private RectTransform corruptionFill;
        [SerializeField] private RectTransform suspicionFill;
        [SerializeField] private RectTransform fireFill;
        [SerializeField] private Text investigationWarning;

        private static readonly string[] DayNames = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu" };
        private static readonly string[] MonthNames =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        private static readonly DateTime FirstDay = new DateTime(2025, 7, 14);

        private static readonly Color FireHandledColor = new Color(0.36f, 0.78f, 0.45f, 1f);
        private static readonly Color FireWarnColor = new Color(0.96f, 0.62f, 0.04f, 1f);
        private static readonly Color FireUnhandledColor = new Color(0.94f, 0.42f, 0.32f, 1f);

        private float corruptionWidth;
        private float suspicionWidth;
        private float fireWidth;
        private Image fireFillImage;
        private OfficeHudPaperRefs paperRefs;
        private FirstPersonController playerController;
        private int lastSeatedState = -1;
        private int lastMinuteOfDay = int.MinValue;
        private int lastDay = int.MinValue;
        private int lastCorruption = int.MinValue;
        private int lastSuspicion = int.MinValue;
        private int lastFire = int.MinValue;
        private int lastFireHandled = int.MinValue;
        private int lastFireColor = int.MinValue;

        private void Awake()
        {
            paperRefs = OfficeHudPaperTheme.ResetAndBuild(transform);

            if (paperRefs != null)
            {
                if (paperRefs.DateLabel != null)
                {
                    dateLabel = paperRefs.DateLabel;
                }

                if (paperRefs.TimeLabel != null)
                {
                    timeLabel = paperRefs.TimeLabel;
                }

                if (paperRefs.DayBadge != null)
                {
                    objectiveDay = paperRefs.DayBadge;
                }

                if (paperRefs.CorruptionValue != null)
                {
                    corruptionValue = paperRefs.CorruptionValue;
                }

                if (paperRefs.CorruptionFill != null)
                {
                    corruptionFill = paperRefs.CorruptionFill;
                }

                if (paperRefs.SuspicionValue != null)
                {
                    suspicionValue = paperRefs.SuspicionValue;
                }

                if (paperRefs.SuspicionFill != null)
                {
                    suspicionFill = paperRefs.SuspicionFill;
                }

                if (paperRefs.InvestigationWarning != null)
                {
                    investigationWarning = paperRefs.InvestigationWarning;
                }

                corruptionWidth = paperRefs.MeterTrackWidth;
                suspicionWidth = paperRefs.MeterTrackWidth;
            }
            else
            {
                corruptionWidth = ResolveTrackWidth(corruptionFill);
                suspicionWidth = ResolveTrackWidth(suspicionFill);
            }

            fireWidth = ResolveTrackWidth(fireFill);
            fireFillImage = fireFill != null ? fireFill.GetComponent<Image>() : null;
        }

        private void Update()
        {
            if (paperRefs == null)
            {
                return;
            }

            if (playerController == null)
            {
                playerController = FindFirstObjectByType<FirstPersonController>();
            }

            var seated = playerController == null || playerController.IsSeated;
            var state = seated ? 1 : 0;
            if (state != lastSeatedState)
            {
                lastSeatedState = state;
                OfficeHudPaperTheme.SetPostureHints(paperRefs, seated);
            }
        }

        private static float ResolveTrackWidth(RectTransform fill)
        {
            if (fill == null)
            {
                return 0f;
            }

            if (fill.parent != null && fill.name.EndsWith("_Fill", StringComparison.Ordinal))
            {
                var trackName = fill.name.Substring(0, fill.name.Length - "_Fill".Length) + "_Track";
                if (fill.parent.Find(trackName) is RectTransform siblingTrack && siblingTrack.sizeDelta.x > 0f)
                {
                    return siblingTrack.sizeDelta.x;
                }
            }

            if (fill.parent is RectTransform track && track.sizeDelta.x > 0f)
            {
                return track.sizeDelta.x;
            }

            return fill.sizeDelta.x;
        }

        public void Refresh(GameClock clock, MeterSystem meters, FireCondition fire = null)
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
                    objectiveDay.text = "HARI " + clock.Day + " / 5  \u2022  POSKO BTT";
                }
            }

            var corruption = Mathf.RoundToInt(Mathf.Clamp(meters.Corruption, 0f, MeterSystem.MaxValue));
            if (corruption != lastCorruption)
            {
                lastCorruption = corruption;
                SetMeter(corruption, corruptionValue, corruptionFill, corruptionWidth);
                OfficeHudPaperTheme.UpdateCorruptionStamp(paperRefs?.CorruptionStamp, corruption);
            }

            var suspicion = Mathf.RoundToInt(Mathf.Clamp(meters.Suspicion, 0f, MeterSystem.MaxValue));
            if (suspicion != lastSuspicion)
            {
                lastSuspicion = suspicion;
                SetMeter(suspicion, suspicionValue, suspicionFill, suspicionWidth);
                OfficeHudPaperTheme.UpdateSuspicionStamp(paperRefs?.SuspicionStamp, suspicion);
            }

            if (fire == null)
            {
                return;
            }

            var fireContainment = Mathf.RoundToInt(Mathf.Clamp(fire.Containment, 0f, MeterSystem.MaxValue));
            if (fireContainment != lastFire)
            {
                lastFire = fireContainment;
                SetMeter(fireContainment, fireValue, fireFill, fireWidth);
            }

            var handled = fire.ApiTertangani ? 1 : 0;
            if (handled != lastFireHandled)
            {
                lastFireHandled = handled;
                if (fireStatus != null)
                {
                    fireStatus.text = handled == 1 ? "STATUS: TERTANGANI" : "STATUS: BELUM TERTANGANI";
                    fireStatus.color = handled == 1 ? FireHandledColor : FireUnhandledColor;
                }
            }

            var colorState = handled == 1 ? 2 : (fireContainment >= 50 ? 1 : 0);
            if (colorState != lastFireColor)
            {
                lastFireColor = colorState;
                if (fireFillImage != null)
                {
                    fireFillImage.color = colorState == 2
                        ? FireHandledColor
                        : (colorState == 1 ? FireWarnColor : FireUnhandledColor);
                }
            }
        }

        public void SetObjective(string text)
        {
            if (objectiveText != null && !string.IsNullOrEmpty(text))
            {
                objectiveText.text = text;
            }
        }

        public void SetInvestigationWarning(float suspicion, float threshold, bool inspectorScheduled)
        {
            if (investigationWarning == null)
            {
                return;
            }

            var warning = inspectorScheduled || suspicion >= threshold;
            investigationWarning.text = inspectorScheduled
                ? "INSPEKTUR DIJADWALKAN"
                : warning
                    ? "PERINGATAN INVESTIGASI  |  " + Mathf.RoundToInt(suspicion) + "%"
                    : "AMBANG PENYELIDIKAN  |  " + Mathf.RoundToInt(threshold) + "%";

            var color = warning
                ? OfficeHudPaperTheme.StampRed
                : OfficeHudPaperTheme.InkMuted;
            if (warning)
            {
                color.a = Mathf.Lerp(0.68f, 1f, (Mathf.Sin(Time.unscaledTime * 5f) + 1f) * 0.5f);
            }

            investigationWarning.color = color;
        }

        public void SetAgenda(string text, int lineCount)
        {
            if (objectiveText != null)
            {
                objectiveText.text = text ?? string.Empty;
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
