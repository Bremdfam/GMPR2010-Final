using System.Collections.Generic;
using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Stores the Orc's current perceived objects and available movement directions.
    /// </summary>
    public sealed class OrcAgentContext : MonoBehaviour
    {
        /// <summary>
        /// Gets or sets the currently visible player.
        /// </summary>
        public Transform VisiblePlayer { get; set; }

        /// <summary>
        /// Gets or sets the currently visible sword.
        /// </summary>
        public Transform VisibleSword { get; set; }

        /// <summary>
        /// Gets or sets the currently visible chest.
        /// </summary>
        public Transform VisibleChest { get; set; }

        /// <summary>
        /// Gets the movement directions that are not blocked by walls or pits.
        /// </summary>
        public List<CardinalDirection> AvailableDirections { get; } = new();

        /// <summary>
        /// Clears object perception values before the next perception update.
        /// </summary>
        public void ClearPerception()
        {
            VisiblePlayer = null;
            VisibleSword = null;
            VisibleChest = null;
        }
    }
}
