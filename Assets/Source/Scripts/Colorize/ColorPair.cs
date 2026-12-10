using UnityEngine;

namespace Assets.Source.Scripts.Colorize
{
    public readonly struct ColorPair
    {
        public ColorPair(Color result, Color first, Color second)
        {
            Result = result;
            First = first;
            Second = second;
        }

        public Color Result { get; }
        public Color First { get; }
        public Color Second { get; }
    }
}