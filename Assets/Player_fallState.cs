using UnityEngine;

public class Player_fallState : Player_airState
{
    public Player_fallState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void update()
    {
        base.update();


        if (player.isGrounded)
        {
            stateMachine.changeState(player.idleState);
        }
    }
}
