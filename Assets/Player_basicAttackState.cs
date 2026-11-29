using UnityEngine;

public class Player_basicAttackState : EntityState
{

    private float attackVelocityTimer;

    public float lastTimeAttacked;

    private Vector2 attackVelocity;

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

        lastTimeAttacked = Time.time;
    }
    private void handleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime;

        if(attackVelocityTimer < 0) 
            player.setVelocity(0,rb.linearVelocityY);
    }

    private void applyAttackVelocity()
    {
        attackVelocity = player.AttackVelocity[comboIndex - 1];
        attackVelocityTimer = player.AttackVelocityDuaration;
        player.setVelocity(attackVelocity.x * player.faceingDirection, attackVelocity.y);
    }

    private void resetComboIndexIfNeeded()
    {

        
        if (comboIndex > comboLimit || Time.time > lastTimeAttacked + player.ComboResetTime)
            comboIndex = FIRST_COMBO_INDEX;
    }
}
