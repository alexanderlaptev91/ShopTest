using HCCodeClient.Core;
using UnityEngine;

namespace HCCodeClient.Location
{
    [CreateAssetMenu(fileName = "LocationTransaction", menuName = "HCCodeClient/LocationTransaction")]
    public class LocationTransaction: BaseTransaction
    {
        [SerializeField] private string _nameLocation;
        
        public override bool CanApply()
        {
            return true;
        }

        public override void Apply()
        {
            PlayerData.Instance.SetData(LocationKey.Location, _nameLocation);
        }
    }
}