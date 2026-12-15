/*
 * PROVIDED FILE
 *
 * Describes one rotation or swap the AI can evaluate.
 */
public class AIModificationCandidate
{
    public HexCell FirstCell;
    public HexCell SecondCell;
    public int FirstRotation;
    public int SecondRotation;

    public bool IsRotationOnly
    {
        get { return FirstCell == SecondCell; }
    }

    public AIModificationCandidate(HexCell firstCell, HexCell secondCell, int firstRotation, int secondRotation)
    {
        FirstCell = firstCell;
        SecondCell = secondCell;
        FirstRotation = firstRotation;
        SecondRotation = secondRotation;
    }
}
