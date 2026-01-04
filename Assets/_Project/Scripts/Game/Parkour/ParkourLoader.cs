
using System;
using UnityEngine;

namespace LuaMeister.TP.Game.Parkour
{
    /// <summary>
    /// Handles loading and instantiating parkour prefabs at runtime.
    /// </summary>
    public class ParkourLoader : MonoBehaviour
    {
        #region Unity Inspector
        
        [SerializeField, Tooltip("The transform that the parkour instance will be parented to.")]
        private Transform instanceParent;

        #endregion

        public ParkourLoadResult Load(ParkourInfo parkourInfo)
        {
            if (parkourInfo == null)
            {
                Debug.LogError("ParkourInfo is null. Cannot load parkour.");
                return new ParkourLoadResult(Vector3.zero);
            }

            if (parkourInfo.Prefab == null)
            {
                Debug.LogError($"Parkour prefab is null for '{parkourInfo.Name}'. Cannot load parkour.");
                return new ParkourLoadResult(Vector3.zero);
            }

            var instance = Instantiate(parkourInfo.Prefab, instanceParent);

            ParkourStartTrigger parkourStartPart = instance.GetComponentInChildren<ParkourStartTrigger>();
            if (parkourStartPart == null)
            {
                Debug.LogError($"Parkour prefab '{parkourInfo.Name}' does not contain a {nameof(ParkourStartTrigger)} component. Cannot determine start position.");
                return new ParkourLoadResult(Vector3.zero);
            }

            Vector3 startPosition = parkourStartPart.transform.position + new Vector3(0, 8, 0);

            Debug.Log($"Loaded {parkourInfo.Name}");
            return new ParkourLoadResult(startPosition);
        }
    }

    /// <summary>
    /// The final data structure when the parkour has been loaded. This contains all of the required information and values
    /// to run the parkour.
    /// </summary>
    [Serializable]
    public struct ParkourLoadResult
    {
        public Vector3 startPosition;

        public ParkourLoadResult(Vector3 startPosition)
        {
            this.startPosition = startPosition;
        }
    }
}