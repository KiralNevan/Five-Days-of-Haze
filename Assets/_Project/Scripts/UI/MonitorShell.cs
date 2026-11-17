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
            "PETA SEBARAN TITIK PANAS (HOTSPOT) KALTENG",
            "REALISASI & SERAPAN DANA DARURAT",
            "PENGAJUAN PROPOSAL BELANJA MENDESAK"
        };

        private static readonly string[] SecondaryPanelNames =
        {
            null,
            "TabPanel_Hotspot",
            "TabPanel_Realisasi",
            "TabPanel_Pengajuan"
        };

        private static readonly Color ActiveColor = new Color(0.067f, 0.220f, 0.420f);
        private static readonly Color IdleColor = new Color(0.320f, 0.360f, 0.410f);
        private static readonly Color ActiveTabBackground = new Color(0.992f, 0.992f, 0.988f);
        private static readonly Color IdleTabBackground = new Color(0.875f, 0.890f, 0.905f);

        private int activeTab;
        private string status = string.Empty;
        private GameObject[] secondaryPanels;

        private void Awake()
        {
            CacheSecondaryPanels();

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
            if (secondaryPanels == null)
            {
                CacheSecondaryPanels();
            }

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

        private void CacheSecondaryPanels()
        {
            Transform terminal = transform.Find("Monitor_Terminal");
            if (terminal == null)
            {
                return;
            }

            secondaryPanels = new GameObject[SecondaryPanelNames.Length];
            for (var i = 1; i < SecondaryPanelNames.Length; i++)
            {
                Transform found = terminal.Find(SecondaryPanelNames[i]);
                if (found != null)
                {
                    secondaryPanels[i] = found.gameObject;
                }
            }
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

            if (secondaryPanels != null)
            {
                for (var i = 1; i < secondaryPanels.Length; i++)
                {
                    if (secondaryPanels[i] != null)
                    {
                        secondaryPanels[i].SetActive(i == index);
                    }
                }
            }
        }
    }
}
