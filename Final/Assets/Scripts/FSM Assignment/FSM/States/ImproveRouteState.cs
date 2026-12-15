/*
 * PROVIDED FILE
 *
 * Selects the legal modification that most reduces Player 2's route cost.
 */
public class ImproveRouteState : AIState
{
    public override string StateName
    {
        get { return "Improve Route State"; }
    }

    public ImproveRouteState(AIPlayerContext context) : base(context)
    {
    }

    public override void ExecuteTurn()
    {
        AIModificationEvaluation evaluation = context.GetBestEvaluation(AIScoreType.Improve);

        if (evaluation == null || !context.Evaluator.ApplyCandidate(evaluation.Candidate))
        {
            context.GameManager.PassModificationTurn();
        }
    }
}
