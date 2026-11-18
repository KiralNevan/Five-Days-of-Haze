using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FiveDaysOfHaze.Player;

namespace FiveDaysOfHaze.UI
{
    public sealed class OttOverlayView : MonoBehaviour
    {
        private GameObject root;
        private Text title;
        private Text body;

        public static OttOverlayView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("OttOverlayView").AddComponent<OttOverlayView>();
            host.transform.SetParent(parent, false);
            host.root = OverlayFactory.Create(
                host.transform,
                "OttCanvas",
                new Color(0.840f, 0.270f, 0.255f, 1f),
                "OPERASI TANGKAP TANGAN",
                skin,
                out host.title,
                out host.body,
                out var action,
                out var actionLabel);
            actionLabel.text = "Muat Ulang Hari";
            action.onClick.AddListener(host.ReloadDay);
            return host;
        }

        public void Show(string text)
        {
            if (body != null)
            {
                body.text = text ?? string.Empty;
            }

            if (root != null)
            {
                root.SetActive(true);
            }

            Object.FindFirstObjectByType<FirstPersonController>()?.SetModalOverlay(true);
        }

        private void ReloadDay()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0)
            {
                SceneManager.LoadScene(scene.buildIndex);
            }
            else
            {
                SceneManager.LoadScene(scene.name);
            }
        }
    }
}
