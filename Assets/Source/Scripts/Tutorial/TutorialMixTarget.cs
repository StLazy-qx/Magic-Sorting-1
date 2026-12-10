using System.Collections.Generic;
using Assets.Source.Scripts.Colorize;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.Vessels;
using UnityEngine;

namespace Assets.Source.Scripts.Tutorial
{
    public class TutorialMixTarget
    {
        private const float ColorEpsilon = 0.01f;

        private readonly TutorialMatchHighlighter _highlighter;

        private IReadOnlyList<MagicColumn> _columns;
        private ColorPair _pair;
        private bool _isFirstCollected;
        private bool _isSecondCollected;
        private bool _isPendingFirst;

        public TutorialMixTarget(TutorialMatchHighlighter highlighter)
        {
            _highlighter = highlighter;
        }

        public bool HasPair { get; private set; }

        public bool TrySelect(
            IReadOnlyList<MagicColumn> columns,
            IReadOnlyList<ColorPair> pairs,
            IReadOnlyList<Vessel> activeVessels)
        {
            _columns = columns;
            _isFirstCollected = false;
            _isSecondCollected = false;
            HasPair = false;

            if (pairs == null || pairs.Count == 0)
                return false;

            // Пара, результат которой нужен одному из активных сосудов
            foreach (Vessel vessel in activeVessels)
            {
                foreach (ColorPair pair in pairs)
                {
                    if (ColorsMatch(vessel.Color, pair.Result))
                        return Select(pair);
                }
            }

            // Нужного сосуда пока нет — берём первую пару
            return Select(pairs[0]);
        }

        public bool TryGetNextCell(out MagicCell cell)
        {
            cell = null;

            if (HasPair == false)
                return false;

            if (_isFirstCollected == false
                && _highlighter.TryFindUpperCell(_columns, _pair.First, out cell))
            {
                _isPendingFirst = true;
                return true;
            }

            if (_isSecondCollected == false
                && _highlighter.TryFindUpperCell(_columns, _pair.Second, out cell))
            {
                _isPendingFirst = false;
                return true;
            }

            return false;
        }

        public void MarkPendingCollected()
        {
            if (_isPendingFirst)
                _isFirstCollected = true;
            else
                _isSecondCollected = true;
        }

        private bool Select(ColorPair pair)
        {
            _pair = pair;
            HasPair = true;

            Debug.Log($"Tutorial: пара {pair.First} + {pair.Second} -> {pair.Result}");
            return true;
        }

        private bool ColorsMatch(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < ColorEpsilon
                && Mathf.Abs(a.g - b.g) < ColorEpsilon
                && Mathf.Abs(a.b - b.b) < ColorEpsilon;
        }
    }
}