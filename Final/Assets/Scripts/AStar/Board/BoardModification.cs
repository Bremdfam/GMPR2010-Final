/*
 * PROVIDED FILE
 *
 * Captures the original state of a proposed board modification so it can be restored.
 */
public struct BoardModification
{
    public HexCell FirstCell;
    public HexCell SecondCell;
    public RoadTile FirstTile;
    public RoadTile SecondTile;
    public int FirstRotation;
    public int SecondRotation;

    public BoardModification(HexCell firstCell, HexCell secondCell)
    {
        FirstCell = firstCell;
        SecondCell = secondCell;
        FirstTile = firstCell == null ? null : firstCell.RoadTile;
        SecondTile = secondCell == null ? null : secondCell.RoadTile;
        FirstRotation = FirstTile == null ? 0 : FirstTile.RotationSteps;
        SecondRotation = SecondTile == null ? 0 : SecondTile.RotationSteps;
    }
}
