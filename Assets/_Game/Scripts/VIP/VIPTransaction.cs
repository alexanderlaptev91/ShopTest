using System;
using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.VIP
{
    [CreateAssetMenu(fileName = "VIPTransaction", menuName = "HCCodeClient/VIPTransaction")]
    public class VIPTransaction: BaseTransaction
    {
        [SerializeField] private int _seconds;
        
        public override bool CanApply()
        {
            var currentVip = PlayerData.Instance.GetData<TimeSpan>(VIPKey.VIP);
            if (_seconds < 0)
            {
                return currentVip.TotalSeconds >= -_seconds;
            }

            return true;
        }

        public override void Apply()
        {
            var currentVip = PlayerData.Instance.GetData<TimeSpan>(VIPKey.VIP);
            var newVip = currentVip.Add(TimeSpan.FromSeconds(_seconds));
            PlayerData.Instance.SetData(VIPKey.VIP, newVip.TotalSeconds >= 0 ? newVip : TimeSpan.Zero); 
        }
    }
}