using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Builds a bounded set of cells and candidate road modifications for the AI.
 */
public class AIModificationGenerator
{
    private HexRouteGameManager gameManager;
    private int minimumRandomCells;
    private int maximumRandomCells;
    private int maximumCandidateCells;
    private int maximumSwapPairs;

    public AIModificationGenerator(HexRouteGameManager gameManager, int minimumRandomCells, int maximumRandomCells, int maximumCandidateCells, int maximumSwapPairs)
    {
        this.gameManager = gameManager;
        this.minimumRandomCells = minimumRandomCells;
        this.maximumRandomCells = maximumRandomCells;
        this.maximumCandidateCells = maximumCandidateCells;
        this.maximumSwapPairs = maximumSwapPairs;
    }

    public List<AIModificationCandidate> GenerateCandidates()
    {
        List<HexCell> cells = BuildCandidateCellPool();
        List<AIModificationCandidate> candidates = new List<AIModificationCandidate>();

        AddRotationCandidates(cells, candidates);
        AddSwapCandidates(cells, candidates);

        return candidates;
    }

    private List<HexCell> BuildCandidateCellPool()
    {
        List<HexCell> candidateCells = new List<HexCell>();
        AddPathCells(gameManager.PlayerOne.CurrentPath, candidateCells);
        AddPathCells(gameManager.PlayerTwo.CurrentPath, candidateCells);

        List<HexCell> otherCells = new List<HexCell>();
        foreach (HexCell cell in gameManager.Board.Cells)
        {
            if (IsAvailable(cell) && !candidateCells.Contains(cell))
            {
                otherCells.Add(cell);
            }
        }

        Shuffle(otherCells);
        int randomCellCount = Random.Range(minimumRandomCells, maximumRandomCells + 1);
        int remainingCapacity = Mathf.Max(0, maximumCandidateCells - candidateCells.Count);
        randomCellCount = Mathf.Min(randomCellCount, remainingCapacity, otherCells.Count);

        for (int i = 0; i < randomCellCount; i++)
        {
            candidateCells.Add(otherCells[i]);
        }

        if (candidateCells.Count > maximumCandidateCells)
        {
            candidateCells.RemoveRange(maximumCandidateCells, candidateCells.Count - maximumCandidateCells);
        }

        return candidateCells;
    }

    private void AddPathCells(List<HexNode> path, List<HexCell> candidateCells)
    {
        if (path == null)
        {
            return;
        }

        foreach (HexNode node in path)
        {
            if (node != null && IsAvailable(node.Cell) && !candidateCells.Contains(node.Cell))
            {
                candidateCells.Add(node.Cell);
            }
        }
    }

    private bool IsAvailable(HexCell cell)
    {
        return cell != null && cell.CanBeModified() && !gameManager.IsCellOccupied(cell);
    }

    private void AddRotationCandidates(List<HexCell> cells, List<AIModificationCandidate> candidates)
    {
        foreach (HexCell cell in cells)
        {
            int currentRotation = cell.RoadTile.RotationSteps;

            for (int offset = 1; offset < 6; offset++)
            {
                candidates.Add(new AIModificationCandidate(cell, cell, currentRotation + offset, currentRotation + offset));
            }
        }
    }

    private void AddSwapCandidates(List<HexCell> cells, List<AIModificationCandidate> candidates)
    {
        List<Vector2Int> pairs = new List<Vector2Int>();

        for (int firstIndex = 0; firstIndex < cells.Count; firstIndex++)
        {
            for (int secondIndex = firstIndex + 1; secondIndex < cells.Count; secondIndex++)
            {
                pairs.Add(new Vector2Int(firstIndex, secondIndex));
            }
        }

        Shuffle(pairs);
        int pairCount = Mathf.Min(maximumSwapPairs, pairs.Count);

        for (int i = 0; i < pairCount; i++)
        {
            HexCell firstCell = cells[pairs[i].x];
            HexCell secondCell = cells[pairs[i].y];
            int firstRotation = firstCell.RoadTile.RotationSteps;
            int secondRotation = secondCell.RoadTile.RotationSteps;

            candidates.Add(new AIModificationCandidate(firstCell, secondCell, firstRotation, secondRotation));
            candidates.Add(new AIModificationCandidate(firstCell, secondCell, firstRotation + Random.Range(0, 6), secondRotation + Random.Range(0, 6)));
            candidates.Add(new AIModificationCandidate(firstCell, secondCell, firstRotation + Random.Range(0, 6), secondRotation + Random.Range(0, 6)));
        }
    }

    private void Shuffle<T>(List<T> values)
    {
        for (int i = values.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            T temporaryValue = values[i];
            values[i] = values[swapIndex];
            values[swapIndex] = temporaryValue;
        }
    }
}
