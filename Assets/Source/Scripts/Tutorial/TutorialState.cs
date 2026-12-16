    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Assets.Source.Scripts.Tutorial
    {
        public abstract class TutorialState
        {
            protected readonly TutorialStateFlow Context;

            protected TutorialState(TutorialStateFlow context)
            {
                Context = context;
            }

            public abstract void Enter();
            public abstract void Exit();
        }
    }
