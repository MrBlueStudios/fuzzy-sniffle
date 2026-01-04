
using LuaMeister.Stopwatch;
using LuaMeister.TP.Game.Parkour;
using UnityEngine;

namespace LuaMeister.TP.Game
{
    /// <summary>
    /// A central data container that holds values nessecary for the parkours and results.
    /// </summary>
    [CreateAssetMenu(fileName = "New RoundData", menuName = "TP/Create RoundData", order = 11)]
    public class RoundData : ScriptableObject
    {
        #region Unity Inspector

        [SerializeField, Tooltip("The parkour that will be loaded when the game scene is entered.")]
        private ParkourInfo parkourInfo;

        #endregion

        #region Properties

        public ParkourInfo CurrentParkour { get => parkourInfo; set => parkourInfo = value;  }
        public ScaledStopwatch RoundTimer { get; } = new();
        public bool InProgress { get; set; } = false;

        #endregion
    }
}