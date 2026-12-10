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
                // Туториал по смешиванию завершен. 
                // Здесь можно вызвать показ следующей панели или разблокировать управление.
                // Например: _presenter.ShowWaitPointMechanicsPanel();
            }

            public override void Exit() { }
        }
    }