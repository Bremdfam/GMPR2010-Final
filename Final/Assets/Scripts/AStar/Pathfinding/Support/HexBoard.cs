using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Discovers the HexCells contained by this board and builds the
 * fixed spatial relationships used by the navigation system.
 *
 * HexCell coordinates are calculated from Scene positions.
 * Individual coordinates and cell references do not need to be
 * assigned in the Inspector.
 */
public class HexBoard : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField]
    private float horizontalSpacing = 1f;

    [SerializeField]
    private float rowSpacing = 0.8660254f;

    [SerializeField]
    private float rowHorizontalOffset = 0.5f;

    [SerializeField]
    private float cellPositionTolerance = 0.01f;

    #endregion

    #region Private Variables

    // All board cells discovered beneath this HexBoard.
    private readonly List<HexCell> cells =
        new List<HexCell>();

    // Allows a cell to be found efficiently using its axial coordinate.
    private readonly Dictionary<Vector2Int, HexCell> cellsByCoordinate =
        new Dictionary<Vector2Int, HexCell>();

    // All navigation nodes created for the board.
    private readonly List<HexNode> nodes =
        new List<HexNode>();

    /*
     * These offsets correspond to the HexDirection enum.
     *
     * NorthEast = ( 0,  1)
     * East      = ( 1,  0)
     * SouthEast = ( 1, -1)
     * SouthWest = ( 0, -1)
     * West      = (-1,  0)
     * NorthWest = (-1,  1)
     */
    private static readonly Vector2Int[] neighbourOffsets =
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(1, -1),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0),
        new Vector2Int(-1, 1)
    };

    #endregion

    #region Public Properties

    /// <summary>
    /// All fixed cells belonging to this board.
    /// </summary>
    public IReadOnlyList<HexCell> Cells
    {
        get
        {
            return cells;
        }
    }

    #endregion

    #region Unity Methods

    private void Awake()
    {
        InitializeBoard();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Converts a world position into the nearest axial Q/R coordinate.
    /// The HexBoard Transform acts as axial coordinate (0, 0).
    /// </summary>
    public Vector2Int WorldToAxial(
        Vector3 worldPosition)
    {
        Vector3 localPosition = transform.InverseTransformPoint(worldPosition);

        float calculatedR = localPosition.z / rowSpacing;

        float calculatedQ = (localPosition.x - calculatedR * rowHorizontalOffset) / horizontalSpacing;

        return new Vector2Int(Mathf.RoundToInt(calculatedQ), Mathf.RoundToInt(calculatedR));
    }

    /// <summary>
    /// Calculates the expected local board position of an axial coordinate.
    /// </summary>
    public Vector3 AxialToLocalPosition(Vector2Int axialCoordinate)
    {
        float localX = axialCoordinate.x * horizontalSpacing + axialCoordinate.y * rowHorizontalOffset;

        float localZ = axialCoordinate.y * rowSpacing;

        return new Vector3(localX, 0f, localZ);
    }

    /// <summary>
    /// Resets the A* search data stored by every node.
    /// </summary>
    public void ResetSearch()
    {
        foreach (HexNode node in nodes)
        {
            node.ResetSearch();
        }
    }

    /// <summary>
    /// Returns the cell assigned to an axial coordinate.
    /// Returns null when the board contains no cell at that coordinate.
    /// </summary>
    public HexCell GetCell(Vector2Int axialCoordinate)
    {
        cellsByCoordinate.TryGetValue(axialCoordinate, out HexCell cell);

        return cell;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Discovers cells and builds the complete board representation.
    /// </summary>
    private void InitializeBoard()
    {
        cells.Clear();
        cellsByCoordinate.Clear();
        nodes.Clear();

        HexCell[] discoveredCells = GetComponentsInChildren<HexCell>(true);

        cells.AddRange(discoveredCells);

        foreach (HexCell cell in cells)
        {
            cell.Initialize(this);
        }

        BuildNodes();
        BuildNeighbours();
    }

    /// <summary>
    /// Creates one HexNode for every discovered HexCell.
    /// </summary>
    private void BuildNodes()
    {
        foreach (HexCell cell in cells)
        {
            Vector2Int coordinate =
                cell.AxialCoordinate;

            if (cellsByCoordinate.ContainsKey(coordinate))
            {
                Debug.LogError($"Multiple HexCells resolve to axial coordinate {coordinate}. " +
                    $"Check the positions of {cellsByCoordinate[coordinate].name} and {cell.name}.",
                    cell);

                continue;
            }

            ValidateCellPosition(cell);

            cellsByCoordinate.Add(coordinate, cell);

            HexNode node = new HexNode(cell);

            cell.Node = node;

            nodes.Add(node);
        }
    }

    /// <summary>
    /// Assigns the six potential spatial neighbours of each cell.
    /// Missing coordinates produce null neighbour references.
    /// </summary>
    private void BuildNeighbours()
    {
        foreach (HexCell cell in cells)
        {
            for (int i = 0;
                 i < neighbourOffsets.Length;
                 i++)
            {
                Vector2Int neighbourCoordinate = cell.AxialCoordinate + neighbourOffsets[i];

                cellsByCoordinate.TryGetValue(neighbourCoordinate, out HexCell neighbour);

                cell.SetNeighbour((HexDirection)i, neighbour);
            }
        }
    }

    /// <summary>
    /// Warns when a Scene cell is not positioned close to the calculated
    /// location of its resulting axial coordinate.
    /// </summary>
    private void ValidateCellPosition(HexCell cell)
    {
        Vector3 actualLocalPosition = transform.InverseTransformPoint(cell.transform.position);

        Vector3 expectedLocalPosition =AxialToLocalPosition(cell.AxialCoordinate);

        Vector2 actualPlanarPosition = new Vector2(actualLocalPosition.x, actualLocalPosition.z);

        Vector2 expectedPlanarPosition = new Vector2(expectedLocalPosition.x, expectedLocalPosition.z);

        float difference = Vector2.Distance(actualPlanarPosition, expectedPlanarPosition);

        if (difference > cellPositionTolerance)
        {
            Debug.LogWarning($"HexCell {cell.name} is {difference.ToString("F4")} units from the expected position for axial coordinate {cell.AxialCoordinate}." +
                $"Expected local position {expectedLocalPosition} but found {actualLocalPosition}.",
                cell);
        }
    }

    #endregion
}