using System.Collections.Generic;
using Assets.Source.Scripts.Extensions;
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

            if (colors.Count > _colorImages.Length)
            {
                Debug.LogWarning(
                    $"{nameof(ColorMixView)}: {colors.Count} colors, but only {_colorImages.Length} images.");
            }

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
    }
}