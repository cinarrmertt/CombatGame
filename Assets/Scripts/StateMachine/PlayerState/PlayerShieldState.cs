using UnityEngine;

public class PlayerShieldState : PlayerBaseState
{
    private float _shieldWalkSpeed = 2f;
    private float _shieldRotationSpeed = 12f; 

    public override void EnterState(PlayerStateManager player)
    {
        player.animator.SetBool("isShielding", true);
        player.SetDebugState(PlayerStateEnum.Shield); 
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (!player.input.shieldPressed || !player.hasShield)
        {
            player.SwitchState(player.input.moveInput.magnitude > 0.1f ? player.WalkState : player.IdleState);
            return;
        }
        
        Vector3 moveDirection = player.GetMovementDirection();
        
        Vector3 cameraForward = player.mainCamera.transform.forward;
        cameraForward.y = 0; 
        
        if (cameraForward != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(cameraForward);
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation, 
                targetRot, 
                _shieldRotationSpeed * Time.deltaTime
            );
        }
        
        player.controller.Move(moveDirection * _shieldWalkSpeed * Time.deltaTime);
        
        player.controller.Move(Vector3.down * 9.81f * Time.deltaTime);
        
        player.animator.SetFloat("InputX", player.input.moveInput.x, 0.1f, Time.deltaTime);
        player.animator.SetFloat("InputY", player.input.moveInput.y, 0.1f, Time.deltaTime);
        
        if (player.input.attackPressed) player.SwitchState(player.AttackState);
    }

    public override void ExitState(PlayerStateManager player)
    {
        player.animator.SetBool("isShielding", false);
    }
}