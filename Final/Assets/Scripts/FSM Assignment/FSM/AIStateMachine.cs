/*
 * PROVIDED FILE
 *
 * Stores the active AI state and coordinates state transitions.
 */
public class AIStateMachine
{
    private AIState currentState;

    public AIState CurrentState
    {
        get { return currentState; }
    }

    public void ChangeState(AIState newState)
    {
        if (newState == null || newState == currentState)
        {
            return;
        }

        if (currentState != null)
        {
            currentState.Exit();
        }

        currentState = newState;
        currentState.Enter();
    }
}
