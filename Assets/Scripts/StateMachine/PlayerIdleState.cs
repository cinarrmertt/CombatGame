public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Idle);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (player.input.moveInput.magnitude > 0.1f)
            player.SwitchState(player.WalkState);
        
        if (player.input.jumpPressed && player.controller.isGrounded)
            player.SwitchState(player.JumpState);
    }

    public override void ExitState(PlayerStateManager player) { }
}