using UnityEngine;

public class Player_dashState : EntityState
{
    private float originalGravity;
    private int dashDir;
    public Player_dashState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();

        originalGravity = rb.gravityScale;
        stateTimer = player.dashDuaration;
        rb.gravityScale = 0;
        dashDir = player.movementInput.x != 0 ? ((int)player.movementInput.x) : player.faceingDirection;

    }

    public override void update()
    {
        base.update();

        cancleDashIfNeeded();

        player.setVelocity(player.dashSpeed * dashDir, 0);

        if (stateTimer < 0)
        {
            if(player.isGrounded)
                stateMachine.changeState(player.idleState);
            else
                stateMachine.changeState(player.fallState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.setVelocity(0, 0);
        rb.gravityScale = originalGravity;
        player.dashCooldownTimer = player.dashCooldown;
    }

    private void cancleDashIfNeeded()
    {
        if (player.isFacingWall)
        {
            if (player.isGrounded)
                stateMachine.changeState(player.idleState);
            else 
                stateMachine.changeState(player.wallSlideState);
        }
    }
}
