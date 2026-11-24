using FiveDaysOfHaze.Meters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class DemoControls : MonoBehaviour
    {
        private static readonly float[] MeterPresets = { 0f, 50f, 95f };
        private int meterPresetIndex;
        private int endingIndex;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            var root = GameRoot.Instance;
            var session = root != null ? root.Session : null;
            if (session == null)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            var control = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;

            if (keyboard.f6Key.wasPressedThisFrame)
            {
                if (control)
                {
                    session.Meters.Set(MeterType.Corruption, 50f, "demo.corruption");
                }
                else
                {
                    root.AdvanceDay();
                }
            }
            else if (keyboard.f7Key.wasPressedThisFrame)
            {
                if (control)
                {
                    session.Meters.Set(MeterType.Suspicion, 95f, "demo.suspicion");
                }
                else
                {
                    CycleMeters(session);
                }
            }
            else if (keyboard.f8Key.wasPressedThisFrame)
            {
                if (control)
                {
                    if (session.Clock.IsRunning)
                    {
                        session.Clock.SetMinuteOfDay((int)session.Clock.MinuteOfDay + 15);
                    }
                }
                else
                {
                    CycleEnding(root);
                }
            }
            else if (keyboard.f9Key.wasPressedThisFrame)
            {
                if (control)
                {
                    root.ResetCampaign();
                }
                else if (session.Clock.IsRunning)
                {
                    session.Clock.SetMinuteOfDay((int)session.Clock.MinuteOfDay + 60);
                }
            }
        }

        private void CycleMeters(GameSession session)
        {
            meterPresetIndex = (meterPresetIndex + 1) % MeterPresets.Length;
            var value = MeterPresets[meterPresetIndex];
            session.Meters.Set(MeterType.Corruption, value, "demo.corruption");
            session.Meters.Set(MeterType.Suspicion, value, "demo.suspicion");
        }

        private void CycleEnding(GameRoot root)
        {
            var kind = (EndingKind)(endingIndex % 4);
            endingIndex++;
            root.TriggerEnding(kind);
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
