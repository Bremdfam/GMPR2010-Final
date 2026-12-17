using System.Collections.Generic;
using UnityEngine;

public enum GuardType
{
    Patrol,
    Exit,
    Medic
}

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(AgentContext))]
[RequireComponent(typeof(ContextSensor))]
public class PatrolGuardContext : MonoBehaviour
{
    private static readonly List<PatrolGuardContext> allGuards =
        new List<PatrolGuardContext>();

    [Header("Guard Type")]
    [SerializeField] private GuardType guardType;

    [Header("Patrol Route")]
    [SerializeField] private Transform[] patrolPoints;

    [Header("Exit Guard")]
    [SerializeField] private Transform guardPost;

    [Header("Watch Settings")]
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float watchDuration = 2f;

    [Header("Incapacitated Guard Detection")]
    [SerializeField] private float reportRadius = 6f;
    [SerializeField] private float reportFieldOfView = 120f;
    [SerializeField] private float reportInterval = 0.5f;
    [SerializeField] private float reportEyeHeight = 1f;
    [SerializeField] private LayerMask guardLayer;
    [SerializeField] private LayerMask reportBlockingMask;

    [Header("Medic Settings")]
    [SerializeField] private float reviveDuration = 2f;
    [SerializeField] private float reviveDistance = 1.25f;

    private float reportTimer;

    public GuardAIStateMachine StateMachine { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public WatchState WatchState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public SearchState SearchState { get; private set; }
    public ReturnState ReturnState { get; private set; }
    public IncapacitatedState IncapacitatedState { get; private set; }

    public MedicIdleState MedicIdleState { get; private set; }
    public MedicRespondState MedicRespondState { get; private set; }
    public MedicReviveState MedicReviveState { get; private set; }

    public PathFollower PathFollower { get; private set; }
    public AgentContext AgentContext { get; private set; }
    public ContextSensor ContextSensor { get; private set; }
    public Rigidbody Rigidbody { get; private set; }

    public GuardType GuardType => guardType;

    public Transform[] PatrolPoints => patrolPoints;
    public Transform GuardPost => guardPost;

    public float RotationSpeed => rotationSpeed;
    public float WatchDuration => watchDuration;

    public float ReviveDuration => reviveDuration;
    public float ReviveDistance => reviveDistance;

    public PatrolGuardContext AssignedMedic { get; private set; }

    public PatrolGuardContext MedicTarget { get; private set; }

    public bool IsIncapacitated =>
        StateMachine.CurrentState == IncapacitatedState;

    private void OnEnable()
    {
        if (!allGuards.Contains(this))
        {
            allGuards.Add(this);
        }
    }

    private void OnDisable()
    {
        allGuards.Remove(this);

        ReleaseMedicTarget();
    }

    private void Awake()
    {
        PathFollower = GetComponent<PathFollower>();
        AgentContext = GetComponent<AgentContext>();
        ContextSensor = GetComponent<ContextSensor>();
        Rigidbody = GetComponent<Rigidbody>();

        StateMachine = new GuardAIStateMachine();

        PatrolState = new PatrolState(this);
        WatchState = new WatchState(this);
        ChaseState = new ChaseState(this);
        SearchState = new SearchState(this);
        ReturnState = new ReturnState(this);
        IncapacitatedState = new IncapacitatedState(this);

        MedicIdleState = new MedicIdleState(this);
        MedicRespondState = new MedicRespondState(this);
        MedicReviveState = new MedicReviveState(this);
    }

    private void Start()
    {
        ReturnToDefaultState();
    }

    private void Update()
    {
        StateMachine.CurrentState?.Execute();

        if (IsIncapacitated)
        {
            return;
        }

        // Active Patrol and Exit guards can report fallen guards.
        if (guardType == GuardType.Medic)
        {
            return;
        }

        reportTimer += Time.deltaTime;

        if (reportTimer >= reportInterval)
        {
            reportTimer = 0f;
            CheckForIncapacitatedGuards();
        }
    }

    private void FixedUpdate()
    {
        if (StateMachine.CurrentState == WatchState)
        {
            WatchState.FixedExecute();
        }
    }

    public void ReturnToDefaultState()
    {
        switch (guardType)
        {
            case GuardType.Patrol:
                StateMachine.ChangeState(PatrolState);
                break;

            case GuardType.Exit:
                StateMachine.ChangeState(WatchState);
                break;

            case GuardType.Medic:
                StateMachine.ChangeState(MedicIdleState);
                break;
        }
    }

    public void Incapacitate()
    {
        if (IsIncapacitated)
        {
            return;
        }

        ReleaseMedicTarget();

        StateMachine.ChangeState(IncapacitatedState);
    }

    public void Revive()
    {
        if (!IsIncapacitated)
        {
            return;
        }

        // Restore perception.
        ContextSensor.enabled = true;

        AgentContext.VisiblePlayer = null;

        // Restore normal movement constraints.
        Rigidbody.constraints =
            RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;

        PathFollower.ClearDestination();
        PathFollower.enabled = true;

        // Return to the correct default state.
        ReturnToDefaultState();

        Debug.Log($"{name} has been revived.");
    }

    public bool ReceiveReport(PatrolGuardContext fallenGuard)
    {
        if (guardType != GuardType.Medic)
        {
            return false;
        }

        if (IsIncapacitated)
        {
            return false;
        }

        if (StateMachine.CurrentState != MedicIdleState)
        {
            return false;
        }

        if (fallenGuard == null ||
            !fallenGuard.IsIncapacitated ||
            fallenGuard == this)
        {
            return false;
        }

        if (fallenGuard.AssignedMedic != null)
        {
            return false;
        }

        MedicTarget = fallenGuard;
        fallenGuard.AssignedMedic = this;

        Debug.Log($"{name} received a medical report.");

        StateMachine.ChangeState(MedicRespondState);

        return true;
    }

    public void ReleaseMedicTarget()
    {
        if (MedicTarget != null &&
            MedicTarget.AssignedMedic == this)
        {
            MedicTarget.AssignedMedic = null;
        }

        MedicTarget = null;
    }

    private void CheckForIncapacitatedGuards()
    {
        Collider[] nearbyColliders =
            Physics.OverlapSphere(
                transform.position,
                reportRadius,
                guardLayer,
                QueryTriggerInteraction.Collide
            );

        foreach (Collider collider in nearbyColliders)
        {
            PatrolGuardContext fallenGuard =
                collider.GetComponentInParent<PatrolGuardContext>();

            if (fallenGuard == null || fallenGuard == this)
            {
                continue;
            }

            if (!fallenGuard.IsIncapacitated)
            {
                continue;
            }

            if (fallenGuard.AssignedMedic != null)
            {
                continue;
            }

            if (!CanSeeFallenGuard(fallenGuard))
            {
                continue;
            }

            ReportFallenGuard(fallenGuard);
        }
    }

    private bool CanSeeFallenGuard(
        PatrolGuardContext fallenGuard)
    {
        Vector3 direction =
            fallenGuard.transform.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            float angle = Vector3.Angle(
                transform.forward,
                direction
            );

            if (angle > reportFieldOfView * 0.5f)
            {
                return false;
            }
        }

        Vector3 origin =
            transform.position + Vector3.up * reportEyeHeight;

        Vector3 target =
            fallenGuard.transform.position +
            Vector3.up * reportEyeHeight;

        return !Physics.Linecast(
            origin,
            target,
            reportBlockingMask,
            QueryTriggerInteraction.Ignore
        );
    }

    private void ReportFallenGuard(
        PatrolGuardContext fallenGuard)
    {
        PatrolGuardContext closestMedic = null;
        float closestDistance = float.MaxValue;

        foreach (PatrolGuardContext guard in allGuards)
        {
            if (guard == null ||
                !guard.isActiveAndEnabled ||
                guard.guardType != GuardType.Medic ||
                guard.IsIncapacitated ||
                guard.StateMachine.CurrentState != guard.MedicIdleState)
            {
                continue;
            }

            float distance = Vector3.Distance(
                guard.transform.position,
                fallenGuard.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestMedic = guard;
            }
        }

        if (closestMedic != null)
        {
            closestMedic.ReceiveReport(fallenGuard);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, reportRadius);
    }
}