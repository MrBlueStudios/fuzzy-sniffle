
using LuaMeister.ScriptableEvents.Primitives;
using UnityEngine;

namespace LuaMeister.TP.Game.Parkour
{
    [RequireComponent(typeof(Collider))]
    public class ParkourStartTrigger : MonoBehaviour
    {
        #region Unity Inspector

        [SerializeField, Tooltip("Reference to the ScriptableBoolEvent 'onParkourStarted'")]
        private ScriptableBoolEvent onParkourStarted;

        #endregion

        private void Awake()
        {
            if (onParkourStarted == null)
                Debug.LogWarning($"The ScriptableBoolEvent 'onParkourStarted' has not been assigned on {gameObject.name}.");
        }

        private void OnTriggerExit(Collider other)
        {
            if (onParkourStarted != null)
                onParkourStarted.Invoke(true);
        }
    }
}