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

        context.ContextSensor.enabled = false;

        context.AgentContext.VisiblePlayer = null;

        context.Rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    }

    public override void Execute()
    {
        
    }

    public override void Exit()
    {
        base.Exit();
    }
}