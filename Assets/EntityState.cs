using UnityEngine;

public abstract class EntityState 
{
    protected StateMechine stateMachine;
    protected string stateBoolName;
    protected Player player;
    protected Rigidbody2D rb;
    protected PlayerInputSet playerInputSet;

    private Animator anim;

    public EntityState(StateMechine stateMachine, string stateBoolName, Player player)
    {
        this.stateMachine = stateMachine;
        this.stateBoolName = stateBoolName;
        this.player = player;
        this.anim = player.anim;
        this.rb = player.rb;
        this.playerInputSet = player.inputSet;
    }

    public virtual void enter() { 
        anim.SetBool(stateBoolName, true);
    }

    public virtual void update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocityY);
    }

    public virtual void exit()
    {

        anim.SetBool(stateBoolName, false);

    }
}
