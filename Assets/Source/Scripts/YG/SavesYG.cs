using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Player;
using Assets.Source.Scripts.Save_Policies;
using Assets.Source.Scripts.YG;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class SavesYG
    {
        private const float InitialVolume = 0.5f;

        public int MainPoints;
        public int ActualRoundNumber;
        public int SavedGameMode = 0;
        public float MasterVolume = InitialVolume;
        public float AmbientVolume = InitialVolume;
        public float EffectVolume = InitialVolume;
        public string EquippedItem;
        public string SavedLanguage;
        public List<string> PurchasedItemIdentifiers = new();
        public List<RoundRatingEntry> RoundRatingEntries = new();
        private SaveCoordinator _saveCoordinator;
        private GameModeSection _gameModeSection;
        private ScoreSection _scoreSection;
        private RoundSection _roundSection;
        private AudioSettingsSection _audioSettingsSection;
        private InventorySection _inventorySection;
        private LanguageSection _languageSection;
        private RoundRatingSection _roundRatingSection;

        public GameModeSection GameMode => _gameModeSection;
        public ScoreSection Score => _scoreSection;
        public RoundSection Round => _roundSection;
        public AudioSettingsSection AudioSettings => _audioSettingsSection;
        public InventorySection Inventory => _inventorySection;
        public LanguageSection Language => _languageSection;
        public RoundRatingSection RoundRatings => _roundRatingSection;

        public int Points => Score.Points;
        public string EquippedItemIdentifier => Inventory.EquippedItemIdentifier;

        public void Initialize()
        {
            if (_saveCoordinator != null)
                return;

            var immediateSavePolicy = new ImmediateSavePolicy();
            var debouncedSavePolicy = new DebouncedSavePolicy();

            _gameModeSection = new GameModeSection(this, immediateSavePolicy);
            _scoreSection = new ScoreSection(this, immediateSavePolicy);
            _roundSection = new RoundSection(this, immediateSavePolicy);
            _inventorySection = new InventorySection(this, immediateSavePolicy);
            _languageSection = new LanguageSection(this, immediateSavePolicy);
            _roundRatingSection = new RoundRatingSection(this, immediateSavePolicy);
            _audioSettingsSection = new AudioSettingsSection(this, debouncedSavePolicy);

            _saveCoordinator = new SaveCoordinator(new BaseSection[]
            {
                _gameModeSection,
                _scoreSection,
                _roundSection,
                _audioSettingsSection,
                _inventorySection,
                _languageSection,
                _roundRatingSection
            });

            _saveCoordinator.RebuildAll();
        }

        public void EnableAutoSaveOnExit()
            => Application.quitting += OnApplicationQuit;

        public void DisableAutoSaveOnExit()
            => Application.quitting -= OnApplicationQuit;

        public void ForceSaveAudio()
            => _audioSettingsSection?.Flush();
        public void Shutdown()
        {
            Application.quitting -= OnApplicationQuit;

            _saveCoordinator?.Dispose();
            _saveCoordinator = null;
        }

        public void ResetProgress()
        {
            MainPoints = 0;
            ActualRoundNumber = 0;
            SavedGameMode = 0;
            EquippedItem = null;

            PurchasedItemIdentifiers.Clear();
            RoundRatingEntries.Clear();

            _roundRatingSection?.Rebuild();

            YG2.SaveProgress();
        }

        private void OnApplicationQuit()
            => _saveCoordinator?.FlushAll();
    }
}