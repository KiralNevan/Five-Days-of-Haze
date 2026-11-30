using System.Collections;
using FiveDaysOfHaze.Audio;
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
        private Text actionLabel;
        private Button action;
        private Image dim;
        private Image flash;
        private CanvasGroup group;
        private AudioManager audioManager;
        private bool sequenceRunning;

        public bool IsVisible => root != null && root.activeSelf;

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
                out host.action,
                out host.actionLabel);
            host.root.GetComponent<Canvas>().sortingOrder = 280;
            host.actionLabel.text = "MOHON TUNGGU";
            host.action.interactable = false;
            host.dim = host.root.transform.Find("Dim").GetComponent<Image>();
            host.flash = OverlayFactory.NewImage(host.root.transform, "CameraFlash", Color.clear, null);
            OverlayFactory.Stretch(host.flash.rectTransform);
            host.flash.raycastTarget = false;
            host.group = host.root.AddComponent<CanvasGroup>();
            host.action.onClick.AddListener(host.ReloadDay);
            return host;
        }

        public void Show(string text)
        {
            Show(text, null);
        }

        public void Show(string reason, AudioManager audio)
        {
            if (sequenceRunning)
            {
                return;
            }

            audioManager = audio;
            sequenceRunning = true;
            action.interactable = false;
            actionLabel.text = "MOHON TUNGGU";
            group.alpha = 1f;
            if (root != null)
            {
                root.SetActive(true);
            }

            Object.FindFirstObjectByType<FirstPersonController>()?.SetModalOverlay(true);
            StartCoroutine(PlaySequence(reason ?? string.Empty));
        }

        private IEnumerator PlaySequence(string reason)
        {
            title.text = "PEMADAMAN LISTRIK";
            body.text = "Ruang 304 mendadak gelap.\n\n" + reason;
            dim.color = new Color(0.005f, 0.008f, 0.015f, 1f);
            yield return new WaitForSecondsRealtime(0.55f);

            title.text = "PINTU DIDOBRAK";
            body.text = "Petugas menerobos masuk. Anda tidak sempat meninggalkan meja.";
            audioManager?.PlayDoorBreach();
            yield return new WaitForSecondsRealtime(0.75f);

            title.text = "BLITZ KAMERA";
            body.text = "Wartawan dan penyidik memenuhi ambang pintu.";
            for (var i = 0; i < 3; i++)
            {
                audioManager?.PlayCameraFlash();
                flash.color = new Color(1f, 1f, 1f, 0.95f);
                yield return new WaitForSecondsRealtime(0.07f);
                flash.color = Color.clear;
                yield return new WaitForSecondsRealtime(0.16f);
            }

            title.text = "KONFERENSI PERS PENANGKAPAN OTT";
            body.text =
                "Operasi Tangkap Tangan\n\n" +
                reason + "\n\n" +
                "Permainan berakhir. Anda dapat memuat ulang hari ini untuk mencoba jalur lain.";
            audioManager?.PlayPressCrowd();
            audioManager?.PlaySiren();
            dim.color = new Color(0.015f, 0.020f, 0.030f, 0.91f);
            actionLabel.text = "MUAT ULANG HARI";
            action.interactable = true;
            sequenceRunning = false;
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
