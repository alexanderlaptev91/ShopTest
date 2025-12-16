using UnityEngine;

namespace HCCodeClient.Core
{
    public abstract class BaseTransaction: ScriptableObject
    {
        public abstract bool CanApply();
        public abstract void Apply();
    }
}