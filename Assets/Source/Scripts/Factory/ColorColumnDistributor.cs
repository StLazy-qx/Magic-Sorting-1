using System;
using System.Collections.Generic;
using Assets.Source.Scripts.Colorize;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.Pool;
using Assets.Source.Scripts.UI.Color_Mix_View;
using Assets.Source.Scripts.UI.Tutorial;
using UnityEngine;

namespace Assets.Source.Scripts.Factory
{
    public class ColorColumnDistributor : MonoBehaviour
    {
        private readonly RandomColumnSelector _columnSelector = new();

        [SerializeField] private MagicColumnPool _columnPool;
        [SerializeField] private EntryListColorPool _colorPool;
        [SerializeField] private MageDescribingColorsPanels _mageDescribingColorsDesctop;
        [SerializeField] private MageDescribingColorsPanels _mageDescribingColorsMobile;

        private bool _isGuaranteedSplit;
        private ColorSplitter _splitter;
        private ColorMixView _colorMixView;

        public bool HasTarget => _splitter != null && _splitter.HasTarget;

        public IReadOnlyList<Color> TargetColors
            => _splitter?.TargetColors ?? Array.Empty<Color>();

        public IReadOnlyList<ColorPair> TargetPairs
            => _splitter?.TargetPairs ?? Array.Empty<ColorPair>();

        public void Initialize(
            ColorRecipes colorRecipes,
            ColorConverter colorConverter,
            IEnumerable<IColorStrategy> roundColors,
            int countMixColors,
            int minTargets = 1)
        {
            _splitter = new ColorSplitter(
                colorRecipes,
                colorConverter,
                roundColors,
                countMixColors,
                _isGuaranteedSplit,
                minTargets);
        }

        public void SetGuaranteedSplit(bool isGuaranteed)
        {
            _isGuaranteedSplit = isGuaranteed;
        }

        public void SetColorMixView(ColorMixView colorMixView)
        {
            if (colorMixView == null)
                throw new ArgumentNullException(nameof(colorMixView));

            _colorMixView = colorMixView;
        }

        public void Distribute()
        {
            Validate();

            IReadOnlyList<MagicColumn> columns = _columnPool.GetActiveObjects();

            while (_columnSelector.TryPick(columns, out MagicColumn column))
            {
                ColorEntry entry = _colorPool.Get();

                if (entry == null)
                    break;

                Color color = entry.ConsumeColor();

                int freeSlots = CountFreeSlots(columns);
                int placementsLeft = Math.Min(_colorPool.RemainingCount + 1, freeSlots);

                if (_splitter.TrySplit(
                    color,
                    column.FreeSlots,
                    placementsLeft,
                    out Color first,
                    out Color second))
                {
                    column.AddCell(first, second);
                }
                else
                {
                    column.AddCell(color);
                }
            }

            if (_splitter.HasTarget == false)
            {
                Debug.LogError(
                    "No mix targets after Distribute: no suitable colors in pool " +
                    "or no column with 2 free slots.", this);
            }

            Debug.Log($"Должен добавить цвета {_colorMixView != null}");

            if (_colorMixView != null)
                _colorMixView.Apply(_splitter.TargetColors);

            PlayMagePanels();
        }

        private void PlayMagePanels()
        {
            if (_mageDescribingColorsDesctop != null)
                _mageDescribingColorsDesctop.Play();

            if (_mageDescribingColorsMobile != null)
                _mageDescribingColorsMobile.Play();
        }

        private static int CountFreeSlots(IReadOnlyList<MagicColumn> columns)
        {
            int total = 0;

            for (int i = 0; i < columns.Count; i++)
                total += columns[i].FreeSlots;

            return total;
        }

        private void Validate()
        {
            if (_columnPool == null)
                throw new ArgumentNullException(nameof(_columnPool));

            if (_colorPool == null)
                throw new ArgumentNullException(nameof(_colorPool));

            if (_splitter == null)
            {
                throw new InvalidOperationException(
                    $"{nameof(Initialize)} must be called before {nameof(Distribute)}");
            }
        }
    }
}