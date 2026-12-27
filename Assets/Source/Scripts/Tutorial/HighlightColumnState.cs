using System;
using System.Threading;
using Assets.Source.Scripts.Color_Mixing_Mechanics;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.UI.Tutorial;
using Cysharp.Threading.Tasks;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightColumnState : TutorialState
    {
        private const int StableFramesRequired = 3;

        private readonly TutorialPointer _pointer;
        private readonly VesselMixer _vesselMixer;
        private readonly TutorialState _nextState;

        private CancellationTokenSource _cts;
        private MagicCell _targetCell;
        private bool _isMixerBlocked;

        public HighlightColumnState(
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
            _cts = new CancellationTokenSource();
            TrackTargetAsync(_cts.Token).Forget();
        }

        public override void Exit()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            ReleaseTarget();
            UnblockMixer();
        }

        private async UniTaskVoid TrackTargetAsync(CancellationToken token)
        {
            MagicCell lastCell = null;
            int stableFrames = 0;

            // Следим за целью всё время, пока активно состояние
            while (token.IsCancellationRequested == false)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);

                Context.TryGetNextTargetCell(out MagicCell cell);

                if (cell == null)
                {
                    ReleaseTarget();
                    BlockMixer();
                    lastCell = null;
                    stableFrames = 0;

                    continue;
                }

                stableFrames = cell == lastCell ? stableFrames + 1 : 0;
                lastCell = cell;

                if (cell == _targetCell)
                    continue;

                // Прежняя цель больше не подходит
                ReleaseTarget();

                if (stableFrames >= StableFramesRequired)
                    HighlightTarget(cell);
            }
        }

        private void HighlightTarget(MagicCell cell)
        {
            UnblockMixer();

            _targetCell = cell;
            _targetCell.Interacted += OnCellClicked;
            _pointer.Show(_targetCell.transform);
        }

        private void ReleaseTarget()
        {
            if (_targetCell != null)
                _targetCell.Interacted -= OnCellClicked;

            _targetCell = null;

            if (_pointer != null)
                _pointer.Hide();
        }

        private void BlockMixer()
        {
            if (_isMixerBlocked)
                return;

            _isMixerBlocked = true;
            _vesselMixer.SetClickable(false);
        }

        private void UnblockMixer()
        {
            if (_isMixerBlocked == false)
                return;

            _isMixerBlocked = false;

            if (_vesselMixer != null)
                _vesselMixer.SetClickable(true);
        }

        private void OnCellClicked()
        {
            Context.MarkTargetCollected();
            Context.ChangeState(_nextState);
        }
    }
}