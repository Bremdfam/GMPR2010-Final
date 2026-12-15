using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Represents one fixed board location.
 *
 * The axial coordinate and RoadTile reference are discovered automatically.
 */
public class HexCell : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField]
    private bool isProtected;

    #endregion

    #region Private Variables

    // Axial Q/R coordinate calculated from this cell's Scene position.
    private Vector2Int axialCoordinate;

    // RoadTile currently occupying this board location.
    private RoadTile roadTile;

    // Potential spatial neighbours indexed by HexDirection.
    private HexCell[] neighbours = new HexCell[6];

    // Navigation node representing this cell.
    private HexNode node;

    #endregion

    #region Public Properties

    public Vector2Int AxialCoordinate
    {
        get { return axialCoordinate; }
    }

    public RoadTile RoadTile
    {
        get { return roadTile; }
    }

    public bool IsProtected
    {
        get { return isProtected; }
    }

    public HexNode Node
    {
        get { return node; }
        set { node = value; }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Initializes the automatically discovered cell data.
    /// </summary>
    /// <param name="board">The board containing this cell.</param>
    public void Initialize(HexBoard board)
    {
        axialCoordinate = board.WorldToAxial(transform.position);
        roadTile = GetComponentInChildren<RoadTile>(true);

        if (roadTile != null)
        {
            roadTile.Initialize();
        }
    }

    /// <summary>
    /// Returns the spatial neighbour in the supplied direction.
    /// </summary>
    public HexCell GetNeighbour(HexDirection direction)
    {
        return neighbours[(int)direction];
    }

    /// <summary>
    /// Assigns a spatial neighbour during board construction.
    /// </summary>
    public void SetNeighbour(HexDirection direction, HexCell neighbour)
    {
        neighbours[(int)direction] = neighbour;
    }

    /// <summary>
    /// Assigns a RoadTile to this cell after a swap or rollback.
    /// </summary>
    public void SetRoadTile(RoadTile newRoadTile)
    {
        roadTile = newRoadTile;

        if (roadTile != null)
        {
            roadTile.SetCellParent(transform);
        }
    }

    /// <summary>
    /// Returns whether this cell may be selected for modification.
    /// </summary>
    public bool CanBeModified()
    {
        return !isProtected && roadTile != null;
    }

    /// <summary>
    /// Applies a path colour to the road occupying this cell.
    /// </summary>
    public void SetPathColour(Color colour)
    {
        if (roadTile != null)
        {
            roadTile.SetPathColour(colour);
        }
    }

    /// <summary>
    /// Removes the path colour from the road occupying this cell.
    /// </summary>
    public void RestoreColour()
    {
        if (roadTile != null)
        {
            roadTile.RestorePathColour();
        }
    }

    #endregion
}