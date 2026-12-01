using Assets.Source.Scripts.Player;
using Assets.Source.Scripts.ActionsHandlers;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;
using Zenject;

namespace Assets.Source.Scripts.UI.Buttons.Advertising_Points_Button
{
    [RequireComponent(typeof(Button))]
    public class ButtonRewardedDoubleScore : MonoBehaviour
    {
        private const float ActiveAlpha = 1f;
        private const float InactiveAlpha = 0.3f;

        [SerializeField] private string _rewardId = "double_score";
        [SerializeField] private PulseEffect _pulseEffect;
        [SerializeField] private Image _firstImage;
        [SerializeField] private Image _secondImage;
        [SerializeField] private TMP_Text _text;

        private Button _button;
        private Wallet _wallet;
        private bool _isShowing;
        private bool _isRewarded;

        [Inject]
        private void Construct(Wallet wallet)
        {
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnButtonClick);

            YG2.onCloseRewardedAdv += OnAdFinished;
            YG2.onErrorRewardedAdv += OnAdFinished;
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnButtonClick);

            YG2.onCloseRewardedAdv -= OnAdFinished;
            YG2.onErrorRewardedAdv -= OnAdFinished;
        }

        private void OnButtonClick()
        {
            if (_isShowing || _isRewarded)
                return;

            SetInteractable(false);

            _isShowing = true;

            YG2.RewardedAdvShow(_rewardId, OnRewarded);
        }

        private void OnRewarded()
        {
            if (_isRewarded)
                return;

            _isRewarded = true;

            SetInteractable(false);
            _wallet.MultiplyLastRoundScore();
        }

        private void OnAdFinished()
        {
            if (_isShowing == false)
                return;

            _isShowing = false;
            SetInteractable(_isRewarded == false);

            _pulseEffect.Stop();
        }

        private void SetInteractable(bool value)
        {
            _button.interactable = value;
            float alpha = value ? ActiveAlpha : InactiveAlpha;

            SetImageAlpha(_firstImage, alpha);
            SetImageAlpha(_secondImage, alpha);
            SetTextAlpha(_text, alpha);
        }

        private void SetImageAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }

        private void SetTextAlpha(TMP_Text text, float alpha)
        {
            Color color = text.color;
            color.a = alpha;
            text.color = color;
        }
    }
}