using System;
using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;

namespace Assets.Source.Scripts.Game_Progress
{
    public class RoundRankCalculator
    {
        private const float BadThreshold = 0.4f;
        private const int MaxScorePerVessel = 50;

        public event Action<RoundRating> RatingAssigned;

        public RoundRating Calculate(int earnedScore, int vesselCount)
        {
            Guard.Positive(vesselCount, nameof(vesselCount));

            int maxScore = vesselCount * MaxScorePerVessel;
            float percent = (float)earnedScore / maxScore;

            RoundRating rating;

            if (percent >= 1f)
                rating = RoundRating.Good;
            else if (percent < BadThreshold)
                rating = RoundRating.Bad;
            else
                rating = RoundRating.Medium;

            RatingAssigned?.Invoke(rating);

            return rating;
        }
    }
}