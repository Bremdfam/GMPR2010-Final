using System.Collections;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Invokes Player 2's FSM whenever the game reaches Player 2's turn.
 */
public class AIPlayerController : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField]
    private HexRouteGameManager gameManager;

    [SerializeField]
    private float thinkingDelay = 0.5f;

    [SerializeField]
    private int minimumRandomCells = 10;

    [SerializeField]
    private int maximumRandomCells = 15;

    [SerializeField]
    private int maximumCandidateCells = 30;

    [SerializeField]
    private int maximumSwapPairs = 30;

    #endregion

    #region Private Variables

    private AIPlayerContext context;
    private bool isTakingTurn;

    #endregion

    #region Unity Methods

    private void Start()
    {
        AIModificationGenerator generator = new AIModificationGenerator(gameManager, minimumRandomCells, maximumRandomCells, maximumCandidateCells, maximumSwapPairs);
        AIModificationEvaluator evaluator = new AIModificationEvaluator(gameManager);
        context = new AIPlayerContext(gameManager, generator, evaluator);
        context.StateMachine.ChangeState(context.EvaluateTurnState);
    }

    private void Update()
    {
        if (ShouldTakeTurn())
        {
            StartCoroutine(TakeTurn());
        }
    }

    #endregion

    #region Private Methods

    private bool ShouldTakeTurn()
    {
        return !isTakingTurn
            && !gameManager.GameEnded
            && !gameManager.IsAutomaticMovementActive
            && gameManager.ActivePlayerIndex == 1
            && gameManager.CanActivePlayerModify();
    }

    private IEnumerator TakeTurn()
    {
        isTakingTurn = true;
        yield return new WaitForSeconds(thinkingDelay);

        if (gameManager.ActivePlayerIndex == 1 && !gameManager.GameEnded)
        {
            AIState startingState = context.StateMachine.CurrentState;
            startingState.ExecuteTurn();

            if (gameManager.ActivePlayerIndex == 1 && context.StateMachine.CurrentState != startingState)
            {
                context.StateMachine.CurrentState.ExecuteTurn();
            }
        }

        isTakingTurn = false;
    }

    #endregion
}
