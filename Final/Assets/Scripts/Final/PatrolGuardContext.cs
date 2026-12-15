using UnityEngine;

public class PatrolGuardContext : MonoBehaviour
{
    public GuardAIStateMachine StateMachine { get; private set; }

    public PatrolState PatrolState;
    public ChaseState ChaseState;
    public SearchState SearchState;
    public IncapacitatedState IncapacitatedState;

    private void Awake()
    {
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
}
