using System;
using System.Threading;
using Assets.Source.Scripts.MagicCells;
using Assets.Source.Scripts.Pool;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.Source.Scripts.Tutorial
{
    public class HighlightColumnState : TutorialState
    {
        private const int StableFramesRequired = 3;
        private const int WarningAfterFrames = 300;

        private readonly AnimationParticle _particle;
        private readonly TutorialState _nextState;

        private CancellationTokenSource _cts;
        private MagicCell _targetCell;
        private Action _onCellClicked;

        public HighlightColumnState(
            TutorialStateFlow context,
            AnimationParticle particle,
            TutorialState nextState)
            : base(context)
        {
            _particle = particle;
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

            _particle.Stop();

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

            // Ждём, пока нужная клетка окажется сверху и перестанет меняться,
            // чтобы взять позицию не у летящей клетки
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
                    Debug.LogWarning("HighlightColumnState: нужный цвет пары не появился сверху ни в одном столбе");
                }
            }

            // Повторный вызов фиксирует, какой ингредиент пары подсвечен
            Context.TryGetNextTargetCell(out _targetCell);

            Vector3 position = _targetCell.transform.position;
            Debug.Log($"HighlightColumnState: подсветка {_targetCell.name} в {position}");

            _particle.Play(position);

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