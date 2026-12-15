using System.Collections.Generic;

/*
 * STUDENT IMPLEMENTATION FILE
 *
 * This file contains methods you are required to complete.
 *
 * Required methods are located inside the Student Implementation region.
 * Code outside that region is provided assignment infrastructure and should
 * not be modified unless the assignment instructions say otherwise.
 */
public class HexNavigationGrid
{
    #region Private Variables

    // Board containing the cells and nodes searched by A*.
    private HexBoard board;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a navigation grid using the supplied hex board.
    /// </summary>
    /// <param name="board">
    /// The board containing the navigation cells.
    /// </param>
    public HexNavigationGrid(HexBoard board)
    {
        this.board = board;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Resets the temporary A* search data stored by every board node.
    /// </summary>
    public void ResetSearch()
    {
        board.ResetSearch();
    }

    #endregion

    #region Student Implementation

    /// <summary>
    /// Returns the nodes that may be reached directly from the supplied node.
    /// A spatial neighbour is connected only when both road tiles contain
    /// matching road exits along their shared edge.
    /// </summary>
    /// <param name="node">
    /// The node whose connected neighbours are being requested.
    /// </param>
    /// <returns>
    /// A list containing every directly connected and walkable neighbouring node.
    /// </returns>
    public List<HexNode> GetConnectedNeighbours(HexNode node)
    {
        List<HexNode> connectedNeighbours = new List<HexNode>();

        if (node == null || node.Cell == null)
        {
            return connectedNeighbours;
        }

        for (int i = 0; i < 6; i++)
        {
            HexDirection direction = (HexDirection)i;
            HexCell neighbourCell = node.Cell.GetNeighbour(direction);

            if (neighbourCell == null || neighbourCell.Node == null)
            {
                continue;
            }

            if (!neighbourCell.Node.IsWalkable)
            {
                continue;
            }

            if (AreRoadsConnected(node.Cell, neighbourCell, direction))
            {
                connectedNeighbours.Add(neighbourCell.Node);
            }
        }

        return connectedNeighbours;
    }

    /// <summary>
    /// Determines whether the road tiles in two neighbouring cells connect.
    /// </summary>
    /// <param name="firstCell">
    /// The cell from which the connection is being checked.
    /// </param>
    /// <param name="secondCell">
    /// The neighbouring cell being checked.
    /// </param>
    /// <param name="directionFromFirst">
    /// The direction from the first cell toward the second cell.
    /// </param>
    /// <returns>
    /// True when both road tiles contain matching exits along their shared edge.
    /// </returns>
    public bool AreRoadsConnected(HexCell firstCell, HexCell secondCell, HexDirection directionFromFirst)
    {
        if (firstCell == null || secondCell == null)
        {
            return false;
        }

        if (firstCell.RoadTile == null || secondCell.RoadTile == null)
        {
            return false;
        }

        HexDirection oppositeDirection = HexDirectionUtility.GetOpposite(directionFromFirst);

        bool firstRoadConnects = firstCell.RoadTile.HasRoadExit(directionFromFirst);
        bool secondRoadConnects = secondCell.RoadTile.HasRoadExit(oppositeDirection);

        return firstRoadConnects && secondRoadConnects;
    }

    #endregion
}