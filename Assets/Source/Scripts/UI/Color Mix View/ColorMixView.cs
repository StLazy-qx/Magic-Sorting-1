using Assets.Source.Scripts.Extensions;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.Color_Mix_View
{
    public class ColorMixView : MonoBehaviour
    {
        [SerializeField] private Image[] _colorImages;

        private void Awake()
        {
            Guard.NotNull(_colorImages, nameof(_colorImages));

            foreach (Image image in _colorImages)
                Guard.NotNull(image, nameof(_colorImages));
        }

        public void Apply(IReadOnlyList<Color> colors)
        {
            Guard.NotNull(colors, nameof(colors));

            for (int i = 0; i < _colorImages.Length; i++)
            {
                bool hasColor = i < colors.Count;

                _colorImages[i].gameObject.SetActive(hasColor);

                if (hasColor)
                    _colorImages[i].color = colors[i];
            }
        }

        public void Clear()
        {
            foreach (Image image in _colorImages)
                image.gameObject.SetActive(false);
        }

        //[SerializeField] private Image _colorImage;

        //private bool _hasColor;
        //private Color _color;

        //private void Awake()
        //{
        //    Guard.NotNull(_colorImage, nameof(_colorImage));
        //}

        //public void Apply(Color color, int count)
        //{
        //    ClearState();
        //    Guard.Positive(count, nameof(count));

        //    _color = color;
        //    _hasColor = true;

        //    TryApply();
        //}

        //private void ClearState()
        //{
        //    _hasColor = false;
        //}

        //private void TryApply()
        //{
        //    if (_hasColor == false)
        //        return;

        //    Guard.NotNull(_colorImage, nameof(_colorImage));

        //    _colorImage.color = _color;
        //}
    }
}