using UnityEngine;

public class PlayerAttackState : PlayerBaseState
{
    private float _attackTimer;
    private Quaternion _targetRotation; 
    public float attackDuration = 0.8f;
    public float attackRotationSpeed = 12f;

    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Attack);
        
        Vector3 initialDirection;
        if (player.input.moveInput.magnitude > 0.1f)
        {
            initialDirection = player.GetMovementDirection();
        }
        else
        {
            initialDirection = player.mainCamera.transform.forward;
            initialDirection.y = 0;
        }

        if (initialDirection != Vector3.zero)
            _targetRotation = Quaternion.LookRotation(initialDirection);
        else
            _targetRotation = player.transform.rotation;
        
     
        if (player.currentActiveWeapon == PlayerStateManager.ActiveWeapon.Sword)
        {
            player.animator.CrossFade("Attack",0.1f);
           
        }
        
        else if (player.currentActiveWeapon == PlayerStateManager.ActiveWeapon.Bow) 
        {
            player.animator.SetTrigger("BowAttack");
        }
        
        _attackTimer = 0;
        player.input.UseAttackInput();
        
        if (player.stats.currentStamina < 20f) 
        {
            player.SwitchState(player.IdleState);
            return;
        }

        player.stats.UseStamina(15f);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        _attackTimer += Time.deltaTime;
        
        Vector3 moveDirection = player.GetMovementDirection();
        
        if (moveDirection != Vector3.zero)
        {
            _targetRotation = Quaternion.LookRotation(moveDirection);
            
            player.controller.Move(moveDirection * player.walkSpeed * Time.deltaTime);
        }
        
        player.transform.rotation = Quaternion.Slerp(
            player.transform.rotation, 
            _targetRotation, 
            attackRotationSpeed * Time.deltaTime
        );
        
        if (_attackTimer >= attackDuration)
        {
            player.SwitchState(player.input.moveInput.magnitude > 0.1f ? player.WalkState : player.IdleState);
        }
    }

    public override void ExitState(PlayerStateManager player) { }
}