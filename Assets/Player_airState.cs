using Unity.VisualScripting;
using UnityEngine;

public class Player_airState : EntityState
{
    public Player_airState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void update()
    {

        base.update();

        if (playerInputSet.Player.attack.WasPressedThisFrame())
        {
            stateMachine.changeState(player.jumpAttackState);
 
        }

        if (player.movementInput.x != 0)
        {
            player.setVelocity(player.movementInput.x * (player.moveSpeed * player.inMoveAirMultiplier), rb.linearVelocity.y);
        }

        if (player.isFacingWall)
        {
            stateMachine.changeState(player.wallSlideState);
        }


    }

}
