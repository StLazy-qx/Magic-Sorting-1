using System.Collections.Generic;
using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Factory;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.Tutorial
{
    public class TutorialStateFlow : MonoBehaviour
    {
        [SerializeField] private Button _closePanelButton;
        [SerializeField] private TutorialPanelsPresenter _panelsPresenter;
        [SerializeField] private VesselMixer _vesselMixer;
        [SerializeField] private AnimationParticle _animationParticle;
        [SerializeField] private MagicColumnPool _columnPool;
        [SerializeField] private ColorColumnDistributor _colorColumnDistributor;
        [SerializeField] private TutorialMatchHighlighter _tutorialMatchHighlighter;

        private TutorialMixTarget _mixTarget;
        private TutorialState _currentState;
        private TutorialState _waitForCloseState;
        private TutorialState _finishState;
        private IReadOnlyList<MagicColumn> _columns;
        private int _stateChangeCount;

        private void Awake()
        {
            ValidateDependencies();

            _mixTarget = new TutorialMixTarget(_tutorialMatchHighlighter);
            InitializeStates();
        }

        public void StartTutorial()
        {
            // Столбы существуют только в плей-моде, поэтому собираем их здесь
            _columns = _columnPool.GetActiveObjects();

            bool hasPair = _mixTarget.TrySelect(
                _columns,
                _colorColumnDistributor.TargetPairs,
                _tutorialMatchHighlighter.ActiveVessels);

            if (hasPair == false)
            {
                Debug.LogWarning("TutorialStateFlow: в раунде нет пар для смешивания, туториал не запущен");
                return;
            }

            _tutorialMatchHighlighter.PauseSearch();
            ChangeState(_waitForCloseState);
        }

        public void CompleteTutorial()
        {
            _tutorialMatchHighlighter.ResumeSearch();
        }

        public void ChangeState(TutorialState newState)
        {
            if (newState == null)
            {
                Debug.LogError("TutorialStateFlow: попытка перейти в null-состояние");
                return;
            }

            _stateChangeCount++;
            Debug.Log($"Изменение состояния {_stateChangeCount}: {newState.GetType().Name}");

            _currentState?.Exit();
            _currentState = newState;
            _currentState.Enter();
        }

        private void InitializeStates()
        {
            _finishState = new FinishState(this, _panelsPresenter);

            var highlightMixer3 = new HighlightMixerState(
                this, _animationParticle, _vesselMixer, _finishState);
            var highlightColumn2 = new HighlightColumnState(
                this, _animationParticle, _mixTarget, highlightMixer3);
            var highlightMixer2 = new HighlightMixerState(
                this, _animationParticle, _vesselMixer, highlightColumn2);
            var highlightColumn1 = new HighlightColumnState(
                this, _animationParticle, _mixTarget, highlightMixer2);
            var highlightMixer1 = new HighlightMixerState(
                this, _animationParticle, _vesselMixer, highlightColumn1);

            _waitForCloseState = new WaitForPanelCloseState(
                this, _closePanelButton, highlightMixer1);
        }

        private void OnDestroy()
        {
            _currentState?.Exit();
        }

        private void ValidateDependencies()
        {
            Guard.NotNull(_closePanelButton, nameof(_closePanelButton));
            Guard.NotNull(_panelsPresenter, nameof(_panelsPresenter));
            Guard.NotNull(_vesselMixer, nameof(_vesselMixer));
            Guard.NotNull(_animationParticle, nameof(_animationParticle));
            Guard.NotNull(_columnPool, nameof(_columnPool));
            Guard.NotNull(_colorColumnDistributor, nameof(_colorColumnDistributor));
            Guard.NotNull(_tutorialMatchHighlighter, nameof(_tutorialMatchHighlighter));
        }
    }
}