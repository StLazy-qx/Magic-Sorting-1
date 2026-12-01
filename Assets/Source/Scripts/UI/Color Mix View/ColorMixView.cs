using Assets.Source.Scripts.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.Color_Mix_View
{
    public class ColorMixView : MonoBehaviour
    {
        [SerializeField] private Image _colorImage;

        private bool _hasColor;
        private Color _color;

        private void Awake()
        {
            Guard.NotNull(_colorImage, nameof(_colorImage));
        }

        public void Apply(Color color, int count)
        {
            ClearState();
            Guard.Positive(count, nameof(count));

            _color = color;
            _hasColor = true;

            TryApply();
        }

        private void ClearState()
        {
            _hasColor = false;
        }

        private void TryApply()
        {
            if (_hasColor == false)
                return;

            Guard.NotNull(_colorImage, nameof(_colorImage));

            _colorImage.color = _color;
        }
    }
}