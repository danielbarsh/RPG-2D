using UnityEngine;

public class Player_wallSlideState : EntityState
{
    public Player_wallSlideState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    void Start()
    {
        
    }

    public override void update()
    {
        base.update();

        if (player.inputSet.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.changeState(player.wallJumpState);
        }

        if (playerInputSet.Player.attack.WasPressedThisFrame())
        {
            player.setVelocity(player.jumpAttackVelocity.x * -player.faceingDirection, player.jumpAttackVelocity.y);
            player.flip();
            stateMachine.changeState(player.jumpAttackState);
        }

        if (player.isFacingWall == false)
        {
            stateMachine.changeState(player.fallState);
        }

        if(player.isGrounded)
        {
            stateMachine.changeState(player.idleState);
            player.flip();
        }

        handleWallSlide();

    }   
    
    private void handleWallSlide()
    {
        if (player.movementInput.y < 0)
        {
            player.setVelocity(rb.linearVelocityX,rb.linearVelocityY);
        }
        else
        {
            player.setVelocity(rb.linearVelocityX, rb.linearVelocityY * player.wallSlideSlowMultiplier);
        }
    }


}
