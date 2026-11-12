using UnityEngine;

namespace FiveDaysOfHaze.Interaction
{
    public sealed class DeskHoverHighlighter : MonoBehaviour
    {
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Color normalColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        [SerializeField] private Color hoverColor = new Color(1f, 0.85f, 0.35f, 1f);

        private MaterialPropertyBlock _block;
        private bool _isHovered;

        public bool IsHovered => _isHovered;

        private void Awake()
        {
            if (targetRenderer == null)
            {
                targetRenderer = GetComponent<Renderer>();
            }

            ApplyColor(normalColor);
        }

        private void OnDisable()
        {
            _isHovered = false;
            ApplyColor(normalColor);
        }

        public void SetHovered(bool hovered)
        {
            if (_isHovered == hovered)
            {
                return;
            }

            _isHovered = hovered;
            ApplyColor(hovered ? hoverColor : normalColor);
        }

        private void ApplyColor(Color color)
        {
            if (targetRenderer == null)
            {
                return;
            }

            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            targetRenderer.GetPropertyBlock(_block);
            _block.SetColor("_BaseColor", color);
            _block.SetColor("_Color", color);
            targetRenderer.SetPropertyBlock(_block);
        }
    }
}
