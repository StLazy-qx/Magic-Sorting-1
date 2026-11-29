using Assets.Source.Scripts.SceneManagement;
using UnityEngine;

namespace Assets.Source.Scripts.EntryPoint
{
    public class PlatformMenuAdapter : BasePlatformAdapter
    {
        [Header("Loading Windows")]
        [SerializeField] private LoadingWindow _mobileLoadindgPanel;
        [SerializeField] private LoadingWindow _desktopLoadindgPanel;

        protected override void OnMobileSelected() { }

        protected override void OnDesktopSelected() { }
    }
}