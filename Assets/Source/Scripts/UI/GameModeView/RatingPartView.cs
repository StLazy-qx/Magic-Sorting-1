using Assets.Source.Scripts.Enums;
using UnityEngine;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public abstract class RatingPartView : MonoBehaviour
    {
        protected virtual void Awake()
            => SetVisible(false);

        public void Show(RoundRating rating)
        {
            if (rating == RoundRating.NotCompleted)
            {
                Hide();

                return;
            }

            SetVisible(true);
            Apply(rating);
        }

        public void Hide()
        {
            Apply(RoundRating.NotCompleted);
            SetVisible(false);
        }

        protected abstract void Apply(RoundRating rating);

        private void SetVisible(bool isVisible)
        {
            gameObject.SetActive(isVisible);
        }
    }
}