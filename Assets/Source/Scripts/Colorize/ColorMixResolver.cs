using Assets.Source.Scripts.Extensions;
using UnityEngine;

namespace Assets.Source.Scripts.Colorize
{
    public class ColorMixResolver
    {
        private readonly ColorRecipes _recipes;
        private readonly ColorConverter _converter;

        public ColorMixResolver(ColorRecipes recipes, ColorConverter converter)
        {
            Guard.NotNull(recipes, nameof(recipes));
            Guard.NotNull(converter, nameof(converter));

            _recipes = recipes;
            _converter = converter;
        }

        public IColorStrategy Mix(IColorStrategy first, IColorStrategy second)
        {
            Guard.NotNull(first, nameof(first));
            Guard.NotNull(second, nameof(second));

            if (_recipes.TryGetResult(first, second, out IColorStrategy recipeResult))
                return recipeResult;

            Color blend = Color.Lerp(first.Value, second.Value, 0.5f);

            return _converter.TransformColorToStrategy(blend);
        }
    }
}