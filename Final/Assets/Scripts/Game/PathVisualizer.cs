using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Displays both calculated routes using tile colours rather than Gizmos.
 */
public class PathVisualizer : MonoBehaviour
{
    [SerializeField]
    private HexBoard board;
    [SerializeField]
    private Color sharedPathColour = new Color(0.7f, 0.2f, 0.8f);

    public void ShowPaths(List<HexNode> firstPath, Color firstColour, List<HexNode> secondPath, Color secondColour)
    {
        ClearPaths();

        HashSet<HexCell> firstCells = GetCells(firstPath);
        HashSet<HexCell> secondCells = GetCells(secondPath);

        foreach (HexCell cell in firstCells)
        {
            cell.SetPathColour(secondCells.Contains(cell) ? sharedPathColour : firstColour);
        }

        foreach (HexCell cell in secondCells)
        {
            if (!firstCells.Contains(cell))
            {
                cell.SetPathColour(secondColour);
            }
        }
    }

    public void ClearPaths()
    {
        foreach (HexCell cell in board.Cells)
        {
            if (cell != null)
            {
                cell.RestoreColour();
            }
        }
    }

    private HashSet<HexCell> GetCells(List<HexNode> path)
    {
        HashSet<HexCell> cells = new HashSet<HexCell>();

        if (path == null)
        {
            return cells;
        }

        foreach (HexNode node in path)
        {
            if (node != null && node.Cell != null)
            {
                cells.Add(node.Cell);
            }
        }

        return cells;
    }
}
