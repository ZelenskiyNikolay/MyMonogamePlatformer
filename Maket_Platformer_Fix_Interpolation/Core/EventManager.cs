using System;
using System.Collections.Generic;

namespace Maket_Platformer_Fix_Interpolation
{
    public class EventManager
    {
        private static EventManager _instance;
        public static EventManager Instance => _instance ??= new EventManager();

        private readonly Dictionary<Type, List<Delegate>> _eventTable = new();

        private EventManager() { }

        // Подписка
        public void Subscribe<T>(Action<T> listener)
        {
            var type = typeof(T);
            if (!_eventTable.ContainsKey(type))
                _eventTable[type] = new List<Delegate>();
            _eventTable[type].Add(listener);
        }

        // Отписка
        public void Unsubscribe<T>(Action<T> listener)
        {
            var type = typeof(T);
            if (_eventTable.ContainsKey(type))
                _eventTable[type].Remove(listener);
        }

        // Вызов события
        public void Trigger<T>(T eventData)
        {
            var type = typeof(T);
            if (_eventTable.TryGetValue(type, out var listeners))
            {
                foreach (var listener in listeners)
                    ((Action<T>)listener)?.Invoke(eventData);
            }
        }
    }
}
