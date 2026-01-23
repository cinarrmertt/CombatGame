using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    private float _rotationSpeed = 5f;

    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.SetDebugState(EnemyState.Attack);
        enemy.agent.isStopped = true;
        enemy.animator.SetTrigger("Attack");
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        float distance = Vector3.Distance(enemy.transform.position, enemy.player.position);

        Vector3 direction = (enemy.player.position - enemy.transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        if (distance <= enemy.attackRange)
        {
            if (!enemy.animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                enemy.animator.SetTrigger("Attack");
            }
        }
        else
        {
            enemy.SwitchState(enemy.RunState);
        }
    }
}