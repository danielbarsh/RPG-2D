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

        // if the player is nearby wall and trying to move
        if (player.movementInput.x == player.faceingDirection && player.isFacingWall)
            return;


        base.update();

     

        if (player.movementInput.x != 0 )
        {
            stateMachine.changeState(player.moveState);
        }

  
    }

    
}
 