using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the student-designed Custom Orc.
    /// </summary>
    public sealed class CustomOrc : OrcController
    {
        [SerializeField]
        private Transform[] keySpawnLocations;

        [SerializeField]
        private float spawnArrivalDistance = 0.4f;

        [SerializeField]
        private float searchDuration = 15f;

        private Transform currentKeyTarget;
        private Vector3 lastKnownPlayerPosition;
        private float lastSeenTime;
        private bool hasLastKnownPlayerLocation;
        private float searchNearestKeyStartTime;
        private bool isSearching;
        private bool hasCompletedNearestKeySearch;

        /// <summary>
        /// Evaluates the current context and chooses the Custom Orc's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            // Requirements:
            // - Minimum 5 rules
            // - Minimum 3 contexts
            // - Minimum 1 avoidance rule
            // - Minimum 1 persistent behavior
            // - Minimum 1 powered-player response
            //
            // Document the completed rules in a rules table.

            // Variables
            int bestPriority = -1;
            string priorityAction = "";
            int fleePoweredPlayer = 100;
            int pursueSword = 80;
            int chasePlayer = 60;
            int searchForPlayer = 40;
            int searchNearestKeySpawn = 20;
            int searchKeySpawns = 0;

            // Rule 1:
            // Powered Player Visible -> Flee Directly Away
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
            // Search the players last know location
            // Give up after 10 seconds
            if (Context.VisiblePlayer == null &&
                hasLastKnownPlayerLocation &&
                Time.time - lastSeenTime < searchDuration &&
                bestPriority < searchForPlayer)
            {
                priorityAction = "searchForPlayer";
                bestPriority = searchForPlayer;
            }

            // Rule 5:
            // Search key spawn locations nearest to the players last known location
            if (Context.VisiblePlayer == null &&
                hasLastKnownPlayerLocation &&
                keySpawnLocations != null &&
                keySpawnLocations.Length > 0 &&
                !hasCompletedNearestKeySearch &&
                bestPriority < searchNearestKeySpawn)
            {
                if (IsSearchNearestKey())
                {
                    hasCompletedNearestKeySearch = true;
                }
                else
                {
                    priorityAction = "searchNearestKeySpawn";
                    bestPriority = searchNearestKeySpawn;
                }
            }

            // Rule 6:
            // Search key spawn locations
            if (priorityAction == "")
            {
                priorityAction = "searchKeySpawns";
            }


            switch (priorityAction)
            {
                case "fleePoweredPlayer":
                    return MoveAway(Context.VisiblePlayer.position);

                case "pursueSword":
                    return MoveToward(Context.VisibleSword.position);

                case "chasePlayer":
                    lastKnownPlayerPosition = Context.VisiblePlayer.position;
                    lastSeenTime = Time.time;
                    hasLastKnownPlayerLocation = true;
                    isSearching = false;
                    hasCompletedNearestKeySearch = false;
                    return MoveToward(Context.VisiblePlayer.position);

                case "searchForPlayer":
                    isSearching = false;
                    return MoveToward(lastKnownPlayerPosition);

                case "searchNearestKeySpawn":
                    if (!isSearching)
                    {
                        currentKeyTarget = GetNearestKeySpawn(lastKnownPlayerPosition);

                        searchNearestKeyStartTime = Time.time;
                        isSearching = true;
                    }

                    return MoveToward(currentKeyTarget.position);

                case "searchKeySpawns":
                    isSearching = false;

                    if (keySpawnLocations == null
                        || keySpawnLocations.Length == 0)
                    {
                        return Wander();
                    }

                    if (currentKeyTarget == null)
                    {
                        ChooseNewKeyTarget();
                    }

                    if (Vector3.Distance(
                        transform.position,
                        currentKeyTarget.position)
                        <= spawnArrivalDistance)
                    {
                        ChooseNewKeyTarget();
                    }

                    return MoveToward(currentKeyTarget.position);

                default:
                    return Wander();
            }


        }

        /// <summary>
        /// Checks if the orc is searching and if enough search time has elapsed
        /// </summary>
        /// <returns></returns>
        private bool IsSearchNearestKey()
        {
            return isSearching && Time.time - searchNearestKeyStartTime >= searchDuration;
        }


        /// <summary>
        /// Chooses a new key spawn target that differs from the
        /// current target when possible.
        /// </summary>
        private void ChooseNewKeyTarget()
        {
            if (currentKeyTarget == null)
            {
                currentKeyTarget = keySpawnLocations[0];
                return;
            }

            Transform previousTarget = currentKeyTarget;

            do
            {
                currentKeyTarget = keySpawnLocations[Random.Range(0, keySpawnLocations.Length)];
            }
            while (currentKeyTarget == previousTarget);
        }

        /// <summary>
        /// Gets the nearest key spawn relative to the player's last seen location
        /// </summary>
        private Transform GetNearestKeySpawn(Vector3 lastKnownPlayerPosition)
        {
            Transform nearest = keySpawnLocations[0];
            float nearestDistance = Vector3.Distance(lastKnownPlayerPosition, nearest.position);

            for (int i = 1; i < keySpawnLocations.Length; i++)
            {
                float distance =
                    Vector3.Distance(
                        lastKnownPlayerPosition,
                        keySpawnLocations[i].position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = keySpawnLocations[i];
                }
            }

            return nearest;
        }

    }
}
