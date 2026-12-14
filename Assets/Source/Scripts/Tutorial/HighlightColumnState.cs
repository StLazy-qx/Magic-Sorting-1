using System;
using System.Threading;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.UI.Tutorial;
using Cysharp.Threading.Tasks;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightColumnState : TutorialState
    {
        private const int StableFramesRequired = 3;
        private const int WarningAfterFrames = 300;

        private readonly TutorialPointer _pointer;
        private readonly TutorialState _nextState;

        private CancellationTokenSource _cts;
        private MagicCell _targetCell;
        private Action _onCellClicked;

        public HighlightColumnState(
            TutorialStateFlow context,
            TutorialPointer pointer,
            TutorialState nextState)
            : base(context)
        {
            _pointer = pointer;
            _nextState = nextState;
        }

        public override void Enter()
        {
            _cts = new CancellationTokenSource();
            WaitTargetAndHighlightAsync(_cts.Token).Forget();
        }

        public override void Exit()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            if (_pointer != null)
                _pointer.Hide();

            if (_targetCell != null && _onCellClicked != null)
                _targetCell.Interacted -= _onCellClicked;

            _targetCell = null;
            _onCellClicked = null;
        }

        private async UniTaskVoid WaitTargetAndHighlightAsync(CancellationToken token)
        {
            MagicCell lastCell = null;
            int stableFrames = 0;
            int waitedFrames = 0;
            bool isWarned = false;

            while (stableFrames < StableFramesRequired)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                waitedFrames++;

                Context.TryGetNextTargetCell(out MagicCell cell);

                if (cell != null && cell == lastCell)
                    stableFrames++;
                else
                    stableFrames = 0;

                lastCell = cell;

                if (isWarned == false && waitedFrames >= WarningAfterFrames)
                {
                    isWarned = true;
                }
            }

            Context.TryGetNextTargetCell(out _targetCell);
            _pointer.Show(_targetCell.transform);

            _onCellClicked = OnCellClicked;
            _targetCell.Interacted += _onCellClicked;
        }

        private void OnCellClicked()
        {
            Context.MarkTargetCollected();
            Context.ChangeState(_nextState);
        }
    }
}