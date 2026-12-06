using UnityEngine;

public abstract class EntityState 
{
    protected StateMechine stateMachine;
    protected string stateBoolName;
    protected Player player;
    protected Rigidbody2D rb;
    protected PlayerInputSet playerInputSet;
    protected float stateTimer;
    protected bool triggerCalled;
    protected Animator anim;

    public EntityState(StateMechine stateMachine, string stateBoolName, Player player)
    {
        this.stateMachine = stateMachine;
        this.stateBoolName = stateBoolName;
        this.player = player;
        this.anim = player.anim;
        this.rb = player.rb;
        this.playerInputSet = player.inputSet;
       
    }

    public virtual void Enter() { 
        anim.SetBool(stateBoolName, true);
        triggerCalled = false;
    }

    public virtual void update()
    {
        stateTimer -= Time.deltaTime;

        anim.SetFloat("yVelocity", rb.linearVelocityY);

        if (playerInputSet.Player.dash.WasPressedThisFrame() && canDash())
        {
            stateMachine.changeState(player.dashState);
        }
    }

    public void callAnimationTrigger()
    {
        triggerCalled = true;
    }

    public virtual void Exit()
    {

        anim.SetBool(stateBoolName, false);

    }

    private bool canDash()
    {
        if (player.isFacingWall || stateMachine.currentState == player.dashState )
            return false;

        return true;
    }
}
