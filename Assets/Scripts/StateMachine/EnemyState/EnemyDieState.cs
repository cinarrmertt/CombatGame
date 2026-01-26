using UnityEngine;

public class EnemyDieState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.SetDebugState(EnemyState.Die);
        
        enemy.isDead = true;
        
        enemy.GetComponent<Collider>().enabled = false;
        
        if (enemy.enemyWeapon != null) 
        {
            enemy.enemyWeapon.enabled = false;
        }
        
        if (enemy.rangeIndicator != null) 
            enemy.rangeIndicator.SetActive(false);
        
        enemy.agent.isStopped = true; 
        enemy.agent.enabled = false; 
        
        enemy.animator.SetTrigger("Die");
        
        Collider col = enemy.GetComponent<Collider>();
        if (col != null) col.enabled = false;
        
        enemy.EndEnemyAttack();
        enemy.animator.ResetTrigger("Attack");
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
    }
}