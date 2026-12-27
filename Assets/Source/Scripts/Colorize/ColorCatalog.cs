using System.Collections.Generic;
using UnityEngine;

namespace Assets.Source.Scripts.Colorize
{
    public class ColorCatalog
    {
        public IColorStrategy Red { get; } = new ColorStrategy("Red", new Color(1f, 0f, 0f));
        public IColorStrategy Green { get; } = new ColorStrategy("Green", new Color(0f, 1f, 0f));
        public IColorStrategy Blue { get; } = new ColorStrategy("Blue", new Color(0f, 0f, 1f));
        public IColorStrategy Yellow { get; } = new ColorStrategy("Yellow", new Color(1f, 1f, 0f));
        public IColorStrategy Orange { get; } = new ColorStrategy("Orange", new Color(1f, 0.5f, 0f));
        public IColorStrategy Purple { get; } = new ColorStrategy("Purple", new Color(0.5f, 0f, 0.5f));
        public IColorStrategy Pink { get; } = new ColorStrategy("Pink", new Color(1f, 0.15f, 0.55f));
        public IColorStrategy Grey { get; } = new ColorStrategy("Grey", new Color(0.6f, 0.6f, 0.6f));
        public IColorStrategy Cyan { get; } = new ColorStrategy("Cyan", new Color(0.2f, 1f, 1f));
        public IColorStrategy Lavender { get; } = new ColorStrategy("Lavender", new Color(0.7f, 0.5f, 0.9f));
        public IColorStrategy White { get; } = new ColorStrategy("White", new Color(1f, 1f, 1f));
        public IColorStrategy Black { get; } = new ColorStrategy("Black", new Color(0f, 0f, 0f));
        public IColorStrategy Magenta { get; } = new ColorStrategy("Magenta", new Color(1f, 0f, 1f));

        // --- Второй уровень ---
        public IColorStrategy Brown { get; } = new ColorStrategy("Brown", new Color(0.55f, 0.3f, 0.1f));
        public IColorStrategy Maroon { get; } = new ColorStrategy("Maroon", new Color(0.5f, 0f, 0.1f));
        public IColorStrategy Teal { get; } = new ColorStrategy("Teal", new Color(0f, 0.5f, 0.5f));
        public IColorStrategy SkyBlue { get; } = new ColorStrategy("SkyBlue", new Color(0.5f, 0.8f, 1f));
        public IColorStrategy Lime { get; } = new ColorStrategy("Lime", new Color(0.6f, 1f, 0.1f));
        public IColorStrategy Gold { get; } = new ColorStrategy("Gold", new Color(1f, 0.8f, 0.1f));
        public IColorStrategy Turquoise { get; } = new ColorStrategy("Turquoise", new Color(0.2f, 0.9f, 0.75f));
        public IColorStrategy Violet { get; } = new ColorStrategy("Violet", new Color(0.5f, 0f, 1f));
        public IColorStrategy Indigo { get; } = new ColorStrategy("Indigo", new Color(0.3f, 0f, 0.5f));
        public IColorStrategy Plum { get; } = new ColorStrategy("Plum", new Color(0.7f, 0.15f, 0.7f));
        public IColorStrategy Rose { get; } = new ColorStrategy("Rose", new Color(1f, 0.2f, 0.7f));
        public IColorStrategy Salmon { get; } = new ColorStrategy("Salmon", new Color(1f, 0.5f, 0.4f));
        public IColorStrategy Khaki { get; } = new ColorStrategy("Khaki", new Color(0.72f, 0.68f, 0.45f));
        public IColorStrategy Beige { get; } = new ColorStrategy("Beige", new Color(0.82f, 0.72f, 0.58f));
        public IColorStrategy Mustard { get; } = new ColorStrategy("Mustard", new Color(0.8f, 0.65f, 0.15f));
        public IColorStrategy Chocolate { get; } = new ColorStrategy("Chocolate", new Color(0.45f, 0.22f, 0.08f));
        public IColorStrategy Burgundy { get; } = new ColorStrategy("Burgundy", new Color(0.45f, 0.05f, 0.2f));
        public IColorStrategy Emerald { get; } = new ColorStrategy("Emerald", new Color(0.15f, 0.7f, 0.4f));
        public IColorStrategy Lilac { get; } = new ColorStrategy("Lilac", new Color(0.82f, 0.68f, 0.88f));
        public IColorStrategy Amber { get; } = new ColorStrategy("Amber", new Color(1f, 0.65f, 0.05f));
        public IColorStrategy Steel { get; } = new ColorStrategy("Steel", new Color(0.5f, 0.62f, 0.72f));

        public IReadOnlyList<IColorStrategy> All { get; }

        public ColorCatalog()
        {
            All = new List<IColorStrategy>
            {
                Red, Green, Blue, Yellow, Orange, 
				Purple, Pink, Grey, Cyan, Lavender, 
				Black, Magenta, White, 
                Brown, Maroon, Teal, SkyBlue,
                Lime, Gold, Turquoise, Violet, Indigo, Plum, Rose, Salmon, Khaki,
                Beige, Mustard, Chocolate, Burgundy, Emerald, Lilac, Amber, Steel
            };
        }
    }
}