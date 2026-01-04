
using LuaMeister.Cursors;
using UnityEngine;
using UnityEngine.UI;

namespace LuaMeister.TP.Game.Results
{
    public class ResultController : MonoBehaviour
    {
        #region Unity Inspector

        [SerializeField, Tooltip("")]
        private CursorObject mouseCursor;

        [SerializeField, Tooltip("Transform of the panel that holds all UI elements.")]
        private RectTransform contentTransform;

        [SerializeField, Tooltip("")]
        private Image backgroundImage;

        #endregion

        private void OnEnable()
        {
            
        }

        private void OnDisable()
        {
            
        }

        public void MoveIn()
        {
            var currentColor = backgroundImage.color;
            backgroundImage.color = new Color(currentColor.r, currentColor.g, currentColor.b, 0.1f);
            contentTransform.gameObject.SetActive(true);

            CursorController.Instance.SetCursorMode(Cursors.CursorMode.Unlocked);
            CursorController.Instance.SetCursor(mouseCursor);
        }

        public void MoveOut()
        {
            var currentColor = backgroundImage.color;
            backgroundImage.color = new Color(currentColor.r, currentColor.g, currentColor.b, 0f);
            contentTransform.gameObject.SetActive(false);


        }
    }
}