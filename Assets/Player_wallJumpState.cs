using UnityEngine;

public class Player_wallJumpState : EntityState
{
    public Player_wallJumpState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void Enter()
    {

        base.Enter();
        player.setVelocity(player.wallJumpForce.x * -player.faceingDirection, player.wallJumpForce.y);
        player.flip();



    }

    public override void update()
    {
        base.update();

        if (playerInputSet.Player.attack.WasPressedThisFrame())
        {
            stateMachine.changeState(player.jumpAttackState);
            return;
        }

        if (rb.linearVelocityY < 0)
        {
            stateMachine.changeState(player.fallState);
        }

        if (player.isFacingWall)
        {
            stateMachine.changeState(player.wallSlideState);
        }
    }
}
