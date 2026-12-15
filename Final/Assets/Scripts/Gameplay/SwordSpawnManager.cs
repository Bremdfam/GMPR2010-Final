using System.Collections;
using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Spawns and respawns the sword at configured locations.
    /// </summary>
    public sealed class SwordSpawnManager : MonoBehaviour
    {
        /// <summary>
        /// Gets the single sword-spawn manager instance.
        /// </summary>
        public static SwordSpawnManager Instance { get; private set; }

        [SerializeField]
        private GameObject swordPrefab;

        [SerializeField]
        private Transform[] spawnLocations;

        [SerializeField]
        private float respawnDelay = 8f;

        private GameObject activeSword;
        private Coroutine spawnRoutine;

        /// <summary>
        /// Initializes the singleton instance.
        /// </summary>
        private void Awake()
        {
            Instance = this;
        }

        /// <summary>
        /// Spawns the first sword.
        /// </summary>
        private void Start()
        {
            SpawnNow();
        }

        /// <summary>
        /// Removes the collected sword and schedules its respawn.
        /// </summary>
        public void CollectSword()
        {
            if (activeSword != null)
            {
                Destroy(activeSword);
            }

            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
            }

            spawnRoutine = StartCoroutine(Respawn());
        }

        /// <summary>
        /// Waits before spawning the next sword.
        /// </summary>
        private IEnumerator Respawn()
        {
            yield return new WaitForSeconds(respawnDelay);
            SpawnNow();
            spawnRoutine = null;
        }

        /// <summary>
        /// Spawns a sword at a random configured location.
        /// </summary>
        private void SpawnNow()
        {
            if (swordPrefab == null || spawnLocations == null || spawnLocations.Length == 0)
            {
                return;
            }

            Transform location = spawnLocations[Random.Range(0, spawnLocations.Length)];
            activeSword = Instantiate(swordPrefab, location.position, location.rotation);
        }
    }
}
