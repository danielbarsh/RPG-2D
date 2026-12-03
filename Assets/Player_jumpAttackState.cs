using UnityEngine;

public class Player_jumpAttackState : EntityState
{
    private bool touchedGround;
    public Player_jumpAttackState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        touchedGround = false;

        player.setVelocity(player.jumpAttackVelocity.x * player.faceingDirection, player.jumpAttackVelocity.y);
    }
    public override void update()
    {
        base.update();

        if (player.isGrounded && touchedGround == false)
        {
            touchedGround = true;
            anim.SetTrigger("jumpAttackTrigger");
            player.setVelocity(0, rb.linearVelocityY);
        }

        if (triggerCalled && player.isGrounded)
            stateMachine.changeState(player.idleState);
    }
}
