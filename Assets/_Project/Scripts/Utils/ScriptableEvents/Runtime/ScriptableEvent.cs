
using System;
using UnityEngine;
using System.Collections.Generic;

namespace LuaMeister.ScriptableEvents.Runtime
{
    [Serializable]
    public class ScriptableEvent<T> : ScriptableEventBase
    {
        public event Action<T> OnRaised;

        private readonly List<IScriptableEventListener<T>> _listeners = new List<IScriptableEventListener<T>>();

        public void Invoke(T value)
        {
            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i].OnInvoke(value);
            OnRaised?.Invoke(value);
        }

        public override void Invoke(object value)
        {
            if (value is T typedValue)
                Invoke(typedValue);
        }

        public void AddListener(IScriptableEventListener<T> listener)
        {
            if (!_listeners.Contains(listener))
                _listeners.Add(listener);
        }

        public void RemoveListener(IScriptableEventListener<T> listener) =>
            _listeners.Remove(listener);
    }
    
    public abstract class ScriptableEventBase : ScriptableObject
    {
        public abstract void Invoke(object value);
    }
}
