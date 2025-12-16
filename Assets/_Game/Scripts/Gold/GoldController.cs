using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Gold
{
    public class GoldController: MonoBehaviour
    {
        [SerializeField] private GoldResourceView _goldResourceView;
        [SerializeField] private GoldInitData _goldInitData;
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
            if (!PlayerData.Instance.HasData<int>(GoldKey.Gold))
            {
                PlayerData.Instance.SetData(GoldKey.Gold, _goldInitData.StartAmount);
            }
        }
        private void SetupView()
        {
            var current = PlayerData.Instance.GetData<int>(GoldKey.Gold);
            _goldResourceView.Setup(current.ToString(), OnPlusClick);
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
            if (key == GoldKey.Gold)
            {
                _goldResourceView.UpdateTopView(value.ToString());
            }
        }

        private void OnPlusClick()
        {
           var current = PlayerData.Instance.GetData<int>(GoldKey.Gold);
           PlayerData.Instance.SetData(GoldKey.Gold, current + _goldInitData.CheatAddAmount);
        }
    }
}