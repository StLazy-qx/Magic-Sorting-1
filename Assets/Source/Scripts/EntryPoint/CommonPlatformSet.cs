using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.UI.LanguageView;
using Assets.Source.Scripts.UI.SoundView;
using Assets.Source.Scripts.UI.StoreView;
using UnityEngine;

namespace Assets.Source.Scripts.EntryPoint
{
    class CommonPlatformSet
    {
        [field: SerializeField] public Transform StoreContent { get; private set; }
        [field: SerializeField] public ItemSelectionHandler StorePresenter { get; private set; }
        [field: SerializeField] public VolumeSliderViewHandler AudioHandler { get; private set; }
        [field: SerializeField] public LanguageView LanguageView { get; private set; }

        public void Validate(string name)
        {
            Guard.NotNull(StoreContent, $"{name}.{nameof(StoreContent)}");
            Guard.NotNull(StorePresenter, $"{name}.{nameof(StorePresenter)}");
            Guard.NotNull(AudioHandler, $"{name}.{nameof(AudioHandler)}");
            Guard.NotNull(LanguageView, $"{name}.{nameof(LanguageView)}");
        }
    }
}
