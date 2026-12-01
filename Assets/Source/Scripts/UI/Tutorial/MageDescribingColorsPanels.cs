using Assets.Source.Scripts.UI.GamePanel;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Source.Scripts.UI.Tutorial
{
    public class MageDescribingColorsPanels : MonoBehaviour
    {
        [SerializeField] private Panel _firstPanel;
        [SerializeField] private Panel _secondPanel;
        [SerializeField] private Image _firstIconMage;
        [SerializeField] private Image _secondIconMage;
        [SerializeField, Min(0f)] private float _displayDuration = 3f;
        [SerializeField, Min(0.01f)] private float _fadeDuration = 0.35f;

        private CanvasGroup _firstPanelGroup;
        private Sequence _sequence;

        private void Awake()
        {
            if (_firstPanel == null || _secondPanel == null || _firstIconMage == null || _secondIconMage == null)
            {
                enabled = false;

                return;
            }

            _firstPanelGroup = _firstPanel.GetComponent<CanvasGroup>();

            if (_firstPanelGroup == null)
            {
                enabled = false;

                return;
            }

            _sequence = DOTween.Sequence()
                .SetAutoKill(false)
                .SetRecyclable(true)
                .AppendInterval(_displayDuration)
                .Append(_firstPanelGroup.DOFade(0f, _fadeDuration).SetEase(Ease.Linear))
                .Join(_firstIconMage.DOFade(0f, _fadeDuration).SetEase(Ease.Linear))
                .OnComplete(SwitchToSecondPanel)
                .Pause();
        }

        private void OnDestroy()
        {
            _sequence?.Kill();

            _sequence = null;
        }

        public void Play()
        {
            if (_firstPanelGroup == null || _sequence == null)
                return;

            _secondPanel.Close();
            _secondIconMage.gameObject.SetActive(false);

            _firstPanelGroup.alpha = 1f;

            SetAlpha(_firstIconMage, 1f);
            _firstPanel.Open();
            _firstIconMage.gameObject.SetActive(true);
            _sequence.Restart();
        }

        public void Stop()
        {
            if (_sequence == null)
                return;

            _sequence.Pause();

            _firstPanel.Close();
            _secondPanel.Close();
            _firstIconMage.gameObject.SetActive(false);
            _secondIconMage.gameObject.SetActive(false);
        }

        private void SwitchToSecondPanel()
        {
            _firstPanel.Close();
            _firstIconMage.gameObject.SetActive(false);
            SetAlpha(_secondIconMage, 1f);
            _secondPanel.Open();
            _secondIconMage.gameObject.SetActive(true);
        }

        private static void SetAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}