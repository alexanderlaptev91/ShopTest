using System;
using System.Collections.Generic;
using UnityEngine;

namespace HCCodeClient.Core
{
    public class PlayerData : MonoBehaviour
    {
        private static PlayerData _instance;
        public static PlayerData Instance => _instance;
        private readonly Dictionary<string, object> _data = new();
        public event Action<string, object> OnDataChanged;
        
        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetData<T>(string key, T value)
        {
            _data[key] = value;
            OnDataChanged?.Invoke(key, value);
        }

        public T GetData<T>(string key)
        {
            return _data.TryGetValue(key, out var value) ? (T)value : default;
        }

        public bool HasData<T>(string key)
        {
            return _data.ContainsKey(key);
        }
    }
}