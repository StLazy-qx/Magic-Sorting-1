using System;
using System.Collections.Generic;
using Assets.Source.Scripts.Extensions;
using Assets.Source.Scripts.InteractiveObjects;
using UnityEngine;

namespace Assets.Source.Scripts.Colorize
{
    public class TargetColorTracker : IDisposable
    {
        private readonly MagicMixer _mixer;
        private readonly List<Color> _targets = new();
        private readonly List<bool> _collected = new();

        public TargetColorTracker(MagicMixer mixer)
        {
            Guard.NotNull(mixer, nameof(mixer));

            _mixer = mixer;
            _mixer.MixedColorDelivered += OnMixedColorDelivered;
        }

        public event Action<int> TargetCollected;

        public void SetTargets(IReadOnlyList<Color> targets)
        {
            Guard.NotNull(targets, nameof(targets));

            _targets.Clear();
            _collected.Clear();

            for (int i = 0; i < targets.Count; i++)
            {
                _targets.Add(targets[i]);
                _collected.Add(false);
            }
        }

        public void Dispose()
        {
            if (_mixer != null)
                _mixer.MixedColorDelivered -= OnMixedColorDelivered;
        }

        private void OnMixedColorDelivered(Color deliveredColor)
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                if (_collected[i] || _targets[i] != deliveredColor)
                    continue;

                _collected[i] = true;

                TargetCollected?.Invoke(i);

                return;
            }
        }
    }
}