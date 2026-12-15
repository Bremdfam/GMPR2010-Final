namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Hunter Orc's priority-based decisions.
    /// </summary>
    public sealed class HunterOrc : OrcController
    {
        /// <summary>
        /// Evaluates the current context and chooses the Hunter's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            // Variables
            int bestPriority = -1;
            string priorityAction = "";
            int fleePoweredPlayer = 100;
            int pursueSword = 80;
            int chasePlayer = 60;
            int wander = 0;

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
            // Otherwise Wander
            if (bestPriority < wander)
            {
                priorityAction = "wander";
            }

            switch (priorityAction)
            {
                case "fleePoweredPlayer":
                    return MoveAway(Context.VisiblePlayer.position);
                case "pursueSword":
                    return MoveAway(Context.VisibleSword.position);
                case "chasePlayer":
                    return MoveToward(Context.VisiblePlayer.position);
                case "wander":
                    return Wander();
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
    }
}
