using Assets.Source.Scripts.Enums;
using TMPro;
using UnityEngine;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public class ResultTitleView : RatingPartView
    {
        [SerializeField] private TMP_Text _victoryText;
        [SerializeField] private TMP_Text _lossText;

        protected override void Apply(RoundRating rating)
        {
            bool isLoss = rating == RoundRating.Bad;

            _lossText.gameObject.SetActive(isLoss);
            _victoryText.gameObject.SetActive(isLoss == false);
        }
    }
}