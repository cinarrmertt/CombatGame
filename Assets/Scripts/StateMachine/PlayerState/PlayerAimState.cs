using UnityEngine;

public class PlayerAimState : PlayerBaseState
{
    private float _aimWalkSpeed = 2.5f;
    private float _aimRotationSpeed = 15f;

    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Aim); 
        player.animator.SetBool("isAiming", true);
        
        if (player.crosshair != null) 
            player.crosshair.SetActive(true);
        player.mainCamera.GetComponent<CameraController>().SetAimView(true);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (!player.input.shieldPressed || player.currentActiveWeapon != PlayerStateManager.ActiveWeapon.Bow)
        {
            player.SwitchState(player.IdleState);
            return;
        }
        
        Vector3 camForward = player.mainCamera.transform.forward;
        camForward.y = 0;
        if (camForward != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(camForward);
            player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRot, _aimRotationSpeed * Time.deltaTime);
        }
        
        Vector3 moveDir = player.GetMovementDirection();
        player.controller.Move(moveDir * _aimWalkSpeed * Time.deltaTime);
        player.controller.Move(Vector3.down * 9.81f * Time.deltaTime); 
        
        player.animator.SetFloat("InputX", player.input.moveInput.x, 0.1f, Time.deltaTime);
        player.animator.SetFloat("InputY", player.input.moveInput.y, 0.1f, Time.deltaTime);
        
        if (player.input.attackPressed)
        {
            FireArrow(player);
            player.input.UseAttackInput();
        }
    }

    private void FireArrow(PlayerStateManager player)
    {
        player.animator.SetTrigger("FireArrow");
        
        Ray ray = player.mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;
        
        if (Physics.Raycast(ray, out hit, 1000f))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(1000f);
        }
        
        Vector3 spawnPos = player.transform.position + Vector3.up * 1.5f + player.transform.forward * 0.5f;
        
        Vector3 aimDirection = (targetPoint - spawnPos).normalized;
        
        if (player.arrowPrefab != null)
        {
            GameObject arrow = Object.Instantiate(player.arrowPrefab, spawnPos, 
                Quaternion.LookRotation(aimDirection) * Quaternion.Euler(0, 180, 0));
        }
    }
    
    public override void ExitState(PlayerStateManager player)
    {
        player.animator.SetBool("isAiming", false);
        player.animator.SetFloat("InputX", 0);
        player.animator.SetFloat("InputY", 0);
        
        if (player.crosshair != null) 
            player.crosshair.SetActive(false);
        player.mainCamera.GetComponent<CameraController>().SetAimView(false);
    }
}