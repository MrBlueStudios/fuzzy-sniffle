
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LuaMeister.TP.Player.Input
{
    /// <summary>
    /// 
    /// </summary>
    [DefaultExecutionOrder(-100)] // Ensure InputController runs before other scripts that depend on input.
    public class InputController : MonoBehaviour
    {
        public static InputController Instance { get; private set; }

        public InputsForPlayer PlayerInputActions { get; private set; }

        public Action onJumpPressed;
        //public Action onJumpReleased; // Will be used in the future to allow variable jump heights.

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            PlayerInputActions = new InputsForPlayer();
        }
        
        private void OnEnable()
        {
            PlayerInputActions.Enable();
            PlayerInputActions.Player.Look.performed += OnLookActionPerformed;
            PlayerInputActions.Player.Look.canceled += OnLookActionPerformed;
            PlayerInputActions.Player.Move.performed += OnMoveActionPerformed;
            PlayerInputActions.Player.Move.canceled += OnMoveActionPerformed;
            PlayerInputActions.Player.Jump.started += OnJumpActionStarted;
        }

        private void OnDisable()
        {
            PlayerInputActions.Disable();
            PlayerInputActions.Player.Look.performed -= OnLookActionPerformed;
            PlayerInputActions.Player.Look.canceled -= OnLookActionPerformed;
            PlayerInputActions.Player.Move.performed -= OnMoveActionPerformed;
            PlayerInputActions.Player.Move.canceled -= OnMoveActionPerformed;
            PlayerInputActions.Player.Jump.started -= OnJumpActionStarted;
        }

        private void OnLookActionPerformed(InputAction.CallbackContext context)
        {
            LookInput = context.ReadValue<Vector2>();
        }

        private void OnMoveActionPerformed(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();
        }

        private void OnJumpActionStarted(InputAction.CallbackContext context)
        {
            onJumpPressed?.Invoke();
        }
    }
}