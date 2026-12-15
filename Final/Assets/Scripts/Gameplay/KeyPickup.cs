using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Handles player interaction with the key.
    /// </summary>
    public sealed class KeyPickup : MonoBehaviour
    {
        /// <summary>
        /// Gives the key to the player and disables the pickup.
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            Transform root = other.transform.root;

            if (!root.CompareTag("Player"))
            {
                return;
            }

            PlayerState playerState = root.GetComponent<PlayerState>();

            if (playerState == null)
            {
                return;
            }

            playerState.GiveKey();
            gameObject.SetActive(false);
            GameManager.Instance.NotifyKeyCollected();
        }
    }
}
