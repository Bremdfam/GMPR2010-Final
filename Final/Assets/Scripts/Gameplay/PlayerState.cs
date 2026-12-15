using System.Collections;
using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Stores player state used by gameplay systems and Orc AI.
    /// </summary>
    public sealed class PlayerState : MonoBehaviour
    {
        [SerializeField]
        private float poweredDuration = 6f;

        /// <summary>
        /// Gets the single player-state instance.
        /// </summary>
        public static PlayerState Instance { get; private set; }

        /// <summary>
        /// Gets whether the player is currently powered by the sword.
        /// </summary>
        public bool IsPowered { get; private set; }

        /// <summary>
        /// Gets whether the player currently carries the key.
        /// </summary>
        public bool HasKey { get; private set; }

        private Coroutine poweredRoutine;

        /// <summary>
        /// Initializes the singleton instance.
        /// </summary>
        private void Awake()
        {
            Instance = this;
        }

        /// <summary>
        /// Gives the player the key.
        /// </summary>
        public void GiveKey()
        {
            HasKey = true;
        }

        /// <summary>
        /// Removes the player's key.
        /// </summary>
        public void ClearKey()
        {
            HasKey = false;
        }

        /// <summary>
        /// Activates or refreshes the sword power-up.
        /// </summary>
        public void ActivateSword()
        {
            if (poweredRoutine != null)
            {
                StopCoroutine(poweredRoutine);
            }

            poweredRoutine = StartCoroutine(PoweredTimer());
        }

        /// <summary>
        /// Resets the player's key and powered state.
        /// </summary>
        public void ResetState()
        {
            if (poweredRoutine != null)
            {
                StopCoroutine(poweredRoutine);
            }

            poweredRoutine = null;
            IsPowered = false;
            HasKey = false;
        }

        /// <summary>
        /// Manages the duration of the sword power-up.
        /// </summary>
        private IEnumerator PoweredTimer()
        {
            IsPowered = true;
            yield return new WaitForSeconds(poweredDuration);
            IsPowered = false;
            poweredRoutine = null;
        }
    }
}
