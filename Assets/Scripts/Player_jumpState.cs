using UnityEngine;

public class Player_jumpState : Player_airState
{
    public Player_jumpState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.setVelocity(rb.linearVelocityX, player.JumpForce);
        
    }

    public override void update()
    {
        base.update();


        if (rb.linearVelocityY < 0 && stateMachine.currentState != player.jumpAttackState)
        {
            stateMachine.changeState(player.fallState);
        }
    }
}
