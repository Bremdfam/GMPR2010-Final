/*
 * PROVIDED FILE
 *
 * Contains direction calculations shared by the board and road systems.
 */
public static class HexDirectionUtility
{
    /// <summary>
    /// Returns the direction on the opposite side of a hex.
    /// </summary>
    public static HexDirection GetOpposite(HexDirection direction)
    {
        return (HexDirection)(((int)direction + 3) % 6);
    }

    /// <summary>
    /// Rotates a direction by the supplied number of clockwise 60-degree steps.
    /// </summary>
    public static HexDirection Rotate(HexDirection direction, int clockwiseSteps)
    {
        int normalizedSteps = NormalizeSteps(clockwiseSteps);
        return (HexDirection)(((int)direction + normalizedSteps) % 6);
    }

    /// <summary>
    /// Wraps a rotation-step value into the valid range of 0 through 5.
    /// </summary>
    public static int NormalizeSteps(int steps)
    {
        return ((steps % 6) + 6) % 6;
    }
}