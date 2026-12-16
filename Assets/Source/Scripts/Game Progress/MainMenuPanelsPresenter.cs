using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Player;
using Assets.Source.Scripts.SceneManagement;
using Assets.Source.Scripts.UI.Buttons;
using Assets.Source.Scripts.UI.Buttons.Main_Mode_Panel;
using Assets.Source.Scripts.UI.GameModeView;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Source.Scripts.Game_Progress
{
    public class MainMenuPanelsPresenter : MonoBehaviour
    {
        private const int DefaultIndexMode = 0;

        [SerializeField] private ClickButton[] _gameModeButtons;
        [SerializeField] private ClickButton _buttonLeftNavigation;
        [SerializeField] private ClickButton _buttonRightNavigation;
        [SerializeField] private GameResumerButton _playButton;
        [SerializeField] private RatingImagesView _ratingView;

        private SceneLoader _sceneLoader;
        private PlayerProgress _playerProgress;
        private GameModePanel[] _gameModePanels;
        private Action[] _modeClickHandlers;
        private int _currentModeIndex;
        private bool _isStarted;
        private bool _pendingInitialize;

        private GameModePanel CurrentPanel => _gameModePanels[_currentModeIndex];

        private void Awake()
        {
            Guard.NotNullOrEmpty(_gameModeButtons, nameof(_gameModeButtons));
            Guard.NotNull(_buttonLeftNavigation, nameof(_buttonLeftNavigation));
            Guard.NotNull(_buttonRightNavigation, nameof(_buttonRightNavigation));
            Guard.NotNull(_playButton, nameof(_playButton));
            Guard.NotNull(_ratingView, nameof(_ratingView));

            _gameModePanels = new GameModePanel[_gameModeButtons.Length];
            _modeClickHandlers = new Action[_gameModeButtons.Length];

            for (int i = 0; i < _gameModeButtons.Length; i++)
            {
                GameModePanel panel = _gameModeButtons[i].GetComponent<GameModePanel>();
                Guard.NotNull(panel, $"GameModePanel отсутствует на кнопке {_gameModeButtons[i].name}");

                _gameModePanels[i] = panel;

                int index = i;
                _modeClickHandlers[i] = () => OnModeButtonClicked(index);
                _gameModeButtons[i].Clicked += _modeClickHandlers[i];
            }

            _buttonLeftNavigation.Clicked += OnChangeLeftView;
            _buttonRightNavigation.Clicked += OnChangeRightView;

            _currentModeIndex = DefaultIndexMode;
            UpdatePanelsVisibility();
        }

        private void Start()
        {
            _isStarted = true;

            SelectSavedModePanel();
            RefreshAll();

            if (_pendingInitialize)
            {
                _pendingInitialize = false;
                Initialize();
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _gameModeButtons.Length; i++)
            {
                if (_gameModeButtons[i] != null)
                    _gameModeButtons[i].Clicked -= _modeClickHandlers[i];
            }

            if (_buttonLeftNavigation != null)
                _buttonLeftNavigation.Clicked -= OnChangeLeftView;

            if (_buttonRightNavigation != null)
                _buttonRightNavigation.Clicked -= OnChangeRightView;
        }

        [Inject]
        public void Construct(SceneLoader sceneLoader, PlayerProgress playerProgress)
        {
            _sceneLoader = sceneLoader;
            _playerProgress = playerProgress;
        }

        /// Вызывается из CompositionRoot после Reload(). Может прийти раньше Start — не теряем.
        public void Initialize()
        {
            if (_isStarted == false)
            {
                _pendingInitialize = true;

                return;
            }

            SelectSavedModePanel();
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshModeAvailability();
            UpdateView();
        }

        private void RefreshModeAvailability()
        {
            foreach (GameModePanel panel in _gameModePanels)
                panel.SetAvailable(_playerProgress.IsModeAvailable(panel.Mode));
        }

        private void SelectSavedModePanel()
        {
            GameMode savedMode = _playerProgress.CurrentMode;

            for (int i = 0; i < _gameModePanels.Length; i++)
            {
                if (_gameModePanels[i].Mode == savedMode)
                {
                    _currentModeIndex = i;

                    return;
                }
            }

            _currentModeIndex = DefaultIndexMode;
        }

        private void UpdateView()
        {
            UpdatePanelsVisibility();
            UpdatePlayButton();
            UpdateRatingView();
        }

        private void UpdatePanelsVisibility()
        {
            for (int i = 0; i < _gameModeButtons.Length; i++)
                _gameModeButtons[i].gameObject.SetActive(i == _currentModeIndex);
        }

        private void UpdatePlayButton()
            => _playButton.SetInteractable(_playerProgress.IsModeAvailable(CurrentPanel.Mode));

        private void UpdateRatingView()
        {
            GameMode mode = CurrentPanel.Mode;

            // Обучение (Tutorial) и endless (FreeMode) оценки не имеют:
            // блок рейтинга прячем целиком и расчёт не запускаем.
            if (_playerProgress.IsModeRated(mode) == false)
            {
                _ratingView.Hide();

                return;
            }

            if (_playerProgress.TryGetModeRating(mode, out RoundRating rating))
                _ratingView.Show(rating);
            else
                _ratingView.Hide();
        }

        private void OnModeButtonClicked(int index)
        {
            GameModePanel panel = _gameModePanels[index];

            if (_playerProgress.IsModeAvailable(panel.Mode) == false)
                return;

            _playerProgress.SaveSelectedMode(panel.Mode);
            _sceneLoader.LoadScene(panel.SceneIndex);
        }

        private void OnChangeLeftView()
        {
            _currentModeIndex--;

            if (_currentModeIndex < 0)
                _currentModeIndex = _gameModeButtons.Length - 1;

            UpdateView();
        }

        private void OnChangeRightView()
        {
            _currentModeIndex++;

            if (_currentModeIndex >= _gameModeButtons.Length)
                _currentModeIndex = 0;

            UpdateView();
        }
    }
}