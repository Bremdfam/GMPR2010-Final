/*
 * PROVIDED FILE
 *
 * Base class for the Player 2 finite state machine.
 */
public abstract class AIState
{
    protected AIPlayerContext context;

    public AIState(AIPlayerContext context)
    {
        this.context = context;
    }

    public abstract string StateName { get; }

    public virtual void Enter()
    {
        UnityEngine.Debug.Log($"AI entered {StateName}.");
    }

    public abstract void ExecuteTurn();

    public virtual void Exit()
    {
        UnityEngine.Debug.Log($"AI exited {StateName}.");
    }
}
