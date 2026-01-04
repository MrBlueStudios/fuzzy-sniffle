
using UnityEngine;
using UnityEngine.Events;

namespace LuaMeister.ScriptableEvents.Runtime
{
    public class ScriptableEventListener<T> : MonoBehaviour, IScriptableEventListener<T>
    {
        [SerializeField]
        private ScriptableEvent<T> scriptableEvent;
        [SerializeField]
        private UnityEvent<T> _response;

        private void OnEnable()
        {
            if (scriptableEvent != null)
                scriptableEvent.AddListener(this);
        }

        private void OnDisable()
        {
            if (scriptableEvent != null)
                scriptableEvent.RemoveListener(this);
        }

        private void OnDestroy()
        {
            if (scriptableEvent != null)
                scriptableEvent.RemoveListener(this);
        }

        public void OnInvoke(T value)
        {
            _response?.Invoke(value);
        }
    }
}