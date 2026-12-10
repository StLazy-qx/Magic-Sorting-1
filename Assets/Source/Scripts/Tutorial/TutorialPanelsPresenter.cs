using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.GameBehaviour;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.UI.Buttons;
using Assets.Source.Scripts.UI.GamePanel;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.Tutorial
{
    public class TutorialPanelsPresenter : MonoBehaviour
    {
        private const int BeginPanelIndex = 0;
        private const int ColorMixMechanicsPanelIndex = 1;
        private const int WaitPointMechanicsPanelIndex = 2;
        private const int ReverseMechanicsPanelIndex = 3;
        private const int AmountCellActionColorMixMechanics = 2;
        private const int AmountCellActionWaitingMechanics = 4;
        private const int ReverseMechanicsRoundIndex = 1;
        private const float MechanicsPanelDelay = 1.7f;

        private readonly AsyncTimer _asyncTimer = new AsyncTimer();

        [SerializeField] private TutorialGameHandler _gameHandler;
        [SerializeField] private TutorialStateFlow _tutorialStateFlow;
        [SerializeField] private MagicCellRouter _magicCellRouter;
        [SerializeField] private ReverseButton _reverseButton;
        [SerializeField] private Button _colorMixPanelCloseButton;
        [SerializeField] private Panel[] _panels;

        private int _cellActionCount;
        private bool _IsShowWaitPointMechanics;
        private bool _IsShowColorMixMechanics;

        private void Awake()
        {
            Guard.NotNull(_gameHandler, nameof(_gameHandler));
            Guard.NotNull(_tutorialStateFlow, nameof(_tutorialStateFlow));
            Guard.NotNull(_magicCellRouter, nameof(_magicCellRouter));
            Guard.NotNull(_reverseButton, nameof(_reverseButton));
            Guard.NotNull(_colorMixPanelCloseButton, nameof(_colorMixPanelCloseButton));
            Guard.NotNullOrEmpty(_panels, nameof(_panels));

            _cellActionCount = 0;
            _IsShowWaitPointMechanics = false;
            _IsShowColorMixMechanics = false;
        }

        private void Start()
        {
            ShowBeginPanel();
        }

        private void OnEnable()
        {
            _magicCellRouter.CellDeparturing += OnAddCellAction;
            _magicCellRouter.WaitingPointUsing += OnWaitingPointPlaceUsed;
            _gameHandler.TutorialRoundStarted += OnTutorialRoundStarted;
        }

        private void OnDisable()
        {
            _magicCellRouter.CellDeparturing -= OnAddCellAction;
            _magicCellRouter.WaitingPointUsing -= OnWaitingPointPlaceUsed;
            _gameHandler.TutorialRoundStarted -= OnTutorialRoundStarted;
            _colorMixPanelCloseButton.onClick.RemoveListener(OnColorMixPanelClosed);
            _asyncTimer.StopTimer();
        }

        public void ShowBeginPanel()
        {
            _gameHandler.PauseGame();
            _panels[BeginPanelIndex].Open();
        }

        public void ShowReverseMechanicsPanel()
        {
            _gameHandler.PauseGame();
            _panels[ReverseMechanicsPanelIndex].Open();
            _reverseButton.gameObject.SetActive(true);
            _reverseButton.Enable();
        }

        private void OnWaitingPointPlaceUsed()
        {
            TryShowWaitingPointMechanicsPanel();
        }

        private void OnTutorialRoundStarted(int roundIndex)
        {
            if (roundIndex == ReverseMechanicsRoundIndex)
                ShowReverseMechanicsPanel();
        }

        private void OnAddCellAction()
        {
            _cellActionCount++;

            if (_cellActionCount >= AmountCellActionColorMixMechanics)
                TryShowColorMixMechanicsPanel();

            if (_cellActionCount >= AmountCellActionWaitingMechanics)
                TryShowWaitingPointMechanicsPanel();
        }

        private void TryShowWaitingPointMechanicsPanel()
        {
            if (_IsShowWaitPointMechanics)
                return;

            _IsShowWaitPointMechanics = true;

            ShowWaitPointMechanicsPanel();
        }

        private void TryShowColorMixMechanicsPanel()
        {
            if (_IsShowColorMixMechanics)
                return;

            _IsShowColorMixMechanics = true;

            ShowColorMixtMechanicsPanel();
        }

        private void ShowColorMixtMechanicsPanel()
        {
            _asyncTimer.StopTimer();
            _asyncTimer.StartTimer(
                MechanicsPanelDelay,
                () =>
                {
                    _gameHandler.PauseGame();
                    _panels[ColorMixMechanicsPanelIndex].Open();

                    // Поток стартует по закрытию именно этой панели
                    _colorMixPanelCloseButton.onClick.RemoveListener(OnColorMixPanelClosed);
                    _colorMixPanelCloseButton.onClick.AddListener(OnColorMixPanelClosed);
                });
        }

        private void OnColorMixPanelClosed()
        {
            _colorMixPanelCloseButton.onClick.RemoveListener(OnColorMixPanelClosed);
            _tutorialStateFlow.StartTutorial();
        }

        private void ShowWaitPointMechanicsPanel()
        {
            _asyncTimer.StopTimer();
            _asyncTimer.StartTimer(
                MechanicsPanelDelay,
                () =>
                {
                    _gameHandler.PauseGame();
                    _panels[WaitPointMechanicsPanelIndex].Open();
                });
        }
    }
}