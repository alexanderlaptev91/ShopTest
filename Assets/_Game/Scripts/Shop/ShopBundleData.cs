using System.Linq;
using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Shop
{
    [CreateAssetMenu(fileName = "ShopBundleData", menuName = "HCCodeClient/ShopBundleData")]
    public class ShopBundleData: ScriptableObject
    {
        [SerializeField] private string _bundleName;
        [SerializeField] private BaseTransaction[] _costs;
        [SerializeField] private BaseTransaction[] _rewards;

        public string BundleName => _bundleName;

        public bool CanPurchase()
        {
            return _costs.All(cost => cost.CanApply());
        }

        public void Purchase()
        {
            foreach (var cost in _costs)
            {
                cost.Apply();
            }

            foreach (var reward in _rewards)
            {
                reward.Apply();
            }
        }
    }
}