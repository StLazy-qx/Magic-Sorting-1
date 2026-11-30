using DG.Tweening;
using UnityEngine;

namespace Assets.Source.Scripts.ActionsHandlers
{
    public class PulseEffect : MonoBehaviour
    {
        private const float DefaultScaleMultiplier = 1.1f;
        private const float DefaultDuration = 0.6f;

        [SerializeField] private RectTransform _target;
        [SerializeField, Min(1f)] private float _scaleMultiplier = DefaultScaleMultiplier;
        [SerializeField, Min(0.01f)] private float _duration = DefaultDuration;
        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private bool _useUnscaledTime = true;

        private Vector3 _startScale;
        private Tween _tween;

        private void Awake()
        {
            if (_target == null)
                _target = transform as RectTransform;

            _startScale = _target.localScale;
        }

        private void OnEnable()
            => Play();

        private void OnDisable()
            => Stop();

        private void OnDestroy()
            => _tween?.Kill();

        public void Play()
        {
            Stop();

            _tween = _target
                .DOScale(_startScale * _scaleMultiplier, _duration)
                .SetEase(_ease)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(_useUnscaledTime)
                .SetLink(gameObject);
        }

        public void Stop()
        {
            _tween?.Kill();
            _tween = null;

            if (_target != null)
                _target.localScale = _startScale;
        }
    }
}
