using UnityEngine;

public class StateMechine 
{

    public EntityState currentState { get; private set; }

    public void Initialize(EntityState startingState)
    {
        currentState = startingState;
        currentState.enter();
    }

    
    public void changeState(EntityState newState)
    {
        currentState.exit();
        currentState = newState;
        currentState.enter();
    }

    public void UpdateActiveState()
    {
        currentState.update();
    }
}
