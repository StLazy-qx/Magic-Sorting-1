using Assets.Source.Scripts.Extensions;
using UnityEngine;

namespace Assets.Source.Scripts.UI.Tutorial
{
    public class TutorialPointer : MonoBehaviour
    {
        [SerializeField] private Camera _worldCamera;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private RectTransform _pointer;

        [Header("Position")]
        [SerializeField] private Vector3 _worldOffset = new(0f, 0.5f, 0f);
        [SerializeField] private float _distance = 20f;

        [Header("Bobbing")]
        [SerializeField] private float _amplitude = 15f;
        [SerializeField] private float _speed = 5f;

        private Transform _target;

        private void Awake()
        {
            Guard.NotNull(_worldCamera, nameof(_worldCamera));
            Guard.NotNull(_canvas, nameof(_canvas));
            Guard.NotNull(_pointer, nameof(_pointer));

            SetVisible(false);
        }

        // LateUpdate: камера и цель уже переместились в этом кадре
        private void LateUpdate()
        {
            UpdatePosition();
        }

        public void Show(Transform target)
        {
            _target = target;

            // Сразу ставим на место, чтобы не было кадра в старой позиции
            UpdatePosition();
        }

        public void Hide()
        {
            _target = null;
            SetVisible(false);
        }

        private void UpdatePosition()
        {
            if (_target == null || _target.gameObject.activeInHierarchy == false)
            {
                SetVisible(false);
                return;
            }

            Vector3 screenPoint = _worldCamera.WorldToScreenPoint(
                _target.position + _worldOffset);

            Camera uiCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : _canvas.worldCamera;

            RectTransform parent = (RectTransform)_pointer.parent;

            // z < 0 означает, что цель позади камеры
            if (screenPoint.z < 0f
                || RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    parent, screenPoint, uiCamera, out Vector3 position) == false)
            {
                SetVisible(false);
                return;
            }

            float bob = Mathf.Sin(Time.unscaledTime * _speed) * _amplitude;
            Vector3 offset = parent.TransformVector(
                _pointer.localRotation * Vector3.up * (_distance + bob));

            _pointer.position = position + offset;
            SetVisible(true);
        }

        private void SetVisible(bool isVisible)
        {
            // _pointer может быть уже уничтожен при выгрузке сцены
            if (_pointer != null && _pointer.gameObject.activeSelf != isVisible)
                _pointer.gameObject.SetActive(isVisible);
        }
    }
}
