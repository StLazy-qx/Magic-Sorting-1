using UnityEngine.UI;

namespace Assets.Source.Scripts.Tutorial
{
    public class WaitForPanelCloseState : TutorialState
    {
        private readonly Button _closeButton;
        private readonly TutorialState _nextState;
        private UnityEngine.Events.UnityAction _onCloseClicked;

        public WaitForPanelCloseState(
            TutorialStateFlow context, 
            Button closeButton, 
            TutorialState nextState)
            : base(context)
        {
            _closeButton = closeButton;
            _nextState = nextState;
        }

        public override void Enter()
        {
            if (_closeButton == null)
                return;

            _onCloseClicked = OnCloseClicked;

            _closeButton.onClick.AddListener(_onCloseClicked);
        }

        private void OnCloseClicked()
        {
            Context.ChangeState(_nextState);
        }

        public override void Exit()
        {
            if (_closeButton != null && _onCloseClicked != null)
            {
                _closeButton.onClick.RemoveListener(_onCloseClicked);
            }
        }
    }
}