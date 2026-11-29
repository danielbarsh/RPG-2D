using UnityEngine;

public class Player_basicAttackState : EntityState
{

    private float attackVelocityTimer;

    private const int FIRST_COMBO_INDEX = 1; // initilazing the first combo seq
    private int comboIndex = 1;
    private int comboLimit = 3;
    public Player_basicAttackState(StateMechine stateMachine, string stateBoolName, Player player) : base(stateMachine, stateBoolName, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        resetComboIndexIfNeeded();

        applyAttackVelocity();
        player.anim.SetInteger("basicAttackIndex", comboIndex);

    }

    public override void update()
    {
        base.update();

        handleAttackVelocity();

        if (triggerCalled)
        {
            stateMachine.changeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        comboIndex++;
    }
    private void handleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime;

        if(attackVelocityTimer < 0) 
            player.setVelocity(0,rb.linearVelocityY);
    }

    private void applyAttackVelocity()
    {
        attackVelocityTimer = player.AttackVelocityDuaration;
        player.setVelocity(player.AttackVelocity.x * player.faceingDirection, player.AttackVelocity.y);
    }

    private void resetComboIndexIfNeeded()
    {
        if (comboIndex > comboLimit)
            comboIndex = FIRST_COMBO_INDEX;
    }
}
