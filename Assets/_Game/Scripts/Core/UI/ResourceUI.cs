using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HCCodeClient.Core.UI
{
    public class ResourceUI: MonoBehaviour
    {
        [SerializeField] protected TMP_Text _titleText;
        [SerializeField] protected TMP_Text _valueText;
        [SerializeField] protected Button _button;

        public void Setup(string title, string value, Action onClick)
        {
            _titleText.text = title;
            _valueText.text = value;
            _button.onClick.AddListener(() => onClick?.Invoke());
        }
        
        public void UpdateValueText(string text)
        {
            _valueText.text = text;
        }
    }
}