using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        player.verticalVelocity.y = Mathf.Sqrt(player.jumpHeight * -2f * player.gravity);
        player.SetDebugState(PlayerStateEnum.Jump);
        
        player.animator.SetTrigger("Jump");
    }

    public override void UpdateState(PlayerStateManager player)
    {
        Vector3 moveDirection = player.GetMovementDirection();
        player.controller.Move(moveDirection * player.walkSpeed * Time.deltaTime);

        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRot, player.rotationSpeed * Time.deltaTime);
        }
        
        if (player.isGrounded && player.verticalVelocity.y < 0)
        {
            if (player.input.moveInput.magnitude > 0.1f)
                player.SwitchState(player.input.isSprinting ? player.SprintState : player.WalkState);
            else
                player.SwitchState(player.IdleState);
        }
    }

    public override void ExitState(PlayerStateManager player) { }
}