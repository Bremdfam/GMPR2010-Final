/*
 * PROVIDED FILE
 *
 * Selects the legal modification with the strongest combined route advantage.
 */
public class BalancedMoveState : AIState
{
    public override string StateName
    {
        get { return "Balanced Move State"; }
    }

    public BalancedMoveState(AIPlayerContext context) : base(context)
    {
    }

    public override void ExecuteTurn()
    {
        AIModificationEvaluation evaluation = context.GetBestEvaluation(AIScoreType.Balanced);

        if (evaluation == null || !context.Evaluator.ApplyCandidate(evaluation.Candidate))
        {
            context.GameManager.PassModificationTurn();
        }

        context.StateMachine.ChangeState(context.EvaluateTurnState);
    }
}
