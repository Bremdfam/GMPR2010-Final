using UnityEngine;

public class MedicRespondState : GuardAIState
{
    public override string StateName => "Medic Respond";

    public MedicRespondState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        PatrolGuardContext target = context.MedicTarget;

        if (target == null || !target.IsIncapacitated)
        {
            ReturnToIdle();
            return;
        }

        context.Rigidbody.constraints =
            RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;

        context.PathFollower.enabled = true;

        context.PathFollower.SetDestination(target.transform);
    }

    public override void Execute()
    {
        PatrolGuardContext target = context.MedicTarget;

        if (target == null || !target.IsIncapacitated)
        {
            ReturnToIdle();
            return;
        }

        Vector3 directionToTarget = target.transform.position - context.transform.position;

        directionToTarget.y = 0f;

        float distance = directionToTarget.magnitude;

        if (distance <= context.ReviveDistance)
        {
            context.StateMachine.ChangeState(context.MedicReviveState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        context.PathFollower.ClearDestination();
    }

    private void ReturnToIdle()
    {
        context.ReleaseMedicTarget();

        context.StateMachine.ChangeState(context.MedicIdleState);
    }
}