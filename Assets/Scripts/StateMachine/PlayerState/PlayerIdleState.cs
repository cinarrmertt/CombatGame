using UnityEngine;
using System;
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
        
        if (player.input.attackPressed)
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

    public override void ExitState(PlayerStateManager player) { }
}