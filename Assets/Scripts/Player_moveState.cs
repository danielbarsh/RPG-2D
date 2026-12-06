using UnityEngine;

public class Player_moveState : Player_groundState
{
    public Player_moveState(StateMechine stateMachine, string stateName, Player player) : base(stateMachine, stateName, player)
    {
    }

    public override void update()
    {
        base.update();


        player.setVelocity(player.movementInput.x * player.moveSpeed, rb.linearVelocityY);

        if (player.movementInput.x == 0 || player.isFacingWall)
        {
            stateMachine.changeState(player.idleState);
        }
    }
}
