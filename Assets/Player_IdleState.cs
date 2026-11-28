using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PlayerIdle_state : Player_groundState
{
    public PlayerIdle_state(StateMechine stateMachine, string stateName, Player player) : base(stateMachine, stateName, player)
    {
    }

    public override void update()
    {
        base.update();

        if (player.movementInput.x != 0)
        {
            stateMachine.changeState(player.moveState);
        }
    }

    
}
 