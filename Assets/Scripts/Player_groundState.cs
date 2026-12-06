using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Player_groundState : EntityState
{
    public Player_groundState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }


    public override void update()
    {
        base.update();

        if (stateMachine.currentState != this)
            return;

        if (rb.linearVelocityY < 0 && player.isGrounded == false)
        {
            stateMachine.changeState(player.fallState);
        }

        if (player.movementInput.x != 0 && !player.isFacingWall)
        {
            stateMachine.changeState(player.moveState);
        }

        if(player.inputSet.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.changeState(player.jumpState);
        }

        if (playerInputSet.Player.attack.WasPressedThisFrame())
        {
            stateMachine.changeState(player.basicAttackState);
        }
    }
}