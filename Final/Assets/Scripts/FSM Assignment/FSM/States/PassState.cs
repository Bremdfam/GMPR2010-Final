/*
 * PROVIDED FILE
 *
 * Preserves Player 2's remaining modifications by passing the current turn.
 */
public class PassState : AIState
{
    public override string StateName
    {
        get { return "Pass State"; }
    }

    public PassState(AIPlayerContext context) : base(context)
    {
    }

    public override void ExecuteTurn()
    {
        context.GameManager.PassModificationTurn();
        context.StateMachine.ChangeState(context.EvaluateTurnState);
    }
}
