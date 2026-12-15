using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Collector Orc's pursuit and persistent search decisions.
    /// </summary>
    public sealed class CollectorOrc : OrcController
    {
        [SerializeField]
        private Transform[] swordSpawnLocations;

        [SerializeField]
        private float spawnArrivalDistance = 0.65f;

        private Transform currentSwordTarget;
        private CardinalDirection fleeDirection = CardinalDirection.None;

        /// <summary>
        /// Evaluates the current context and chooses the Collector's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            // Variables
            int bestPriority = -1;
            string priorityAction = "";
            int fleePoweredPlayer = 100;
            int pursueSword = 80;
            int chasePlayer = 60;
            int searchSwordSpawns = 40;

            // Rule 1:
            // Powered Player Visible -> Flee Using A Persistent Random Direction
            //
            // Choose a random movement direction once.
            // Continue using that direction while it remains available.
            // Do not choose a new random direction every frame.
            if (PlayerState.Instance != null &&
                PlayerState.Instance.IsPowered &&
                Context.VisiblePlayer != null &&
                bestPriority < fleePoweredPlayer)
            {
                priorityAction = "fleePoweredPlayer";
                bestPriority = fleePoweredPlayer;
            }

            // Rule 2:
            // Sword Visible -> Move Toward Sword
            if (Context.VisibleSword != null
                && bestPriority < pursueSword)
            {
                priorityAction = "pursueSword";
                bestPriority = pursueSword;
            }

            // Rule 3:
            // Player Visible -> Chase Player
            if (Context.VisiblePlayer != null
                && bestPriority < chasePlayer)
            {
                priorityAction = "chasePlayer";
                bestPriority = chasePlayer;
            }

            // Rule 4:
            // Otherwise Search Known Sword Spawn Locations
            //
            // Remember the current spawn target.
            // Choose a different target after arriving.
            if (bestPriority < searchSwordSpawns)
            {
                priorityAction = "searchSwordSpawns";
            }


            switch (priorityAction)
            {
                case "fleePoweredPlayer":

                    if (fleeDirection == CardinalDirection.None
                        || !IsDirectionAvailable(fleeDirection))
                    {
                        fleeDirection = GetRandomDirection();
                    }

                    return fleeDirection;

                case "pursueSword":

                    fleeDirection = CardinalDirection.None;

                    return MoveToward(Context.VisibleSword.position);

                case "chasePlayer":

                    fleeDirection = CardinalDirection.None;

                    return MoveToward(Context.VisiblePlayer.position);

                case "searchSwordSpawns":

                    fleeDirection = CardinalDirection.None;

                    if (swordSpawnLocations == null
                        || swordSpawnLocations.Length == 0)
                    {
                        return Wander();
                    }

                    if (currentSwordTarget == null)
                    {
                        ChooseNewSwordTarget();
                    }

                    if (Vector3.Distance(
                        transform.position,
                        currentSwordTarget.position)
                        <= spawnArrivalDistance)
                    {
                        ChooseNewSwordTarget();
                    }

                    return MoveToward(currentSwordTarget.position);

                default:
                    return Wander();
            }

        }

        /// <summary>
        /// Allows reversal while fleeing from a visible powered player.
        /// </summary>
        public override bool AllowReverse()
        {
            return PlayerState.Instance != null
                && PlayerState.Instance.IsPowered
                && Context.VisiblePlayer != null;
        }

        /// <summary>
        /// Chooses a new sword spawn target that differs from the current target when possible.
        /// </summary>
        private void ChooseNewSwordTarget()
        {

            if (currentSwordTarget == null)
            {
                currentSwordTarget = swordSpawnLocations[0];
                return;
            }

            Transform previousTarget = currentSwordTarget;

            do
            {
                currentSwordTarget = swordSpawnLocations[Random.Range(0, swordSpawnLocations.Length)];
            }
            while (currentSwordTarget == previousTarget);
        }
    }
}
