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
            Debug.LogWarning("ExitGuard has no assigned post.");

            context.StateMachine.ChangeState(context.WatchState);
            return;
        }

        context.Rigidbody.constraints =
            RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;

        context.PathFollower.enabled = true;

        context.PathFollower.SetDestination(context.GuardPost);

        Debug.Log("ExitGuard returning to post.");
    }

    public override void Execute()
    {
        if (context.AgentContext.VisiblePlayer != null)
        {
            context.StateMachine.ChangeState(context.ChaseState);
            return;
        }

        if (context.GuardPost == null)
        {
            return;
        }

        Vector3 directionToPost =
            context.GuardPost.position - context.transform.position;

        directionToPost.y = 0f;

        float distance = directionToPost.magnitude;

        if (distance <= postReachedDistance)
        {
            Debug.Log("ExitGuard returned to post.");

            context.StateMachine.ChangeState(context.WatchState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        context.PathFollower.ClearDestination();
    }
}