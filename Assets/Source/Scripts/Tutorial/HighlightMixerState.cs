using Assets.Source.Scripts.Color_Mixing_Mechanics;
using System;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightMixerState : TutorialState
    {
        private readonly AnimationParticle _particle;
        private readonly VesselMixer _vesselMixer;
        private readonly TutorialState _nextState;
        private Action _onMixerClicked;

        public HighlightMixerState(
            TutorialStateFlow context,
            AnimationParticle particle,
            VesselMixer vesselMixer,
            TutorialState nextState)
            : base(context)
        {
            _particle = particle;
            _vesselMixer = vesselMixer;
            _nextState = nextState;
        }

        public override void Enter()
        {
            if (_vesselMixer == null || _particle == null)
                return;

            _particle.Play(_vesselMixer.transform.position);

            _onMixerClicked = OnMixerClicked;
            _vesselMixer.Interacted += _onMixerClicked;
        }

        private void OnMixerClicked()
        {
            Context.ChangeState(_nextState);
        }

        public override void Exit()
        {
            if (_particle != null)
                _particle.Stop();

            if (_vesselMixer != null && _onMixerClicked != null)
                _vesselMixer.Interacted -= _onMixerClicked;
        }
    }
}