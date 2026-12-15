using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Represents a cardinal movement direction.
    /// </summary>
    public enum CardinalDirection
    {
        None,
        North,
        East,
        South,
        West
    }

    /// <summary>
    /// Provides helper methods for cardinal movement directions.
    /// </summary>
    public static class CardinalDirectionExtensions
    {
        /// <summary>
        /// Converts a cardinal direction to a world-space vector.
        /// </summary>
        public static Vector3 ToVector(this CardinalDirection direction)
        {
            switch (direction)
            {
                case CardinalDirection.North:
                    return Vector3.forward;

                case CardinalDirection.East:
                    return Vector3.right;

                case CardinalDirection.South:
                    return Vector3.back;

                case CardinalDirection.West:
                    return Vector3.left;

                default:
                    return Vector3.zero;
            }
        }

        /// <summary>
        /// Returns the opposite cardinal direction.
        /// </summary>
        public static CardinalDirection Opposite(this CardinalDirection direction)
        {
            switch (direction)
            {
                case CardinalDirection.North:
                    return CardinalDirection.South;

                case CardinalDirection.East:
                    return CardinalDirection.West;

                case CardinalDirection.South:
                    return CardinalDirection.North;

                case CardinalDirection.West:
                    return CardinalDirection.East;

                default:
                    return CardinalDirection.None;
            }
        }
    }
}
