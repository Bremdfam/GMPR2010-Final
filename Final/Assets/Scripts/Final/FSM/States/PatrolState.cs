using UnityEngine;

public class PatrolState : GuardAIState
{
    public override string StateName => "Patrol";

    private int currentPatrolIndex;
    private readonly float patrolPointReachedDistance = 0.5f;

    public PatrolState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        currentPatrolIndex = 0;

        if (context.PatrolPoints.Length == 0)
        {
            Debug.LogWarning("No patrol points assigned.");
            return;
        }

        MoveToCurrentPatrolPoint();
    }

    public override void Execute()
    {
        if (context.AgentContext.VisiblePlayer != null)
        {
            Debug.Log("Patrol to Chase");

            context.StateMachine.ChangeState(context.ChaseState);

            return;
        }

        if (context.PatrolPoints.Length == 0)
        {
            return;
        }

        Transform currentPoint = context.PatrolPoints[currentPatrolIndex];

        float distance =
            Vector3.Distance(
                context.transform.position,
                currentPoint.position);

        if (distance <= patrolPointReachedDistance)
        {
            AdvancePatrolPoint();
            MoveToCurrentPatrolPoint();
        }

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

    public override void Exit()
    {
        base.Exit();
    }

    private void AdvancePatrolPoint()
    {
        currentPatrolIndex++;

        if (currentPatrolIndex >= context.PatrolPoints.Length)
        {
            currentPatrolIndex = 0;
        }

        Debug.Log($"Moving to patrol point {currentPatrolIndex}");
    }

    private void MoveToCurrentPatrolPoint()
    {
        context.PathFollower.SetDestination(context.PatrolPoints[currentPatrolIndex]);
    }
}