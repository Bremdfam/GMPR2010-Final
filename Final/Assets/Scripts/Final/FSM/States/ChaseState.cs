using UnityEngine;

public class ChaseState : GuardAIState
{
    public override string StateName => "Chase";

    private float repathTimer;
    private const float repathInterval = 0.25f;

    public ChaseState(PatrolGuardContext context) : base(context)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Transform player = context.AgentContext.VisiblePlayer;

        if (player != null)
        {
            context.PathFollower.SetDestination(context.AgentContext.VisiblePlayer);
        }

        Debug.Log("Guard is chasing player.");
    }

    public override void Execute()
    {
        if (context.AgentContext.VisiblePlayer == null)
        {
            Debug.Log("Chase to Search");

            context.StateMachine.ChangeState(context.SearchState);

            return;
        }

        repathTimer += Time.deltaTime;

        if (repathTimer >= repathInterval)
        {
            repathTimer = 0f;

            context.PathFollower.SetDestination(context.AgentContext.VisiblePlayer);
        }

        float distance =
            Vector3.Distance(
                context.transform.position,
                context.AgentContext.VisiblePlayer.position);

        if (distance <= 1.25f)
        {
            Debug.Log("Player caught.");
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
}