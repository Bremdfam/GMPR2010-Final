using UnityEngine;

public class SearchState : GuardAIState
{
    public override string StateName => "Search";

    public SearchState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Execute()
    {
        Debug.Log("Searching State");

        // Test transition using 1234
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            context.StateMachine.ChangeState(context.ChaseState);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            context.StateMachine.ChangeState(context.SearchState);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            context.StateMachine.ChangeState(context.PatrolState);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            context.StateMachine.ChangeState(context.IncapacitatedState);
        }
    }
}