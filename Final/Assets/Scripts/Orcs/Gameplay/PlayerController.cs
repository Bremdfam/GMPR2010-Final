using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Handles player input and movement execution.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(PlayerState))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private float moveSpeed = 2.75f;

        private Rigidbody rigidBody;
        private Vector3 input;

        /// <summary>
        /// Caches and configures the Rigidbody.
        /// </summary>
        private void Awake()
        {
            rigidBody = GetComponent<Rigidbody>();
            rigidBody.constraints = RigidbodyConstraints.FreezeRotation
                | RigidbodyConstraints.FreezePositionY;
        }

        /// <summary>
        /// Reads player movement input.
        /// </summary>
        private void Update()
        {
            input = new Vector3(
                Input.GetAxisRaw("Horizontal"),
                0f,
                Input.GetAxisRaw("Vertical"));

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }
        }

        /// <summary>
        /// Applies player movement and facing direction.
        /// </summary>
        private void FixedUpdate()
        {
            rigidBody.MovePosition(
                rigidBody.position + input * moveSpeed * Time.fixedDeltaTime);

            if (input.sqrMagnitude > 0.01f)
            {
                transform.forward = input.normalized;
            }
        }
    }
}
