using System.Collections.Generic;
using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.Colorize;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Factory;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.Pool;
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
        [SerializeField] private AnimationParticle _animationParticle;
        [SerializeField] private MagicColumnPool _columnPool;
        [SerializeField] private ColorColumnDistributor _colorColumnDistributor;
        [SerializeField] private VesselFactory _vesselFactory;

        private readonly List<StackMagicCells> _stacks = new();

        private TutorialState _currentState;
        private TutorialState _startState;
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
        }

        private void OnDestroy()
        {
            _currentState?.Exit();
        }

        public void StartTutorial()
        {
            if (_isRunning)
                return;

            _isRunning = true;

            StartTutorialNextFrameAsync().Forget();
        }

        public void CompleteTutorial()
        {
            _isRunning = false;
            _hasPair = false;
            _animationParticle.Stop();

            Debug.Log("TutorialStateFlow: обучение смешиванию завершено");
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

        private async UniTaskVoid StartTutorialNextFrameAsync()
        {
            // Даём кнопке закрыть панель и снять паузу, прежде чем включать подсветку
            await UniTask.Yield(PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());

            // Столбы существуют только в плей-моде, поэтому собираем стеки здесь
            CacheStacks();

            if (TrySelectPair() == false)
            {
                _isRunning = false;
                Debug.LogWarning("TutorialStateFlow: в раунде нет пар для смешивания, туториал не запущен");
                return;
            }

            ChangeState(_startState);
        }

        private void InitializeStates()
        {
            _finishState = new FinishState(this, _panelsPresenter);

            var highlightMixer3 = new HighlightMixerState(
                this, _animationParticle, _vesselMixer, _finishState);
            var highlightColumn2 = new HighlightColumnState(
                this, _animationParticle, highlightMixer3);
            var highlightMixer2 = new HighlightMixerState(
                this, _animationParticle, _vesselMixer, highlightColumn2);
            var highlightColumn1 = new HighlightColumnState(
                this, _animationParticle, highlightMixer2);

            _startState = new HighlightMixerState(
                this, _animationParticle, _vesselMixer, highlightColumn1);
        }

        private void CacheStacks()
        {
            _stacks.Clear();

            foreach (MagicColumn column in _columnPool.GetActiveObjects())
            {
                if (column != null && column.TryGetComponent(out StackMagicCells stack))
                    _stacks.Add(stack);
            }

            Debug.Log($"TutorialStateFlow: найдено стеков {_stacks.Count}");
        }

        private bool TrySelectPair()
        {
            _hasPair = false;
            _isFirstCollected = false;
            _isSecondCollected = false;

            IReadOnlyList<ColorPair> pairs = _colorColumnDistributor.TargetPairs;

            if (pairs.Count == 0)
                return false;

            // Пара, результат которой нужен одному из активных сосудов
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

            // Подходящего активного сосуда нет — берём первую пару
            return SelectPair(pairs[0]);
        }

        private bool SelectPair(ColorPair pair)
        {
            _pair = pair;
            _hasPair = true;

            Debug.Log($"TutorialStateFlow: пара {pair.First} + {pair.Second} -> {pair.Result}");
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
            Guard.NotNull(_animationParticle, nameof(_animationParticle));
            Guard.NotNull(_columnPool, nameof(_columnPool));
            Guard.NotNull(_colorColumnDistributor, nameof(_colorColumnDistributor));
            Guard.NotNull(_vesselFactory, nameof(_vesselFactory));
        }
    }
}