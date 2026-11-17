using System;
using System.Globalization;
using FiveDaysOfHaze.Budgeting;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class BudgetPanelView : MonoBehaviour
    {
        private const int PositionCount = 4;

        [SerializeField] private Slider[] positionSliders = Array.Empty<Slider>();
        [SerializeField] private Text[] positionValues = Array.Empty<Text>();
        [SerializeField] private Text[] positionStatuses = Array.Empty<Text>();
        [SerializeField] private Slider skimSlider;
        [SerializeField] private Text skimValue;
        [SerializeField] private Text totalValue;
        [SerializeField] private Text effectiveValue;
        [SerializeField] private Text warningText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button commitButton;
        [SerializeField] private Text commitLabel;
        [SerializeField] private PieChartGraphic pie;
        [SerializeField] private Text[] logLines = Array.Empty<Text>();

        private static readonly Color[] SliceColors =
        {
            new Color(0.850f, 0.330f, 0.200f, 1f),
            new Color(0.100f, 0.450f, 0.750f, 1f),
            new Color(0.200f, 0.620f, 0.380f, 1f),
            new Color(0.450f, 0.500f, 0.580f, 1f),
            new Color(0.550f, 0.160f, 0.160f, 1f)
        };

        private BudgetManager _budget;
        private bool _updating;
        private bool _hooked;

        private void Awake()
        {
            Hook();
        }

        private void OnDestroy()
        {
            Unhook();
        }

        public void Bind(BudgetManager budget)
        {
            _budget = budget;
            Hook();
            Refresh();
        }

        private void Hook()
        {
            if (_hooked)
            {
                return;
            }

            _hooked = true;

            for (var i = 0; i < positionSliders.Length; i++)
            {
                var slider = positionSliders[i];
                if (slider == null)
                {
                    continue;
                }

                slider.minValue = 0f;
                slider.maxValue = 1f;
                var index = i;
                slider.onValueChanged.AddListener(_ => OnPositionChanged(index));
            }

            if (skimSlider != null)
            {
                skimSlider.minValue = 0f;
                skimSlider.maxValue = 1f;
                skimSlider.onValueChanged.AddListener(_ => OnSkimChanged());
            }

            if (commitButton != null)
            {
                commitButton.onClick.AddListener(Commit);
            }
        }

        private void Unhook()
        {
            if (!_hooked)
            {
                return;
            }

            _hooked = false;

            for (var i = 0; i < positionSliders.Length; i++)
            {
                positionSliders[i]?.onValueChanged.RemoveAllListeners();
            }

            skimSlider?.onValueChanged.RemoveAllListeners();
            commitButton?.onClick.RemoveAllListeners();
        }

        private void OnPositionChanged(int changedIndex)
        {
            if (_updating || _budget == null || _budget.IsCommitted)
            {
                return;
            }

            if (changedIndex < 0 || changedIndex >= PositionCount || changedIndex >= positionSliders.Length)
            {
                return;
            }

            var slider = positionSliders[changedIndex];
            if (slider == null)
            {
                return;
            }

            var value = Mathf.Clamp01(slider.value);
            var total = Math.Max(1L, _budget.TotalBudget);
            var otherSum = 0L;
            for (var i = 0; i < PositionCount; i++)
            {
                if (i != changedIndex)
                {
                    otherSum += _budget.Allocated((BudgetCategory)i);
                }
            }

            var maxAmount = Math.Max(0L, total - otherSum);
            var desired = (long)Math.Round(value * total / 1000d, MidpointRounding.AwayFromZero) * 1000L;
            desired = Math.Clamp(desired, 0L, maxAmount);

            _updating = true;
            slider.SetValueWithoutNotify((float)desired / total);
            _updating = false;

            _budget.SetAllocation((BudgetCategory)changedIndex, desired);
            Refresh();
        }

        private void OnSkimChanged()
        {
            if (_updating || _budget == null || _budget.IsCommitted || skimSlider == null)
            {
                return;
            }

            var percent = Mathf.Lerp(0f, _budget.MaxSkimPercent, Mathf.Clamp01(skimSlider.value));
            _budget.SetSkimPercent(percent);
            Refresh();
        }

        private void Commit()
        {
            if (_budget == null || !_budget.Commit())
            {
                return;
            }

            Refresh();
        }

        private void Refresh()
        {
            if (_budget == null)
            {
                return;
            }

            var budget = _budget;
            var totalBudget = Math.Max(1L, budget.TotalBudget);

            _updating = true;
            for (var i = 0; i < PositionCount && i < positionSliders.Length; i++)
            {
                if (positionSliders[i] != null)
                {
                    positionSliders[i].SetValueWithoutNotify((float)budget.Allocated((BudgetCategory)i) / totalBudget);
                }
            }

            if (skimSlider != null)
            {
                var maxSkim = Mathf.Max(0.0001f, budget.MaxSkimPercent);
                skimSlider.SetValueWithoutNotify(Mathf.Clamp01(budget.SkimPercent / maxSkim));
            }

            _updating = false;

            var locked = budget.IsCommitted;
            for (var i = 0; i < PositionCount && i < positionSliders.Length; i++)
            {
                if (positionSliders[i] != null)
                {
                    positionSliders[i].interactable = !locked;
                }
            }

            if (skimSlider != null)
            {
                skimSlider.interactable = !locked;
            }

            for (var i = 0; i < PositionCount; i++)
            {
                var category = (BudgetCategory)i;
                if (positionValues != null && i < positionValues.Length && positionValues[i] != null)
                {
                    positionValues[i].text = Money(budget.Allocated(category));
                }

                if (positionStatuses != null && i < positionStatuses.Length && positionStatuses[i] != null)
                {
                    positionStatuses[i].text = budget.IsCommitted ? "TERKUNCI" : "AKTIF";
                }
            }

            if (totalValue != null)
            {
                totalValue.text = Money(budget.TotalAllocated);
            }

            var skimPercent = Mathf.RoundToInt(budget.SkimPercent);
            if (skimValue != null)
            {
                skimValue.text = Money(budget.SkimAmount) + "  (" + skimPercent + "%)";
            }

            if (effectiveValue != null)
            {
                effectiveValue.text = Money(budget.EffectiveTotal);
            }

            if (commitButton != null)
            {
                commitButton.interactable = !budget.IsCommitted;
            }

            if (commitLabel != null)
            {
                commitLabel.text = budget.IsCommitted ? "ALOKASI TERKUNCI" : "SAHKAN ALOKASI";
            }

            var remaining = budget.TotalBudget - budget.TotalAllocated;
            if (statusText != null)
            {
                statusText.text = budget.IsCommitted
                    ? "TERSIMPAN & TERKUNCI"
                    : "DRAF  •  Sisa " + Money(Math.Max(0L, remaining));
            }

            var damkar = budget.Allocated(BudgetCategory.Damkar);
            var damkarShare = (float)damkar / totalBudget;
            var lowDamkar = damkarShare < budget.Settings.damkarWarningShare && damkar < budget.Settings.damkar;

            if (warningText != null)
            {
                if (budget.IsCommitted)
                {
                    warningText.text = "Alokasi telah disahkan. Slider dikunci sampai hari berikutnya.";
                }
                else if (remaining <= 0L)
                {
                    warningText.text = "Seluruh anggaran sudah dialokasikan. Geser pos lain untuk mengubah komposisi.";
                }
                else if (lowDamkar)
                {
                    warningText.text = "PERINGATAN: porsi Damkar di bawah 20% dan lebih rendah dari usulan awal. Kecurigaan +5 saat disahkan.";
                }
                else if (budget.SkimPercent > 0f)
                {
                    warningText.text = "POTONGAN AKTIF: " + skimPercent + "% anggaran dialihkan. Korupsi +" + skimPercent + " saat disahkan.";
                }
                else
                {
                    warningText.text = "Sisa " + Money(remaining) + " belum dialokasikan. Setiap pos bergerak independen.";
                }
            }

            if (pie != null)
            {
                var fractions = new float[5];
                for (var i = 0; i < PositionCount; i++)
                {
                    fractions[i] = (float)budget.Effective((BudgetCategory)i) / totalBudget;
                }

                fractions[4] = (float)budget.SkimAmount / totalBudget;
                pie.SetSlices(fractions, SliceColors);
            }

            if (logLines != null)
            {
                if (logLines.Length > 0 && logLines[0] != null)
                {
                    logLines[0].text = "POS: Damkar " + Money(budget.Allocated(BudgetCategory.Damkar))
                        + "  |  Water Bombing " + Money(budget.Allocated(BudgetCategory.WaterBombing));
                }

                if (logLines.Length > 1 && logLines[1] != null)
                {
                    logLines[1].text = "LOGISTIK: " + Money(budget.Allocated(BudgetCategory.Logistik))
                        + "  |  LAIN-LAIN: " + Money(budget.Allocated(BudgetCategory.LainLain))
                        + "  |  POTONGAN: " + Money(budget.SkimAmount);
                }

                if (logLines.Length > 2 && logLines[2] != null)
                {
                    logLines[2].text = budget.IsCommitted
                        ? "STATUS: Keputusan tersimpan di SIPD. Tekan F2 untuk hotspot atau F3 untuk arsip bawahan."
                        : "STATUS: Draf alokasi. Perubahan belum disahkan dan belum mengikat.";
                }
            }
        }

        private static string Money(long value)
        {
            return "Rp " + value.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
        }
    }
}
