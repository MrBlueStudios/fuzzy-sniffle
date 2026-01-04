
using LuaMeister.ScriptableEvents.Primitives;
using UnityEngine;

namespace LuaMeister.TP.Game.Parkour
{
    [RequireComponent(typeof(Collider))]
    public class ParkourFinishTrigger : MonoBehaviour
    {
        #region Unity Inspector

        [SerializeField, Tooltip("Reference to the ScriptableBoolEvent 'onParkourFinished'")]
        private ScriptableBoolEvent onParkourFinished;

        #endregion

        private void Awake()
        {
            if (onParkourFinished == null)
                Debug.LogWarning($"The ScriptableBoolEvent 'onParkourFinished' has not been assigned on {gameObject.name}.");
        }

        private void OnTriggerEnter(Collider other)
        {
            if (onParkourFinished != null)
                onParkourFinished.Invoke(true);
        }
    }
}