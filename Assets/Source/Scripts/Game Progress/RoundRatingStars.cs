using Assets.Source.Scripts.Enums;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Source.Scripts.Game_Progress
{
    public sealed class RoundRatingStars
    {
        public const int MinCount = 1;
        public const int MaxCount = 3;

        public int GetCount(RoundRating rating)
        {
            return rating switch
            {
                RoundRating.Bad => 1,
                RoundRating.Medium => 2,
                RoundRating.Good => 3,
                _ => 0
            };
        }

        public void Apply(IReadOnlyList<Behaviour> stars, RoundRating rating)
        {
            if (stars == null)
                return;

            int count = GetCount(rating);

            for (int i = 0; i < stars.Count; i++)
            {
                if (stars[i] != null)
                    stars[i].enabled = i < count;
            }
        }
    }
}