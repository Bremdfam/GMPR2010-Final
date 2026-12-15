using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Handles player interaction with coin pickups.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CoinPickup : MonoBehaviour
    {
        [SerializeField]
        private int points = 10;

        /// <summary>
        /// Registers this coin with the game manager.
        /// </summary>
        private void Awake()
        {
            GameManager.Instance?.RegisterCoin(this);
        }

        /// <summary>
        /// Adds the coin's points and disables the pickup.
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            Transform root = other.transform.root;

            if (!root.CompareTag("Player"))
            {
                return;
            }

            GameManager.Instance.CollectCoin(this, points);
            gameObject.SetActive(false);
        }
    }
}
