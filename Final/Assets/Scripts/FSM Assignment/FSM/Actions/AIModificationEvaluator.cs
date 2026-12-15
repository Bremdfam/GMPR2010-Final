using System.Collections.Generic;

/*
 * PROVIDED FILE
 *
 * Temporarily applies candidate modifications and evaluates both resulting paths.
 */
public class AIModificationEvaluator
{
    private HexRouteGameManager gameManager;
    private AStarPathfinder pathfinder;

    public AIModificationEvaluator(HexRouteGameManager gameManager)
    {
        this.gameManager = gameManager;
       HexNavigationGrid navigationGrid = new HexNavigationGrid(gameManager.Board);
        pathfinder = new AStarPathfinder(navigationGrid);
    }

    public List<AIModificationEvaluation> EvaluateCandidates(List<AIModificationCandidate> candidates)
    {
        List<AIModificationEvaluation> evaluations = new List<AIModificationEvaluation>();
        int originalPlayerOneCost = CalculatePathCost(gameManager.PlayerOne.CurrentPath);
        int originalPlayerTwoCost = CalculatePathCost(gameManager.PlayerTwo.CurrentPath);

        foreach (AIModificationCandidate candidate in candidates)
        {
            AIModificationEvaluation evaluation = EvaluateCandidate(candidate, originalPlayerOneCost, originalPlayerTwoCost);
            if (evaluation.IsValid)
            {
                evaluations.Add(evaluation);
            }
        }

        return evaluations;
    }

    public bool ApplyCandidate(AIModificationCandidate candidate)
    {
        if (candidate == null)
        {
            return false;
        }

        BoardModification originalState = new BoardModification(candidate.FirstCell, candidate.SecondCell);
        Apply(candidate);

        if (gameManager.TryAcceptModification())
        {
            return true;
        }

        Restore(originalState);
        return false;
    }

    private AIModificationEvaluation EvaluateCandidate(AIModificationCandidate candidate, int originalPlayerOneCost, int originalPlayerTwoCost)
    {
        BoardModification originalState = new BoardModification(candidate.FirstCell, candidate.SecondCell);
        Apply(candidate);

        List<HexNode> playerOnePath = pathfinder.FindPath(gameManager.PlayerOne.Token.CurrentCell.Node, gameManager.PlayerOne.GoalCell.Node);
        List<HexNode> playerTwoPath = pathfinder.FindPath(gameManager.PlayerTwo.Token.CurrentCell.Node, gameManager.PlayerTwo.GoalCell.Node);

        AIModificationEvaluation evaluation = new AIModificationEvaluation();
        evaluation.Candidate = candidate;
        evaluation.IsValid = playerOnePath.Count > 0 && playerTwoPath.Count > 0;

        if (evaluation.IsValid)
        {
            evaluation.PlayerOnePath = playerOnePath;
            evaluation.PlayerTwoPath = playerTwoPath;
            evaluation.PlayerOneCost = CalculatePathCost(playerOnePath);
            evaluation.PlayerTwoCost = CalculatePathCost(playerTwoPath);
            evaluation.ImproveScore = originalPlayerTwoCost - evaluation.PlayerTwoCost;
            evaluation.InterfereScore = evaluation.PlayerOneCost - originalPlayerOneCost;
            evaluation.BalancedScore = evaluation.ImproveScore + evaluation.InterfereScore;
        }

        Restore(originalState);
        return evaluation;
    }

    private void Apply(AIModificationCandidate candidate)
    {
        if (candidate.IsRotationOnly)
        {
            candidate.FirstCell.RoadTile.SetRotation(candidate.FirstRotation);
            return;
        }

        RoadTile firstTile = candidate.FirstCell.RoadTile;
        RoadTile secondTile = candidate.SecondCell.RoadTile;
        candidate.FirstCell.SetRoadTile(secondTile);
        candidate.SecondCell.SetRoadTile(firstTile);
        candidate.FirstCell.RoadTile.SetRotation(candidate.FirstRotation);
        candidate.SecondCell.RoadTile.SetRotation(candidate.SecondRotation);
    }

    private void Restore(BoardModification originalState)
    {
        originalState.FirstCell.SetRoadTile(originalState.FirstTile);
        originalState.SecondCell.SetRoadTile(originalState.SecondTile);

        if (originalState.FirstTile != null)
        {
            originalState.FirstTile.SetRotation(originalState.FirstRotation);
        }

        if (originalState.SecondTile != null)
        {
            originalState.SecondTile.SetRotation(originalState.SecondRotation);
        }
    }

    private int CalculatePathCost(List<HexNode> path)
    {
        if (path == null || path.Count == 0)
        {
            return int.MaxValue;
        }

        int totalCost = 0;
        for (int i = 1; i < path.Count; i++)
        {
            totalCost += path[i].MovementCost;
        }

        return totalCost;
    }
}
