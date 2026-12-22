using Assets.Source.Scripts.Extensions;
using System;
using UnityEngine;

namespace Assets.Source.Scripts.Color_Mixing_Mechanics
{
    public class VesselMixer : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _mixingEffect;
        [SerializeField] private SphereCollider _clickCollider;

        public event Action Interacted;

        private void Awake()
        {
            Guard.NotNull(_mixingEffect, nameof(_mixingEffect));
            Guard.NotNull(_clickCollider, nameof(_clickCollider));
            StopEffect();
        }

        private void OnMouseDown()
        {
            Interacted?.Invoke();
        }

        public void SetClickable(bool isClickable)
        {
            _clickCollider.enabled = isClickable;
        }

        public void Activate()
        {
            if (_mixingEffect.isPlaying)
                return;

            _mixingEffect.Play();
        }

        public void Deactivate()
        {
            StopEffect();
        }

        private void StopEffect()
        {
            _mixingEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
