using FiveDaysOfHaze.Meters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class DemoControls : MonoBehaviour
    {
        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            var session = GameRoot.Instance != null ? GameRoot.Instance.Session : null;
            if (session == null)
            {
                return;
            }

            var clock = session.Clock;
            if (!clock.IsRunning)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            if (keyboard.f8Key.wasPressedThisFrame)
            {
                clock.SetMinuteOfDay((int)clock.MinuteOfDay + 15);
            }
            else if (keyboard.f9Key.wasPressedThisFrame)
            {
                clock.SetMinuteOfDay((int)clock.MinuteOfDay + 60);
            }
            else if (keyboard.f7Key.wasPressedThisFrame)
            {
                session.Meters.Set(MeterType.Suspicion, 95f, "demo.suspicion");
            }
            else if (keyboard.f6Key.wasPressedThisFrame)
            {
                session.Meters.Set(MeterType.Corruption, 50f, "demo.corruption");
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindFirstObjectByType<DemoControls>() != null)
            {
                return;
            }

            var go = new GameObject(nameof(DemoControls));
            go.AddComponent<DemoControls>();
            go.hideFlags = HideFlags.HideAndDontSave;
        }
    }
}
