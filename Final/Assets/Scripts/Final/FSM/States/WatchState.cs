using UnityEngine;

public class WatchState : GuardAIState
{
    public override string StateName => "Watch";

    private readonly Vector3[] watchDirections =
    {
        Vector3.forward,
        Vector3.right,
        Vector3.back,
        Vector3.left
    };

    private int currentDirectionIndex;

    private float watchTimer;

    private bool isRotating;

    public WatchState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        currentDirectionIndex = 0;
        watchTimer = 0f;
        isRotating = true;

        context.PathFollower.ClearDestination();
        context.PathFollower.enabled = false;

        context.Rigidbody.constraints =
            RigidbodyConstraints.FreezePosition |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    public override void Execute()
    {
        // Detect the player while watching.
        context.ContextSensor.RefreshAvailableDirections();

        if (context.AgentContext.VisiblePlayer != null)
        {
            context.StateMachine.ChangeState(context.ChaseState);
            return;
        }

        if (isRotating)
        {
            return;
        }

        watchTimer += Time.deltaTime;

        if (watchTimer >= context.WatchDuration)
        {
            AdvanceDirection();
        }
    }

    public void FixedExecute()
    {
        if (!isRotating)
        {
            return;
        }

        RotateToDirection();
    }

    private void AdvanceDirection()
    {
        currentDirectionIndex =
            (currentDirectionIndex + 1) % watchDirections.Length;

        watchTimer = 0f;
        isRotating = true;
    }

    private void RotateToDirection()
    {
        Quaternion targetRotation =
            Quaternion.LookRotation(
                watchDirections[currentDirectionIndex]
            );

        Quaternion nextRotation =
            Quaternion.RotateTowards(
                context.Rigidbody.rotation,
                targetRotation,
                context.RotationSpeed * Time.fixedDeltaTime
            );

        context.Rigidbody.MoveRotation(nextRotation);

        if (Quaternion.Angle(nextRotation, targetRotation) <= 0.5f)
        {
            context.Rigidbody.MoveRotation(targetRotation);

            isRotating = false;
            watchTimer = 0f;
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}