using System;
using System.Collections.Generic;

namespace FiveDaysOfHaze.Core
{
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null)
            {
                return;
            }

            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var handlers))
            {
                handlers = new List<Delegate>();
                _handlers.Add(type, handlers);
            }

            if (!handlers.Contains(handler))
            {
                handlers.Add(handler);
            }
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null)
            {
                return;
            }

            if (_handlers.TryGetValue(typeof(T), out var handlers))
            {
                handlers.Remove(handler);
            }
        }

        public void Publish<T>(in T evt) where T : struct
        {
            if (!_handlers.TryGetValue(typeof(T), out var handlers) || handlers.Count == 0)
            {
                return;
            }

            var snapshot = handlers.ToArray();
            for (var i = 0; i < snapshot.Length; i++)
            {
                (snapshot[i] as Action<T>)?.Invoke(evt);
            }
        }

        public void Clear()
        {
            _handlers.Clear();
        }
    }
}
