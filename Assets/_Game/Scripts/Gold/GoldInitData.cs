using UnityEngine;

namespace HCCodeClient.Gold
{
    [CreateAssetMenu(fileName = "GoldInitData", menuName = "HCCodeClient/Initialize/GoldInitData")]
    public class GoldInitData: ScriptableObject
    {
        [SerializeField] private int _startAmount;
        [SerializeField] private int _cheatAddAmount;

        public int StartAmount => _startAmount;
        public int CheatAddAmount => _cheatAddAmount;
    }
}