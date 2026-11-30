using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VoltstroStudios.UnityWebBrowser;
using VoltstroStudios.UnityWebBrowser.Communication;
using VoltstroStudios.UnityWebBrowser.Core;
using VoltstroStudios.UnityWebBrowser.Core.Engines;
using VoltstroStudios.UnityWebBrowser.Logging;
using VoltstroStudios.UnityWebBrowser.Shared;
using VoltstroStudios.UnityWebBrowser.Shared.Popups;
using UwbResolution = VoltstroStudios.UnityWebBrowser.Shared.Resolution;

namespace FiveDaysOfHaze.UI
{
    public sealed class XpChromeBrowserView : MonoBehaviour
    {
        private sealed class QuietUwbLogger : IWebBrowserLogger
        {
            public void Debug(object message)
            {
                // Suppress verbose Chromium/website info logs
            }

            public void Warn(object message)
            {
                var text = message != null ? message.ToString() : string.Empty;
                if (text.Contains("CEF Engine Browser Console"))
                {
                    return;
                }

                UnityEngine.Debug.LogWarning("[UWB] " + text);
            }

            public void Error(object message)
            {
                var text = message != null ? message.ToString() : string.Empty;
                if (text.Contains("CEF Engine Browser Console"))
                {
                    return;
                }

                UnityEngine.Debug.LogError("[UWB] " + text);
            }
        }

        private sealed class CefViewportFocusBridge : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
        {
            public Action OnViewportClicked;
            public Action OnViewportEntered;
            public Action OnViewportExited;

            public void OnPointerDown(PointerEventData eventData)
            {
                OnViewportClicked?.Invoke();
            }

            public void OnPointerEnter(PointerEventData eventData)
            {
                OnViewportEntered?.Invoke();
            }

            public void OnPointerExit(PointerEventData eventData)
            {
                OnViewportExited?.Invoke();
            }
        }

        private sealed class BrowserTabSlot
        {
            public GameObject Root;
            public RectTransform Rect;
            public Button Button;
            public Image Background;
            public Text Label;
            public Button CloseButton;
            public Text CloseLabel;
            public string DefaultTitle;
            public string CurrentTitle;
            public string Url;
        }

        private static readonly Color TabStripBg = new Color(0.816f, 0.851f, 0.902f, 1f);
        private static readonly Color TabInactiveBg = new Color(0.875f, 0.902f, 0.941f, 1f);
        private static readonly Color ToolbarBg = new Color(0.945f, 0.953f, 0.961f, 1f);
        private static readonly Color BookmarkBg = new Color(0.973f, 0.976f, 0.980f, 1f);
        private static readonly Color BorderLine = new Color(0.780f, 0.804f, 0.835f, 1f);
        private static readonly Color InkDark = new Color(0.125f, 0.129f, 0.141f, 1f);
        private static readonly Color InkMuted = new Color(0.373f, 0.388f, 0.408f, 1f);
        private static readonly Color ChromeBlue = new Color(0.259f, 0.522f, 0.957f, 1f);
        private static readonly Color ChromeRed = new Color(0.918f, 0.263f, 0.208f, 1f);
        private static readonly Color ChromeYellow = new Color(0.984f, 0.737f, 0.020f, 1f);
        private static readonly Color ChromeGreen = new Color(0.204f, 0.659f, 0.325f, 1f);

        private const string HomeUrl = "https://www.google.com";
        private const uint BrowserWidth = 1368;
        private const uint BrowserHeight = 576;
        private const int MaxTabs = 8;

        private static Sprite _chromeIconSprite;

        private MonitorShell _shell;
        private Font _font;
        private Font _boldFont;
        private GameObject _window;
        private GameObject _taskbarButton;
        private RectTransform _tabStrip;
        private Button _newTabButton;
        private InputField _addressInput;
        private Text _statusBarText;
        private Text _muteButtonLabel;
        private Image _progressBarFill;
        private GameObject _loadingOverlay;
        private Text _loadingOverlayText;

        private WebBrowserUIBasic _cefBrowser;
        private RectTransform _cefViewportRect;
        private TCPCommunicationLayer _commLayer;
        private SafeUwbInputSystemHandler _inputHandler;
        private bool _cefConfigured;
        private bool _cefConnected;
        private bool _cefInputActive;
        private bool _audioMuted;
        private string _pendingUrl;

        private static readonly FieldInfo CoroutineField = typeof(RawImageUwbClientInputHandler)
            .GetField("keyboardAndMouseHandlerCoroutine", BindingFlags.Instance | BindingFlags.NonPublic);

        private readonly List<BrowserTabSlot> _tabs = new List<BrowserTabSlot>();
        private int _activeTabIndex;
        private int _tabCounter;
        private readonly ConcurrentQueue<Action> _mainThreadQueue = new ConcurrentQueue<Action>();

        public bool IsOpen => _window != null && _window.activeSelf;

        public static XpChromeBrowserView Attach(MonitorShell shell, Transform xpDesktop, Transform worldXpOverlay)
        {
            if (shell == null || xpDesktop == null)
            {
                return null;
            }

            var existing = shell.GetComponent<XpChromeBrowserView>();
            if (existing != null)
            {
                return existing;
            }

            var view = shell.gameObject.AddComponent<XpChromeBrowserView>();
            view._shell = shell;
            view.ResolveFonts(xpDesktop);
            view.BuildDesktopIcon(xpDesktop);
            view.BuildWorldIcon(worldXpOverlay);
            view.BuildTaskbarButton(xpDesktop);
            view.BuildBrowserWindow(xpDesktop);
            view.HideWindow(false);
            return view;
        }

        private void Update()
        {
            while (_mainThreadQueue.TryDequeue(out Action action))
            {
                action?.Invoke();
            }

            if (_cefBrowser != null && _cefBrowser.browserClient != null)
            {
                if (!_cefConnected && _cefBrowser.browserClient.IsConnected && _cefBrowser.browserClient.ReadySignalReceived)
                {
                    MarkCefConnected();
                }

                SyncCefHoverState();
            }
        }

        private void SyncCefHoverState()
        {
            if (!_cefConnected || _cefBrowser == null || _cefViewportRect == null || _window == null || !_window.activeInHierarchy)
            {
                return;
            }

            if (_loadingOverlay != null && _loadingOverlay.activeInHierarchy)
            {
                return;
            }

            var mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            Vector2 screenPos = mouse.position.ReadValue();
            Canvas canvas = _cefBrowser.Image != null ? _cefBrowser.Image.canvas : null;
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            bool inside = RectTransformUtility.RectangleContainsScreenPoint(_cefViewportRect, screenPos, cam);

            // Jika kursor sudah berada di dalam viewport saat CEF baru terhubung atau jendela baru dibuka,
            // pastikan coroutine input UWB langsung berjalan tanpa perlu menggeser mouse keluar-masuk dulu.
            if (inside && !_cefInputActive)
            {
                _cefInputActive = true;
                _cefBrowser.OnPointerEnter(new PointerEventData(EventSystem.current));
            }
            else if (!inside && _cefInputActive)
            {
                FlushCefHeldKeys(true);
                _cefInputActive = false;
                _cefBrowser.OnPointerExit(new PointerEventData(EventSystem.current));
                CoroutineField?.SetValue(_cefBrowser, null);
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (_cefConnected)
            {
                FlushCefHeldKeys(true);
            }
        }

        private void FlushCefHeldKeys(bool includeModifiers)
        {
            if (!_cefConnected || _cefBrowser == null || _cefBrowser.browserClient == null || _inputHandler == null)
            {
                return;
            }

            var client = _cefBrowser.browserClient;
            if (!client.IsConnected || !client.ReadySignalReceived || client.HasDisposed)
            {
                return;
            }

            WindowsKey[] keysUp = _inputHandler.DrainHeldKeys(includeModifiers);
            if (keysUp.Length == 0)
            {
                return;
            }

            try
            {
                client.SendKeyboardControls(Array.Empty<WindowsKey>(), keysUp, Array.Empty<char>());
            }
            catch
            {
                // Ignore transient IPC disconnect during shutdown
            }
        }

        private void HandleViewportEntered()
        {
            if (_cefConnected)
            {
                _cefInputActive = true;
            }
        }

        private void HandleViewportExited()
        {
            FlushCefHeldKeys(true);
            _cefInputActive = false;
            if (_cefBrowser != null)
            {
                CoroutineField?.SetValue(_cefBrowser, null);
            }
        }

        private void ReleaseAddressBarFocus()
        {
            if (_addressInput != null && _addressInput.isFocused)
            {
                _addressInput.DeactivateInputField();
            }

            var es = EventSystem.current;
            if (es != null && _addressInput != null && es.currentSelectedGameObject == _addressInput.gameObject)
            {
                es.SetSelectedGameObject(null);
            }
        }

        private void OnDisable()
        {
            FlushCefHeldKeys(true);
            if (_cefBrowser != null && _cefInputActive)
            {
                _cefInputActive = false;
                _cefBrowser.OnPointerExit(null);
                CoroutineField?.SetValue(_cefBrowser, null);
            }

            _inputHandler?.OnStop();
            ReleaseAddressBarFocus();
            if (_cefConnected && _cefBrowser != null)
            {
                SafeMute(true);
            }
        }

        private void OnDestroy()
        {
            if (_cefBrowser != null && _cefBrowser.browserClient != null)
            {
                var client = _cefBrowser.browserClient;
                client.OnClientConnected -= HandleClientConnected;
                client.OnUrlChanged -= HandleUrlChanged;
                client.OnTitleChange -= HandleTitleChanged;
                client.OnLoadStart -= HandleLoadStart;
                client.OnLoadFinish -= HandleLoadFinish;
                client.OnLoadProgressChange -= HandleLoadProgress;
            }

            if (_commLayer != null)
            {
                Destroy(_commLayer);
                _commLayer = null;
            }

            if (_inputHandler != null)
            {
                Destroy(_inputHandler);
                _inputHandler = null;
            }
        }

        public void Open()
        {
            if (_window == null)
            {
                return;
            }

            EnsureCefConfigured();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _window.SetActive(true);
            _window.transform.SetAsLastSibling();
            KeepTaskbarOnTop();
            if (_taskbarButton != null)
            {
                _taskbarButton.SetActive(true);
            }

            if (_cefConnected && _audioMuted && _cefBrowser != null)
            {
                SafeMute(false);
            }
        }

        public void Close()
        {
            if (_cefConnected && _cefBrowser != null)
            {
                SafeMute(true);
            }

            HideWindow(false);
            _shell?.NotifyChromeClosed();
        }

        public void Minimize()
        {
            HideWindow(true);
            _shell?.NotifyChromeClosed();
        }

        public void ToggleFromTaskbar()
        {
            if (IsOpen)
            {
                Minimize();
            }
            else
            {
                _shell?.OpenChrome();
            }
        }

        private void HideWindow(bool keepTaskbarButton)
        {
            FlushCefHeldKeys(true);
            if (_cefBrowser != null && _cefInputActive)
            {
                _cefInputActive = false;
                _cefBrowser.OnPointerExit(null);
                CoroutineField?.SetValue(_cefBrowser, null);
            }

            ReleaseAddressBarFocus();

            if (_window != null)
            {
                _window.SetActive(false);
            }

            if (_taskbarButton != null)
            {
                _taskbarButton.SetActive(keepTaskbarButton);
            }
        }

        private void KeepTaskbarOnTop()
        {
            var desktop = _window != null ? _window.transform.parent : null;
            if (desktop == null)
            {
                return;
            }

            var startMenu = desktop.Find("XP_StartMenu");
            if (startMenu != null)
            {
                startMenu.SetAsLastSibling();
            }

            var taskbar = desktop.Find("XP_Taskbar");
            if (taskbar != null)
            {
                taskbar.SetAsLastSibling();
            }
        }

        private void BuildDesktopIcon(Transform xpDesktop)
        {
            if (xpDesktop.Find("Icon_Chrome") != null)
            {
                return;
            }

            var iconGo = new GameObject("Icon_Chrome", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            iconGo.transform.SetParent(xpDesktop, false);
            var rt = (RectTransform)iconGo.transform;
            SetTopLeft(rt, 34f, -284f, 104f, 112f);

            var bg = iconGo.GetComponent<Image>();
            bg.sprite = null;
            bg.color = Color.white;
            bg.raycastTarget = true;

            var btn = iconGo.GetComponent<Button>();
            btn.targetGraphic = bg;
            var colors = btn.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 0f);
            colors.highlightedColor = new Color(0.20f, 0.46f, 0.86f, 0.36f);
            colors.pressedColor = new Color(0.16f, 0.38f, 0.78f, 0.56f);
            colors.selectedColor = new Color(0.20f, 0.46f, 0.86f, 0.24f);
            colors.fadeDuration = 0.06f;
            btn.colors = colors;
            btn.onClick.AddListener(() => _shell?.OpenChrome());

            var imgGo = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imgGo.transform.SetParent(iconGo.transform, false);
            var imgRt = (RectTransform)imgGo.transform;
            imgRt.anchorMin = new Vector2(0.5f, 1f);
            imgRt.anchorMax = new Vector2(0.5f, 1f);
            imgRt.pivot = new Vector2(0.5f, 1f);
            imgRt.anchoredPosition = new Vector2(0f, -6f);
            imgRt.sizeDelta = new Vector2(52f, 52f);
            var iconImg = imgGo.GetComponent<Image>();
            iconImg.sprite = GetOrCreateChromeIcon();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            var lbl = NewText(iconGo.transform, "Label", "Google\nChrome", 12, Color.white, TextAnchor.UpperCenter, true);
            SetTopLeft(lbl.rectTransform, 2f, -64f, 100f, 38f);
            var shadow = lbl.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.90f);
            shadow.effectDistance = new Vector2(1f, -1f);
        }

        private void BuildWorldIcon(Transform worldXpOverlay)
        {
            if (worldXpOverlay == null || worldXpOverlay.Find("Icon_Chrome") != null)
            {
                return;
            }

            var imgGo = new GameObject("Icon_Chrome", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imgGo.transform.SetParent(worldXpOverlay, false);
            var rt = (RectTransform)imgGo.transform;
            SetTopLeft(rt, 22f, -162f, 36f, 36f);
            var img = imgGo.GetComponent<Image>();
            img.sprite = GetOrCreateChromeIcon();
            img.preserveAspect = true;
            img.raycastTarget = false;

            var lbl = NewText(worldXpOverlay, "Icon_Chrome_Label", "Chrome", 9, Color.white, TextAnchor.UpperCenter, true);
            SetTopLeft(lbl.rectTransform, 10f, -200f, 66f, 16f);
        }

        private void BuildTaskbarButton(Transform xpDesktop)
        {
            var taskbar = xpDesktop.Find("XP_Taskbar");
            if (taskbar == null || taskbar.Find("Task_Chrome_Btn") != null)
            {
                return;
            }

            var go = new GameObject("Task_Chrome_Btn", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(taskbar, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(420f, 0f);
            rt.sizeDelta = new Vector2(180f, 30f);

            var img = go.GetComponent<Image>();
            img.sprite = null;
            img.color = new Color(0.235f, 0.505f, 0.910f, 1f);
            img.raycastTarget = true;

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.11f, 0.25f, 0.58f, 1f);
            outline.effectDistance = new Vector2(1f, -1f);

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(ToggleFromTaskbar);

            var miniIcon = new GameObject("MiniIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            miniIcon.transform.SetParent(go.transform, false);
            var mRt = (RectTransform)miniIcon.transform;
            mRt.anchorMin = new Vector2(0f, 0.5f);
            mRt.anchorMax = new Vector2(0f, 0.5f);
            mRt.pivot = new Vector2(0f, 0.5f);
            mRt.anchoredPosition = new Vector2(8f, 0f);
            mRt.sizeDelta = new Vector2(18f, 18f);
            var mImg = miniIcon.GetComponent<Image>();
            mImg.sprite = GetOrCreateChromeIcon();
            mImg.preserveAspect = true;
            mImg.raycastTarget = false;

            var txt = NewText(go.transform, "Label", "Google Chrome", 12, Color.white, TextAnchor.MiddleLeft, true);
            SetTopLeft(txt.rectTransform, 32f, -4f, 142f, 22f);

            _taskbarButton = go;
            _taskbarButton.SetActive(false);
        }

        private void BuildBrowserWindow(Transform xpDesktop)
        {
            var win = new GameObject("XP_Chrome_Window", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            win.transform.SetParent(xpDesktop, false);
            var winRt = (RectTransform)win.transform;
            winRt.anchorMin = new Vector2(0.5f, 0.5f);
            winRt.anchorMax = new Vector2(0.5f, 0.5f);
            winRt.pivot = new Vector2(0.5f, 0.5f);
            winRt.anchoredPosition = new Vector2(0f, 21f);
            winRt.sizeDelta = new Vector2(1468f, 754f);

            var winImg = win.GetComponent<Image>();
            winImg.sprite = null;
            winImg.color = Color.white;
            winImg.raycastTarget = true;

            var outline = win.AddComponent<Outline>();
            outline.effectColor = new Color(0.10f, 0.24f, 0.54f, 1f);
            outline.effectDistance = new Vector2(2f, -2f);

            var shadow = win.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.42f);
            shadow.effectDistance = new Vector2(4f, -5f);

            // 1. Tab Strip (top 38px)
            _tabStrip = AddPanel(win.transform, "Chrome_TabStrip", TabStripBg);
            SetTopStretch(_tabStrip, 0f, 38f);

            AddBrowserTab("Google", HomeUrl, false);
            AddBrowserTab("YouTube", "https://www.youtube.com", false);
            AddBrowserTab("Wikipedia", "https://id.wikipedia.org", false);
            AddBrowserTab("BMKG", "https://www.bmkg.go.id", false);
            AddBrowserTab("Berita", "https://news.google.com/topstories?hl=id&gl=ID&ceid=ID:id", false);

            _newTabButton = AddButton(_tabStrip, "Btn_Chrome_NewTab", "+", new Color(0.875f, 0.902f, 0.941f, 1f), InkDark, OpenNewTab);
            var newTabColors = _newTabButton.colors;
            newTabColors.highlightedColor = Color.white;
            newTabColors.pressedColor = new Color(0.80f, 0.85f, 0.92f, 1f);
            _newTabButton.colors = newTabColors;

            var minBtn = AddButton(_tabStrip, "Btn_Chrome_Min", "_", new Color(0.74f, 0.78f, 0.84f, 1f), InkDark, Minimize);
            SetTopRight((RectTransform)minBtn.transform, -44f, -5f, 32f, 28f);

            var closeBtn = AddButton(_tabStrip, "Btn_Chrome_Close", "X", new Color(0.84f, 0.24f, 0.19f, 1f), Color.white, Close);
            SetTopRight((RectTransform)closeBtn.transform, -8f, -5f, 32f, 28f);

            RelayoutTabs();

            // 2. Navigation Toolbar & Address Bar (y = -38, height 44px)
            var toolbar = AddPanel(win.transform, "Chrome_Toolbar", ToolbarBg);
            SetTopStretch(toolbar, -38f, 44f);
            AddBottomRule(toolbar, BorderLine);

            var backBtn = AddButton(toolbar, "Btn_Back", "<", Color.white, InkDark, GoBack);
            SetTopLeft((RectTransform)backBtn.transform, 10f, -7f, 30f, 30f);

            var fwdBtn = AddButton(toolbar, "Btn_Forward", ">", Color.white, InkDark, GoForward);
            SetTopLeft((RectTransform)fwdBtn.transform, 44f, -7f, 30f, 30f);

            var reloadBtn = AddButton(toolbar, "Btn_Reload", "R", Color.white, InkDark, Reload);
            SetTopLeft((RectTransform)reloadBtn.transform, 78f, -7f, 30f, 30f);

            var homeBtn = AddButton(toolbar, "Btn_Home", "H", Color.white, InkDark, () => NavigateTo(HomeUrl));
            SetTopLeft((RectTransform)homeBtn.transform, 112f, -7f, 30f, 30f);

            _addressInput = CreateInputField(toolbar, "Chrome_AddressBar", "Ketik URL (mis. youtube.com, wikipedia.org) atau cari di Google...", OnAddressSubmitted);
            SetTopLeft((RectTransform)_addressInput.transform, 152f, -6f, 1138f, 32f);
            _addressInput.text = HomeUrl;

            var goBtn = AddButton(toolbar, "Btn_Go", "Buka", ChromeBlue, Color.white, () => OnAddressSubmitted(_addressInput.text));
            SetTopRight((RectTransform)goBtn.transform, -88f, -6f, 76f, 32f);

            var muteBtn = AddButton(toolbar, "Btn_Mute", "Audio", new Color(0.90f, 0.92f, 0.95f, 1f), InkDark, ToggleMute);
            SetTopRight((RectTransform)muteBtn.transform, -12f, -6f, 68f, 32f);
            _muteButtonLabel = muteBtn.GetComponentInChildren<Text>();

            // 3. Bookmarks Bar (y = -82, height 30px)
            var bookmarks = AddPanel(win.transform, "Chrome_Bookmarks", BookmarkBg);
            SetTopStretch(bookmarks, -82f, 30f);
            AddBottomRule(bookmarks, BorderLine);

            AddBookmark(bookmarks, "Google", 12f, 78f, () => NavigateTo(HomeUrl));
            AddBookmark(bookmarks, "YouTube", 98f, 88f, () => NavigateTo("https://www.youtube.com"));
            AddBookmark(bookmarks, "Wikipedia ID", 194f, 112f, () => NavigateTo("https://id.wikipedia.org"));
            AddBookmark(bookmarks, "BMKG", 314f, 76f, () => NavigateTo("https://www.bmkg.go.id"));
            AddBookmark(bookmarks, "Berita Indonesia", 398f, 134f, () => NavigateTo("https://news.google.com/topstories?hl=id&gl=ID&ceid=ID:id"));
            AddBookmark(bookmarks, "Buka Aplikasi SIPD", 542f, 150f, () => _shell?.OpenSipd());

            // Progress bar (thin 3px bar under bookmarks)
            var progBg = AddPanel(win.transform, "Chrome_ProgressBg", new Color(0.92f, 0.93f, 0.95f, 1f));
            SetTopStretch(progBg, -112f, 3f);
            var progFill = AddPanel(progBg, "Fill", ChromeBlue);
            progFill.anchorMin = new Vector2(0f, 0f);
            progFill.anchorMax = new Vector2(0f, 1f);
            progFill.offsetMin = Vector2.zero;
            progFill.offsetMax = Vector2.zero;
            _progressBarFill = progFill.GetComponent<Image>();

            // 4. Real CEF Chromium Viewport (RawImage + WebBrowserUIBasic)
            var cefGo = new GameObject("Chrome_Cef_Viewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            cefGo.transform.SetParent(win.transform, false);
            var cefRt = (RectTransform)cefGo.transform;
            Stretch(cefRt, 0f, 115f, 0f, 24f);
            _cefViewportRect = cefRt;

            var rawImg = cefGo.GetComponent<RawImage>();
            rawImg.color = Color.white;
            rawImg.raycastTarget = true;

            var focusBridge = cefGo.AddComponent<CefViewportFocusBridge>();
            focusBridge.OnViewportClicked = HandleViewportClicked;
            focusBridge.OnViewportEntered = HandleViewportEntered;
            focusBridge.OnViewportExited = HandleViewportExited;

            // Keep window inactive before adding WebBrowserUIBasic so Start() runs lazily on first Open()
            win.SetActive(false);
            _cefBrowser = cefGo.AddComponent<WebBrowserUIBasic>();

            // 5. Cold-start loading overlay (auto-hides once Chromium connects)
            var overlayRt = AddPanel(win.transform, "Chrome_Cef_LoadingOverlay", new Color(0.97f, 0.98f, 0.99f, 0.96f));
            Stretch(overlayRt, 0f, 115f, 0f, 24f);
            _loadingOverlay = overlayRt.gameObject;

            var logoGo = new GameObject("ChromeLogo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            logoGo.transform.SetParent(overlayRt, false);
            var logoRt = (RectTransform)logoGo.transform;
            logoRt.anchorMin = new Vector2(0.5f, 0.5f);
            logoRt.anchorMax = new Vector2(0.5f, 0.5f);
            logoRt.pivot = new Vector2(0.5f, 0.5f);
            logoRt.anchoredPosition = new Vector2(0f, 44f);
            logoRt.sizeDelta = new Vector2(76f, 76f);
            var logoImg = logoGo.GetComponent<Image>();
            logoImg.sprite = GetOrCreateChromeIcon();
            logoImg.preserveAspect = true;
            logoImg.raycastTarget = false;

            _loadingOverlayText = NewText(
                overlayRt,
                "LoadingText",
                "Menjalankan Chromium Embedded Framework (CEF)...\nMohon tunggu beberapa detik saat mesin browser dibuka pertama kali.",
                16,
                InkDark,
                TextAnchor.MiddleCenter,
                false);
            var loadTxtRt = _loadingOverlayText.rectTransform;
            loadTxtRt.anchorMin = new Vector2(0.5f, 0.5f);
            loadTxtRt.anchorMax = new Vector2(0.5f, 0.5f);
            loadTxtRt.pivot = new Vector2(0.5f, 0.5f);
            loadTxtRt.anchoredPosition = new Vector2(0f, -34f);
            loadTxtRt.sizeDelta = new Vector2(760f, 72f);

            // 6. Status Bar (bottom 24px)
            var statusBar = AddPanel(win.transform, "Chrome_StatusBar", ToolbarBg);
            statusBar.anchorMin = new Vector2(0f, 0f);
            statusBar.anchorMax = new Vector2(1f, 0f);
            statusBar.pivot = new Vector2(0.5f, 0f);
            statusBar.anchoredPosition = Vector2.zero;
            statusBar.sizeDelta = new Vector2(0f, 24f);
            var topRule = AddPanel(statusBar, "TopRule", BorderLine);
            SetTopStretch(topRule, 0f, 1f);
            _statusBarText = NewText(statusBar, "StatusText", "Chromium Embedded Framework (CEF) • Siap dibuka", 11, InkMuted, TextAnchor.MiddleLeft, false);
            Stretch(_statusBarText.rectTransform, 10f, 0f, 10f, 0f);

            _window = win;
            RefreshTabVisuals();
        }

        private void EnsureCefConfigured()
        {
            if (_cefConfigured || _cefBrowser == null)
            {
                return;
            }

            _cefConfigured = true;
            var engine = Resources.Load<EngineConfiguration>("Cef Engine Configuration");
            if (engine == null)
            {
                ShowCefError("Engine CEF ('Cef Engine Configuration') tidak ditemukan. Pastikan paket dev.voltstro.unitywebbrowser.engine.cef terpasang.");
                _cefBrowser.enabled = false;
                return;
            }

            _commLayer = ScriptableObject.CreateInstance<TCPCommunicationLayer>();
            _commLayer.hideFlags = HideFlags.HideAndDontSave;
            _commLayer.inPort = FindFreeTcpPort(5555);
            _commLayer.outPort = FindFreeTcpPort(_commLayer.inPort + 1);

            _inputHandler = ScriptableObject.CreateInstance<SafeUwbInputSystemHandler>();
            _inputHandler.hideFlags = HideFlags.HideAndDontSave;
            _inputHandler.ShouldSuppressKeyboard = () => _addressInput != null && _addressInput.isFocused;

            var client = _cefBrowser.browserClient;
            client.Logger = new QuietUwbLogger();
            client.engine = engine;
            client.communicationLayer = _commLayer;
            client.initialUrl = HomeUrl;
            client.javascript = true;
            client.localStorage = true;
            client.popupAction = PopupAction.Redirect;
            client.backgroundColor = new Color32(255, 255, 255, 255);
            client.windowlessFrameRate = 30;
            client.engineStartupTimeout = 15000;
            client.ignoreLogProcessJsonErrors = true;
            client.logSeverity = LogSeverity.Error;

            // Set initial resolution safely before Start() calls Init()
            var resField = typeof(WebBrowserClient).GetField("resolution", BindingFlags.Instance | BindingFlags.NonPublic);
            if (resField != null)
            {
                resField.SetValue(client, new UwbResolution(BrowserWidth, BrowserHeight));
            }

            _cefBrowser.inputHandler = _inputHandler;
            _cefBrowser.disableMouseInputs = false;
            _cefBrowser.disableKeyboardInputs = false;

            client.OnClientConnected += HandleClientConnected;
            client.OnUrlChanged += HandleUrlChanged;
            client.OnTitleChange += HandleTitleChanged;
            client.OnLoadStart += HandleLoadStart;
            client.OnLoadFinish += HandleLoadFinish;
            client.OnLoadProgressChange += HandleLoadProgress;

            SetStatus("Menghubungkan ke Chromium Embedded Framework (CEF)...");
        }

        private void HandleClientConnected()
        {
            _mainThreadQueue.Enqueue(MarkCefConnected);
        }

        private void MarkCefConnected()
        {
            if (_cefConnected)
            {
                return;
            }

            _cefConnected = true;
            if (_loadingOverlay != null)
            {
                _loadingOverlay.SetActive(false);
            }

            SetStatus("Chromium Embedded Framework (CEF) • Terhubung");

            if (!string.IsNullOrEmpty(_pendingUrl))
            {
                string target = _pendingUrl;
                _pendingUrl = null;
                SafeLoadUrl(target);
            }
        }

        private void HandleUrlChanged(string url)
        {
            _mainThreadQueue.Enqueue(() =>
            {
                if (string.IsNullOrWhiteSpace(url))
                {
                    return;
                }

                if (_loadingOverlay != null && _loadingOverlay.activeSelf)
                {
                    _loadingOverlay.SetActive(false);
                }

                if (_activeTabIndex >= 0 && _activeTabIndex < _tabs.Count)
                {
                    _tabs[_activeTabIndex].Url = url;
                }

                if (_addressInput != null && !_addressInput.isFocused)
                {
                    _addressInput.SetTextWithoutNotify(url);
                }
            });
        }

        private void HandleTitleChanged(string title)
        {
            _mainThreadQueue.Enqueue(() =>
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    return;
                }

                if (_activeTabIndex >= 0 && _activeTabIndex < _tabs.Count)
                {
                    var tab = _tabs[_activeTabIndex];
                    tab.CurrentTitle = title.Length > 17 ? title.Substring(0, 16) + "..." : title;
                    if (tab.Label != null)
                    {
                        tab.Label.text = tab.CurrentTitle;
                    }
                }
            });
        }

        private void HandleLoadStart(string url)
        {
            _mainThreadQueue.Enqueue(() =>
            {
                if (_loadingOverlay != null && _loadingOverlay.activeSelf)
                {
                    _loadingOverlay.SetActive(false);
                }

                SetProgress(0.18f);
                SetStatus("Memuat " + url + " ...");
            });
        }

        private void HandleLoadFinish(string url)
        {
            _mainThreadQueue.Enqueue(() =>
            {
                if (_loadingOverlay != null && _loadingOverlay.activeSelf)
                {
                    _loadingOverlay.SetActive(false);
                }

                SetProgress(0f);
                SetStatus("Selesai • " + url);
            });
        }

        private void HandleLoadProgress(double progress)
        {
            _mainThreadQueue.Enqueue(() =>
            {
                float p = Mathf.Clamp01((float)progress);
                SetProgress(p >= 0.99f ? 0f : p);
            });
        }

        private void SetProgress(float value)
        {
            if (_progressBarFill == null)
            {
                return;
            }

            var rt = _progressBarFill.rectTransform;
            rt.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
            _progressBarFill.enabled = value > 0.005f;
        }

        private void SetStatus(string text)
        {
            if (_statusBarText != null)
            {
                _statusBarText.text = text;
            }
        }

        private void ShowCefError(string message)
        {
            if (_loadingOverlay != null)
            {
                _loadingOverlay.SetActive(true);
            }

            if (_loadingOverlayText != null)
            {
                _loadingOverlayText.text = message;
            }

            SetStatus("CEF Error");
        }

        private void AddBrowserTab(string title, string defaultUrl, bool selectAndNavigate)
        {
            if (_tabStrip == null || _tabs.Count >= MaxTabs)
            {
                return;
            }

            int id = _tabCounter++;
            var go = new GameObject("Tab_" + id, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(_tabStrip, false);
            var rt = (RectTransform)go.transform;
            SetTopLeft(rt, 10f, -6f, 182f, 32f);

            var bg = go.GetComponent<Image>();
            bg.sprite = null;
            bg.color = TabInactiveBg;

            var lbl = NewText(go.transform, "Title", title, 12, InkDark, TextAnchor.MiddleLeft, true);
            Stretch(lbl.rectTransform, 10f, 2f, 30f, 2f);

            // Tombol tutup tab (×) di ujung kanan tab
            var closeGo = new GameObject("Btn_TabClose", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(go.transform, false);
            var closeRt = (RectTransform)closeGo.transform;
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.pivot = new Vector2(1f, 0.5f);
            closeRt.anchoredPosition = new Vector2(-5f, 0f);
            closeRt.sizeDelta = new Vector2(20f, 20f);

            var closeImg = closeGo.GetComponent<Image>();
            closeImg.sprite = null;
            closeImg.color = new Color(0.84f, 0.24f, 0.19f, 0f);
            closeImg.raycastTarget = true;

            var closeBtn = closeGo.GetComponent<Button>();
            closeBtn.targetGraphic = closeImg;
            var closeColors = closeBtn.colors;
            closeColors.normalColor = new Color(1f, 1f, 1f, 0f);
            closeColors.highlightedColor = new Color(0.84f, 0.24f, 0.19f, 0.22f);
            closeColors.pressedColor = new Color(0.84f, 0.24f, 0.19f, 0.42f);
            closeColors.fadeDuration = 0.05f;
            closeBtn.colors = closeColors;

            var closeLbl = NewText(closeGo.transform, "X", "x", 12, InkMuted, TextAnchor.MiddleCenter, true);
            Stretch(closeLbl.rectTransform, 0f, 0f, 0f, 1f);

            var slot = new BrowserTabSlot
            {
                Root = go,
                Rect = rt,
                Button = go.GetComponent<Button>(),
                Background = bg,
                Label = lbl,
                CloseButton = closeBtn,
                CloseLabel = closeLbl,
                DefaultTitle = title,
                CurrentTitle = title,
                Url = defaultUrl
            };

            slot.Button.targetGraphic = bg;
            slot.Button.onClick.AddListener(() => SelectTab(slot));
            slot.CloseButton.onClick.AddListener(() => CloseTab(slot));
            _tabs.Add(slot);

            if (selectAndNavigate)
            {
                _activeTabIndex = _tabs.Count - 1;
                RelayoutTabs();
                NavigateTo(defaultUrl);
            }
        }

        private void OpenNewTab()
        {
            if (_tabs.Count >= MaxTabs)
            {
                SetStatus("Maksimal " + MaxTabs + " tab terbuka bersamaan.");
                return;
            }

            AddBrowserTab("Tab Baru", HomeUrl, true);
        }

        private void CloseTab(BrowserTabSlot slot)
        {
            int idx = _tabs.IndexOf(slot);
            if (idx < 0)
            {
                return;
            }

            _tabs.RemoveAt(idx);
            if (slot.Root != null)
            {
                Destroy(slot.Root);
            }

            if (_tabs.Count == 0)
            {
                // Seperti Chrome asli: menutup tab terakhir menutup jendela & menyiapkan 1 tab baru untuk buka berikutnya
                _activeTabIndex = 0;
                AddBrowserTab("Google", HomeUrl, false);
                RelayoutTabs();
                Close();
                NavigateTo(HomeUrl);
                return;
            }

            if (idx == _activeTabIndex)
            {
                _activeTabIndex = Mathf.Clamp(idx, 0, _tabs.Count - 1);
                RelayoutTabs();
                NavigateTo(_tabs[_activeTabIndex].Url);
            }
            else
            {
                if (idx < _activeTabIndex)
                {
                    _activeTabIndex--;
                }

                RelayoutTabs();
            }
        }

        private void SelectTab(BrowserTabSlot slot)
        {
            int index = _tabs.IndexOf(slot);
            if (index < 0 || index >= _tabs.Count)
            {
                return;
            }

            _activeTabIndex = index;
            RefreshTabVisuals();
            NavigateTo(_tabs[index].Url);
        }

        private void RelayoutTabs()
        {
            const float startX = 10f;
            const float gap = 4f;
            const float maxTotalWidth = 1320f;
            float tabWidth = _tabs.Count > 0
                ? Mathf.Min(182f, Mathf.Floor((maxTotalWidth - (_tabs.Count - 1) * gap) / _tabs.Count))
                : 182f;

            for (var i = 0; i < _tabs.Count; i++)
            {
                float x = startX + i * (tabWidth + gap);
                SetTopLeft(_tabs[i].Rect, x, -6f, tabWidth, 32f);
            }

            if (_newTabButton != null)
            {
                float plusX = startX + _tabs.Count * (tabWidth + gap) + 2f;
                SetTopLeft((RectTransform)_newTabButton.transform, plusX, -8f, 28f, 26f);
                _newTabButton.gameObject.SetActive(_tabs.Count < MaxTabs);
            }

            RefreshTabVisuals();
        }

        private void RefreshTabVisuals()
        {
            for (var i = 0; i < _tabs.Count; i++)
            {
                bool active = i == _activeTabIndex;
                _tabs[i].Background.color = active ? Color.white : TabInactiveBg;
                _tabs[i].Label.color = active ? InkDark : InkMuted;
                if (_tabs[i].CloseLabel != null)
                {
                    _tabs[i].CloseLabel.color = active ? InkDark : InkMuted;
                }
            }
        }

        private void HandleViewportClicked()
        {
            // Lepas fokus dari Address Bar supaya input keyboard langsung masuk ke search bar halaman web
            ReleaseAddressBarFocus();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (_cefConnected && _cefBrowser != null)
            {
                if (!_cefInputActive)
                {
                    _cefInputActive = true;
                    _cefBrowser.OnPointerEnter(new PointerEventData(EventSystem.current));
                }

                // Kirim posisi mouse persis saat klik agar CEF selalu memfokuskan elemen/search bar di titik tersebut
                if (_cefBrowser.Image != null && _cefBrowser.Image.texture != null && _cefBrowser.GetMousePosition(out Vector2 pos))
                {
                    try
                    {
                        _cefBrowser.browserClient.SendMouseMove(pos);
                    }
                    catch (Exception)
                    {
                        // Ignore transient IPC state
                    }
                }
            }
        }

        private void OnAddressSubmitted(string raw)
        {
            ReleaseAddressBarFocus();
            string url = NormalizeAddress(raw);
            NavigateTo(url);
        }

        private static string NormalizeAddress(string raw)
        {
            string trimmed = (raw ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return HomeUrl;
            }

            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            if (!trimmed.Contains(" ") && trimmed.Contains("."))
            {
                return "https://" + trimmed;
            }

            return "https://www.google.com/search?q=" + Uri.EscapeDataString(trimmed);
        }

        private void NavigateTo(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                url = HomeUrl;
            }

            if (_activeTabIndex >= 0 && _activeTabIndex < _tabs.Count)
            {
                _tabs[_activeTabIndex].Url = url;
            }

            if (_addressInput != null)
            {
                _addressInput.SetTextWithoutNotify(url);
            }

            if (!IsCefReady())
            {
                _pendingUrl = url;
                SetStatus("Menunggu Chromium siap untuk membuka " + url + " ...");
                return;
            }

            SafeLoadUrl(url);
        }

        private bool IsCefReady()
        {
            return _cefBrowser != null
                && _cefBrowser.browserClient != null
                && _cefBrowser.browserClient.IsConnected
                && _cefBrowser.browserClient.ReadySignalReceived
                && !_cefBrowser.browserClient.HasDisposed;
        }

        private void SafeLoadUrl(string url)
        {
            try
            {
                _cefBrowser.NavigateUrl(url);
            }
            catch (Exception ex)
            {
                SetStatus("Gagal membuka URL: " + ex.Message);
            }
        }

        private void GoBack()
        {
            if (!IsCefReady())
            {
                return;
            }

            try
            {
                _cefBrowser.GoBack();
            }
            catch (Exception)
            {
                // Ignore if no history
            }
        }

        private void GoForward()
        {
            if (!IsCefReady())
            {
                return;
            }

            try
            {
                _cefBrowser.GoForward();
            }
            catch (Exception)
            {
                // Ignore if no forward history
            }
        }

        private void Reload()
        {
            if (!IsCefReady())
            {
                return;
            }

            try
            {
                _cefBrowser.Refresh();
            }
            catch (Exception)
            {
                // Ignore transient IPC errors
            }
        }

        private void ToggleMute()
        {
            _audioMuted = !_audioMuted;
            SafeMute(_audioMuted);
            if (_muteButtonLabel != null)
            {
                _muteButtonLabel.text = _audioMuted ? "Mute" : "Audio";
            }
        }

        private void SafeMute(bool mute)
        {
            if (!IsCefReady())
            {
                return;
            }

            try
            {
                _cefBrowser.browserClient.AudioMute(mute);
            }
            catch (Exception)
            {
                // Ignore if not connected yet
            }
        }

        private static int FindFreeTcpPort(int fallback)
        {
            try
            {
                var listener = new TcpListener(IPAddress.Loopback, 0);
                listener.Start();
                int port = ((IPEndPoint)listener.LocalEndpoint).Port;
                listener.Stop();
                return port;
            }
            catch (Exception)
            {
                return fallback;
            }
        }

        private void AddBookmark(Transform parent, string label, float x, float width, UnityEngine.Events.UnityAction onClick)
        {
            var btn = AddButton(parent, "Bm_" + label, label, Color.clear, InkMuted, onClick);
            SetTopLeft((RectTransform)btn.transform, x, -3f, width, 24f);
            var colors = btn.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = new Color(0.86f, 0.89f, 0.94f, 1f);
            colors.pressedColor = new Color(0.78f, 0.83f, 0.90f, 1f);
            btn.colors = colors;
            var txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
            {
                txt.fontSize = 11;
                txt.fontStyle = FontStyle.Normal;
            }
        }

        private void ResolveFonts(Transform xpDesktop)
        {
            var existingText = xpDesktop.GetComponentInChildren<Text>(true);
            if (existingText != null && existingText.font != null)
            {
                _font = existingText.font;
                _boldFont = existingText.font;
                return;
            }

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _boldFont = _font;
        }

        private RectTransform AddPanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = null;
            img.color = color;
            img.raycastTarget = false;
            return (RectTransform)go.transform;
        }

        private void AddBottomRule(Transform parent, Color color)
        {
            var rule = AddPanel(parent, "BottomRule", color);
            rule.anchorMin = new Vector2(0f, 0f);
            rule.anchorMax = new Vector2(1f, 0f);
            rule.pivot = new Vector2(0.5f, 0f);
            rule.anchoredPosition = Vector2.zero;
            rule.sizeDelta = new Vector2(0f, 1f);
        }

        private Button AddButton(Transform parent, string name, string label, Color bgColor, Color textColor, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = null;
            img.color = bgColor;
            img.raycastTarget = true;

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            var txt = NewText(go.transform, "Text", label, 13, textColor, TextAnchor.MiddleCenter, true);
            Stretch(txt.rectTransform, 4f, 0f, 4f, 0f);
            return btn;
        }

        private InputField CreateInputField(Transform parent, string name, string placeholderText, UnityEngine.Events.UnityAction<string> onSubmit)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);

            var bg = go.GetComponent<Image>();
            bg.sprite = null;
            bg.color = Color.white;
            bg.raycastTarget = true;

            var outline = go.AddComponent<Outline>();
            outline.effectColor = BorderLine;
            outline.effectDistance = new Vector2(1f, -1f);

            var txt = NewText(go.transform, "Text", string.Empty, 13, InkDark, TextAnchor.MiddleLeft, false);
            txt.supportRichText = false;
            Stretch(txt.rectTransform, 10f, 2f, 10f, 2f);

            var ph = NewText(go.transform, "Placeholder", placeholderText, 13, new Color(0.56f, 0.58f, 0.61f, 1f), TextAnchor.MiddleLeft, false);
            Stretch(ph.rectTransform, 10f, 2f, 10f, 2f);

            var input = go.GetComponent<InputField>();
            input.targetGraphic = bg;
            input.textComponent = txt;
            input.placeholder = ph;
            input.lineType = InputField.LineType.SingleLine;
            input.caretColor = ChromeBlue;
            input.selectionColor = new Color(0.26f, 0.52f, 0.96f, 0.28f);
            input.onSubmit.AddListener(onSubmit);
            return input;
        }

        private Text NewText(Transform parent, string name, string content, int size, Color color, TextAnchor align, bool bold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var txt = go.GetComponent<Text>();
            txt.font = bold ? _boldFont : _font;
            txt.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            txt.fontSize = size;
            txt.color = color;
            txt.alignment = align;
            txt.text = content;
            txt.raycastTarget = false;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            return txt;
        }

        private static Sprite GetOrCreateChromeIcon()
        {
            if (_chromeIconSprite != null)
            {
                return _chromeIconSprite;
            }

            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = "XpIcon_Chrome";
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            var pixels = new Color32[size * size];
            var center = (size - 1) * 0.5f;
            var outerR = size * 0.46f;
            var whiteRingR = outerR * 0.47f;
            var blueOrbR = outerR * 0.37f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - center;
                    var dy = y - center;
                    var dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist > outerR + 1f)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    var alpha = Mathf.Clamp01((outerR + 0.8f - dist) / 1.6f);
                    Color col;
                    if (dist <= blueOrbR)
                    {
                        col = ChromeBlue;
                    }
                    else if (dist <= whiteRingR)
                    {
                        col = Color.white;
                    }
                    else
                    {
                        var angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                        if (angle < 0f)
                        {
                            angle += 360f;
                        }

                        if (angle >= 25f && angle < 145f)
                        {
                            col = ChromeRed;
                        }
                        else if (angle >= 145f && angle < 265f)
                        {
                            col = ChromeGreen;
                        }
                        else
                        {
                            col = ChromeYellow;
                        }
                    }

                    col.a = alpha;
                    pixels[y * size + x] = (Color32)col;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            _chromeIconSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _chromeIconSprite;
        }

        private static void SetTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void SetTopRight(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void SetTopStretch(RectTransform rt, float topY, float height)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, topY);
            rt.sizeDelta = new Vector2(0f, height);
        }

        private static void Stretch(RectTransform rt, float left, float top, float right, float bottom)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }
    }
}
