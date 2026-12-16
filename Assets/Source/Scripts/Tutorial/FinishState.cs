using Assets.Source.Scripts.UI.Tutorial;

namespace Assets.Source.Scripts.Tutorial
{
    public class FinishState : TutorialState
    {
        private readonly TutorialPointer _pointer;

        public FinishState(TutorialStateFlow context, TutorialPointer pointer)
            : base(context)
        {
            _pointer = pointer;
        }

        public override void Enter()
        {
            _pointer.Hide();
            Context.CompleteTutorial();
        }

        public override void Exit() { }
    }
}