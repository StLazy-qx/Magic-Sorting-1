using System;
using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.UI.Tutorial;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightMixerState : TutorialState
    {
        private readonly TutorialPointer _pointer;
        private readonly VesselMixer _vesselMixer;
        private readonly TutorialState _nextState;

        private Action _onMixerClicked;

        public HighlightMixerState(
            TutorialStateFlow context,
            TutorialPointer pointer,
            VesselMixer vesselMixer,
            TutorialState nextState)
            : base(context)
        {
            _pointer = pointer;
            _vesselMixer = vesselMixer;
            _nextState = nextState;
        }

        public override void Enter()
        {
            if (_vesselMixer == null || _pointer == null)
                return;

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
            Context.ChangeState(_nextState);
        }
    }
}