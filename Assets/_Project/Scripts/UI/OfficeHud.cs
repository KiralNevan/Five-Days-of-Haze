using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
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
        [SerializeField] private Text fireValue;
        [SerializeField] private Text fireStatus;
        [SerializeField] private RectTransform corruptionFill;
        [SerializeField] private RectTransform suspicionFill;
        [SerializeField] private RectTransform fireFill;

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
        private RectTransform objectivePanel;
        private Text objectiveTitle;
        private bool agendaStyled;
        private int lastMinuteOfDay = int.MinValue;
        private int lastDay = int.MinValue;
        private int lastCorruption = int.MinValue;
        private int lastSuspicion = int.MinValue;
        private int lastFire = int.MinValue;
        private int lastFireHandled = int.MinValue;
        private int lastFireColor = int.MinValue;

        private void Awake()
        {
            corruptionWidth = ResolveTrackWidth(corruptionFill);
            suspicionWidth = ResolveTrackWidth(suspicionFill);
            fireWidth = ResolveTrackWidth(fireFill);
            fireFillImage = fireFill != null ? fireFill.GetComponent<Image>() : null;

            if (objectiveText != null)
            {
                objectivePanel = objectiveText.rectTransform.parent as RectTransform;
                if (objectivePanel != null)
                {
                    objectivePanel.gameObject.SetActive(false);
                }

                var titleTransform = objectiveText.rectTransform.parent.Find("Objective_Title");
                if (titleTransform != null)
                {
                    objectiveTitle = titleTransform.GetComponent<Text>();
                    if (objectiveTitle != null)
                    {
                        objectiveTitle.text = "AGENDA KERJA HARI INI";
                    }
                }
            }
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

        public void SetAgenda(string text, int lineCount)
        {
            if (objectiveText == null)
            {
                return;
            }

            if (!agendaStyled)
            {
                agendaStyled = true;
                objectivePanel = objectiveText.rectTransform.parent as RectTransform;
                objectiveText.fontSize = 12;
                objectiveText.lineSpacing = 1.05f;
                objectiveText.alignment = TextAnchor.UpperLeft;
                objectiveText.horizontalOverflow = HorizontalWrapMode.Wrap;
                objectiveText.verticalOverflow = VerticalWrapMode.Overflow;

                if (objectivePanel != null)
                {
                    var panelSize = objectivePanel.sizeDelta;
                    objectiveText.rectTransform.sizeDelta = new Vector2(
                        Mathf.Max(objectiveText.rectTransform.sizeDelta.x, panelSize.x - 28f),
                        objectiveText.rectTransform.sizeDelta.y);
                }
            }

            if (objectivePanel != null)
            {
                var panelSize = objectivePanel.sizeDelta;
                var panelHeight = Mathf.Max(140f, 62f + Mathf.Max(1, lineCount) * 18f);
                objectivePanel.sizeDelta = new Vector2(panelSize.x, panelHeight);
                var textSize = objectiveText.rectTransform.sizeDelta;
                objectiveText.rectTransform.sizeDelta = new Vector2(textSize.x, panelHeight - 42f);
            }

            objectiveText.text = text ?? string.Empty;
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
