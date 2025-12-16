using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Health
{
    public class HealthController: MonoBehaviour
    {
        [SerializeField] private HealthResourceView _healthResourceView;
        [SerializeField] private HealthInitData _healthInitData;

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
            if (!PlayerData.Instance.HasData<int>(HealthKey.Health))
            {
                PlayerData.Instance.SetData(HealthKey.Health, _healthInitData.StartAmount);
            }
        }
        private void SetupView()
        {
            var current = PlayerData.Instance.GetData<int>(HealthKey.Health);
            _healthResourceView.Setup(current.ToString(), OnPlusClick);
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
            if (key == HealthKey.Health)
            {
                _healthResourceView.UpdateTopView(value.ToString());
            }
        }

        private void OnPlusClick()
        {
            var current = PlayerData.Instance.GetData<int>(HealthKey.Health);
            PlayerData.Instance.SetData(HealthKey.Health, current + _healthInitData.CheatAddAmount);
        }
    }
}