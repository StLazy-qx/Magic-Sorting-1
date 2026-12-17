using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Source.Scripts.Colorize
{
    public class ColorSplitter
    {
        private const int CellsPerSplit = 2;

        private readonly ColorRecipes _recipes;
        private readonly ColorConverter _converter;
        private readonly HashSet<IColorStrategy> _roundColors;
        private readonly List<Color> _targetColors = new();
        private readonly List<ColorPair> _targetPairs = new();
        private readonly bool _isGuaranteed;
        private readonly int _minTargets;

        private int _remainingSplits;

        public ColorSplitter(
            ColorRecipes recipes,
            ColorConverter converter,
            IEnumerable<IColorStrategy> roundColors,
            int splitsCount,
            bool isGuaranteed = false,
            int minTargets = 1)
        {
            if (recipes == null)
                throw new ArgumentNullException(nameof(recipes));
            if (converter == null)
                throw new ArgumentNullException(nameof(converter));
            if (roundColors == null)
                throw new ArgumentNullException(nameof(roundColors));
            if (splitsCount < 0)
                throw new ArgumentOutOfRangeException(nameof(splitsCount));
            if (minTargets < 0)
                throw new ArgumentOutOfRangeException(nameof(minTargets));

            _recipes = recipes;
            _converter = converter;
            _roundColors = new HashSet<IColorStrategy>(roundColors);
            _remainingSplits = splitsCount;
            _isGuaranteed = isGuaranteed;
            _minTargets = Math.Min(minTargets, splitsCount);
        }

        public bool HasTarget => _targetColors.Count > 0;
        public IReadOnlyList<Color> TargetColors => _targetColors;
        public IReadOnlyList<ColorPair> TargetPairs => _targetPairs;

        public bool TrySplit(
            Color color,
            int columnFreeSlots,
            int remainingEntries,
            out Color first,
            out Color second)
        {
            first = default;
            second = default;

            if (_remainingSplits <= 0 || columnFreeSlots < CellsPerSplit)
                return false;

            IColorStrategy strategy = _converter.TransformColorToStrategy(color);

            if (strategy == null)
                return false;

            if (_recipes.TryGetPair(strategy, out var pair) == false)
                return false;

            if (_roundColors.Contains(pair.First) == false
                || _roundColors.Contains(pair.Second) == false)
                return false;

            bool mustSplit = _targetColors.Count < _minTargets;

            if (mustSplit == false
                && _isGuaranteed == false
                && Random.value >= GetSplitChance(remainingEntries))
                return false;

            first = _converter.TransformStrategyToColor(pair.First);
            second = _converter.TransformStrategyToColor(pair.Second);
            Color result = _converter.TransformStrategyToColor(strategy);

            _targetColors.Add(result);
            _targetPairs.Add(new ColorPair(result, first, second));

            _remainingSplits--;

            return true;
        }

        private float GetSplitChance(int remainingEntries)
        {
            if (remainingEntries <= 0)
                return 1f;

            return Mathf.Clamp01((float)_remainingSplits / remainingEntries);
        }
    }
}