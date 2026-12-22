using Assets.Source.Scripts.Extensions;
using System.Collections;
using UnityEngine;

namespace Assets.Source.Scripts.UI.Buttons
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class ButtonBillboard : MonoBehaviour
    {
        [SerializeField] private CameraHeightSetter _cameraHeightSetter;
        [SerializeField] private Camera _camera;

        private void Awake()
        {
            Guard.NotNull(_cameraHeightSetter, nameof(_cameraHeightSetter));
            Guard.NotNull(_camera, nameof(_camera));
        }

        private void OnEnable()
        {
            _cameraHeightSetter.PoseChanged += FaceCamera;

            FaceCamera();
        }

        private void Start()
        {
            FaceCamera();
        }

        private void OnDisable()
        {
            _cameraHeightSetter.PoseChanged -= FaceCamera;
        }

        private void FaceCamera()
        {
            transform.rotation = _camera.transform.rotation;
        }
    }
}
