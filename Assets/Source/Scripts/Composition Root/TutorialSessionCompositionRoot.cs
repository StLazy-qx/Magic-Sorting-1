using Assets.Source.Scripts.EntryPoint;
using Assets.Source.Scripts.Language;
using Assets.Source.Scripts.Player;
using UnityEngine;

namespace Assets.Source.Scripts.Composition_Root
{
    public class TutorialSessionCompositionRoot : SessionCompositionRootBase
    {
        protected override GameMode ResolveMode()
            => GameMode.Tutorial;

        protected override void ValidateSessionDependencies()
        {
        }

        protected override void InitializeSessionSync()
        {
        }
    }
}