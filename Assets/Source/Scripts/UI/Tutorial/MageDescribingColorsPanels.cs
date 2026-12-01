using Assets.Source.Scripts.UI.GamePanel;
using DG.Tweening;
using System.Linq;
using UnityEngine;

namespace Assets.Source.Scripts.UI.Tutorial
{
    public class MageDescribingColorsPanels : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private Panel _firstPanel;
        [SerializeField] private Panel _secondPanel;
        [Header("Timing")]
        [SerializeField, Min(0f)] private float _displayDuration = 3f;
        [SerializeField, Min(0.01f)] private float _fadeDuration = 0.35f;

        private CanvasGroup _firstPanelGroup;
        private Sequence _sequence;

        private void Awake()
        {
            if (_firstPanel == null || _secondPanel == null)
            {
                Debug.LogError($"{nameof(MageDescribingColorsPanels)}: панели не назначены в инспекторе", this);
                enabled = false;
                return;
            }

            _firstPanelGroup = _firstPanel.GetComponent<CanvasGroup>();

            if (_firstPanelGroup == null)
            {
                Debug.LogError($"{nameof(MageDescribingColorsPanels)}: на {_firstPanel.name} нет CanvasGroup", this);
                enabled = false;
                return;
            }

            _sequence = DOTween.Sequence()
                .SetAutoKill(false)
                .SetRecyclable(true)
                .AppendInterval(_displayDuration)
                .Append(_firstPanelGroup.DOFade(0f, _fadeDuration).SetEase(Ease.Linear))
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

            _firstPanelGroup.alpha = 1f;

            _firstPanel.Open();
            _sequence.Restart();
        }

        public void Stop()
        {
            _sequence.Pause();
            _firstPanel.Close();
            _secondPanel.Close();
        }

        private void SwitchToSecondPanel()
        {
            _firstPanel.Close();
            _secondPanel.Open();
        }
    }
}
