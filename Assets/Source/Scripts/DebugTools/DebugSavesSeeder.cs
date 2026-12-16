#if UNITY_EDITOR
using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Game_Modes;
using Assets.Source.Scripts.Player;
using UnityEngine;
using YG;

namespace Assets.Source.Scripts.DebugTools
{
    public static class DebugSavesSeeder
    {
        /// Easy пройден полностью на Good (3★), Medium частично, Hard не тронут (звёзд нет).
        public static void SeedScenario(IGameModeDataProvider modes)
        {
            if (AreSavesReady() == false)
            {
                Debug.LogWarning("[DebugSavesSeeder] YG2 SDK не инициализирован — сид пропущен.");

                return;
            }

            Clear();
            YG2.saves.Round.DebugSeedRoundNumber(1);

            SeedMode(GameMode.Easy, modes.Get(GameMode.Easy).RoundsCount, RoundRating.Good);
            SeedMode(GameMode.Medium, 2, RoundRating.Good);

            YG2.SaveProgress();
        }

        public static void SeedRandom(IGameModeDataProvider modes)
        {
            if (AreSavesReady() == false)
            {
                Debug.LogWarning("[DebugSavesSeeder] YG2 SDK не инициализирован — сид пропущен.");

                return;
            }

            Clear();
            YG2.saves.Round.DebugSeedRoundNumber(1);

            SeedRandomMode(GameMode.Easy, modes.Get(GameMode.Easy).RoundsCount);
            SeedRandomMode(GameMode.Medium, 2);

            YG2.SaveProgress();
        }

        public static void Clear()
        {
            if (AreSavesReady() == false)
            {
                Debug.LogWarning("[DebugSavesSeeder] Не удалось очистить сейвы: YG2 SDK не инициализирован.");

                return;
            }

            YG2.saves.RoundRatingEntries.Clear();
            YG2.saves.RoundRatings.Rebuild();
            YG2.SaveProgress();
        }

        private static bool AreSavesReady()
            => YG2.saves != null &&
               YG2.saves.RoundRatings != null &&
               YG2.saves.Round != null;

        private static void SeedMode(GameMode mode, int lastRound, RoundRating rating)
        {
            for (int roundNumber = 1; roundNumber <= lastRound; roundNumber++)
                YG2.saves.RoundRatings.Save(mode, roundNumber, rating, keepBest: false);
        }

        private static void SeedRandomMode(GameMode mode, int lastRound)
        {
            for (int roundNumber = 1; roundNumber <= lastRound; roundNumber++)
            {
                var rating = (RoundRating)Random.Range((int)RoundRating.Bad, (int)RoundRating.Good + 1);
                YG2.saves.RoundRatings.Save(mode, roundNumber, rating, keepBest: false);
            }
        }
    }
}
#endif