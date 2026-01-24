using UnityEngine;

public class PlayerWalkState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Walk);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        Vector3 moveDirection = CalculateMoveDirection(player);
        player.controller.Move(moveDirection * player.walkSpeed * Time.deltaTime);
        
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRot, player.rotationSpeed * Time.deltaTime);
        }
        
        if (player.input.moveInput.magnitude < 0.1f) player.SwitchState(player.IdleState);
        if (player.input.isSprinting && player.stats.currentStamina > 10f) 
        {
            player.SwitchState(player.SprintState);
        }
        if (player.input.jumpPressed) player.SwitchState(player.JumpState);
        if (player.input.attackPressed && player.stats.currentStamina > 20f)
        {
            player.SwitchState(player.AttackState);
        }
        if (player.input.shieldPressed && player.hasShield)
        {
            player.SwitchState(player.ShieldState);
        }
        if (player.input.dashPressed && player.stats.currentStamina > 10f)
        {
            player.SwitchState(player.DashState);
        }
        if (player.input.shieldPressed && player.currentActiveWeapon == PlayerStateManager.ActiveWeapon.Bow)
        {
            player.SwitchState(player.AimState);
        }
    }

    private Vector3 CalculateMoveDirection(PlayerStateManager player)
    {
        Vector3 forward = player.mainCamera.transform.forward;
        Vector3 right = player.mainCamera.transform.right;
        forward.y = 0; right.y = 0;
        return (forward * player.input.moveInput.y + right * player.input.moveInput.x).normalized;
    }

    public override void ExitState(PlayerStateManager player) { }
}