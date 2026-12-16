using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Game_Progress;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public class RatingImagesView : RatingPartView
    {
        [SerializeField] private Image[] _stars;

        // Stateless-хелпер без зависимостей: создаём сами, DI в UI не тащим.
        private readonly RoundRatingStars _ratingStars = new RoundRatingStars();

        protected override void Awake()
        {
            Guard.NotNullOrEmpty(_stars, nameof(_stars));
            base.Awake();
        }

        protected override void Apply(RoundRating rating)
            => _ratingStars.Apply(_stars, rating);
    }
}