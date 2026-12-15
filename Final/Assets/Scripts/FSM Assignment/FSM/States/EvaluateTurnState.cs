/*
 * PROVIDED FILE
 *
 * Examines the current game state and selects Player 2's strategy.
 */
public class EvaluateTurnState : AIState
{
    public override string StateName
    {
        get { return "Evaluate Turn State"; }
    }

    public EvaluateTurnState(AIPlayerContext context) : base(context)
    {
    }

    public override void ExecuteTurn()
    {
        context.RefreshEvaluations();

        if (context.PlayerOneRemainingSteps <= 4)
        {
            context.StateMachine.ChangeState(context.PassState);
            return;
        }

        if (context.PlayerTwoPathCost > context.PlayerOnePathCost + 3)
        {
            context.StateMachine.ChangeState(context.ImproveRouteState);
            return;
        }

        if (context.PlayerOnePathCost < context.PlayerTwoPathCost)
        {
            context.StateMachine.ChangeState(context.InterfereState);
            return;
        }

        context.StateMachine.ChangeState(context.PassState);
    }
}
