using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Handles player interaction with the chest goal.
    /// </summary>
    public sealed class ChestGoal : MonoBehaviour
    {
        /// <summary>
        /// Completes the game when the player reaches the chest with the key.
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            Transform root = other.transform.root;

            if (!root.CompareTag("Player"))
            {
                return;
            }

            PlayerState playerState = root.GetComponent<PlayerState>();

            if (playerState == null || !playerState.HasKey)
            {
                return;
            }

            GameManager.Instance.CompleteGame();
        }
    }
}
