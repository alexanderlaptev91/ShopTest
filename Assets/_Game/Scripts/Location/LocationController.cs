using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Location
{
    public class LocationController: MonoBehaviour
    {
        [SerializeField] private LocationResourceView _locationResourceView;
        [SerializeField] private LocationInitData _locationInitData;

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
            if (!PlayerData.Instance.HasData<string>(LocationKey.Location))
            {
                PlayerData.Instance.SetData(LocationKey.Location, _locationInitData.StartLocation);
            }
        }
        private void SetupView()
        {
            var current = PlayerData.Instance.GetData<string>(LocationKey.Location);
            _locationResourceView.Setup(current, OnPlusClick);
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
            if (key == LocationKey.Location)
            {
                _locationResourceView.UpdateTopView(value.ToString());
            }
        }

        private void OnPlusClick()
        {
            PlayerData.Instance.SetData(LocationKey.Location, _locationInitData.StartLocation);
        }
    }
}