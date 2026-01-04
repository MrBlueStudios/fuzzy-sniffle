using UnityEngine;
using UnityEngine.InputSystem;

namespace Axion.Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class FPSCharacterController : MonoBehaviour
    {
        #region Unity Inspector

        [Header("References")]
        [SerializeField]
        private Transform playerCamera;

        [Header("Movement")]
        [SerializeField]
        private float walkSpeed = 5f;
        [SerializeField]
        private float runSpeed = 9f;
        [SerializeField]
        private float acceleration = 10f;
        [SerializeField]
        private float deceleration = 15f;
        [SerializeField]
        private float gravity = -9.81f;
        [SerializeField]
        private float jumpHeight = 1.5f;
        [SerializeField]
        private float groundCheckDistance = 0.3f;
        [SerializeField]
        private LayerMask groundMask = ~0;

        [Header("Look")]
        [SerializeField]
        private float lookSensitivity = 2f;
        [SerializeField]
        private float pitchConstraint = 90f;

        [Header("Input Actions")]
        [SerializeField]
        private InputActionReference moveAction;
        [SerializeField]
        private InputActionReference lookAction;
        [SerializeField]
        private InputActionReference runAction;
        [SerializeField]
        private InputActionReference jumpAction;

        [Header("Control Flags")]
        [Tooltip("If true, player movement and camera look will be frozen.")]
        public bool freeze = false;

        #endregion

        private CharacterController characterController;
        private float _currentPitch;
        private float _currentSpeed;
        private Vector3 _verticalVelocity;
        private bool _isGrounded;
        private bool _isJumping;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
            lookAction.action.Enable();
            runAction.action.Enable();
            jumpAction.action.Enable();
        }

        private void OnDisable()
        {
            moveAction.action.Disable();
            lookAction.action.Disable();
            runAction.action.Disable();
            jumpAction.action.Disable();
        }

        private void Update()
        {
            if (freeze)
            {
                // Stop all motion and animations if frozen
                _currentSpeed = 0f;
                _verticalVelocity = Vector3.zero;
                return;
            }

            HandleLook();
            HandleMovement();
        }

        private bool IsGroundedCustom()
        {
            // Small raycast for grounded check
            return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);
        }

        private void HandleMovement()
        {
            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
            bool isRunning = runAction.action.ReadValue<float>() > 0.5f;
            float targetMoveSpeed = isRunning ? runSpeed : walkSpeed;

            // Calculate horizontal movement
            Vector3 moveDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;
            float targetSpeed = targetMoveSpeed * moveInput.magnitude;

            // Smooth horizontal acceleration
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed,
                (targetSpeed > _currentSpeed ? acceleration : deceleration) * Time.deltaTime);
            Vector3 horizontalVelocity = moveDirection * _currentSpeed;

            // Check if grounded using CharacterController
            _isGrounded = characterController.isGrounded;

            // Jump
            if (jumpAction.action.triggered && _isGrounded)
            {
                _verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                _isJumping = true;
            }

            // Apply gravity (always)
            _verticalVelocity.y += gravity * Time.deltaTime;

            // Combine horizontal + vertical movement
            Vector3 finalVelocity = horizontalVelocity + new Vector3(0, _verticalVelocity.y, 0);
            characterController.Move(finalVelocity * Time.deltaTime);

            if (_isGrounded && _verticalVelocity.y < 0f)
                _verticalVelocity.y = 0f;

            if (_isGrounded && _isJumping)
            {
                _isJumping = false;
            }
        }

        private void HandleLook()
        {
            Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
            if (lookInput.sqrMagnitude < 0.01f)
                return;

            lookInput *= lookSensitivity;
            transform.Rotate(Vector3.up * lookInput.x);

            _currentPitch -= lookInput.y;
            _currentPitch = Mathf.Clamp(_currentPitch, -pitchConstraint, pitchConstraint);

            if (playerCamera)
                playerCamera.localEulerAngles = Vector3.right * _currentPitch;
        }

        public void SetFreeze(bool state)
        {
            freeze = state;
        }
    }
}
