using System.Collections.Generic;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.InteractiveObjects;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.Color_Mix_View
{
    public class ColorMixView : MonoBehaviour
    {
        [SerializeField] private Image[] _colorImages;
        [SerializeField] private MagicMixer _mixer;
        [SerializeField, Range(0f, 1f)] private float _collectedAlpha = 0.3f;

        private readonly List<Color> _targets = new();
        private readonly List<bool> _collected = new();

        private void Awake()
        {
            Guard.NotNull(_colorImages, nameof(_colorImages));
            Guard.NotNull(_mixer, nameof(_mixer));

            foreach (Image image in _colorImages)
            {
                Guard.NotNull(image, nameof(_colorImages));
                Guard.NotNull(image.transform.parent, nameof(_colorImages));
            }

            _mixer.MixedColorDelivered += OnMixedColorDelivered;
        }

        private void OnDestroy()
        {
            if (_mixer != null)
                _mixer.MixedColorDelivered -= OnMixedColorDelivered;
        }

        public void Apply(IReadOnlyList<Color> colors)
        {
            Guard.NotNull(colors, nameof(colors));
            _targets.Clear();
            _collected.Clear();

            for (int i = 0; i < _colorImages.Length; i++)
            {
                bool hasColor = i < colors.Count;

                SetSlotVisible(_colorImages[i], hasColor);

                Debug.Log($"Должен показать иконку цвета {_colorImages[i]}");

                if (hasColor)
                {
                    _colorImages[i].color = colors[i];

                    _targets.Add(colors[i]);
                    _collected.Add(false);
                }
            }
        }

        public void Clear()
        {
            _targets.Clear();
            _collected.Clear();

            foreach (Image image in _colorImages)
                SetSlotVisible(image, false);
        }

        private void SetSlotVisible(Image colorImage, bool isVisible)
        {
            colorImage.gameObject.SetActive(isVisible);
            colorImage.transform.parent.gameObject.SetActive(isVisible);
        }

        private void OnMixedColorDelivered(Color deliveredColor)
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                if (_collected[i] || _targets[i] != deliveredColor)
                    continue;

                _collected[i] = true;

                MarkCollected(i);

                return;
            }
        }

        private void MarkCollected(int index)
        {
            Color color = _colorImages[index].color;
            color.a = _collectedAlpha;
            _colorImages[index].color = color;
        }
    }
}