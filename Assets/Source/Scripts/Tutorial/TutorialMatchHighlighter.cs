using Assets.Source.Scripts.ActionsHandlers;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Factory;
using Assets.Source.Scripts.GameBehaviour;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.Pool;
using Assets.Source.Scripts.UI.Buttons;
using Assets.Source.Scripts.Vessels;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.Tutorial
{
    public class TutorialMatchHighlighter : MonoBehaviour
    {
        private const float ColorEpsilon = 0.01f;

        [SerializeField] private GameSessionHandler _gameHandler;
        [SerializeField] private AnimationParticle _animationParticle;
        [SerializeField] private MagicCellRouter _cellRouter;
        [SerializeField] private MagicColumnPool _magicColumnPool;
        [SerializeField] private VesselPool _vesselPool;
        [SerializeField] private VesselFactory _vesselFactory;
        [SerializeField] private WaitingPoint _waitingPoint;
        [SerializeField] private ClickModeSwitcher _modeSwitcher;
        [SerializeField] private Transform[] _columns;

        private float _beginsearchInterval = 1.5f;
        private float _searchInterval = 8f;
        private ReverseButton _reverseButton;
        private AsyncTimer _timer;
        private List<MagicColumn> _currentColumns;
        private List<Vessel> _currentVessels;
        private bool _isPaused;

        public IReadOnlyList<Vessel> ActiveVessels
        {
            get
            {
                LoadCurrentVessels();
                return _currentVessels;
            }
        }

        private void Awake()
        {
            _timer = new AsyncTimer();
            _currentVessels = new List<Vessel>();
            _currentColumns = new List<MagicColumn>();
            _isPaused = false;

            ValidateDependencies();
        }

        private void Start()
        {
            if (_isPaused)
                return;

            _timer.StartTimer(_beginsearchInterval, PerformAnalysis);
        }

        private void OnEnable()
        {
            if (_gameHandler != null)
                _gameHandler.GameLaunching += OnStartInitialSearch;

            if (_cellRouter != null)
                _cellRouter.CellDeparturing += OnStartSearchLoop;

            if (_modeSwitcher != null)
                _modeSwitcher.RewardedEnded += OnStartSearchLoopAfterRewarded;
        }

        private void OnDisable()
        {
            if (_gameHandler != null)
                _gameHandler.GameLaunching -= OnStartInitialSearch;

            if (_cellRouter != null)
                _cellRouter.CellDeparturing -= OnStartSearchLoop;

            if (_modeSwitcher != null)
            {
                _modeSwitcher.RewardedEnded -= OnStartSearchLoopAfterRewarded;

                if (_reverseButton != null)
                    _modeSwitcher.ReverseButtonActivating -= OnReverseButtonActivated;
            }

            _timer?.StopTimer();
        }

        public void SetButtonRewarded(
            IconRewardedAdvertisement rewardedButton,
            ReverseButton reverseButton)
        {
            Guard.NotNull(rewardedButton, nameof(rewardedButton));
            Guard.NotNull(reverseButton, nameof(reverseButton));

            if (_reverseButton != null)
                _modeSwitcher.ReverseButtonActivating -= OnReverseButtonActivated;

            _reverseButton = reverseButton;

            if (_modeSwitcher != null)
                _modeSwitcher.ReverseButtonActivating += OnReverseButtonActivated;
        }

        public void LoadCurrentColumns()
        {
            _currentColumns.Clear();
            _currentColumns.AddRange(_magicColumnPool.GetActiveObjects());
        }

        public void LoadCurrentVessels()
        {
            _currentVessels.Clear();

            foreach (var vessel in _vesselFactory.Objects)
            {
                if (vessel.IsActive)
                    _currentVessels.Add(vessel);
            }
        }

        public bool TryFindUpperCell(
            IReadOnlyList<MagicColumn> columns,
            Color color,
            out MagicCell cell)
        {
            cell = null;

            if (columns == null)
                return false;

            foreach (MagicColumn column in columns)
            {
                if (column == null || column.gameObject.activeInHierarchy == false)
                    continue;

                StackMagicCells stack = column.GetComponent<StackMagicCells>();

                if (stack == null)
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

        public void PauseSearch()
        {
            _isPaused = true;
            _timer.StopTimer();
            _animationParticle.Stop();
        }

        public void ResumeSearch()
        {
            _isPaused = false;
            _animationParticle.Stop();
            _timer.StartTimer(_beginsearchInterval, PerformAnalysis);
        }

        private void OnStartSearchLoopAfterRewarded()
        {
            if (_isPaused)
                return;

            _animationParticle.Stop();
            UpdateReverseButtonAvailability();
            _timer.StartTimer(0, PerformAnalysis);
        }

        private void OnStartSearchLoop()
        {
            if (_isPaused)
                return;

            _animationParticle.Stop();
            UpdateReverseButtonAvailability();
            _timer.StartTimer(_searchInterval, PerformAnalysis);
        }

        private void OnStartInitialSearch()
        {
            if (_isPaused)
                return;

            if (_reverseButton == null)
                return;

            _reverseButton.UIButton.interactable = true;

            _animationParticle.Stop();
            _timer.StartTimer(_beginsearchInterval, PerformAnalysis);
        }

        private void OnReverseButtonActivated()
        {
            if (_isPaused)
                return;

            bool anyCanReverse = false;

            LoadCurrentColumns();
            LoadCurrentVessels();

            foreach (MagicColumn column in _currentColumns)
            {
                StackMagicCells stack = column.GetComponent<StackMagicCells>();

                if (stack.CanReverseColumn())
                {
                    anyCanReverse = true;
                    break;
                }
            }

            if (anyCanReverse == false)
            {
                Button reverseButton = GetComponentButton(_reverseButton);

                if (reverseButton != null)
                    _animationParticle.Play(reverseButton);

                return;
            }

            MagicColumn targetColumn = FindReverseColumn();

            if (targetColumn == null)
                return;

            StackMagicCells stackForTarget = targetColumn.GetComponent<StackMagicCells>();
            MagicCell cell = stackForTarget.GetUpperCell();

            if (cell != null)
                _animationParticle.Play(cell.transform.position);
        }

        private MagicColumn FindReverseColumn()
        {
            int thirdIndex = 3;
            int vesselsToCheck = Mathf.Min(_currentVessels.Count, thirdIndex);

            foreach (MagicColumn column in _currentColumns)
            {
                StackMagicCells stack = column.GetComponent<StackMagicCells>();

                for (int i = 0; i < vesselsToCheck; i++)
                {
                    if (stack.CheckLastCells(_currentVessels[i].Color))
                        return column;
                }
            }

            return null;
        }

        private void PerformAnalysis()
        {
            if (_isPaused)
                return;

            LoadCurrentColumns();
            LoadCurrentVessels();
            FindMatch();

            _timer.StartTimer(_searchInterval, PerformAnalysis);
        }

        private void FindMatch()
        {
            if (TryFindTopMatch())
                return;

            MagicCell waitingPointCandidate = FindBottomMatchForAnyVessel();

            ResolveNoMatchCases(waitingPointCandidate);
        }

        private bool TryFindTopMatch()
        {
            foreach (Vessel vessel in _currentVessels)
            {
                Color color = vessel.Color;

                foreach (MagicColumn column in _currentColumns)
                {
                    StackMagicCells stack = column.GetComponent<StackMagicCells>();
                    MagicCell topCell = stack.TryGetCellByColor(color);

                    if (topCell != null)
                    {
                        PlayAnimationCell(topCell);
                        return true;
                    }
                }
            }

            return false;
        }

        private MagicCell FindBottomMatchForAnyVessel()
        {
            foreach (Vessel vessel in _currentVessels)
            {
                Color color = vessel.Color;

                foreach (MagicColumn column in _currentColumns)
                {
                    StackMagicCells stack = column.GetComponent<StackMagicCells>();
                    MagicCell bottomCell = stack.GetBottomCell();

                    if (bottomCell != null && bottomCell.Color == color)
                        return bottomCell;
                }
            }

            return null;
        }

        private void ResolveNoMatchCases(MagicCell waitingPointCandidate)
        {
            if (_waitingPoint.IsFreePlace)
            {
                if (waitingPointCandidate != null)
                    _animationParticle.Play(waitingPointCandidate.transform.position);

                return;
            }

            // Совпадений нет и WaitingPoint занят — подсказываем кнопку Reverse.
            if (_reverseButton == null)
                return;

            Button reverseButton = GetComponentButton(_reverseButton);

            if (reverseButton == null)
                return;

            _animationParticle.Play(reverseButton);
        }

        private void UpdateReverseButtonAvailability()
        {
            if (_reverseButton == null)
                return;

            Button button = GetComponentButton(_reverseButton);

            if (button == null)
                return;

            if (AreAllColumnsEmpty())
            {
                button.interactable = false;
                return;
            }

            button.interactable = true;
        }

        private bool AreAllColumnsEmpty()
        {
            LoadCurrentColumns();

            if (_currentColumns.Count == 0)
                return true;

            foreach (MagicColumn column in _currentColumns)
            {
                StackMagicCells stack = column.GetComponent<StackMagicCells>();

                if (stack.GetUpperCell() != null)
                    return false;
            }

            return true;
        }

        private void PlayAnimationCell(MagicCell magicCell)
        {
            Guard.NotNull(magicCell, nameof(magicCell));
            _animationParticle.Play(magicCell.transform.position);
        }

        private bool ColorsMatch(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < ColorEpsilon
                && Mathf.Abs(a.g - b.g) < ColorEpsilon
                && Mathf.Abs(a.b - b.b) < ColorEpsilon;
        }

        private Button GetComponentButton(Component component)
        {
            if (component == null)
                return null;

            return component.GetComponent<Button>();
        }

        private void ValidateDependencies()
        {
            Guard.NotNull(_animationParticle, nameof(_animationParticle));
            Guard.NotNull(_cellRouter, nameof(_cellRouter));
            Guard.NotNull(_magicColumnPool, nameof(_magicColumnPool));
            Guard.NotNull(_vesselPool, nameof(_vesselPool));
            Guard.NotNull(_vesselFactory, nameof(_vesselFactory));
            Guard.NotNull(_waitingPoint, nameof(_waitingPoint));
        }
    }
}