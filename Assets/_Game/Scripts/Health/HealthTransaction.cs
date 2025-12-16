using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Health
{
    [CreateAssetMenu(fileName = "HealthTransaction", menuName = "HCCodeClient/HealthTransaction")]
    public class HealthTransaction: BaseTransaction
    {
        [SerializeField] private int _amount;
        
        public override bool CanApply()
        {
            var currentHealth = PlayerData.Instance.GetData<int>(HealthKey.Health);
            return currentHealth + _amount >= 0;
        }

        public override void Apply()
        {
            var currentHealth = PlayerData.Instance.GetData<int>(HealthKey.Health);
            var newHealth = currentHealth + _amount;
            PlayerData.Instance.SetData(HealthKey.Health, newHealth >= 0 ? newHealth : 0);
        }
    }
}