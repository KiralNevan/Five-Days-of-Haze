using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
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
        [SerializeField] private BudgetPanelView budgetPanel;

        private static readonly string[] Titles =
        {
            "Alokasi Anggaran Penanganan Karhutla",
            "Sebaran Titik Panas (Hotspot) Kalteng",
            "Arsip Laporan & Realisasi Bawahan",
            "Laporan Harian ke Pimpinan"
        };

        private static readonly string[] SecondaryPanelNames =
        {
            null,
            "TabPanel_Hotspot",
            "TabPanel_Realisasi",
            "TabPanel_Pengajuan"
        };

        private static readonly string[] TabIds =
        {
            "alokasi",
            "hotspot",
            "arsip",
            "laporan"
        };

        private static readonly Color ActiveColor = Color.white;
        private static readonly Color IdleColor = new Color(0.860f, 0.915f, 0.985f);
        private static readonly Color ActiveTabBackground = Color.clear;
        private static readonly Color IdleTabBackground = Color.clear;

        private int activeTab;
        private string status = string.Empty;
        private GameObject[] secondaryPanels;
        private EventBus bus;

        // Windows XP Desktop layer
        private GameObject xpDesktop;
        private GameObject sipdWindow;
        private GameObject startMenu;
        private GameObject noteWindow;
        private GameObject sipdTaskButton;
        private Text trayClockText;
        private GameObject worldXpOverlay;
        private bool sipdLaunched;
        private XpChromeBrowserView chromeBrowser;

        private void Awake()
        {
            CacheReferences();

            if (tabButtons != null)
            {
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
        }

        private void OnEnable()
        {
            if (secondaryPanels == null || xpDesktop == null || chromeBrowser == null)
            {
                CacheReferences();
            }

            // Setiap membuka komputer, selalu masuk ke halaman desktop Windows XP terlebih dahulu
            ShowDesktopOnly();
        }

        private void Update()
        {
            if (sipdWindow == null || !sipdWindow.activeSelf)
            {
                return;
            }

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

        public void SetClock(int hour, int minute)
        {
            if (trayClockText != null)
            {
                trayClockText.text = hour.ToString("00") + ":" + minute.ToString("00") + " WIB";
            }
        }

        public void BindBus(EventBus eventBus)
        {
            bus = eventBus;
        }

        public void BindBudget(BudgetManager budget)
        {
            if (budgetPanel == null)
            {
                budgetPanel = GetComponentInChildren<BudgetPanelView>(true);
            }

            budgetPanel?.Bind(budget);
        }

        public void Select(int index)
        {
            if (index < 0 || index >= Titles.Length)
            {
                return;
            }

            activeTab = index;
            Apply(index);
            bus?.Publish(new TabOpened(TabIds[index]));
        }

        public void OpenChrome()
        {
            if (chromeBrowser == null)
            {
                CacheReferences();
            }

            if (startMenu != null)
            {
                startMenu.SetActive(false);
            }

            if (noteWindow != null)
            {
                noteWindow.SetActive(false);
            }

            if (sipdWindow != null && sipdWindow.activeSelf)
            {
                MinimizeSipd();
            }

            if (worldXpOverlay != null)
            {
                worldXpOverlay.SetActive(false);
            }

            chromeBrowser?.Open();
        }

        public void NotifyChromeClosed()
        {
            bool sipdVisible = sipdWindow != null && sipdWindow.activeSelf;
            if (!sipdVisible && worldXpOverlay != null)
            {
                worldXpOverlay.SetActive(true);
            }
        }

        public void OpenSipd()
        {
            if (sipdWindow == null)
            {
                CacheReferences();
            }

            sipdLaunched = true;
            if (chromeBrowser != null && chromeBrowser.IsOpen)
            {
                chromeBrowser.Minimize();
            }

            if (startMenu != null)
            {
                startMenu.SetActive(false);
            }

            if (noteWindow != null)
            {
                noteWindow.SetActive(false);
            }

            if (sipdWindow != null)
            {
                sipdWindow.SetActive(true);
            }

            if (sipdTaskButton != null)
            {
                sipdTaskButton.SetActive(true);
            }

            if (worldXpOverlay != null)
            {
                worldXpOverlay.SetActive(false);
            }

            Apply(activeTab);
        }

        public void CloseSipd()
        {
            sipdLaunched = false;
            if (sipdWindow != null)
            {
                sipdWindow.SetActive(false);
            }

            if (sipdTaskButton != null)
            {
                sipdTaskButton.SetActive(false);
            }

            bool chromeVisible = chromeBrowser != null && chromeBrowser.IsOpen;
            if (!chromeVisible && worldXpOverlay != null)
            {
                worldXpOverlay.SetActive(true);
            }
        }

        public void MinimizeSipd()
        {
            if (sipdWindow != null)
            {
                sipdWindow.SetActive(false);
            }

            if (sipdTaskButton != null)
            {
                sipdTaskButton.SetActive(true);
            }
        }

        public void ToggleSipdFromTaskbar()
        {
            if (sipdWindow != null && sipdWindow.activeSelf)
            {
                MinimizeSipd();
            }
            else
            {
                OpenSipd();
            }
        }

        public void ToggleStartMenu()
        {
            if (startMenu != null)
            {
                startMenu.SetActive(!startMenu.activeSelf);
            }
        }

        public void OpenNoteWindow()
        {
            if (chromeBrowser != null && chromeBrowser.IsOpen)
            {
                chromeBrowser.Minimize();
            }

            if (startMenu != null)
            {
                startMenu.SetActive(false);
            }

            if (noteWindow != null)
            {
                noteWindow.SetActive(true);
            }
        }

        public void CloseNoteWindow()
        {
            if (noteWindow != null)
            {
                noteWindow.SetActive(false);
            }
        }

        public void ExitComputer()
        {
            if (startMenu != null)
            {
                startMenu.SetActive(false);
            }

            var player = FindFirstObjectByType<FiveDaysOfHaze.Player.FirstPersonController>();
            if (player != null)
            {
                player.CloseOverlay();
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void ShowDesktopOnly()
        {
            sipdLaunched = false;
            if (xpDesktop != null)
            {
                xpDesktop.SetActive(true);
            }

            if (sipdWindow != null)
            {
                sipdWindow.SetActive(false);
            }

            if (startMenu != null)
            {
                startMenu.SetActive(false);
            }

            if (noteWindow != null)
            {
                noteWindow.SetActive(false);
            }

            if (sipdTaskButton != null)
            {
                sipdTaskButton.SetActive(false);
            }

            chromeBrowser?.Close();

            if (worldXpOverlay != null)
            {
                worldXpOverlay.SetActive(true);
            }
        }

        private void CacheReferences()
        {
            Transform sipdWinTf = transform.Find("XP_Sipd_Window");
            Transform terminal = sipdWinTf != null ? sipdWinTf.Find("Monitor_Terminal") : transform.Find("Monitor_Terminal");
            if (sipdWinTf != null)
            {
                sipdWindow = sipdWinTf.gameObject;
                BindButton(sipdWinTf, "Btn_Sipd_Close", CloseSipd);
                BindButton(sipdWinTf, "Btn_Sipd_Min", MinimizeSipd);
            }
            else if (terminal != null)
            {
                sipdWindow = terminal.gameObject;
                BindButton(terminal, "Btn_Sipd_Close", CloseSipd);
                BindButton(terminal, "Btn_Sipd_Min", MinimizeSipd);
            }

            if (terminal != null)
            {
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

            GameObject worldCanvas = GameObject.Find("Monitor_WorldUI");
            if (worldCanvas != null)
            {
                Transform overlay = worldCanvas.transform.Find("World_XP_Overlay");
                if (overlay != null)
                {
                    worldXpOverlay = overlay.gameObject;
                }
            }

            Transform desktop = transform.Find("XP_Desktop_Root");
            if (desktop != null)
            {
                xpDesktop = desktop.gameObject;

                Transform balloon = desktop.Find("XP_Tray_Balloon");
                if (balloon != null)
                {
                    BindButton(balloon, "Btn_Balloon_Close", () => balloon.gameObject.SetActive(false));
                }

                Transform startMenuTf = desktop.Find("XP_StartMenu");
                if (startMenuTf != null)
                {
                    startMenu = startMenuTf.gameObject;
                    BindButton(startMenuTf, "StartItem_SIPD", OpenSipd);
                    BindButton(startMenuTf, "StartItem_Note", OpenNoteWindow);
                    BindButton(startMenuTf, "StartItem_Exit", ExitComputer);
                }

                Transform noteTf = desktop.Find("XP_NoteWindow");
                if (noteTf != null)
                {
                    noteWindow = noteTf.gameObject;
                    BindButton(noteTf, "Btn_Note_Close", CloseNoteWindow);
                }

                Transform taskbar = desktop.Find("XP_Taskbar");
                if (taskbar != null)
                {
                    BindButton(taskbar, "XP_StartButton", ToggleStartMenu);
                    Transform taskBtn = taskbar.Find("Task_SIPD_Btn");
                    if (taskBtn != null)
                    {
                        sipdTaskButton = taskBtn.gameObject;
                        BindButton(taskbar, "Task_SIPD_Btn", ToggleSipdFromTaskbar);
                    }

                    Transform clockTf = taskbar.Find("XP_Tray_Clock");
                    if (clockTf != null)
                    {
                        trayClockText = clockTf.GetComponent<Text>();
                    }
                }

                BindButton(desktop, "Icon_SIPD", OpenSipd);
                BindButton(desktop, "Icon_Folder", OpenNoteWindow);
                BindButton(desktop, "Icon_Trash", OpenNoteWindow);

                chromeBrowser = XpChromeBrowserView.Attach(
                    this,
                    desktop,
                    worldXpOverlay != null ? worldXpOverlay.transform : null);
            }
        }

        private static void BindButton(Transform parent, string childName, UnityEngine.Events.UnityAction action)
        {
            Transform t = parent.Find(childName);
            if (t == null)
            {
                return;
            }

            Button btn = t.GetComponent<Button>();
            if (btn == null)
            {
                return;
            }

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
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

            if (!sipdLaunched && sipdWindow != null)
            {
                sipdWindow.SetActive(false);
            }
        }
    }
}
