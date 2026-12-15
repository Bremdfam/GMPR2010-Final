using System.Collections.Generic;
using UnityEngine;

/*
 * STUDENT IMPLEMENTATION FILE
 *
 * This file contains methods you are required to complete.
 *
 * Required methods are located inside the Student Implementation region.
 * Code outside that region is provided assignment infrastructure and should
 * not be modified unless the assignment instructions say otherwise.
 */
public class AStarPathfinder
{
    #region Private Variables

    // Provides connected-neighbour information and resets the node data
    // before each pathfinding search.
    private HexNavigationGrid navigationGrid;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a pathfinder that searches the supplied navigation grid.
    /// </summary>
    /// <param name="navigationGrid">
    /// The navigation grid containing the nodes and road connections.
    /// </param>
    public AStarPathfinder(HexNavigationGrid navigationGrid)
    {
        this.navigationGrid = navigationGrid;
    }

    #endregion

    #region Student Implementation

    /// <summary>
    /// Finds the lowest-cost valid road path between two nodes using A*.
    /// </summary>
    /// <param name="startNode">
    /// The node occupied by the token when the search begins.
    /// </param>
    /// <param name="goalNode">
    /// The destination node the token must reach.
    /// </param>
    /// <returns>
    /// The completed path in start-to-goal order.
    /// Returns an empty list when no valid path exists.
    /// </returns>
    public List<HexNode> FindPath(HexNode startNode, HexNode goalNode)
    {
        // STUDENT TODO:
        // Implement the A* search demonstrated during Module 4.
        //
        // Your implementation must account for:
        // - invalid or non-walkable start and goal nodes;
        // - valid road connections between neighbouring nodes;
        // - weighted movement costs;
        // - open and closed nodes;
        // - cheaper routes to previously discovered nodes;
        // - reaching the goal;
        // - cases where no valid path exists.

        List<HexNode> openNodes = new List<HexNode>();

        if (startNode == null || goalNode == null || !startNode.IsWalkable || !goalNode.IsWalkable)
        {
            return new List<HexNode>();
        }

        navigationGrid.ResetSearch();
        startNode.GCost = 0;
        startNode.HCost = CalculateHexDistance(startNode, goalNode);
        startNode.CalculateFCost();
        startNode.IsOpen = true;
        openNodes.Add(startNode);

        while (openNodes.Count > 0)
        {
            HexNode currentNode = GetLowestCostNode(openNodes);

            if (currentNode == goalNode)
            {
                return ReconstructPath(goalNode);
            }

            openNodes.Remove(currentNode);
            currentNode.IsOpen = false;
            currentNode.IsClosed = true;

            foreach (HexNode neighbourNode in navigationGrid.GetConnectedNeighbours(currentNode))
            {
                if (neighbourNode.IsClosed)
                {
                    continue;
                }

                int candidateGCost = currentNode.GCost + neighbourNode.MovementCost;

                if (candidateGCost < neighbourNode.GCost)
                {
                    neighbourNode.Parent = currentNode;

                    neighbourNode.GCost = candidateGCost;
                    neighbourNode.HCost = CalculateHexDistance(neighbourNode, goalNode);
                    neighbourNode.CalculateFCost();
                }

                if (!neighbourNode.IsOpen)
                {
                    neighbourNode.IsOpen = true;
                    openNodes.Add(neighbourNode);
                }
            }
        }

        return new List<HexNode>();
    }

    /// <summary>
    /// Selects the open node with the lowest estimated total cost.
    /// Estimated distance to the goal is used to resolve equal total costs.
    /// </summary>
    /// <param name="openNodes">
    /// Nodes that have been discovered but not fully evaluated.
    /// </param>
    /// <returns>
    /// The node A* should evaluate next.
    /// </returns>
    private HexNode GetLowestCostNode(List<HexNode> openNodes)
    {
        // STUDENT TODO:
        // Select the most appropriate open node for A* to evaluate next.

        HexNode bestNode = openNodes[0];

        foreach (HexNode candidateNode in openNodes)
        {
            if (candidateNode.FCost < bestNode.FCost || candidateNode.FCost == bestNode.FCost && candidateNode.HCost < bestNode.HCost)
            {
                bestNode = candidateNode;
            }
        }

        return bestNode;
    }

    /// <summary>
    /// Calculates the minimum number of hex transitions between two nodes.
    /// </summary>
    /// <param name="firstNode">
    /// The first node in the distance calculation.
    /// </param>
    /// <param name="secondNode">
    /// The second node in the distance calculation.
    /// </param>
    /// <returns>
    /// The hex-grid distance between the two axial coordinates.
    /// </returns>
    private int CalculateHexDistance(HexNode firstNode, HexNode secondNode)
    {
        // STUDENT TODO:
        // Translate the Hex Grid Distance resource into code using the
        // axial coordinates provided by the two nodes.

        int firstQ = firstNode.AxialCoordinate.x;
        int firstR = firstNode.AxialCoordinate.y;

        int secondQ = secondNode.AxialCoordinate.x;
        int secondR = secondNode.AxialCoordinate.y;

        int firstS = -(firstQ + firstR);
        int secondS = -(secondQ + secondR);

        int qDifference = Mathf.Abs(firstQ - secondQ);
        int rDifference = Mathf.Abs(firstR - secondR);
        int sDifference = Mathf.Abs(firstS - secondS);

        return (qDifference + rDifference + sDifference) / 2;
    }

    /// <summary>
    /// Reconstructs a completed path by following Parent references
    /// backward from the goal node.
    /// </summary>
    /// <param name="goalNode">
    /// The goal node reached by the A* search.
    /// </param>
    /// <returns>
    /// The completed path in start-to-goal order.
    /// </returns>
    private List<HexNode> ReconstructPath(HexNode goalNode)
    {
        // STUDENT TODO:
        // Follow the Parent references and return the route in
        // start-to-goal order.

        List<HexNode> path = new List<HexNode>();

        HexNode currentNode = goalNode;

        while (currentNode != null)
        {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }

        path.Reverse();

        return path;
    }

    #endregion
}