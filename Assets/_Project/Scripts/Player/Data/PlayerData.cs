
using LuaMeister.Stopwatch;
using LuaMeister.TP.Game.Parkour;
using UnityEngine;

namespace LuaMeister.TP.Player.Input
{
    /// <summary>
    /// The player's data object.
    /// </summary>
    [CreateAssetMenu(fileName = "New RoundData", menuName = "TP/Create PlayerData", order = 11)]
    public class PlayerData : ScriptableObject
    {
        public int Tickets { get => _tickets; }
        
        private int _tickets = 0;

        public void Load()
        {
            
        }

        public void Save()
        {
            
        }
    }
}