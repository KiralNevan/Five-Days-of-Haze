using System.Collections;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class EndingPresentationView : MonoBehaviour
    {
        private GameObject _root;
        private CanvasGroup _group;
        private RectTransform _window;
        private Text _title;
        private Text _body;
        private Button _restart;
        private Text _restartLabel;
        private EndingDefinition[] _definitions;
        private GameRoot _gameRoot;
        private FirstPersonController _player;
        private Coroutine _animation;

        public bool IsVisible => _root != null && _root.activeSelf;

        public static EndingPresentationView Attach(
            Transform parent,
            OverlaySkin skin,
            GameRoot gameRoot,
            FirstPersonController player)
        {
            var host = new GameObject("EndingPresentationView").AddComponent<EndingPresentationView>();
            host.transform.SetParent(parent, false);
            host._gameRoot = gameRoot;
            host._player = player;
            host._definitions = Resources.LoadAll<EndingDefinition>("Endings");
            host.Build(skin);
            return host;
        }

        public void Show(EndingResolved result, string additionalDetails = null)
        {
            var definition = FindDefinition(result.Kind);
            if (definition == null)
            {
                Debug.LogError("Missing EndingDefinition for " + result.Kind + " in Resources/Endings.", this);
                return;
            }

            _title.text = definition.Title;
            _body.text =
                definition.Description + "\n\n" +
                "Korupsi akhir: " + Mathf.RoundToInt(result.Corruption) + "%\n" +
                "Karhutla: " + (result.ApiTertangani ? "tertangani" : "belum tertangani");
            if (!string.IsNullOrEmpty(additionalDetails))
            {
                _body.text += "\n\n" + additionalDetails;
            }

            var accent = AccentFor(result.Kind);
            var bar = _window.Find("Accent").GetComponent<Image>();
            bar.color = accent;
            _restart.GetComponent<Image>().color = accent;
            _restartLabel.color = accent.grayscale > 0.6f ? new Color(0.06f, 0.08f, 0.11f, 1f) : Color.white;

            _root.SetActive(true);
            _player?.SetModalOverlay(true);
            if (_animation != null)
            {
                StopCoroutine(_animation);
            }

            _animation = StartCoroutine(AnimateIn());
        }

        private void Build(OverlaySkin skin)
        {
            var initialAccent = AccentFor(EndingKind.Happy);
            _root = OverlayFactory.Create(
                transform,
                "EndingCanvas",
                initialAccent,
                "AKHIR KAMPANYE",
                skin,
                out _title,
                out _body,
                out _restart,
                out _restartLabel);
            _root.GetComponent<Canvas>().sortingOrder = 300;
            _group = _root.AddComponent<CanvasGroup>();
            _window = (RectTransform)_root.transform.Find("Window");
            _restartLabel.text = "MULAI KAMPANYE BARU";
            _restart.onClick.AddListener(RestartCampaign);
        }

        private IEnumerator AnimateIn()
        {
            const float duration = 0.3f;
            var elapsed = 0f;
            _group.alpha = 0f;
            _window.localScale = Vector3.one * 0.96f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(elapsed / duration);
                _group.alpha = progress;
                _window.localScale = Vector3.one * Mathf.Lerp(0.96f, 1f, progress);
                yield return null;
            }

            _group.alpha = 1f;
            _window.localScale = Vector3.one;
            _animation = null;
        }

        private EndingDefinition FindDefinition(EndingKind kind)
        {
            if (_definitions == null)
            {
                return null;
            }

            for (var i = 0; i < _definitions.Length; i++)
            {
                if (_definitions[i] != null && _definitions[i].Kind == kind)
                {
                    return _definitions[i];
                }
            }

            return null;
        }

        private void RestartCampaign()
        {
            if (_gameRoot == null)
            {
                Debug.LogError("Cannot restart the campaign because GameRoot is missing.", this);
                return;
            }

            _root.SetActive(false);
            _player?.SetModalOverlay(false);
            _gameRoot.ResetCampaign();
        }

        private static Color AccentFor(EndingKind kind)
        {
            switch (kind)
            {
                case EndingKind.Happy:
                    return new Color(0.18f, 0.47f, 0.32f, 1f);
                case EndingKind.NegeriDalamKabut:
                    return new Color(0.34f, 0.42f, 0.48f, 1f);
                case EndingKind.Bad:
                    return new Color(0.65f, 0.34f, 0.18f, 1f);
                default:
                    return new Color(0.62f, 0.48f, 0.20f, 1f);
            }
        }
    }
}
