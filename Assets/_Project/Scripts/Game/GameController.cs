
using Axion.Game.Player;
using LuaMeister.TP.Game.Parkour;
using UnityEngine;

namespace LuaMeister.TP.Game
{
    /// <summary>
    /// 
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class GameController : MonoBehaviour
    {
        #region Unity Inspector

        [SerializeField, Tooltip("Reference to the RoundData object.")]
        private RoundData roundData;
        [SerializeField, Tooltip("The transform of the player's root GameObject.")]
        private Transform playerTransform;
        [SerializeField, Tooltip("The first-person character controller.")]
        private FPSCharacterController fpsCharacter;
        [SerializeField]
        private ParkourLoader parkourLoader;
        
        #endregion

        private ParkourLoadResult parkourLoadResult;

        private void Awake()
        {
            print(roundData.CurrentParkour);
            parkourLoadResult = parkourLoader.Load(roundData.CurrentParkour);
        }

        private void Start()
        {
            fpsCharacter.SetFreeze(true);
            playerTransform.position = parkourLoadResult.startPosition;
            fpsCharacter.SetFreeze(false);
        }

        /// <summary>
        /// 
        /// </summary>
        public void RestartParkour()
        {
            playerTransform.position = parkourLoadResult.startPosition;
            fpsCharacter.SetFreeze(true);
        }

        /// <summary>
        /// Can be called when the ParkourStartTrigger gets invoked. Set up via a ScriptableEventListener.
        /// </summary>
        public void OnParkourStarted()
        {
            roundData.RoundTimer.Start();
        }

        /// <summary>
        /// Can be called when the ParkourFinishTrigger gets invoked. Set up via a ScriptableEventListener.
        /// </summary>
        public void OnParkourFinished()
        {
            roundData.RoundTimer.Stop();
            fpsCharacter.SetFreeze(true);
        }
    }
}