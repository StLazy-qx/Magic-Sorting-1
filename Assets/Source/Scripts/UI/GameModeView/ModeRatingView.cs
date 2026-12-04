using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.Game_Progress;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public class ModeRatingView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _victoryText;
        [SerializeField] private TMP_Text _lossText;
        [SerializeField] private Button _advertisementsButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Image[] _stars;

        private void Awake()
        {
            Guard.NotNullOrEmpty(_stars, nameof(_stars));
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
            bool isVictory = isLoss == false;

            _lossText.gameObject.SetActive(isLoss);
            _restartButton.gameObject.SetActive(isLoss);
            _victoryText.gameObject.SetActive(isVictory);
            _continueButton.gameObject.SetActive(isVictory);
            _advertisementsButton.gameObject.SetActive(isVictory);
            RoundRatingStars.Apply(_stars, rating);
        }

        public void Hide()
            => gameObject.SetActive(false);
    }
}