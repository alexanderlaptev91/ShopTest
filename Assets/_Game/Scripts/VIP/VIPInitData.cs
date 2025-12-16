using UnityEngine;

namespace HCCodeClient.VIP
{
    [CreateAssetMenu(fileName = "VIPInitData", menuName = "HCCodeClient/Initialize/VIPInitData")]
    public class VIPInitData: ScriptableObject
    {
        [SerializeField] private int _startVipSecond;
        public int StartVipSecond => _startVipSecond;
    }
}