using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Coordinates score, pickups, player resets, and game completion.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        /// <summary>
        /// Gets the single game-manager instance.
        /// </summary>
        public static GameManager Instance { get; private set; }

        [SerializeField]
        private PlayerState player;

        [SerializeField]
        private Transform[] playerRespawnLocations;

        [SerializeField]
        private GameObject keyObject;

        [SerializeField]
        private Transform[] keySpawnLocations;

        [SerializeField]
        private TMP_Text scoreText;

        [SerializeField]
        private TMP_Text statusText;

        private readonly List<CoinPickup> coins = new();
        private int score;

        /// <summary>
        /// Initializes the singleton instance and UI.
        /// </summary>
        private void Awake()
        {
            Instance = this;
            UpdateUI();
        }

        /// <summary>
        /// Registers a coin so it can be restored after the player is caught.
        /// </summary>
        public void RegisterCoin(CoinPickup coin)
        {
            if (!coins.Contains(coin))
            {
                coins.Add(coin);
            }
        }

        /// <summary>
        /// Adds collected coin points to the score.
        /// </summary>
        public void CollectCoin(CoinPickup coin, int points)
        {
            score += points;
            UpdateUI();
        }

        /// <summary>
        /// Updates the status after the key is collected.
        /// </summary>
        public void NotifyKeyCollected()
        {
            if (statusText != null)
            {
                statusText.text = "Key collected. Reach the chest.";
            }
        }

        /// <summary>
        /// Resets score, coins, key state, and player position after capture.
        /// </summary>
        public void ResetAfterCaught()
        {
            score = 0;
            player.ResetState();

            foreach (CoinPickup coin in coins)
            {
                coin.gameObject.SetActive(true);
            }

            SpawnKey();

            if (playerRespawnLocations != null && playerRespawnLocations.Length > 0)
            {
                Transform respawnLocation = playerRespawnLocations[
                    Random.Range(0, playerRespawnLocations.Length)];

                player.transform.position = respawnLocation.position;
            }

            if (statusText != null)
            {
                statusText.text = "Caught! Score, coins, and key reset.";
            }

            UpdateUI();
        }

        /// <summary>
        /// Displays the final score and pauses the game.
        /// </summary>
        public void CompleteGame()
        {
            if (statusText != null)
            {
                statusText.text = $"Chest opened. Final score: {score}";
            }

            Time.timeScale = 0f;
        }

        /// <summary>
        /// Exits play mode or closes the built application.
        /// </summary>
        public void ExitGame()
        {
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
        }

        /// <summary>
        /// Reloads the current scene.
        /// </summary>
        public void RestartScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Places and enables the key at a random configured location.
        /// </summary>
        private void SpawnKey()
        {
            if (keyObject == null || keySpawnLocations == null || keySpawnLocations.Length == 0)
            {
                return;
            }

            Transform spawnLocation = keySpawnLocations[Random.Range(0, keySpawnLocations.Length)];
            keyObject.transform.position = spawnLocation.position;
            keyObject.SetActive(true);
        }

        /// <summary>
        /// Updates the score display.
        /// </summary>
        private void UpdateUI()
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }
        }
    }
}
