using UnityEngine;

public class GuardAIStateMachine
{
    private GuardAIState currentState;

    public GuardAIState CurrentState => currentState;

    public void ChangeState(GuardAIState newState)
    {
        if (newState == null || newState == currentState)
            return;

        currentState?.Exit();

        currentState = newState;
        currentState.Enter();

        Debug.Log($"Transitioned to {currentState.StateName}");
    }
}
