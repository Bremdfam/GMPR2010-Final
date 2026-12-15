using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Shares game state, state instances, and modification services with the FSM.
 */
public class AIPlayerContext
{
    public HexRouteGameManager GameManager;
    public AIStateMachine StateMachine;
    public AIModificationGenerator Generator;
    public AIModificationEvaluator Evaluator;

    public EvaluateTurnState EvaluateTurnState;
    public ImproveRouteState ImproveRouteState;
    public InterfereState InterfereState;
    public BalancedMoveState BalancedMoveState;
    public PassState PassState;

    public List<AIModificationEvaluation> CurrentEvaluations = new List<AIModificationEvaluation>();

    public int PlayerOnePathCost
    {
        get { return CalculatePathCost(GameManager.PlayerOne.CurrentPath); }
    }

    public int PlayerTwoPathCost
    {
        get { return CalculatePathCost(GameManager.PlayerTwo.CurrentPath); }
    }

    public int PlayerOneRemainingSteps
    {
        get { return Mathf.Max(0, GameManager.PlayerOne.CurrentPath.Count - 1); }
    }

    public AIPlayerContext(HexRouteGameManager gameManager, AIModificationGenerator generator, AIModificationEvaluator evaluator)
    {
        GameManager = gameManager;
        Generator = generator;
        Evaluator = evaluator;
        StateMachine = new AIStateMachine();

        EvaluateTurnState = new EvaluateTurnState(this);
        ImproveRouteState = new ImproveRouteState(this);
        InterfereState = new InterfereState(this);
        BalancedMoveState = new BalancedMoveState(this);
        PassState = new PassState(this);
    }

    public void RefreshEvaluations()
    {
        CurrentEvaluations = Evaluator.EvaluateCandidates(Generator.GenerateCandidates());
    }

    public AIModificationEvaluation GetBestEvaluation(AIScoreType scoreType)
    {
        List<AIModificationEvaluation> bestEvaluations = new List<AIModificationEvaluation>();
        int bestScore = int.MinValue;

        foreach (AIModificationEvaluation evaluation in CurrentEvaluations)
        {
            int score = GetScore(evaluation, scoreType);

            if (score > bestScore)
            {
                bestScore = score;
                bestEvaluations.Clear();
                bestEvaluations.Add(evaluation);
            }
            else if (score == bestScore)
            {
                bestEvaluations.Add(evaluation);
            }
        }

        if (bestEvaluations.Count == 0 || bestScore <= 0)
        {
            return null;
        }

        return bestEvaluations[Random.Range(0, bestEvaluations.Count)];
    }

    private int GetScore(AIModificationEvaluation evaluation, AIScoreType scoreType)
    {
        if (scoreType == AIScoreType.Improve)
        {
            return evaluation.ImproveScore;
        }

        if (scoreType == AIScoreType.Interfere)
        {
            return evaluation.InterfereScore;
        }

        return evaluation.BalancedScore;
    }

    private int CalculatePathCost(List<HexNode> path)
    {
        int totalCost = 0;
        for (int i = 1; i < path.Count; i++)
        {
            totalCost += path[i].MovementCost;
        }

        return totalCost;
    }
}

public enum AIScoreType
{
    Improve,
    Interfere,
    Balanced
}
