using System;
using System.Collections.Generic;

namespace Game.Core.Flow
{
    public sealed class FlowBus
    {
        private readonly Dictionary<Type, List<Delegate>> _subs = new();

        public void Subscribe<T>(Action<T> h)
        {
            var t = typeof(T);
            if (!_subs.TryGetValue(t, out var list)) { list = new List<Delegate>(4); _subs[t] = list; }
            if (!list.Contains(h)) list.Add(h);
        }

        public void Unsubscribe<T>(Action<T> h)
        {
            var t = typeof(T);
            if (_subs.TryGetValue(t, out var list)) list.Remove(h);
        }

        public void Publish<T>(T evt)
        {
            var t = typeof(T);
            if (_subs.TryGetValue(t, out var list))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] is Action<T> a) a(evt);
                }
            }
        }
    }
}
