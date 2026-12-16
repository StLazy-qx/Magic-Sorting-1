using System;
using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.UI.Tutorial;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightMixerState : TutorialState
    {
        private const int DefaultClicksToExit = 3;

        private readonly TutorialPointer _pointer;
        private readonly VesselMixer _vesselMixer;
        private readonly TutorialState _nextState;
        private readonly int _clicksToExit;

        private Action _onMixerClicked;
        private int _clickCount;

        public HighlightMixerState(
            TutorialStateFlow context,
            TutorialPointer pointer,
            VesselMixer vesselMixer,
            TutorialState nextState,
            int clicksToExit = DefaultClicksToExit)
            : base(context)
        {
            _pointer = pointer;
            _vesselMixer = vesselMixer;
            _nextState = nextState;
            _clicksToExit = clicksToExit;
        }

        public override void Enter()
        {
            if (_vesselMixer == null || _pointer == null)
                return;

            _clickCount = 0;

            _pointer.Show(_vesselMixer.transform);

            _onMixerClicked = OnMixerClicked;
            _vesselMixer.Interacted += _onMixerClicked;
        }

        public override void Exit()
        {
            if (_pointer != null)
                _pointer.Hide();

            if (_vesselMixer != null && _onMixerClicked != null)
                _vesselMixer.Interacted -= _onMixerClicked;

            _onMixerClicked = null;
        }

        private void OnMixerClicked()
        {
            _clickCount++;

            if (_clickCount < _clicksToExit)
                return;

            Context.ChangeState(_nextState);
        }
    }
}