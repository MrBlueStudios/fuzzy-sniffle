
using UnityEngine;
using UnityEngine.UI;

namespace LuaMeister.TP.Game.Parkour
{
    /// <summary>
    /// Simple scriptable object that holds parkour-specific data for the menu and game to read.
    /// </summary>
    [CreateAssetMenu(fileName = "New ParkourInfo", menuName = "TP/Parkour/Create ParkourInfo")]
    public class ParkourInfo : ScriptableObject
    {
        #region Unity Inspector
        
        [Header("Metadata")]
        [SerializeField, Tooltip("Name of this parkour, presented in UI in the Menu, Game & Results scene.")]
        private string parkourName;
        [SerializeField, Tooltip("How much it costs to unlock this parkour with tickets.")]
        private int parkourCost;
        [SerializeField, Tooltip("A snapshot of the parkour which is shown in the UI.")]
        private RawImage parkourThumbnail;

        [Header("Content")]
        [SerializeField, Tooltip("The prefab of the level which will be instantiated when selected.")]
        private GameObject parkourPrefab;

        #endregion

        // Properties to expose set metadata values.
        public string Name => parkourName;
        public int Cost => parkourCost;
        public RawImage Thumbnail => parkourThumbnail;
    
        // Properties to expose set content values.
        public GameObject Prefab => parkourPrefab;
    }
}