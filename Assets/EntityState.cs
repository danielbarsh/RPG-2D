using UnityEngine;

public abstract class EntityState 
{
    protected StateMechine stateMachine;
    protected string stateName;
    protected Player player;

    public EntityState(StateMechine stateMachine, string stateName, Player player)
    {
        this.stateMachine = stateMachine;
        this.stateName = stateName;
        this.player = player;
    }

    public virtual void enter() { 
        //every time state will be changed enter will be called
        Debug.Log("Entering state: " + stateName);
    }

    public virtual void update()
    {
        //the logic of the states
        Debug.Log("Updating state: " + stateName);
    }

    public virtual void exit()
    {

        //every time state will be changed exit will be called
        Debug.Log("Exiting state: " + stateName);

    }
}
