using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Handles contact between an Orc and the player.
    /// </summary>
    [RequireComponent(typeof(OrcMovementController))]
    public sealed class OrcPlayerContact : MonoBehaviour
    {
        private OrcMovementController movementController;

        /// <summary>
        /// Caches the Orc movement controller.
        /// </summary>
        private void Awake()
        {
            movementController = GetComponent<OrcMovementController>();
        }

        /// <summary>
        /// Handles player collisions.
        /// </summary>
        private void OnCollisionEnter(Collision collision)
        {
            ResolveContact(collision.transform.root);
        }

        /// <summary>
        /// Handles player trigger contact.
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            ResolveContact(other.transform.root);
        }

        /// <summary>
        /// Resolves contact based on the player's powered state.
        /// </summary>
        private void ResolveContact(Transform target)
        {
            if (!target.CompareTag("Player"))
            {
                return;
            }

            if (PlayerState.Instance != null && PlayerState.Instance.IsPowered)
            {
                movementController.Respawn();
            }
            else
            {
                GameManager.Instance.ResetAfterCaught();
            }
        }
    }
}
