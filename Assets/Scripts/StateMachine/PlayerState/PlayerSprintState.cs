using UnityEngine;

public class PlayerSprintState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Sprint);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (player.stats.currentStamina <= 1f)
        {
            player.SwitchState(player.WalkState);
            return;
        }
        
        player.stats.UseStamina(15f * Time.deltaTime);
        
        Vector3 moveDirection = player.GetMovementDirection();
        player.controller.Move(moveDirection * player.sprintSpeed * Time.deltaTime);
        
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRot, player.rotationSpeed * Time.deltaTime);
        }
        
        if (player.input.moveInput.magnitude < 0.1f) 
            player.SwitchState(player.IdleState);
        
        else if (!player.input.isSprinting) 
            player.SwitchState(player.WalkState);

        if (player.input.jumpPressed && player.controller.isGrounded)
            player.SwitchState(player.JumpState);
        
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
    }

    public override void ExitState(PlayerStateManager player) { }
}