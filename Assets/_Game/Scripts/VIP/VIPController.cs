using System;
using System.Globalization;
using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.VIP
{
    public class VIPController: MonoBehaviour
    {
        [SerializeField] private VIPResourceView _vipResourceView;
        [SerializeField] private VIPInitData _vipInitData;
        
        private void Start()
        {
            Initialize();
            SetupView();
            SubscribePlayerData();
        }
        private void OnDestroy()
        {
            UnsubscribePlayerData();
        }
        private void Initialize()
        {
            if (PlayerData.Instance.HasData<TimeSpan>(VIPKey.VIP)) return;
            
            var startTime = TimeSpan.FromSeconds(_vipInitData.StartVipSecond);
            PlayerData.Instance.SetData(VIPKey.VIP, startTime);
        }
        private void SetupView()
        {
            var current = PlayerData.Instance.GetData<TimeSpan>(VIPKey.VIP);
            _vipResourceView.Setup(FormatTime(current), OnPlusClick);
        }
        private void SubscribePlayerData()
        {
            if (PlayerData.Instance != null)
            {
                PlayerData.Instance.OnDataChanged += OnPlayerDataChanged;
            }
        }

        private void UnsubscribePlayerData()
        {
            if (PlayerData.Instance != null)
            {
                PlayerData.Instance.OnDataChanged -= OnPlayerDataChanged;
            }
        }

        private void OnPlayerDataChanged(string key, object value)
        {
            if (key == VIPKey.VIP)
            {
                var timeSpan = (TimeSpan)value;
                _vipResourceView.UpdateTopView(FormatTime(timeSpan));
            }
        }

        private string FormatTime(TimeSpan timeSpan)
        {
            return timeSpan.TotalSeconds.ToString(CultureInfo.InvariantCulture);
        }

        private void OnPlusClick()
        {
            PlayerData.Instance.SetData(VIPKey.VIP, TimeSpan.Zero);
        }
    }
}