using UnityEngine;

namespace HCCodeClient.Location
{
    [CreateAssetMenu(fileName = "LocationInitData", menuName = "HCCodeClient/Initialize/LocationInitData")]
    public class LocationInitData: ScriptableObject
    {
        [SerializeField] private string _startLocation;
        public string StartLocation => _startLocation;
    }
}