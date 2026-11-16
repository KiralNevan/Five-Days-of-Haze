using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class MonitorShell : MonoBehaviour
    {
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private Text[] tabLabels;
        [SerializeField] private Text contentTitle;
        [SerializeField] private Text contentSub;
        [SerializeField] private GameObject[] alokasiPanels;

        private static readonly string[] Titles =
        {
            "RENCANA ALOKASI BELANJA TIDAK TERDUGA (BTT)",
            "PETA SEBARAN TITIK PANAS (HOTSPOT)",
            "REALISASI & SERAPAN DANA DARURAT",
            "PENGAJUAN PROPOSAL BELANJA MENDESAK"
        };

        private static readonly Color ActiveColor = new Color(0.145f, 0.360f, 0.570f);
        private static readonly Color IdleColor = new Color(0.400f, 0.420f, 0.430f);
        private static readonly Color ActiveTabBackground = new Color(0.982f, 0.982f, 0.972f);
        private static readonly Color IdleTabBackground = new Color(0.835f, 0.845f, 0.830f);

        private int activeTab;
        private string status = string.Empty;

        private void Awake()
        {
            if (tabButtons == null)
            {
                return;
            }

            for (var i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null)
                {
                    continue;
                }

                var index = i;
                tabButtons[i].onClick.AddListener(() => Select(index));
            }
        }

        private void OnEnable()
        {
            Apply(activeTab);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.f1Key.wasPressedThisFrame)
            {
                Select(0);
            }
            else if (keyboard.f2Key.wasPressedThisFrame)
            {
                Select(1);
            }
            else if (keyboard.f3Key.wasPressedThisFrame)
            {
                Select(2);
            }
            else if (keyboard.f4Key.wasPressedThisFrame)
            {
                Select(3);
            }
        }

        public void SetStatus(string text)
        {
            text ??= string.Empty;
            if (status == text)
            {
                return;
            }

            status = text;
            if (contentSub != null)
            {
                contentSub.text = status;
            }
        }

        public void Select(int index)
        {
            if (index < 0 || index >= Titles.Length)
            {
                return;
            }

            activeTab = index;
            Apply(index);
        }

        private void Apply(int index)
        {
            if (tabLabels != null)
            {
                for (var i = 0; i < tabLabels.Length; i++)
                {
                    if (tabLabels[i] != null)
                    {
                        tabLabels[i].color = i == index ? ActiveColor : IdleColor;
                    }
                }
            }

            if (tabButtons != null)
            {
                for (var i = 0; i < tabButtons.Length; i++)
                {
                    if (tabButtons[i] == null)
                    {
                        continue;
                    }

                    var background = tabButtons[i].GetComponent<Image>();
                    if (background != null)
                    {
                        background.color = i == index ? ActiveTabBackground : IdleTabBackground;
                    }

                    var bar = tabButtons[i].transform.Find("Active_Bar");
                    if (bar != null)
                    {
                        bar.gameObject.SetActive(i == index);
                    }
                }
            }

            if (contentTitle != null)
            {
                contentTitle.text = Titles[index];
            }

            if (contentSub != null && !string.IsNullOrEmpty(status))
            {
                contentSub.text = status;
            }

            if (alokasiPanels != null)
            {
                for (var i = 0; i < alokasiPanels.Length; i++)
                {
                    if (alokasiPanels[i] != null)
                    {
                        alokasiPanels[i].SetActive(index == 0);
                    }
                }
            }
        }
    }
}
