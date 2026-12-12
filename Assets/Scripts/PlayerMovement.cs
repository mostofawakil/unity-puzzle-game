using UnityEngine;
using UnityEngine.InputSystem;

namespace PuzzleGame
{
    /// <summary>
    /// Moves the player cube on the XZ plane using the Unity Input System and pushes dynamic obstacles.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6f;

        private Rigidbody rb;
        private InputAction moveAction;
        private Vector2 moveInput;
        private bool canMove = true;

        /// <summary>
        /// True while the player is allowed to move (false after Win or Game Over).
        /// </summary>
        public bool CanMove => canMove;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            moveAction.AddCompositeBinding("Dpad")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("Dpad")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick");
        }

        private void OnEnable()
        {
            moveAction?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.Disable();
        }

        private void OnDestroy()
        {
            moveAction?.Dispose();
        }

        private void Update()
        {
            if (!canMove)
            {
                moveInput = Vector2.zero;
                return;
            }

            Vector2 input = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            if (input == Vector2.zero)
            {
                Keyboard kb = Keyboard.current;
                if (kb != null && kb.enabled)
                {
                    float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                            - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
                    float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                            - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
                    input = new Vector2(x, y);
                }
            }

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            moveInput = input;
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = new Vector3(
                moveInput.x * moveSpeed,
                rb.linearVelocity.y,
                moveInput.y * moveSpeed);
        }

        /// <summary>
        /// Enables or disables player movement and zeroes horizontal velocity when disabled.
        /// </summary>
        public void SetCanMove(bool enabled)
        {
            canMove = enabled;
            if (!canMove && rb != null)
            {
                moveInput = Vector2.zero;
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            }
        }
    }
}
