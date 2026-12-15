using System.Collections.Generic;

/*
 * PROVIDED FILE
 *
 * Stores the pathfinding result produced by one candidate modification.
 */
public class AIModificationEvaluation
{
    public AIModificationCandidate Candidate;
    public bool IsValid;
    public List<HexNode> PlayerOnePath = new List<HexNode>();
    public List<HexNode> PlayerTwoPath = new List<HexNode>();
    public int PlayerOneCost;
    public int PlayerTwoCost;
    public int ImproveScore;
    public int InterfereScore;
    public int BalancedScore;
}
