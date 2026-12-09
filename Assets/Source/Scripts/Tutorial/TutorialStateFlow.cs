using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.Extensions;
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
        //[SerializeField] private StackMagicCells _targetColumn;
        //[SerializeField] private AnimationParticle _animationParticle;

        private TutorialState _currentState;
        private TutorialState _waitForCloseState;
        private TutorialState _highlightMixer1State;
        private TutorialState _highlightColumn1State;
        private TutorialState _highlightMixer2State;
        private TutorialState _highlightColumn2State;
        private TutorialState _highlightMixer3State;
        private TutorialState _finishState;

        private void Awake()
        {
            ValidateDependencies();
            InitializeStates();
        }

        public void StartTutorial()
        {
            ChangeState(_waitForCloseState);
        }

        [ContextMenu("ChangeState")]    
        public void ChangeState(TutorialState newState)
        {
            Debug.Log("Изменения состояния");

            _currentState?.Exit();

            _currentState = newState;

            _currentState.Enter();
        }

        private void InitializeStates()
        {
            Debug.Log("Инициализация машины состояний");

            _finishState = new FinishState(this, _panelsPresenter);
            //_highlightMixer3State = new HighlightMixerState(
            //    this, _animationParticle, _vesselMixer, _finishState);
            //_highlightColumn2State = new HighlightColumnState(
            //    this, _animationParticle, _targetColumn, _highlightMixer3State);
            //_highlightMixer2State = new HighlightMixerState(
            //    this, _animationParticle, _vesselMixer, _highlightColumn2State);
            //_highlightColumn1State = new HighlightColumnState(
            //    this, _animationParticle, _targetColumn, _highlightMixer2State);
            //_highlightMixer1State = new HighlightMixerState(
            //    this, _animationParticle, _vesselMixer, _highlightColumn1State);
            //_waitForCloseState = new WaitForPanelCloseState(
            //    this, _closePanelButton, _highlightMixer1State);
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
            //Guard.NotNull(_targetColumn, nameof(_targetColumn));
            //Guard.NotNull(_animationParticle, nameof(_animationParticle));
        }
    }
}