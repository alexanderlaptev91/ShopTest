using UnityEngine;

namespace HCCodeClient.Health
{
    [CreateAssetMenu(fileName = "HealthInitData", menuName = "HCCodeClient/Initialize/HealthInitData")]
    public class HealthInitData: ScriptableObject
    {
        [SerializeField] private int _startAmount;
        [SerializeField] private int _cheatAddAmount;

        public int StartAmount => _startAmount;
        public int CheatAddAmount => _cheatAddAmount;
    }
}