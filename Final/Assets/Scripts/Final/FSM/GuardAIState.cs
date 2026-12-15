/*
 * PROVIDED FILE
 *
 * Base class for the finite state machine.
 */

using UnityEngine;

public abstract class GuardAIState
{
    protected PatrolGuardContext context;

    public GuardAIState(PatrolGuardContext context)
    {
        this.context = context;
    }

    public abstract string StateName { get; }

    public virtual void Enter()
    {
        Debug.Log($"AI entered {StateName}.");
    }

    public abstract void Execute();

    public virtual void Exit()
    {
        Debug.Log($"AI exited {StateName}.");
    }
}



