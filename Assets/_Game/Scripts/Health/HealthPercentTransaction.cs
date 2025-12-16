using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Health
{
    [CreateAssetMenu(fileName = "HealthPercentTransaction", menuName = "HCCodeClient/HealthPercentTransaction")]
    public class HealthPercentTransaction: BaseTransaction
    {
        [SerializeField][Range(-100,100)]private int _persent;
        
        public override bool CanApply()
        {
            return true;
        }

        public override void Apply()
        {
            var currentHealth = PlayerData.Instance.GetData<int>(HealthKey.Health);
            var healthChange = (int) (currentHealth * _persent/100f);
            var newHealth = currentHealth + healthChange;
            PlayerData.Instance.SetData(HealthKey.Health, newHealth >= 0 ? newHealth : 0);
        }
    }
}