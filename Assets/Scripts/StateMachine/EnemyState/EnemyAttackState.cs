using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    private float _attackTimer;

    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.SetDebugState(EnemyState.Attack);
        
        enemy.agent.isStopped = true;
        enemy.animator.SetTrigger("Attack");
        _attackTimer = 1.5f; 
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0)
        {
            float distance = Vector3.Distance(enemy.transform.position, enemy.player.position);
            
            enemy.SwitchState(distance <= enemy.attackRange ? enemy.AttackState : enemy.RunState);
        }
    }
}