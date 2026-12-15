using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Moves a board token exactly one node along its current path.
 */
public class TokenController : MonoBehaviour
{
    [SerializeField] private HexCell currentCell;
    [SerializeField] private float tokenHeight = 0.5f;

    public HexCell CurrentCell { get { return currentCell; } }

    private void Start()
    {
        SnapToCurrentCell();
    }

    public void MoveOneHex(List<HexNode> path)
    {
        if (path == null || path.Count < 2)
        {
            return;
        }

        currentCell = path[1].Cell;

        SnapToCurrentCell();
    }

    private void SnapToCurrentCell()
    {
        if (currentCell != null)
        {
            transform.position = currentCell.transform.position + Vector3.up * tokenHeight;
        }
    }
}
