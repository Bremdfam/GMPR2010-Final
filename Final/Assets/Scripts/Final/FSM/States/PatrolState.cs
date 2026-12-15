using UnityEngine;

public class PatrolState : GuardAIState
{
    public override string StateName => "Patrol";

    public PatrolState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Execute()
    {
        Debug.Log("Patrolling State");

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