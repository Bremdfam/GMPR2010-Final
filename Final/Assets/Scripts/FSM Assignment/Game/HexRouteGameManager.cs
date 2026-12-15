using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Assignment 4 version of the Hex Route game manager.
 * Player 1 remains human-controlled and Player 2 is controlled by the FSM.
 */
public class HexRouteGameManager : MonoBehaviour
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

    private HexNavigationGrid navigationGrid;
    private AStarPathfinder pathfinder;
    private int activePlayerIndex;
    private int[] modificationsUsed = new int[2];
    private int completedTurnsThisRound;
    private bool gameEnded;
    private bool isAutomaticMovementActive;

    #endregion

    #region Public Properties

    public HexBoard Board
    {
        get { return board; }
    }

    public PlayerRoute PlayerOne
    {
        get { return playerOne; }
    }

    public PlayerRoute PlayerTwo
    {
        get { return playerTwo; }
    }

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

    public bool TryAcceptModification()
    {
        if (gameEnded || isAutomaticMovementActive || !CanActivePlayerModify())
        {
            return false;
        }

        if (!TryCalculateBothPaths(out List<HexNode> playerOnePath, out List<HexNode> playerTwoPath))
        {
            return false;
        }

        playerOne.CurrentPath = playerOnePath;
        playerTwo.CurrentPath = playerTwoPath;

        pathVisualizer.ShowPaths(playerOnePath, playerOne.PathColour, playerTwoPath, playerTwo.PathColour);

        PlayerRoute activePlayer = GetActivePlayer();
        modificationsUsed[activePlayerIndex]++;
        int remainingModifications = GetRemainingModifications(activePlayerIndex);
        Debug.Log($"{activePlayer.PlayerName} modification accepted. {remainingModifications} modifications remaining.");

        CompleteModificationTurn();
        return true;
    }

    public void PassModificationTurn()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        Debug.Log($"{GetActivePlayer().PlayerName} passed.");
        CompleteModificationTurn();
    }

    public bool IsCellOccupied(HexCell cell)
    {
        return cell != null && (playerOne.Token.CurrentCell == cell || playerTwo.Token.CurrentCell == cell);
    }

    public int GetRemainingModifications(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= modificationsUsed.Length)
        {
            return 0;
        }

        return Mathf.Max(0, modificationsPerPlayer - modificationsUsed[playerIndex]);
    }

    public bool CanActivePlayerModify()
    {
        return GetRemainingModifications(activePlayerIndex) > 0;
    }

    #endregion

    #region Private Methods

    private PlayerRoute GetActivePlayer()
    {
        return activePlayerIndex == 0 ? playerOne : playerTwo;
    }

    private bool TryCalculateBothPaths(out List<HexNode> playerOnePath, out List<HexNode> playerTwoPath)
    {
        playerOnePath = new List<HexNode>();
        playerTwoPath = new List<HexNode>();

        if (playerOne.Token == null || playerTwo.Token == null || playerOne.Token.CurrentCell == null || playerTwo.Token.CurrentCell == null || playerOne.GoalCell == null || playerTwo.GoalCell == null)
        {
            return false;
        }

        playerOnePath = pathfinder.FindPath(playerOne.Token.CurrentCell.Node, playerOne.GoalCell.Node);
        playerTwoPath = pathfinder.FindPath(playerTwo.Token.CurrentCell.Node, playerTwo.GoalCell.Node);
        return playerOnePath.Count > 0 && playerTwoPath.Count > 0;
    }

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

        Debug.Log($"{GetActivePlayer().PlayerName} has no modifications remaining. Turn automatically passed.");
        CompleteModificationTurn();
    }

    private void BeginAutomaticMovement()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        Debug.Log("Both players have used all modifications. Completing remaining routes automatically.");
        StartCoroutine(MoveUntilComplete());
    }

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
        pathVisualizer.ShowPaths(playerOne.CurrentPath, playerOne.PathColour, playerTwo.CurrentPath, playerTwo.PathColour);
    }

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

    private bool HaveBothPlayersUsedAllModifications()
    {
        return GetRemainingModifications(0) == 0 && GetRemainingModifications(1) == 0;
    }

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
        pathVisualizer.ShowPaths(playerOnePath, playerOne.PathColour, playerTwoPath, playerTwo.PathColour);
        Debug.Log("Both players have valid starting paths.");
        return true;
    }

    private void LogCurrentTurn()
    {
        if (gameEnded || isAutomaticMovementActive)
        {
            return;
        }

        PlayerRoute activePlayer = GetActivePlayer();
        int remainingModifications = GetRemainingModifications(activePlayerIndex);
        string controller = activePlayerIndex == 0 ? "Human" : "FSM";
        Debug.Log($"{activePlayer.PlayerName}'s turn ({controller}). {remainingModifications} modifications remaining.");
    }

    #endregion
}
