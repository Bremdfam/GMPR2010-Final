using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Guardian Orc's chest-searching and guarding decisions.
    /// </summary>
    public sealed class GuardianOrc : OrcController
    {
        [SerializeField]
        private Transform homeCorner;

        [SerializeField]
        private float guardRadius = 4f;

        [SerializeField]
        private float patrolInnerRadius = 1.5f;

        private Transform rememberedChest;

        /// <summary>
        /// Evaluates the current context and chooses the Guardian's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            // Variables
            int bestPriority = -1;
            string priorityAction = "";
            int returnHome = 100;
            int searchChest = 80;
            int interceptPlayer = 60;
            int interceptSword = 40;
            int returnToChest = 20;
            int createGuardingDistance = 10;
            int patrolGuardZone = 0;
            float guardDistanceToChest = 0f;

            // Remember the chest after it is detected.
            if (Context.VisibleChest != null)
            {
                rememberedChest = Context.VisibleChest;
            }

            // Distance to chest
            if (rememberedChest != null)
            {
                guardDistanceToChest =
                    Vector3.Distance(
                        transform.position,
                        rememberedChest.position);
            }

            // Rule 1:
            // Powered Player Visible -> Return Home Corner
            if (PlayerState.Instance != null &&
                PlayerState.Instance.IsPowered &&
                Context.VisiblePlayer != null &&
                bestPriority < returnHome)
            {
                priorityAction = "returnHome";
                bestPriority = returnHome;
            }

            // Rule 2:
            // Before Chest Found -> Wander
            if (rememberedChest == null
                && bestPriority < searchChest)
            {
                priorityAction = "searchChest";
                bestPriority = searchChest;
            }

            // Rule 3:
            // Player Near Chest -> Move Toward Player
            if (Context.VisiblePlayer != null
                && rememberedChest != null
                && bestPriority < interceptPlayer)
            {
                float playerDistanceToChest =
                    Vector3.Distance(
                        Context.VisiblePlayer.position,
                        rememberedChest.position);

                if (playerDistanceToChest <= guardRadius)
                {
                    priorityAction = "interceptPlayer";
                    bestPriority = interceptPlayer;
                }
            }

            // Rule 4:
            // Sword Near Chest -> Move Toward Sword
            if (Context.VisibleSword != null &&
                rememberedChest != null &&
                bestPriority < interceptSword)
            {
                float swordDistanceToChest =
                    Vector3.Distance(
                        Context.VisibleSword.position,
                        rememberedChest.position);

                if (swordDistanceToChest <= guardRadius)
                {
                    priorityAction = "interceptSword";
                    bestPriority = interceptSword;
                }
            }

            // Rule 5:
            // Too Far From Chest -> Return To Chest
            if (guardDistanceToChest > guardRadius &&
            bestPriority < returnToChest &&
            rememberedChest != null)
            {
                priorityAction = "returnToChest";
                bestPriority = returnToChest;
            }

            // Rule 6:
            // Too Close To Chest -> Move Away From Chest
            if (guardDistanceToChest < patrolInnerRadius &&
            bestPriority < createGuardingDistance &&
            rememberedChest != null)
            {
                priorityAction = "createGuardingDistance";
                bestPriority = createGuardingDistance;
            }

            // Rule 7:
            // Within Guard Zone -> Wander
            if (priorityAction == "")
            {
                priorityAction = "patrolGuardZone";
                bestPriority = patrolGuardZone;
            }

            switch (priorityAction)
            {
                case "returnHome":
                    return MoveToward(homeCorner.position);
                case "searchChest":
                    return Wander();
                case "interceptPlayer":
                    return MoveToward(Context.VisiblePlayer.position);
                case "interceptSword":
                    return MoveToward(Context.VisibleSword.position);
                case "returnToChest":
                    return MoveToward(rememberedChest.position);
                case "createGuardingDistance":
                    return MoveAway(rememberedChest.position);
                case "patrolGuardZone":
                    return Wander();
                default:
                    return Wander();
            }
        }

        /// <summary>
        /// Allows reversal while returning home from a powered player.
        /// </summary>
        public override bool AllowReverse()
        {
            return PlayerState.Instance != null && PlayerState.Instance.IsPowered;
        }
    }
}
