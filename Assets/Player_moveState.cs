using UnityEngine;

public class Player_moveState : EntityState
{
    public Player_moveState(StateMechine stateMachine, string stateName, Player player) : base(stateMachine, stateName, player)
    {
    }

    public override void update()
    {
        base.update();

        if (player.movementInput.x == 0)
        {
            stateMachine.changeState(player.idleState);
        }
    }
}
