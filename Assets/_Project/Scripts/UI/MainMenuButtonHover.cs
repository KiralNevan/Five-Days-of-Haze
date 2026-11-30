using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class MainMenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Text targetText;
        [SerializeField] private Color normalColor = new Color(0.93f, 0.91f, 0.87f, 0.86f);
        [SerializeField] private Color hoverColor = Color.white;
        [SerializeField] private Color disabledColor = new Color(0.85f, 0.83f, 0.78f, 0.34f);
        [SerializeField] private float hoverSlideX = 10f;

        private Button _button;
        private RectTransform _textRect;
        private Vector2 _basePos;
        private bool _hovered;

        private void Awake()
        {
            _button = GetComponent<Button>();
            if (targetText == null)
            {
                targetText = GetComponentInChildren<Text>();
            }

            if (targetText != null)
            {
                _textRect = targetText.rectTransform;
                _basePos = _textRect.anchoredPosition;
            }
        }

        private void OnEnable()
        {
            _hovered = false;
            ApplyVisual();
        }

        private void Update()
        {
            if (_button == null || targetText == null)
            {
                return;
            }

            if (!_button.interactable && _hovered)
            {
                _hovered = false;
                ApplyVisual();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable)
            {
                return;
            }

            _hovered = true;
            ApplyVisual();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            ApplyVisual();
        }

        public void ApplyVisual()
        {
            if (targetText == null)
            {
                return;
            }

            bool canClick = _button == null || _button.interactable;
            targetText.color = !canClick ? disabledColor : (_hovered ? hoverColor : normalColor);

            if (_textRect != null)
            {
                _textRect.anchoredPosition = _hovered && canClick
                    ? _basePos + new Vector2(hoverSlideX, 0f)
                    : _basePos;
            }
        }
    }
}
