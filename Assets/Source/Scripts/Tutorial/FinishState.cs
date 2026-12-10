    namespace Assets.Source.Scripts.Tutorial
    {
        public class FinishState : TutorialState
        {
            private readonly TutorialPanelsPresenter _presenter;

            public FinishState(TutorialStateFlow context, TutorialPanelsPresenter presenter)
                : base(context)
            {
                _presenter = presenter;
            }

            public override void Enter()
            {
                Context.CompleteTutorial();
            }

            public override void Exit() { }
        }
    }