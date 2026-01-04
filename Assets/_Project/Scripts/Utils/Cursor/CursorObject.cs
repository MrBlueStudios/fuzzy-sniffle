
using UnityEngine;

namespace LuaMeister.Cursors
{
    [CreateAssetMenu(fileName = "New Cursor", menuName = "LuaMeister/Cursor/New Cursor Object")]
    public class CursorObject : ScriptableObject
    {
        #region Unity Inspector

        [Header("Locked Mode")]
        [SerializeField, Tooltip("The sprite drawn in the user interface.")]
        private Sprite sprite;
        [SerializeField, Tooltip("In case the image/sprite needs to be rescaled. Default set to.")]
        private Vector2 spriteSize;

        [Header("Unlocked Mode")]
        [SerializeField, Tooltip("The cursor texture used to set through Unity API. These MUST be set to import type -- ")]
        private Texture2D cursor;
        [SerializeField, Tooltip("The hotspot of the cursor texture. Set this to (sizeX/2, sizeY/2) unless a custom hotspot is desired.")]
        private Vector2 hotspot;

        #endregion

        public Sprite Sprite => sprite;
        public Vector2 SpriteSize => spriteSize;
        public Texture2D Cursor => cursor;
        public Vector2 Hotspot => hotspot;
    }
}