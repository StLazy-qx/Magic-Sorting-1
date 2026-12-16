using System;
using Assets.Source.Scripts.InteractiveObjects;
using Assets.Source.Scripts.UI.Tutorial;
using UnityEngine;

namespace Assets.Source.Scripts.Tutorial
{
    public class WaitMixedCellDeliveryState : TutorialState
    {
        private readonly TutorialPointer _pointer;
        private readonly MagicMixer _magicMixer;
        private readonly TutorialState _nextState;

        private Action<Color> _onDelivered;

        public WaitMixedCellDeliveryState(
            TutorialStateFlow context,
            TutorialPointer pointer,
            MagicMixer magicMixer,
            TutorialState nextState)
            : base(context)
        {
            _pointer = pointer;
            _magicMixer = magicMixer;
            _nextState = nextState;
        }

        public override void Enter()
        {
            if (_magicMixer == null || _pointer == null)
                return;

            _pointer.Show(_magicMixer.transform);

            _onDelivered = OnMixedColorDelivered;
            _magicMixer.MixedColorDelivered += _onDelivered;
        }

        public override void Exit()
        {
            if (_pointer != null)
                _pointer.Hide();

            if (_magicMixer != null && _onDelivered != null)
                _magicMixer.MixedColorDelivered -= _onDelivered;

            _onDelivered = null;
        }

        private void OnMixedColorDelivered(Color color)
        {
            Context.ChangeState(_nextState);
        }
    }
}