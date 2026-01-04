
using LuaMeister.TP.Game;
using LuaMeister.TP.Game.Parkour;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LuaMeister.TP.Menu
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField]
        private ParkourInfo testParkour;

        [SerializeField]
        private RoundData roundData;

        public void StartGame()
        {
            roundData.CurrentParkour = testParkour;
            SceneManager.LoadScene(1);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}