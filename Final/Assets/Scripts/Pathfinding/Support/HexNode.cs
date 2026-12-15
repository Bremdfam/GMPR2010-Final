using UnityEngine;

/*
 * SUPPORT FILE
 *
 * Contains the board and search data used by the pathfinding implementation.
 *
 * Review the comments and public members in this file so you understand the
 * information available to your A* system.
 *
 * You are not required to modify this file.
 */
public class HexNode
{
    #region Private Variables

    // Fixed board location represented by this node.
    private HexCell cell;

    #endregion

    #region Public Variables

    // Cheapest known cost of travelling from the start node to this node
    // during the current A* search.
    public int GCost;

    // Estimated remaining cost from this node to the goal node.
    public int HCost;

    // Estimated total route cost through this node.
    // FCost is calculated by adding GCost and HCost.
    public int FCost;

    // True after the node has been discovered but before it has been
    // fully evaluated.
    public bool IsOpen;

    // True after the node's connected neighbours have been evaluated.
    public bool IsClosed;

    // Previous node on the cheapest route currently known.
    // Parent references are followed backward to reconstruct the final path.
    public HexNode Parent;

    #endregion

    #region Public Properties

    /// <summary>
    /// Fixed board cell represented by this node.
    /// </summary>
    public HexCell Cell
    {
        get { return cell; }
    }

    /// <summary>
    /// Axial Q/R coordinate of this node's board cell.
    /// </summary>
    public Vector2Int AxialCoordinate
    {
        get { return cell.AxialCoordinate; }
    }

    /// <summary>
    /// Cost of entering this node.
    /// </summary>
    public int MovementCost
    {
        get
        {
            if (cell.RoadTile == null)
            {
                return int.MaxValue;
            }

            return cell.RoadTile.MovementCost;
        }
    }

    /// <summary>
    /// Returns whether this node contains a RoadTile.
    /// Road exits determine whether it connects to neighbouring nodes.
    /// </summary>
    public bool IsWalkable
    {
        get { return cell.RoadTile != null; }
    }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a navigation node representing a fixed board cell.
    /// </summary>
    /// <param name="cell">
    /// The board cell represented by this node.
    /// </param>
    public HexNode(HexCell cell)
    {
        this.cell = cell;
        ResetSearch();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Updates FCost using the node's current GCost and HCost.
    /// </summary>
    public void CalculateFCost()
    {
        FCost = GCost + HCost;
    }

    /// <summary>
    /// Clears the temporary data left by a previous A* search.
    /// </summary>
    public void ResetSearch()
    {
        GCost = int.MaxValue;
        HCost = 0;
        FCost = int.MaxValue;
        IsOpen = false;
        IsClosed = false;
        Parent = null;
    }

    #endregion
}