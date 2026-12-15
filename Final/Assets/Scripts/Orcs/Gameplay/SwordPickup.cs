using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Handles player and Orc sword collection.
    /// </summary>
    public sealed class SwordPickup : MonoBehaviour
    {
        /// <summary>
        /// Applies the sword effect to the collecting object.
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            Transform root = other.transform.root;

            if (root.CompareTag("Player"))
            {
                PlayerState playerState = root.GetComponent<PlayerState>();

                if (playerState != null)
                {
                    playerState.ActivateSword();
                    SwordSpawnManager.Instance.CollectSword();
                }

                return;
            }

            if (root.CompareTag("Orc"))
            {
                OrcMovementController movementController = root.GetComponent<OrcMovementController>();

                if (movementController != null)
                {
                    movementController.ActivateSwordBoost();
                    SwordSpawnManager.Instance.CollectSword();
                }
            }
        }
    }
}
