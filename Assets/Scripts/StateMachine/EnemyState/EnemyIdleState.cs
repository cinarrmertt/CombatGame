using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.SetDebugState(EnemyState.Idle);
        
        if(enemy.agent.isOnNavMesh) enemy.agent.isStopped = true;
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        float distance = Vector3.Distance(enemy.transform.position, enemy.player.position);

        if (distance <= enemy.attackRange)
        {
            enemy.SwitchState(enemy.AttackState);
        }
        else if (distance <= enemy.detectionRange)
        {
            enemy.SwitchState(enemy.RunState);
        }
    }
}