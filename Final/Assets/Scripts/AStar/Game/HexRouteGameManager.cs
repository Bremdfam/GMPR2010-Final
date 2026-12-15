using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Coordinates route validation, player modification turns, simultaneous
 * token movement, path display, and win/draw detection.
 *
 * Passing does not consume a modification.
 *
 * A player who has used all available modifications is automatically
 * passed on future turns.
 *
 * Once both players have used all available modifications, the game
 * automatically moves both tokens until the game ends.
 */
public class HexRouteGameManager2 : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField]
    private HexBoard board;

    [SerializeField]
    private PathVisualizer pathVisualizer;

    [SerializeField]
    private PlayerRoute playerOne;

    [SerializeField]
    private PlayerRoute playerTwo;

    [SerializeField]
    private int modificationsPerPlayer = 4;

    [SerializeField]
    private float automaticMovementDelay = 0.5f;

    #endregion

    #region Private Variables

    // Provides access to valid road connections on the board.
    private HexNavigationGrid navigationGrid;

    // Calculates routes and validates proposed road changes.
    private AStarPathfinder pathfinder;

    // Index of the player currently taking a modification turn.
    // 0 represents Player 1 and 1 represents Player 2.
    private int activePlayerIndex;

    // Number of accepted road modifications used by each player.
    // Passing does not increase these values.
    private int[] modificationsUsed = new int[2];

    // Number of player turns resolved during the current round.
    private int completedTurnsThisRound;

    // Prevents additional actions after a win or draw.
    private bool gameEnded;

    // True while both tokens are automatically completing their routes.
    private bool isAutomaticMovementActive;

    #endregion

    #region Public Properties

    public bool GameEnded
    {
        get { return gameEnded; }
    }

    public int ActivePlayerIndex
    {
        get { return activePlayerIndex; }
    }

    public bool IsAutomaticMovementActive
    {
        get { return isAutomaticMovementActive; }
    }

    #endregion

    #region Unity Methods

    /// <summary>
    /// Creates the navigation systems and calculates the initial paths.
    /// </summary>
    private void Start()
    {
        navigationGrid = new HexNavigationGrid(board);
        pathfinder = new AStarPathfinder(navigationGrid);

        activePlayerIndex = 0;
        completedTurnsThisRound = 0;
        gameEnded = false;
        isAutomaticMovementActive = false;

        if (!RecalculateAndDisplayPaths())
        {
            return;
        }

        AdvancePastUnavailablePlayers();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Attempts to accept the road modification currently previewed.
    /// </summary>
    /// <returns>True when both players retain a valid route.</returns>
    public bool TryAcceptModification()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return false;
        }

        if (!CanActivePlayerModify())
        {
            return false;
        }

        if (!TryCalculateBothPaths(out List<HexNode> playerOnePath, out List<HexNode> playerTwoPath))
        {
            return false;
        }

        playerOne.CurrentPath = playerOnePath;
        playerTwo.CurrentPath = playerTwoPath;

        pathVisualizer.ShowPaths(
            playerOnePath,
            playerOne.PathColour,
            playerTwoPath,
            playerTwo.PathColour);

        PlayerRoute activePlayer = GetActivePlayer();

        modificationsUsed[activePlayerIndex]++;

        int remainingModifications = GetRemainingModifications(activePlayerIndex);

        Debug.Log($"{activePlayer.PlayerName} modification accepted. {remainingModifications} modifications remaining.");

        CompleteModificationTurn();

        return true;
    }

    /// <summary>
    /// Ends the active player's turn without changing the board.
    /// Passing does not consume a modification.
    /// </summary>
    public void PassModificationTurn()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        PlayerRoute activePlayer = GetActivePlayer();

        Debug.Log($"{activePlayer.PlayerName} passed.");

        CompleteModificationTurn();
    }

    /// <summary>
    /// Returns whether either token currently occupies the supplied cell.
    /// </summary>
    public bool IsCellOccupied(HexCell cell)
    {
        if (cell == null)
        {
            return false;
        }

        return playerOne.Token.CurrentCell == cell || playerTwo.Token.CurrentCell == cell;
    }

    /// <summary>
    /// Returns the number of unused modifications belonging to a player.
    /// </summary>
    /// <param name="playerIndex">0 for Player 1 or 1 for Player 2.</param>
    public int GetRemainingModifications(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= modificationsUsed.Length)
        {
            return 0;
        }

        return Mathf.Max(0, modificationsPerPlayer - modificationsUsed[playerIndex]);
    }

    /// <summary>
    /// Returns whether the active player has a road modification available.
    /// </summary>
    public bool CanActivePlayerModify()
    {
        return GetRemainingModifications(activePlayerIndex) > 0;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Returns the PlayerRoute belonging to the active player.
    /// </summary>
    private PlayerRoute GetActivePlayer()
    {
        return activePlayerIndex == 0 ? playerOne : playerTwo;
    }

    /// <summary>
    /// Calculates a path from each token's current cell to its goal.
    /// </summary>
    private bool TryCalculateBothPaths(out List<HexNode> playerOnePath, out List<HexNode> playerTwoPath)
    {
        playerOnePath = new List<HexNode>();
        playerTwoPath = new List<HexNode>();

        if (playerOne.Token == null
            || playerTwo.Token == null
            || playerOne.Token.CurrentCell == null
            || playerTwo.Token.CurrentCell == null
            || playerOne.GoalCell == null
            || playerTwo.GoalCell == null)
        {
            return false;
        }

        playerOnePath = pathfinder.FindPath(
            playerOne.Token.CurrentCell.Node,
            playerOne.GoalCell.Node);

        playerTwoPath = pathfinder.FindPath(
            playerTwo.Token.CurrentCell.Node,
            playerTwo.GoalCell.Node);

        return playerOnePath.Count > 0 && playerTwoPath.Count > 0;
    }

    /// <summary>
    /// Completes the current player's turn.
    /// Both tokens move after two player turns have been resolved.
    /// </summary>
    private void CompleteModificationTurn()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        completedTurnsThisRound++;
        activePlayerIndex = 1 - activePlayerIndex;

        if (completedTurnsThisRound >= 2)
        {
            completedTurnsThisRound = 0;

            MoveTokensAndCheckResult();

            if (gameEnded)
            {
                return;
            }

            if (HaveBothPlayersUsedAllModifications())
            {
                BeginAutomaticMovement();
                return;
            }
        }

        AdvancePastUnavailablePlayers();
    }

    /// <summary>
    /// Automatically resolves turns belonging to players who have no
    /// modifications remaining.
    /// </summary>
    private void AdvancePastUnavailablePlayers()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        if (HaveBothPlayersUsedAllModifications())
        {
            BeginAutomaticMovement();
            return;
        }

        if (CanActivePlayerModify())
        {
            LogCurrentTurn();
            return;
        }

        PlayerRoute activePlayer = GetActivePlayer();

        Debug.Log($"{activePlayer.PlayerName} has no modifications remaining. Turn automatically passed.");

        CompleteModificationTurn();
    }

    /// <summary>
    /// Starts automatic movement after both players use all modifications.
    /// </summary>
    private void BeginAutomaticMovement()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        Debug.Log("Both players have used all modifications. Completing remaining routes automatically.");

        StartCoroutine(MoveUntilComplete());
    }

    /// <summary>
    /// Moves both tokens one hex and updates the game state.
    /// </summary>
    private void MoveTokensAndCheckResult()
    {
        if (gameEnded)
        {
            return;
        }

        playerOne.Token.MoveOneHex(playerOne.CurrentPath);
        playerTwo.Token.MoveOneHex(playerTwo.CurrentPath);

        Debug.Log($"{playerOne.PlayerName} moved to {playerOne.Token.CurrentCell.AxialCoordinate}. {playerTwo.PlayerName} moved to {playerTwo.Token.CurrentCell.AxialCoordinate}.");

        if (CheckGameResult())
        {
            return;
        }

        TrimTraversedPath(playerOne);
        TrimTraversedPath(playerTwo);

        pathVisualizer.ShowPaths(
            playerOne.CurrentPath,
            playerOne.PathColour,
            playerTwo.CurrentPath,
            playerTwo.PathColour);
    }

    /// <summary>
    /// Automatically moves both tokens until the game ends.
    /// </summary>
    private IEnumerator MoveUntilComplete()
    {
        if (isAutomaticMovementActive || gameEnded)
        {
            yield break;
        }

        isAutomaticMovementActive = true;

        while (!gameEnded)
        {
            yield return new WaitForSeconds(automaticMovementDelay);
            MoveTokensAndCheckResult();
        }

        isAutomaticMovementActive = false;
    }

    /// <summary>
    /// Checks whether one or both players have reached their goals.
    /// </summary>
    /// <returns>True when the game has ended.</returns>
    private bool CheckGameResult()
    {
        bool playerOneFinished = playerOne.HasReachedGoal;
        bool playerTwoFinished = playerTwo.HasReachedGoal;

        if (!playerOneFinished && !playerTwoFinished)
        {
            return false;
        }

        gameEnded = true;

        if (playerOneFinished && playerTwoFinished)
        {
            Debug.Log("Draw.");
        }
        else if (playerOneFinished)
        {
            Debug.Log($"{playerOne.PlayerName} wins.");
        }
        else
        {
            Debug.Log($"{playerTwo.PlayerName} wins.");
        }

        return true;
    }

    /// <summary>
    /// Removes travelled nodes so the stored path begins at the token's current cell.
    /// </summary>
    private void TrimTraversedPath(PlayerRoute player)
    {
        if (player.CurrentPath == null)
        {
            return;
        }

        while (player.CurrentPath.Count > 0 && player.CurrentPath[0].Cell != player.Token.CurrentCell)
        {
            player.CurrentPath.RemoveAt(0);
        }
    }

    /// <summary>
    /// Returns whether both players have used every available modification.
    /// </summary>
    private bool HaveBothPlayersUsedAllModifications()
    {
        return GetRemainingModifications(0) == 0 && GetRemainingModifications(1) == 0;
    }

    /// <summary>
    /// Calculates the initial paths and updates the path display.
    /// </summary>
    /// <returns>True when both players have valid starting paths.</returns>
    private bool RecalculateAndDisplayPaths()
    {
        if (!TryCalculateBothPaths(out List<HexNode> playerOnePath, out List<HexNode> playerTwoPath))
        {
            Debug.LogWarning("The starting board does not contain a valid path for both players.");

            playerOne.CurrentPath = new List<HexNode>();
            playerTwo.CurrentPath = new List<HexNode>();

            pathVisualizer.ClearPaths();
            gameEnded = true;

            return false;
        }

        playerOne.CurrentPath = playerOnePath;
        playerTwo.CurrentPath = playerTwoPath;

        pathVisualizer.ShowPaths(
            playerOnePath,
            playerOne.PathColour,
            playerTwoPath,
            playerTwo.PathColour);

        Debug.Log("Both players have valid starting paths.");

        return true;
    }

    /// <summary>
    /// Logs the active player, remaining modifications, and available actions.
    /// </summary>
    private void LogCurrentTurn()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        PlayerRoute activePlayer = GetActivePlayer();
        int remainingModifications = GetRemainingModifications(activePlayerIndex);

        Debug.Log($"{activePlayer.PlayerName}'s turn. {remainingModifications} modifications remaining. Select a tile to modify or press Space to pass.");
    }

    #endregion
}