using System;
using UnityEngine;

namespace HCCodeClient.Core.UI
{
    public abstract class BaseResourceView: MonoBehaviour
    {
        [SerializeField] protected ResourceUI _resourceUI;
        protected abstract string NameView { get; }
        
        public void Setup(string currentValue, Action onPlusButtonClick)
        {
            _resourceUI.Setup(NameView, currentValue, onPlusButtonClick);
        }

        public void UpdateTopView(string value)
        {
            _resourceUI.UpdateValueText(value);
        }
    }
}