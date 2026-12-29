using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.UI.Color_Mix_View;
using Assets.Source.Scripts.UI.GameModeView;
using Assets.Source.Scripts.UI.GamePanel;
using UnityEngine;

namespace Assets.Source.Scripts.EntryPoint
{
    class GamePlatformSet
    {
        [field: SerializeField] public ObjectsBeginPositionSetter ObjectsPosition { get; private set; }
        [field: SerializeField] public Panel EndRoundPanel { get; private set; }
        [field: SerializeField] public Panel EndModePanel { get; private set; }
        [field: SerializeField] public ReverseButtonView ReverseButtonView { get; private set; }
        [field: SerializeField] public ColorMixView ColorMixView { get; private set; }
        [field: SerializeField] public MagicCell MagicCellPrefab { get; private set; }

        public void Validate(string name)
        {
            Guard.NotNull(ObjectsPosition, $"{name}.{nameof(ObjectsPosition)}");
            Guard.NotNull(EndRoundPanel, $"{name}.{nameof(EndRoundPanel)}");
            Guard.NotNull(EndModePanel, $"{name}.{nameof(EndModePanel)}");
            Guard.NotNull(ReverseButtonView, $"{name}.{nameof(ReverseButtonView)}");
            Guard.NotNull(ColorMixView, $"{name}.{nameof(ColorMixView)}");
            Guard.NotNull(MagicCellPrefab, $"{name}.{nameof(MagicCellPrefab)}");
        }
    }
}
