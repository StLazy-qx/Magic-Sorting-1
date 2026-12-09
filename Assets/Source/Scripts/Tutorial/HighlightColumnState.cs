using System;
using Assets.Source.Scripts.Pool;
using Assets.Source.Scripts.MagicCells;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightColumnState : TutorialState
    {
        private readonly AnimationParticle _particle;
        private readonly StackMagicCells _column;
        private readonly TutorialState _nextState;
        private Action _onCellClicked;
        private MagicCell _currentUpperCell;

        public HighlightColumnState(
            TutorialStateFlow context, 
            AnimationParticle particle, 
            StackMagicCells column, 
            TutorialState nextState)
            : base(context)
        {
            _particle = particle;
            _column = column;
            _nextState = nextState;
        }

        public override void Enter()
        {
            if (_column == null || _particle == null) return;

            _currentUpperCell = _column.GetUpperCell();

            if (_currentUpperCell != null)
            {
                _particle.Play(_currentUpperCell.transform.position);

                _onCellClicked = OnCellClicked;
                _currentUpperCell.Interacted += _onCellClicked;
            }
        }

        private void OnCellClicked()
        {
            Context.ChangeState(_nextState);
        }

        public override void Exit()
        {
            if (_particle != null) 
                _particle.Stop();

            if (_currentUpperCell != null && _onCellClicked != null)
                _currentUpperCell.Interacted -= _onCellClicked;
        }
    }
}