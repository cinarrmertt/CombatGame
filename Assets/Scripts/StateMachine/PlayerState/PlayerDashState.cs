using UnityEngine;

public class PlayerDashState : PlayerBaseState
{
    private float _dashTimer;
    public float dashForce = 7.5f;
    public float dashDuration = .86f; 

    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Dash);
        _dashTimer = dashDuration;
        
        player.animator.SetBool("Dash",true);
        
        player.animator.SetFloat("Speed", 0);

        player.stats.UseStamina(10f);
        player.input.UseDashInput();
    }

    public override void UpdateState(PlayerStateManager player)
    {
        _dashTimer -= Time.deltaTime;
        
        player.controller.Move(player.transform.forward * dashForce * Time.deltaTime);
        
        if (_dashTimer <= 0)
        {
            player.SwitchState(player.WalkState);
        }
    }

    public override void ExitState(PlayerStateManager player)
    {
        player.animator.SetBool("Dash", false);
    }
}