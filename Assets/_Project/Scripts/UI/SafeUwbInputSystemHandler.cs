using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using VoltstroStudios.UnityWebBrowser.Input;
using VoltstroStudios.UnityWebBrowser.Shared;

namespace FiveDaysOfHaze.UI
{
    public sealed class SafeUwbInputSystemHandler : WebBrowserInputHandler
    {
        private readonly List<WindowsKey> _keysDown = new List<WindowsKey>();
        private readonly List<WindowsKey> _keysUp = new List<WindowsKey>();
        private readonly Dictionary<Key, WindowsKey> _heldKeys = new Dictionary<Key, WindowsKey>();
        private readonly List<Key> _staleKeys = new List<Key>();
        private string _inputBuffer = string.Empty;
        private Keyboard _keyboard;
        private IMECompositionMode _compositionMode = IMECompositionMode.Auto;
        private const float ScrollClamp = 0.22f;

        public Func<bool> ShouldSuppressKeyboard;

        private static bool IsBlockedKey(Key keyCode, bool ctrlPressed)
        {
            // Never forward Alt/Escape/Tab/Meta keys to CEF:
            // - Alt+Tab leaves WindowsKey.Menu stuck down in CEF, turning every subsequent left-click into
            //   Chromium's Alt+Click ("Download link target") and dumping .html files into Windows Downloads.
            if (keyCode == Key.Escape ||
                keyCode == Key.Tab ||
                keyCode == Key.LeftAlt ||
                keyCode == Key.RightAlt ||
                keyCode == Key.LeftMeta ||
                keyCode == Key.RightMeta ||
                keyCode == Key.ContextMenu)
            {
                return true;
            }

            if (ctrlPressed)
            {
                // Block Save Page (Ctrl+S), Print (Ctrl+P), Open (Ctrl+O), View Source (Ctrl+U),
                // Downloads (Ctrl+J), Close/New Window shortcuts while allowing Copy/Paste/Cut/SelectAll/Undo.
                if (keyCode == Key.S ||
                    keyCode == Key.P ||
                    keyCode == Key.O ||
                    keyCode == Key.U ||
                    keyCode == Key.J ||
                    keyCode == Key.W ||
                    keyCode == Key.N ||
                    keyCode == Key.T)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsCtrlPressed()
        {
            if (_keyboard == null)
            {
                return false;
            }

            return (_keyboard.leftCtrlKey != null && _keyboard.leftCtrlKey.isPressed) ||
                   (_keyboard.rightCtrlKey != null && _keyboard.rightCtrlKey.isPressed);
        }

        public override float GetScroll()
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return 0f;
            }

            float y = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(y) < 0.001f)
            {
                return 0f;
            }

            return Mathf.Clamp(y, -ScrollClamp, ScrollClamp);
        }

        public override Vector2 GetCursorPos()
        {
            var mouse = Mouse.current;
            return mouse != null ? mouse.position.ReadValue() : Vector2.zero;
        }

        public override WindowsKey[] GetDownKeys()
        {
            _keysDown.Clear();
            if (_keyboard == null || (ShouldSuppressKeyboard != null && ShouldSuppressKeyboard()))
            {
                return Array.Empty<WindowsKey>();
            }

            bool ctrlPressed = IsCtrlPressed();

            foreach (KeyControl key in _keyboard.allKeys)
            {
                if (key == null || !key.wasPressedThisFrame)
                {
                    continue;
                }

                if (IsBlockedKey(key.keyCode, ctrlPressed))
                {
                    continue;
                }

                try
                {
                    WindowsKey mapped = key.keyCode.UnityKeyToWindowKey();
                    _heldKeys[key.keyCode] = mapped;
                    _keysDown.Add(mapped);
                }
                catch (ArgumentOutOfRangeException)
                {
                    // Ignore unmapped keys
                }
            }

            return _keysDown.Count == 0 ? Array.Empty<WindowsKey>() : _keysDown.ToArray();
        }

        public override WindowsKey[] GetUpKeys()
        {
            _keysUp.Clear();
            bool suppress = ShouldSuppressKeyboard != null && ShouldSuppressKeyboard();

            // Always flush any previously-held keys that are no longer physically pressed
            // (or when keyboard input is suppressed), so modifiers like Ctrl/Shift never get stuck in CEF.
            if (_heldKeys.Count > 0)
            {
                _staleKeys.Clear();
                foreach (var pair in _heldKeys)
                {
                    KeyControl ctrl = _keyboard != null ? _keyboard[pair.Key] : null;
                    if (suppress || ctrl == null || !ctrl.isPressed)
                    {
                        _staleKeys.Add(pair.Key);
                        if (!_keysUp.Contains(pair.Value))
                        {
                            _keysUp.Add(pair.Value);
                        }
                    }
                }

                for (int i = 0; i < _staleKeys.Count; i++)
                {
                    _heldKeys.Remove(_staleKeys[i]);
                }
            }

            if (_keyboard == null || suppress)
            {
                return _keysUp.Count == 0 ? Array.Empty<WindowsKey>() : _keysUp.ToArray();
            }

            foreach (KeyControl key in _keyboard.allKeys)
            {
                if (key == null || !key.wasReleasedThisFrame)
                {
                    continue;
                }

                if (IsBlockedKey(key.keyCode, false))
                {
                    continue;
                }

                try
                {
                    WindowsKey mapped = key.keyCode.UnityKeyToWindowKey();
                    _heldKeys.Remove(key.keyCode);
                    if (!_keysUp.Contains(mapped))
                    {
                        _keysUp.Add(mapped);
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    // Ignore unmapped keys
                }
            }

            return _keysUp.Count == 0 ? Array.Empty<WindowsKey>() : _keysUp.ToArray();
        }

        public WindowsKey[] DrainHeldKeys(bool includeModifiers)
        {
            var released = new List<WindowsKey>(_heldKeys.Count + 3);
            foreach (var pair in _heldKeys)
            {
                if (!released.Contains(pair.Value))
                {
                    released.Add(pair.Value);
                }
            }

            _heldKeys.Clear();

            if (includeModifiers)
            {
                if (!released.Contains(WindowsKey.Menu))
                {
                    released.Add(WindowsKey.Menu);
                }

                if (!released.Contains(WindowsKey.ControlKey))
                {
                    released.Add(WindowsKey.ControlKey);
                }

                if (!released.Contains(WindowsKey.ShiftKey))
                {
                    released.Add(WindowsKey.ShiftKey);
                }
            }

            return released.Count == 0 ? Array.Empty<WindowsKey>() : released.ToArray();
        }

        public override string GetFrameInputBuffer()
        {
            string buffer = _inputBuffer;
            _inputBuffer = string.Empty;
            if (ShouldSuppressKeyboard != null && ShouldSuppressKeyboard())
            {
                return string.Empty;
            }

            return buffer;
        }

        public override void OnStart()
        {
            _keyboard = Keyboard.current;
            if (_keyboard != null)
            {
                _keyboard.onTextInput -= OnTextEnter;
                _keyboard.onTextInput += OnTextEnter;
            }

            _inputBuffer = string.Empty;
            _keysDown.Clear();
            _keysUp.Clear();
            _heldKeys.Clear();
        }

        private void OnTextEnter(char character)
        {
            if (ShouldSuppressKeyboard != null && ShouldSuppressKeyboard())
            {
                return;
            }

            if (character == '\t' || character == '\u001b')
            {
                return;
            }

            _inputBuffer += character;
        }

        public override void OnStop()
        {
            if (_keyboard != null)
            {
                _keyboard.onTextInput -= OnTextEnter;
                _keyboard = null;
            }

            DisableIme();
            _inputBuffer = string.Empty;
            _keysDown.Clear();
            _keysUp.Clear();
            _heldKeys.Clear();
        }

        public override void EnableIme(Vector2 location)
        {
            var kb = _keyboard ?? Keyboard.current;
            if (kb == null)
            {
                return;
            }

            _compositionMode = UnityEngine.Input.imeCompositionMode;
            UnityEngine.Input.imeCompositionMode = IMECompositionMode.On;
            kb.SetIMEEnabled(true);
            kb.SetIMECursorPosition(location);
        }

        public override void DisableIme()
        {
            var kb = _keyboard ?? Keyboard.current;
            UnityEngine.Input.imeCompositionMode = _compositionMode;
            if (kb == null)
            {
                return;
            }

            kb.SetIMEEnabled(_compositionMode != IMECompositionMode.Off);
        }
    }
}
