using UnityEngine;

public class MedicIdleState : GuardAIState
{
    public override string StateName => "Medic Idle";

    public MedicIdleState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        context.PathFollower.ClearDestination();

        context.PathFollower.enabled = false;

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