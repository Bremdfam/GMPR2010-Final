using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Selects two cells, permits free rotation during preview, and asks the
 * game manager to validate or reject the resulting road network.
 *
 * Selecting the same cell twice creates a rotation-only modification.
 */
public class TileModificationController : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField]
    private HexRouteGameManager gameManager;

    #endregion

    #region Private Variables

    // First cell selected for the current modification.
    private HexCell firstCell;

    // Second cell selected for the current modification.
    // This may be the same cell as firstCell for rotation-only modifications.
    private HexCell secondCell;

    // Original tile locations and rotations used to restore a rejected
    // or cancelled modification.
    private BoardModification previewModification;

    // True after the second cell has been selected and a preview is active.
    private bool hasPreview;

    #endregion

    #region Public Methods

    /// <summary>
    /// Selects a cell for a rotation or swap modification.
    /// </summary>
    /// <param name="cell">The cell selected by the player.</param>
    public void SelectCell(HexCell cell)
    {
        if (cell == null)
        {
            return;
        }

        if (!cell.CanBeModified())
        {
            Debug.Log($"Tile {cell.AxialCoordinate} cannot be modified.");
            return;
        }

        if (gameManager.IsCellOccupied(cell))
        {
            Debug.Log($"Tile {cell.AxialCoordinate} cannot be modified because it is occupied by a token.");
            return;
        }

        if (hasPreview)
        {
            Debug.Log("A modification preview is already active. Press Enter to confirm or Escape to cancel.");
            return;
        }

        if (firstCell == null)
        {
            firstCell = cell;

            Debug.Log($"Selected tile {cell.AxialCoordinate}. Select another tile to swap, or select the same tile again to rotate.");
            return;
        }

        secondCell = cell;
        BeginPreview();

        if (firstCell == secondCell)
        {
            Debug.Log($"Rotation preview started for tile {firstCell.AxialCoordinate}. Q/E: Rotate | Enter: Confirm | Escape: Cancel");
        }
        else
        {
            Debug.Log($"Swap preview started for tiles {firstCell.AxialCoordinate} and {secondCell.AxialCoordinate}. Q/E: Rotate first | A/D: Rotate second | Enter: Confirm | Escape: Cancel");
        }
    }

    /// <summary>
    /// Rotates the road in the first selected cell clockwise.
    /// </summary>
    public void RotateFirstClockwise()
    {
        if (hasPreview && firstCell.RoadTile != null)
        {
            firstCell.RoadTile.RotateClockwise();
        }
    }

    /// <summary>
    /// Rotates the road in the first selected cell counter-clockwise.
    /// </summary>
    public void RotateFirstCounterClockwise()
    {
        if (hasPreview && firstCell.RoadTile != null)
        {
            firstCell.RoadTile.RotateCounterClockwise();
        }
    }

    /// <summary>
    /// Rotates the road in the second selected cell clockwise.
    /// </summary>
    public void RotateSecondClockwise()
    {
        if (hasPreview && secondCell != firstCell && secondCell.RoadTile != null)
        {
            secondCell.RoadTile.RotateClockwise();
        }
    }

    /// <summary>
    /// Rotates the road in the second selected cell counter-clockwise.
    /// </summary>
    public void RotateSecondCounterClockwise()
    {
        if (hasPreview && secondCell != firstCell && secondCell.RoadTile != null)
        {
            secondCell.RoadTile.RotateCounterClockwise();
        }
    }

    /// <summary>
    /// Attempts to accept the currently previewed modification.
    /// </summary>
    public void ConfirmPreview()
    {
        if (!hasPreview)
        {
            Debug.Log("There is no modification to confirm.");
            return;
        }

        if (gameManager.TryAcceptModification())
        {
            ClearSelection();
            return;
        }

        Debug.Log("Modification rejected. Both players must retain a valid route to their goal.");

        RestorePreview();
        ClearSelection();
    }

    /// <summary>
    /// Cancels the current selection or modification preview.
    /// </summary>
    public void CancelPreview()
    {
        if (hasPreview)
        {
            RestorePreview();
            Debug.Log("Modification cancelled.");
        }
        else if (firstCell != null)
        {
            Debug.Log("Tile selection cancelled.");
        }

        ClearSelection();
    }

    /// <summary>
    /// Cancels the current selection and passes the active player's turn.
    /// Passing does not consume a modification.
    /// </summary>
    public void PassTurn()
    {
        CancelPreview();
        gameManager.PassModificationTurn();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Captures the original tile state and creates the modification preview.
    /// </summary>
    private void BeginPreview()
    {
        previewModification = new BoardModification(firstCell, secondCell);
        hasPreview = true;

        if (firstCell == secondCell)
        {
            return;
        }

        RoadTile firstTile = firstCell.RoadTile;
        RoadTile secondTile = secondCell.RoadTile;

        firstCell.SetRoadTile(secondTile);
        secondCell.SetRoadTile(firstTile);
    }

    /// <summary>
    /// Restores the road locations and rotations captured before the preview.
    /// </summary>
    private void RestorePreview()
    {
        previewModification.FirstCell.SetRoadTile(previewModification.FirstTile);
        previewModification.SecondCell.SetRoadTile(previewModification.SecondTile);

        if (previewModification.FirstTile != null)
        {
            previewModification.FirstTile.SetRotation(previewModification.FirstRotation);
        }

        if (previewModification.SecondTile != null)
        {
            previewModification.SecondTile.SetRotation(previewModification.SecondRotation);
        }
    }

    /// <summary>
    /// Clears the current cell selection and preview state.
    /// </summary>
    private void ClearSelection()
    {
        firstCell = null;
        secondCell = null;
        hasPreview = false;
    }

    #endregion
}