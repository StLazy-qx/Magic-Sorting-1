using Assets.Source.Scripts.Colorize;
using Assets.Source.Scripts.Extensions;
using UnityEngine;

namespace Assets.Source.Scripts.InteractiveObjects
{
    public class MixerState
    {
        private readonly ColorMixResolver _mixResolver;
        private readonly ColorConverter _colorConverter;

        private IColorStrategy _firstColor;
        private bool _hasMixedResult;

        public MixerState(ColorMixResolver mixResolver, ColorConverter colorConverter)
        {
            Guard.NotNull(mixResolver, nameof(mixResolver));
            Guard.NotNull(colorConverter, nameof(colorConverter));

            _mixResolver = mixResolver;
            _colorConverter = colorConverter;
        }

        public bool HasFirstIngredient => _firstColor != null;
        public bool HasMixedResult => _hasMixedResult;
        public bool CanAcceptCell => _hasMixedResult == false;

        // Совместимость больше не проверяется: принимается любой цвет.
        public bool CanAcceptCellColor(Color color) => CanAcceptCell;

        public void AcceptFirst(Color color)
        {
            _firstColor = _colorConverter.TransformColorToStrategy(color);
        }

        public bool TryMix(Color secondColor, out Color resultColor)
        {
            resultColor = default;

            if (_firstColor == null)
                return false;

            IColorStrategy second = _colorConverter.TransformColorToStrategy(secondColor);
            IColorStrategy result = _mixResolver.Mix(_firstColor, second);

            resultColor = _colorConverter.TransformStrategyToColor(result);
            _firstColor = null;
            _hasMixedResult = true;

            return true;
        }

        public void Reset()
        {
            _firstColor = null;
            _hasMixedResult = false;
        }

        //private readonly ColorRecipes _colorRecipes;
        //private readonly ColorConverter _colorConverter;

        //private IColorStrategy _firstColor;
        //private bool _hasMixedResult;

        //public MixerState(ColorRecipes colorRecipes, ColorConverter colorConverter)
        //{
        //    Guard.NotNull(colorRecipes, nameof(colorRecipes));
        //    Guard.NotNull(colorConverter, nameof(colorConverter));

        //    _colorRecipes = colorRecipes;
        //    _colorConverter = colorConverter;
        //}

        //public bool HasFirstIngredient => _firstColor != null;
        //public bool HasMixedResult => _hasMixedResult;
        //public bool CanAcceptCell => _hasMixedResult == false;

        //public bool CanAcceptCellColor(Color color)
        //{
        //    if (CanAcceptCell == false)
        //        return false;

        //    IColorStrategy newColor = _colorConverter.TransformColorToStrategy(color);

        //    if (_firstColor == null)
        //        return _colorRecipes.CanBeIngredient(newColor);

        //    return _colorRecipes.CanMix(_firstColor, newColor);
        //}

        //public void AcceptFirst(Color color)
        //{
        //    _firstColor = _colorConverter.TransformColorToStrategy(color);
        //}

        //public bool TryMix(Color secondColor, out Color resultColor)
        //{
        //    resultColor = default;

        //    if (_firstColor == null)
        //        return false;

        //    IColorStrategy second = _colorConverter.TransformColorToStrategy(secondColor);

        //    if (_firstColor == second
        //        || _colorRecipes.TryGetResult(
        //            _firstColor,
        //            second,
        //            out IColorStrategy resultStrategy) == false)
        //    {
        //        return false;
        //    }

        //    resultColor = _colorConverter.TransformStrategyToColor(resultStrategy);
        //    _firstColor = null;
        //    _hasMixedResult = true;

        //    return true;
        //}

        //public void Reset()
        //{
        //    _firstColor = null;
        //    _hasMixedResult = false;
        //}
    }
}