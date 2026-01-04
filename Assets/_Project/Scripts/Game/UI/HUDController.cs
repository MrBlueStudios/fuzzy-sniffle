
using System.IO;
using LuaMeister.ScriptableEvents.Primitives;
using LuaMeister.TP.Game;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace LuaMeister.TP.Game.UI
{
    public class HUDController : MonoBehaviour
    {
        #region Unity Inspector

        [SerializeField, Tooltip("Reference to the RoundData ScriptableObject")]
        private RoundData roundData;

        [Header("UI")]
        [SerializeField, Tooltip("")]
        private TextMeshProUGUI hitCountText;
        
        [SerializeField, Tooltip("")]
        private TMP_Text timerText;

        #endregion

        private void OnEnable()
        {
            
        }

        private void OnDisable()
        {
            
        }

        private void Update()
        {
            timerText.text = roundData.RoundTimer.FormattedTime;
        }

         public void MoveIn()
        {
            timerText.gameObject.SetActive(true);
            hitCountText.gameObject.SetActive(true);
        }

        public void MoveOut()
        {
            timerText.gameObject.SetActive(false);
            hitCountText.gameObject.SetActive(false);
        }
    }
}