using Assets.Source.Scripts.ActionsHandlers;
using Assets.Source.Scripts.Colorize;
using Assets.Source.Scripts.EntryPoint;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Factory;
using Assets.Source.Scripts.GameBehaviour;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.Player;
using Assets.Source.Scripts.UI.Color_Mix_View;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Assets.Source.Scripts.Composition_Root
{
    public abstract class SessionCompositionRootBase : CompositionRootBase
    {
        [SerializeField] private BasePlatformAdapter _platformSetter;
        [SerializeField] private ColorRandomizer _colorRandomizer;
        [SerializeField] private LevelCounter _levelCounter;
        [SerializeField] private RoundSequenceTracker _roundTracker;
        [SerializeField] private BaseGameHandler _gameHandler;

        [Header("Color mixing")]
        [SerializeField] private MagicMixer _magicMixer;
        [SerializeField] private MagicCellRouter _magicCellRouter;
        [SerializeField] private ClickModeSwitcher _clickModeSwitcher;
        [SerializeField] private ColorColumnDistributor _columnDistributor;
        [SerializeField] private ColorMixView _colorMixView;

        private PlayerProgress _playerProgress;
        private bool _isMixingSubscribed;

        public ColorContext ColorContext { get; private set; }
        public ColorRecipes ColorRecipes => ColorContext?.Recipes;
        public ColorConverter ColorConverter => ColorContext?.Converter;

        protected override BasePlatformAdapter PlatformAdapter => _platformSetter;
        protected PlayerProgress Progress => _playerProgress;
        protected BaseGameHandler GameHandler => _gameHandler;
        protected MagicMixer MagicMixer => _magicMixer;

        [Inject]
        private void ConstructSession(PlayerProgress playerProgress)
        {
            _playerProgress = playerProgress;
        }

        protected abstract GameMode ResolveMode();

        protected virtual void ValidateSessionDependencies() { }
        protected virtual void InitializeSessionSync() { }
        protected virtual void SpawnAdditionalFactories() { }

        private void OnEnable()
        {
            SubscribeMixing();
        }

        private void OnDisable()
        {
            UnsubscribeMixing();
        }

        protected sealed override void ValidateDependencies()
        {
            Validator.AllNotNull(
                (_platformSetter, nameof(_platformSetter)),
                (_colorRandomizer, nameof(_colorRandomizer)),
                (_levelCounter, nameof(_levelCounter)),
                (_roundTracker, nameof(_roundTracker)),
                (_gameHandler, nameof(_gameHandler)),
                (_magicMixer, nameof(_magicMixer)),
                (_magicCellRouter, nameof(_magicCellRouter)),
                (_clickModeSwitcher, nameof(_clickModeSwitcher)),
                (_columnDistributor, nameof(_columnDistributor)),
                (_colorMixView, nameof(_colorMixView)));

            ValidateSessionDependencies();
        }

        protected sealed override void InitializeSceneDependencies()
        {
            ColorContext = new ColorContext(new ColorCatalog());

            _colorRandomizer.Initialize(
                ColorContext.Catalog,
                ColorContext.Converter,
                ColorContext.Recipes);
            _gameHandler.SetColorContext(
                ColorContext.Recipes,
                ColorContext.Converter);
            _magicMixer.Initialize(
                ColorContext.Recipes,
                ColorContext.Converter);
            _columnDistributor.SetColorMixView(_colorMixView);
            InitializeSessionSync();
        }

        protected sealed override IEnumerator InitializeSceneDependenciesAsync()
        {
            if (_playerProgress.IsInitialized == false)
                _playerProgress.Initialize();

            yield return new WaitUntil(() => _playerProgress.IsInitialized);

            _levelCounter.Initialize(ResolveMode());
            _roundTracker.Initialize(_levelCounter);
        }

        protected sealed override IEnumerator InitializeFactoriesAsync()
        {
            SpawnAdditionalFactories();

            yield return UniTask.ToCoroutine(() 
                => _gameHandler.LaunchFirstRoundAsync());

            ValidateRoundColorsOwnership(_colorRandomizer.RoundColors);
        }

        protected override void CollectSceneInitializables()
        {
            AddInitializable(_gameHandler);
        }

        protected override void OnEntityInitialized(IObjectInitilizable obj)
        {
            if (obj is Inventory inventory)
                inventory.SetScin();
        }

        private void SubscribeMixing()
        {
            if (_isMixingSubscribed)
                return;

            if (_magicCellRouter == null ||
                _magicMixer == null ||
                _clickModeSwitcher == null)
            {
                return;
            }

            _magicCellRouter.CellSentToMixer += _clickModeSwitcher.OnMixerCellSent;
            _magicMixer.MixFailed += _clickModeSwitcher.OnMixFailed;
            _isMixingSubscribed = true;
        }

        private void UnsubscribeMixing()
        {
            if (_isMixingSubscribed == false)
                return;

            if (_magicCellRouter != null && _clickModeSwitcher != null)
                _magicCellRouter.CellSentToMixer -= _clickModeSwitcher.OnMixerCellSent;

            if (_magicMixer != null && _clickModeSwitcher != null)
                _magicMixer.MixFailed -= _clickModeSwitcher.OnMixFailed;

            _isMixingSubscribed = false;
        }

        private void ValidateRoundColorsOwnership(IEnumerable<IColorStrategy> roundColors)
        {
            int foreignCount = 0;

            foreach (var strategy in roundColors)
            {
                bool owned = false;

                foreach (var catalogStrategy in ColorContext.Catalog.All)
                {
                    if (ReferenceEquals(catalogStrategy, strategy))
                    {
                        owned = true;
                        break;
                    }
                }

                if (owned == false)
                    foreignCount++;
            }

            Guard.IsTrue(
                foreignCount == 0,
                nameof(_colorRandomizer),
                $"RoundColors содержат {foreignCount} стратегий из чужого ColorCatalog — " +
                "рецепты не будут совпадать по ссылке, колонки останутся пустыми.");
        }
    }
}