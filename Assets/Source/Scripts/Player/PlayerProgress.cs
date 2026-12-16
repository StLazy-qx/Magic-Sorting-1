using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Game_Modes;
using Assets.Source.Scripts.Game_Progress;
using System;
using UnityEngine;
using YG;
using Zenject;

namespace Assets.Source.Scripts.Player
{
    public class PlayerProgress : IInitializable
    {
        private const int FirstRoundNumber = 1;
        private const int BadRoundStars = (int)RoundRating.Bad;
        private const int MinModeStars = (int)RoundRating.Bad;
        private const int MaxModeStars = (int)RoundRating.Good;

        private bool _isInitialized;
        private int _roundNumber = FirstRoundNumber;
        private IGameModeDataProvider _dataProvider;
        private GameMode _currentMode = GameMode.Tutorial;

        public bool IsInitialized => _isInitialized;
        public bool IsFreeModeAvailable => IsModeAvailable(GameMode.FreeMode);
        public int CurrentRoundNumber => _roundNumber;
        public GameMode CurrentMode => _currentMode;

        /// Секции создаются только в SavesYG.Initialize(); до него YG2.saves.RoundRatings == null.
        public static bool AreSavesReady =>
            YG2.saves != null &&
            YG2.saves.GameMode != null &&
            YG2.saves.Round != null &&
            YG2.saves.RoundRatings != null;

        [Inject]
        private void Construct(IGameModeDataProvider dataProvider)
            => _dataProvider = dataProvider;

        public void Initialize()
        {
            if (_isInitialized)
                return;

            Reload();
        }

        public void Reload()
        {
            if (AreSavesReady == false)
            {
                Debug.LogWarning("[PlayerProgress] Reload: сейвы не инициализированы (SavesYG.Initialize).");

                return;
            }

            _currentMode = YG2.saves.GameMode.HasSavedMode
                ? YG2.saves.GameMode.Load()
                : GameMode.Tutorial;

            _roundNumber = ResolveRoundNumber(_dataProvider.Get(_currentMode));
            _isInitialized = true;
        }

        public void SaveSelectedMode(GameMode mode)
        {
            if (AreSavesReady == false)
            {
                Debug.LogWarning($"[PlayerProgress] Режим {mode} не сохранён: сейвы не инициализированы.");

                return;
            }

            YG2.saves.GameMode.Save(mode);
            Reload();
        }

        /// Имеет ли режим оценку вообще: обучение и endless — нет.
        public bool IsModeRated(GameMode mode)
            => _dataProvider.Get(mode).IsRated;

        public bool IsModeAvailable(GameMode mode)
        {
            foreach (GameMode required in _dataProvider.Get(mode).RequiredModes)
            {
                if (IsModeCompleted(required) == false)
                    return false;
            }

            return true;
        }

        public GameModeData GetModeData(GameMode mode)
            => _dataProvider.Get(mode);

        public int GetTotalRoundsCount(GameMode mode)
        {
            GameModeData data = _dataProvider.Get(mode);

            return data.IsEndless ? 0 : data.RoundsCount;
        }

        public void MarkRoundFinished(GameMode mode, int roundNumber, RoundRating rating, bool keepBest = true)
        {
            Guard.IsTrue(rating != RoundRating.NotCompleted, nameof(rating),
                "Нельзя закончить раунд рейтингом NotCompleted.");

            GameModeData data = _dataProvider.Get(mode);

            if (data.IsRated == false)
                return;

            Guard.InRange(roundNumber, 1, data.RoundsCount, nameof(roundNumber));

            if (AreSavesReady == false)
            {
                Debug.LogWarning($"[PlayerProgress] Раунд {mode}/{roundNumber} не сохранён: сейвы не инициализированы.");

                return;
            }

            YG2.saves.RoundRatings.Save(mode, roundNumber, rating, keepBest);
        }

        public RoundRating GetRoundRating(GameMode mode, int roundNumber)
            => AreSavesReady
                ? YG2.saves.RoundRatings.Get(mode, roundNumber)
                : RoundRating.NotCompleted;

        public int GetCompletedRoundsCount(GameMode mode)
        {
            if (IsModeRated(mode) == false)
                return 0;

            int total = GetTotalRoundsCount(mode);
            int count = 0;

            for (int roundNumber = 1; roundNumber <= total; roundNumber++)
            {
                if (GetRoundRating(mode, roundNumber) != RoundRating.NotCompleted)
                    count++;
            }

            return count;
        }

        /// Только для разблокировки следующих режимов: требует 100% прохождения.
        public bool IsModeCompleted(GameMode mode)
        {
            int total = GetTotalRoundsCount(mode);

            return IsModeRated(mode)
                && total > 0
                && GetCompletedRoundsCount(mode) == total;
        }

        /// Оценка режима для главного меню: Bad = 1★, Medium = 2★, Good = 3★.
        /// Не пройден ни один раунд — оценки нет. Непройденные раунды считаются как Bad.
        public bool TryGetModeRating(GameMode mode, out RoundRating rating)
        {
            rating = RoundRating.NotCompleted;
            GameModeData data = _dataProvider.Get(mode);

            // Обучение и endless (FreeMode) не оцениваются.
            if (data.IsRated == false)
                return false;

            int total = data.RoundsCount;

            if (total <= 0)
                return false;

            int completed = 0;
            int starsSum = 0;

            for (int roundNumber = 1; roundNumber <= total; roundNumber++)
            {
                RoundRating roundRating = GetRoundRating(mode, roundNumber);

                if (roundRating == RoundRating.NotCompleted)
                {
                    starsSum += BadRoundStars;
                    continue;
                }

                completed++;
                starsSum += (int)roundRating;
            }

            if (completed == 0)
                return false;

            int average = (int)Math.Round((double)starsSum / total, MidpointRounding.AwayFromZero);
            rating = (RoundRating)Mathf.Clamp(average, MinModeStars, MaxModeStars);

            return true;
        }

        /// Только endless продолжает из сейва, остальные начинаются с первого раунда.
        private static int ResolveRoundNumber(GameModeData data)
        {
            return data.IsEndless
                ? Mathf.Max(FirstRoundNumber, YG2.saves.Round.GetNumber())
                : FirstRoundNumber;
        }
    }
}