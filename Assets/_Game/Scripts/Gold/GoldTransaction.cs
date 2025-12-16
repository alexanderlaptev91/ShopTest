using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Gold
{
    [CreateAssetMenu(fileName = "GoldTransaction", menuName = "HCCodeClient/GoldTransaction")]
    public class GoldTransaction: BaseTransaction
    {
        [SerializeField] private int _amount;

        public override bool CanApply()
        {
            var currentGold = PlayerData.Instance.GetData<int>(GoldKey.Gold);
            return currentGold + _amount >= 0;
        }

        public override void Apply()
        {
            var currentGold = PlayerData.Instance.GetData<int>(GoldKey.Gold);
            var newGold = currentGold + _amount;
            PlayerData.Instance.SetData(GoldKey.Gold, newGold >= 0 ? newGold : 0);
        }
    }
}