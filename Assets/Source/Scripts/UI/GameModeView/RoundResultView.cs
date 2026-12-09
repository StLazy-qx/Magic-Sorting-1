using Assets.Source.Scripts.Enums;
using Assets.Source.Scripts.Extensions;
using UnityEngine;

namespace Assets.Source.Scripts.UI.GameModeView
{
    public class RoundResultView : MonoBehaviour
    {
        [SerializeField] private RatingPartView[] _parts;

        private void Awake()
        {
            Guard.NotNullOrEmpty(_parts, nameof(_parts));
        }

        public void Show(RoundRating rating)
        {
            gameObject.SetActive(rating != RoundRating.NotCompleted);

            foreach (RatingPartView part in _parts)
                part.Show(rating);
        }

        public void Hide()
        {
            foreach (RatingPartView part in _parts)
                part.Hide();

            gameObject.SetActive(false);
        }
    }
}