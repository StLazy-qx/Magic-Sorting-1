using Assets.Source.Scripts.Color_Mixing_Mechanics;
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
        private const int CloseVesselMechanicsPanelIndex = 4;
        private const int AmountCellActionColorMixMechanics = 2;
        private const int AmountCellActionWaitingMechanics = 6;
        private const int AmountCloseVessel = 7;
        private const int ReverseMechanicsRoundIndex = 1;
        private const float MechanicsPanelDelay = 1.7f;

        private readonly AsyncTimer _colorMixTimer = new AsyncTimer();
        private readonly AsyncTimer _waitPointTimer = new AsyncTimer();
        private readonly AsyncTimer _closeVesselTimer = new AsyncTimer();

        [SerializeField] private TutorialGameHandler _gameHandler;
        [SerializeField] private TutorialStateFlow _tutorialStateFlow;
        [SerializeField] private MagicCellRouter _magicCellRouter;
        [SerializeField] private VesselMixer _vesselMixer;
        [SerializeField] private ReverseButton _reverseButton;
        [SerializeField] private Button _colorMixPanelCloseButton;
        [SerializeField] private Panel[] _panels;

        private int _cellActionCount;
        private bool _isShowColorMixMechanics;
        private bool _isShowWaitPointMechanics;
        private bool _isShowCloseVesselMechanics;
        private bool _isColorMixPanelOpened;
        private bool _isMixerClickedEarly;

        private void Awake()
        {
            Guard.NotNull(_gameHandler, nameof(_gameHandler));
            Guard.NotNull(_tutorialStateFlow, nameof(_tutorialStateFlow));
            Guard.NotNull(_magicCellRouter, nameof(_magicCellRouter));
            Guard.NotNull(_vesselMixer, nameof(_vesselMixer));
            Guard.NotNull(_reverseButton, nameof(_reverseButton));
            Guard.NotNull(_colorMixPanelCloseButton, nameof(_colorMixPanelCloseButton));
            Guard.NotNullOrEmpty(_panels, nameof(_panels));

            _cellActionCount = 0;
            _isShowColorMixMechanics = false;
            _isShowWaitPointMechanics = false;
            _isShowCloseVesselMechanics = false;
            _isColorMixPanelOpened = false;
            _isMixerClickedEarly = false;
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
            _vesselMixer.Interacted += OnVesselMixerInteracted;
        }

        private void OnDisable()
        {
            _magicCellRouter.CellDeparturing -= OnAddCellAction;
            _magicCellRouter.WaitingPointUsing -= OnWaitingPointPlaceUsed;
            _gameHandler.TutorialRoundStarted -= OnTutorialRoundStarted;
            _vesselMixer.Interacted -= OnVesselMixerInteracted;

            _colorMixPanelCloseButton.onClick.RemoveListener(OnColorMixPanelClosed);

            _colorMixTimer.StopTimer();
            _waitPointTimer.StopTimer();
            _closeVesselTimer.StopTimer();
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

        private void OnVesselMixerInteracted()
        {
            // OnMouseDown срабатывает и сквозь UI, поэтому на паузе клики игнорируются
            if (_gameHandler.IsPaused || _isColorMixPanelOpened)
                return;

            _isMixerClickedEarly = true;
            _isShowColorMixMechanics = true;
            _colorMixTimer.StopTimer();

            OpenColorMixMechanicsPanel();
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

            if (_cellActionCount >= AmountCloseVessel)
                TryShowCloseVesselMechanicsPanel();
        }

        private void TryShowColorMixMechanicsPanel()
        {
            if (_isShowColorMixMechanics)
                return;

            _isShowColorMixMechanics = true;

            ShowColorMixMechanicsPanel();
        }

        private void TryShowWaitingPointMechanicsPanel()
        {
            if (_isShowWaitPointMechanics)
                return;

            _isShowWaitPointMechanics = true;

            ShowWaitPointMechanicsPanel();
        }

        private void TryShowCloseVesselMechanicsPanel()
        {
            if (_isShowCloseVesselMechanics)
                return;

            _isShowCloseVesselMechanics = true;

            ShowCloseVesselMechanicsPanel();
        }

        private void ShowColorMixMechanicsPanel()
        {
            _colorMixTimer.StartTimer(MechanicsPanelDelay, OpenColorMixMechanicsPanel);
        }

        private void ShowWaitPointMechanicsPanel()
        {
            _waitPointTimer.StartTimer(
                MechanicsPanelDelay,
                () => OpenMechanicsPanel(WaitPointMechanicsPanelIndex));
        }

        private void ShowCloseVesselMechanicsPanel()
        {
            _closeVesselTimer.StartTimer(
                MechanicsPanelDelay,
                () => OpenMechanicsPanel(CloseVesselMechanicsPanelIndex));
        }

        private void OpenColorMixMechanicsPanel()
        {
            _isColorMixPanelOpened = true;

            OpenMechanicsPanel(ColorMixMechanicsPanelIndex);

            _colorMixPanelCloseButton.onClick.RemoveListener(OnColorMixPanelClosed);
            _colorMixPanelCloseButton.onClick.AddListener(OnColorMixPanelClosed);
        }

        private void OpenMechanicsPanel(int panelIndex)
        {
            _gameHandler.PauseGame();
            _panels[panelIndex].Open();
        }

        private void OnColorMixPanelClosed()
        {
            _colorMixPanelCloseButton.onClick.RemoveListener(OnColorMixPanelClosed);
            _tutorialStateFlow.StartTutorial(_isMixerClickedEarly);
        }
    }
}