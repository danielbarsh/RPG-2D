using UnityEngine;

public class StateMechine 
{

    public EntityState currentState { get; private set; }

    public void Initialize(EntityState startingState)
    {
        currentState = startingState;
        currentState.Enter();
    }

    
    public void changeState(EntityState newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void UpdateActiveState()
    {
        currentState.update();
    }
}
