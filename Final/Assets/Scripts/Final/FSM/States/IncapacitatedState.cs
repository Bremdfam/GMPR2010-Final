using UnityEngine;

public class IncapacitatedState : GuardAIState
{
    public override string StateName => "Incapacitated";

    public IncapacitatedState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        context.PathFollower.ClearDestination();

        context.PathFollower.enabled = false;

        ContextSensor sensor = context.GetComponent<ContextSensor>();

        if (sensor != null)
        {
            sensor.enabled = false;
        }

        context.AgentContext.VisiblePlayer = null;
        
        Rigidbody rb = context.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }

        Debug.Log("Guard has been incapacitated.");
    }

    public override void Execute()
    {
        Debug.Log("Guard is incapacitated.");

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