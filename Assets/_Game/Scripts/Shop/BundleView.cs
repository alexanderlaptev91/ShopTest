using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HCCodeClient.Shop
{
    public class BundleView: MonoBehaviour
    {
        [SerializeField] protected TMP_Text _titleText;
        [SerializeField] protected Button _infoButton;
        [SerializeField] protected Button _buyButton;
        [SerializeField] protected TMP_Text _buyButtonText;

        public void Setup(string title, Action<BundleView> onInfoClick, Action<BundleView> onBuyClick)
        {
            _titleText.text = title;
            _infoButton.onClick.AddListener(() => onInfoClick?.Invoke(this));
            _buyButton.onClick.AddListener(() => onBuyClick?.Invoke(this));
        }

        public void EnableButtonForServer(bool state)
        {
            EnableBuyButton(!state);
            _buyButtonText.text = state ? "Обработка..." : "Купить";
        }

        public void EnableBuyButton(bool canPurchase)
        {
            _buyButton.image.color = canPurchase ? Color.green : Color.red;
            _buyButton.interactable = canPurchase;
        }
    }
}