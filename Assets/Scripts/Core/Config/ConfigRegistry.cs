using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Config
{
    public sealed class ConfigRegistry
    {
        private readonly Dictionary<Type, ScriptableObject> _singletons = new();

        public void Register<T>(T asset) where T : ScriptableObject
            => _singletons[typeof(T)] = asset;

        public bool TryGet<T>(out T asset) where T : ScriptableObject
        {
            if (_singletons.TryGetValue(typeof(T), out var obj) && obj is T typed)
            {
                asset = typed;
                return true;
            }
            asset = null;
            return false;
        }

        public void Clear() => _singletons.Clear();
    }
}
