using UnityEngine;

public class MedicReviveState : GuardAIState
{
    public override string StateName => "Medic Revive";

    private float reviveTimer;

    public MedicReviveState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        reviveTimer = 0f;

        context.PathFollower.ClearDestination();
        context.PathFollower.enabled = false;

        context.Rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    }

    public override void Execute()
    {
        PatrolGuardContext target = context.MedicTarget;

        if (target == null || !target.IsIncapacitated)
        {
            ReturnToPost();
            return;
        }

        Vector3 directionToTarget = target.transform.position - context.transform.position;

        directionToTarget.y = 0f;

        float distance = directionToTarget.magnitude;

        if (distance > context.ReviveDistance)
        {
            context.StateMachine.ChangeState(context.MedicRespondState);

            return;
        }

        reviveTimer += Time.deltaTime;

        if (reviveTimer >= context.ReviveDuration)
        {
            ReviveTarget();
        }
    }

    private void ReviveTarget()
    {
        PatrolGuardContext target = context.MedicTarget;

        if (target != null && target.IsIncapacitated)
        {
            target.Revive();
        }

        ReturnToPost();
    }

    private void ReturnToPost()
    {
        context.ReleaseMedicTarget();

        context.StateMachine.ChangeState(context.ReturnState);
    }

    public override void Exit()
    {
        base.Exit();
    }
}