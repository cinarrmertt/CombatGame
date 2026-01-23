using UnityEngine;

public class EnemyRunState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.SetDebugState(EnemyState.Run);
        
        if(enemy.agent.isOnNavMesh) enemy.agent.isStopped = false;
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        float distance = Vector3.Distance(enemy.transform.position, enemy.player.position);
        
        if (distance <= enemy.attackRange)
        {
            enemy.SwitchState(enemy.AttackState);
            return;
        }
        
        if (enemy.agent.enabled)
        {
            enemy.agent.isStopped = false;
            enemy.agent.SetDestination(enemy.player.position);
        }
    }
}