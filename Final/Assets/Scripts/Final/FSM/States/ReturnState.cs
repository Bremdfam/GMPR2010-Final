using UnityEngine;

public class ReturnState : GuardAIState
{
    public override string StateName => "Return";

    private readonly float postReachedDistance = 0.5f;

    public ReturnState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (context.GuardPost == null)
        {
            ReturnToDefaultState();
            return;
        }

        context.Rigidbody.constraints =
            RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;

        context.PathFollower.enabled = true;

        context.PathFollower.SetDestination(context.GuardPost);
    }

    public override void Execute()
    {
        if (context.GuardType == GuardType.Exit)
        {
            if (context.AgentContext.VisiblePlayer != null)
            {
                context.StateMachine.ChangeState(context.ChaseState);
                return;
            }
        }

        if (context.GuardPost == null)
        {
            return;
        }

        Vector3 directionToPost = context.GuardPost.position - context.transform.position;

        directionToPost.y = 0f;

        float distance = directionToPost.magnitude;

        if (distance <= postReachedDistance)
        {
            ReturnToDefaultState();
        }
    }

    private void ReturnToDefaultState()
    {
        if (context.GuardType == GuardType.Exit)
        {
            context.StateMachine.ChangeState(context.WatchState);
        }
        else if (context.GuardType == GuardType.Medic)
        {
            context.StateMachine.ChangeState(context.MedicIdleState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        context.PathFollower.ClearDestination();
    }
}