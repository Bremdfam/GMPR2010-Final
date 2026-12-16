using UnityEngine;

public enum GuardType
{
    Patrol,
    Exit
}

[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(AgentContext))]
[RequireComponent(typeof(ContextSensor))]
public class PatrolGuardContext : MonoBehaviour
{
    [Header("Guard Type")]
    [SerializeField] private GuardType guardType;

    [Header("Patrol Route")]
    [SerializeField] private Transform[] patrolPoints;

    [Header("Exit Guard")]
    [SerializeField] private Transform guardPost;

    [Header("Watch Settings")]
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float watchDuration = 2f;

    public GuardAIStateMachine StateMachine { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public WatchState WatchState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public ReturnState ReturnState { get; private set; }
    public SearchState SearchState { get; private set; }
    public IncapacitatedState IncapacitatedState { get; private set; }

    public PathFollower PathFollower { get; private set; }
    public AgentContext AgentContext { get; private set; }
    public ContextSensor ContextSensor { get; private set; }
    public Rigidbody Rigidbody { get; private set; }

    public GuardType GuardType => guardType;

    public Transform[] PatrolPoints => patrolPoints;

    public Transform GuardPost => guardPost;

    public float RotationSpeed => rotationSpeed;
    public float WatchDuration => watchDuration;

    public bool IsIncapacitated =>
        StateMachine.CurrentState == IncapacitatedState;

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
        ReturnState = new ReturnState(this);
        SearchState = new SearchState(this);
        IncapacitatedState = new IncapacitatedState(this);
    }

    private void Start()
    {
        if (guardType == GuardType.Patrol)
        {
            StateMachine.ChangeState(PatrolState);
        }
        else
        {
            StateMachine.ChangeState(WatchState);
        }
    }

    private void Update()
    {
        StateMachine.CurrentState?.Execute();
    }

    private void FixedUpdate()
    {
        if (StateMachine.CurrentState == WatchState)
        {
            WatchState.FixedExecute();
        }
    }

    public void Incapacitate()
    {
        if (IsIncapacitated)
        {
            return;
        }

        StateMachine.ChangeState(IncapacitatedState);
    }
}