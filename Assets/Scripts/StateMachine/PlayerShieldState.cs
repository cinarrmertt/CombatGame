using UnityEngine;

public class PlayerShieldState : PlayerBaseState
{
    private float _shieldWalkSpeed = 2.5f;
    private float _shieldRotationSpeed = 12f; 

    public override void EnterState(PlayerStateManager player)
    {
        player.animator.SetBool("isShielding", true);
        player.SetDebugState(PlayerStateEnum.Shield); 
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (!player.input.shieldPressed)
        {
            player.SwitchState(player.input.moveInput.magnitude > 0.1f ? player.WalkState : player.IdleState);
            return;
        }
        
        Vector3 moveDirection = player.GetMovementDirection();
        Vector3 targetDirection;

        if (moveDirection.magnitude > 0.1f)
        {
            targetDirection = moveDirection;
        }
        else
        {
            targetDirection = player.mainCamera.transform.forward;
            targetDirection.y = 0;
        }
        
        if (targetDirection != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(targetDirection);
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation, 
                targetRot, 
                _shieldRotationSpeed * Time.deltaTime
            );
        }
        
        player.controller.Move(moveDirection * _shieldWalkSpeed * Time.deltaTime);
        
        player.controller.Move(Vector3.down * 0.1f);
        
        if (player.input.attackPressed) player.SwitchState(player.AttackState);
    }

    public override void ExitState(PlayerStateManager player)
    {
        player.animator.SetBool("isShielding", false);
    }
}