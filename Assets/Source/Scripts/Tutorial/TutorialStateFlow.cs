using System.Collections.Generic;
using System.Threading;
using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.Colorize;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Factory;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.Pool;
using Assets.Source.Scripts.UI.Tutorial;
using Assets.Source.Scripts.Vessels;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.Source.Scripts.Tutorial
{
    public class TutorialStateFlow : MonoBehaviour
    {
        private const float ColorEpsilon = 0.01f;

        [SerializeField] private TutorialPanelsPresenter _panelsPresenter;
        [SerializeField] private VesselMixer _vesselMixer;
        [SerializeField] private TutorialPointer _pointer;
        [SerializeField] private MagicColumnPool _columnPool;
        [SerializeField] private ColorColumnDistributor _colorColumnDistributor;
        [SerializeField] private VesselFactory _vesselFactory;

        private readonly List<StackMagicCells> _stacks = new();

        private CancellationTokenSource _startCts;
        private TutorialState _currentState;
        private TutorialState _startState;
        private TutorialState _mixerClickedState;
        private TutorialState _finishState;

        private ColorPair _pair;
        private bool _hasPair;
        private bool _isFirstCollected;
        private bool _isSecondCollected;
        private bool _isPendingFirst;
        private bool _isRunning;
        private int _stateChangeCount;

        private void Awake()
        {
            ValidateDependencies();
            InitializeStates();

            _colorColumnDistributor.SetGuaranteedSplit(true);
        }

        private void OnDestroy()
        {
            CancelPendingStart();
            _currentState?.Exit();
        }

        public void StartTutorial(bool isMixerClicked = false)
        {
            if (_isRunning)
                return;

            _isRunning = true;

            CancelPendingStart();
            _startCts = CancellationTokenSource.CreateLinkedTokenSource(
                this.GetCancellationTokenOnDestroy());

            TutorialState firstState = isMixerClicked ? _mixerClickedState : _startState;

            StartTutorialNextFrameAsync(firstState, _startCts.Token).Forget();
        }

        public void CompleteTutorial()
        {
            ResetFlow();
        }

        public void ResetFlow()
        {
            CancelPendingStart();
            _currentState?.Exit();

            _currentState = null;

            _stacks.Clear();

            _hasPair = false;
            _isFirstCollected = false;
            _isSecondCollected = false;
            _isPendingFirst = false;
            _isRunning = false;
            _stateChangeCount = 0;

            _pointer.Hide();
        }

        public void ChangeState(TutorialState newState)
        {
            if (newState == null)
                return;

            _stateChangeCount++;

            _currentState?.Exit();
            _pointer.Hide();

            _currentState = newState;

            _currentState.Enter();
        }

        public bool TryGetNextTargetCell(out MagicCell cell)
        {
            cell = null;

            if (_hasPair == false)
                return false;

            if (_isFirstCollected == false && TryFindUpperCell(_pair.First, out cell))
            {
                _isPendingFirst = true;
                return true;
            }

            if (_isSecondCollected == false && TryFindUpperCell(_pair.Second, out cell))
            {
                _isPendingFirst = false;
                return true;
            }

            return false;
        }

        public void MarkTargetCollected()
        {
            if (_isPendingFirst)
                _isFirstCollected = true;
            else
                _isSecondCollected = true;
        }

        private async UniTaskVoid StartTutorialNextFrameAsync(
            TutorialState firstState,
            CancellationToken token)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            CacheStacks();

            if (TrySelectPair() == false)
            {
                _isRunning = false;

                return;
            }

            ChangeState(firstState);
        }

        private void CancelPendingStart()
        {
            _startCts?.Cancel();
            _startCts?.Dispose();

            _startCts = null;
        }

        private void InitializeStates()
        {
            MagicMixer magicMixer = _vesselMixer.GetComponent<MagicMixer>();
            Guard.NotNull(magicMixer, nameof(magicMixer));

            _finishState = new FinishState(this, _pointer);

            var waitDelivery = new WaitMixedCellDeliveryState(
                this, _pointer, magicMixer, _finishState);
            var highlightColumn2 = new HighlightColumnState(
                this, _pointer, _vesselMixer, waitDelivery);
            var highlightMixer2 = new HighlightMixerState(
                this, _pointer, _vesselMixer, highlightColumn2);
            var highlightColumn1 = new HighlightColumnState(
                this, _pointer, _vesselMixer, highlightMixer2);

            _mixerClickedState = highlightColumn1;

            _startState = new HighlightMixerState(
                this, _pointer, _vesselMixer, highlightColumn1);
        }

        private void CacheStacks()
        {
            _stacks.Clear();

            foreach (MagicColumn column in _columnPool.GetActiveObjects())
            {
                if (column != null && column.
                    TryGetComponent(out StackMagicCells stack))
                {
                    _stacks.Add(stack);
                }
            }
        }

        private bool TrySelectPair()
        {
            _hasPair = false;
            _isFirstCollected = false;
            _isSecondCollected = false;
            IReadOnlyList<ColorPair> pairs = _colorColumnDistributor.TargetPairs;

            if (pairs.Count == 0)
                return false;

            foreach (Vessel vessel in _vesselFactory.Objects)
            {
                if (vessel == null || vessel.IsActive == false)
                    continue;

                foreach (ColorPair pair in pairs)
                {
                    if (ColorsMatch(vessel.Color, pair.Result))
                        return SelectPair(pair);
                }
            }

            return SelectPair(pairs[0]);
        }

        private bool SelectPair(ColorPair pair)
        {
            _pair = pair;
            _hasPair = true;

            return true;
        }

        private bool TryFindUpperCell(Color color, out MagicCell cell)
        {
            cell = null;

            foreach (StackMagicCells stack in _stacks)
            {
                if (stack == null || stack.gameObject.activeInHierarchy == false)
                    continue;

                MagicCell upper = stack.GetUpperCell();

                if (upper != null && ColorsMatch(upper.Color, color))
                {
                    cell = upper;

                    return true;
                }
            }

            return false;
        }

        private bool ColorsMatch(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < ColorEpsilon
                && Mathf.Abs(a.g - b.g) < ColorEpsilon
                && Mathf.Abs(a.b - b.b) < ColorEpsilon;
        }

        private void ValidateDependencies()
        {
            Guard.NotNull(_panelsPresenter, nameof(_panelsPresenter));
            Guard.NotNull(_vesselMixer, nameof(_vesselMixer));
            Guard.NotNull(_pointer, nameof(_pointer));
            Guard.NotNull(_columnPool, nameof(_columnPool));
            Guard.NotNull(_colorColumnDistributor, nameof(_colorColumnDistributor));
            Guard.NotNull(_vesselFactory, nameof(_vesselFactory));
        }
    }
}