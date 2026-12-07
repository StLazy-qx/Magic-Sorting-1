using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using TMPro;
using UnityEngine;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public class ResultTitleView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _victoryText;
        [SerializeField] private TMP_Text _lossText;
        [SerializeField] private RatingImagesView _ratingImagesView;

        private void Awake()
        {
            Guard.NotNull(_ratingImagesView, nameof(_ratingImagesView));
        }

        public void Show(RoundRating rating)
        {
            if (rating == RoundRating.NotCompleted)
            {
                Hide();

                return;
            }

            gameObject.SetActive(true);

            bool isLoss = rating == RoundRating.Bad;

            _lossText.gameObject.SetActive(isLoss);
            _victoryText.gameObject.SetActive(isLoss == false);
            _ratingImagesView.Show(rating);
        }

        public void Hide()
        {
            _ratingImagesView.Hide();
            gameObject.SetActive(false);
        }
    }
}