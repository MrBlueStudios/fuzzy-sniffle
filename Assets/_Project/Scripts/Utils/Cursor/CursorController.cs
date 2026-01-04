using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LuaMeister.Cursors
{
    /// <summary>
    /// A simple singleton that exposes a set-up visuals for the cursor in free-lock & first person
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class CursorController : MonoBehaviour
    {
        public static CursorController Instance { get; private set; }

        #region Unity Inspector

        [Header("References")]
        [SerializeField, Tooltip("The cursor UI element.")]
        private Image cursorImage;

        [Header("Customization")]
        [SerializeField, Tooltip("The cursor used when cursor is reset to default.")]
        private CursorObject defaultCursor;
        [SerializeField, Tooltip("The default")]
        private CursorMode defaultCursorMode;

        // public InputActionReference toggleCursorAction; // TODO: Option to switch between the cursor mode.

        #endregion

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (cursorImage == null) {
                Debug.LogError("Cursor Image has not been assigned in the inspector.");
                return;
            }

            if (defaultCursor == null) {
                Debug.LogError("Default cursor has not been assigned in the inspector.");
                return;
            }
            
            Instance = this;
        }

        private void Start()
        {
            SetCursor(defaultCursor);
            SetCursorMode(defaultCursorMode);
        }

        // for now if we press space unlock and lock
        private void ToggleCursor()
        {
            SetCursorMode(Cursor.lockState == CursorLockMode.Locked ? CursorMode.Unlocked : CursorMode.FirstPerson);
        }

        public void SetCursor(CursorObject cursor)
        {
            var rectTransform = cursorImage.rectTransform;
            rectTransform.sizeDelta = cursor.SpriteSize;

            cursorImage.sprite = cursor.Sprite;
            Cursor.SetCursor(cursor.Cursor, cursor.Hotspot, UnityEngine.CursorMode.Auto);
        }

        /// <summary>
        /// Sets the cursor mode to the given CursorMode and applies the necessary changes.
        /// </summary>
        /// <param name="mode">The CursorMode to set.</param>
        public void SetCursorMode(CursorMode mode)
        {
            if (mode == CursorMode.FirstPerson)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                cursorImage.enabled = true;
            } else {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                cursorImage.enabled = false;
            }
        }
    }

    public enum CursorMode {
        FirstPerson, // Locks the mouse to the center of the screen, hides the Unity API cursor and shows our custom cursor.
        Unlocked, // Unlocks the mouse and shows the cursor through Unity API.
    }
}