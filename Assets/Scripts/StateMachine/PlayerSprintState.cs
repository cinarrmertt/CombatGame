using UnityEngine;

public class PlayerSprintState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Sprint);
    }

    public override void UpdateState(PlayerStateManager player)
    {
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
        
        if (player.input.attackPressed)
        {
            player.SwitchState(player.AttackState);
        }
        if (player.input.shieldPressed)
        {
            player.SwitchState(player.ShieldState);
        }
    }

    public override void ExitState(PlayerStateManager player) { }
}