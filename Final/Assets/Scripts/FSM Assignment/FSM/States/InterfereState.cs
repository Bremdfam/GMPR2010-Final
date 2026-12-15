/*
 * PROVIDED FILE
 *
 * Selects the legal modification that most increases Player 1's route cost.
 */
public class InterfereState : AIState
{
    public override string StateName
    {
        get { return "Interfere State"; }
    }

    public InterfereState(AIPlayerContext context) : base(context)
    {
    }

    public override void ExecuteTurn()
    {
        AIModificationEvaluation evaluation = context.GetBestEvaluation(AIScoreType.Interfere);

        if (evaluation == null || !context.Evaluator.ApplyCandidate(evaluation.Candidate))
        {
            context.GameManager.PassModificationTurn();
        }

        context.StateMachine.ChangeState(context.EvaluateTurnState);
    }
}
