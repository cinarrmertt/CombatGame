using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLocomotionInput : MonoBehaviour,PlayerControls.IPlayerMapActions
{
    public PlayerControls playerControls { get;private set; }
    public Vector2 moveInput { get; private set; }
    public Vector2 lookInput { get; private set; }
    public float scrollInput { get; private set; }
    public bool isSprinting { get; private set; }
    public bool jumpPressed { get; private set; }
    public bool attackPressed { get; private set; }
    public bool shieldPressed { get; private set; }
    public bool dashPressed { get; private set; }
    

    private void OnEnable()
    {
        playerControls = new PlayerControls();
        playerControls.Enable();
        
        playerControls.PlayerMap.Enable();
        playerControls.PlayerMap.SetCallbacks(this);
    }

    private void OnDisable()
    {
        playerControls.PlayerMap.Disable();
        playerControls.PlayerMap.RemoveCallbacks(this);
    }
    
    public void UseAttackInput() => attackPressed = false;
    public void UseDashInput() => dashPressed = false;
    
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
       lookInput = context.ReadValue<Vector2>(); 
    }

    public void OnScroll(InputAction.CallbackContext context)
    {
        scrollInput = context.ReadValue<Vector2>().y;
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started) isSprinting = true;
        if (context.canceled) isSprinting = false;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started) jumpPressed = true;
        else if (context.canceled) jumpPressed = false;
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started) attackPressed = true;
        else if (context.canceled) attackPressed = false;
    }

    public void OnShield(InputAction.CallbackContext context)
    {
        shieldPressed = context.ReadValueAsButton();
    }

    public void OnRoll(InputAction.CallbackContext context)
    {
        if (context.started) dashPressed = true;
        else if (context.canceled) dashPressed = false;
    }
}
