using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.UI.GameModeView;
using Assets.Source.Scripts.Vessels;
using UnityEngine;

namespace Assets.Source.Scripts.Game_Progress
{
    public class RoundRatingPresenter : MonoBehaviour
    {
        [SerializeField] private VesselRoundController _vesselRoundController;
        [SerializeField] private RatingImagesView _ratingView;

        private void Awake()
        {
            Guard.NotNull(_vesselRoundController, nameof(_vesselRoundController));
            Guard.NotNull(_ratingView, nameof(_ratingView));
        }

        private void OnEnable()
            => _vesselRoundController.ResultSummarizing += OnResultSummarizing;

        private void OnDisable()
            => _vesselRoundController.ResultSummarizing -= OnResultSummarizing;

        private void OnResultSummarizing(RoundRating rating)
            => _ratingView.Show(rating);
    }
}