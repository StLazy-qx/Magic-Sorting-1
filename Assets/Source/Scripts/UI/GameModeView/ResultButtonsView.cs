using Assets.Source.Scripts.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public class ResultButtonsView : RatingPartView
    {
        [SerializeField] private Button _advertisementsButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _continueButton;

        protected override void Apply(RoundRating rating)
        {
            bool isLoss = rating == RoundRating.Bad;
            bool isVictory = isLoss == false;

            _restartButton.gameObject.SetActive(isLoss);
            _continueButton.gameObject.SetActive(isVictory);
            _advertisementsButton.gameObject.SetActive(isVictory);
        }
    }
}