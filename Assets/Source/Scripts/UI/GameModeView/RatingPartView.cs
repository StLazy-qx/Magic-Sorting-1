using Assets.Source.Scripts.Enums;
using UnityEngine;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public abstract class RatingPartView : MonoBehaviour
    {
        public void Show(RoundRating rating)
        {
            if (rating == RoundRating.NotCompleted)
            {
                Hide();

                return;
            }

            gameObject.SetActive(true);
            Apply(rating);
        }

        public void Hide()
            => gameObject.SetActive(false);

        protected abstract void Apply(RoundRating rating);
    }
}