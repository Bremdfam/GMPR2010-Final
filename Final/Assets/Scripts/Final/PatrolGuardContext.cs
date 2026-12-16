using UnityEngine;

[RequireComponent(typeof(PathFollower))]
public class PatrolGuardContext : MonoBehaviour
{
    [Header("Patrol Route")]
    [SerializeField] private Transform[] patrolPoints;

    public GuardAIStateMachine StateMachine { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public SearchState SearchState { get; private set; }
    public IncapacitatedState IncapacitatedState { get; private set; }

    public PathFollower PathFollower { get; private set; }

    public Transform[] PatrolPoints
    {
        get { return patrolPoints; }
    }

    public AgentContext AgentContext { get; private set; }

    public bool IsIncapacitated
    {
        get
        {
            return StateMachine.CurrentState == IncapacitatedState;
        }
    }


    private void Awake()
    {
        PathFollower = GetComponent<PathFollower>();
        AgentContext = GetComponent<AgentContext>();

        StateMachine = new GuardAIStateMachine();

        PatrolState = new PatrolState(this);
        ChaseState = new ChaseState(this);
        SearchState = new SearchState(this);
        IncapacitatedState = new IncapacitatedState(this);
    }

    private void Start()
    {
        StateMachine.ChangeState(PatrolState);
    }

    private void Update()
    {
        StateMachine.CurrentState?.Execute();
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