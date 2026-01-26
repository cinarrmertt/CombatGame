using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum PlayerStateEnum
{
    Idle,
    Walk,
    Sprint,
    Jump,
    Attack,
    Shield,
    Die,
    Dash,
    Aim,
}
public class PlayerStateManager : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField] private PlayerStateEnum currentEnumState; //güncel state debug için 
    
    [Header("States")]
    public PlayerBaseState currentState; //base state referansı
    
    public PlayerIdleState IdleState = new PlayerIdleState();
    public PlayerWalkState WalkState = new PlayerWalkState();
    public PlayerSprintState SprintState = new PlayerSprintState();
    public PlayerJumpState JumpState = new PlayerJumpState();
    public PlayerAttackState AttackState = new PlayerAttackState();
    public PlayerShieldState ShieldState = new PlayerShieldState();
    public PlayerDieState DieState = new PlayerDieState();
    public PlayerDashState  DashState = new PlayerDashState();
    public PlayerAimState AimState = new PlayerAimState();
    
    public bool isDead = false;
    
    [Header("References")]
    [HideInInspector] public CharacterController controller;
    [HideInInspector] public PlayerLocomotionInput input;
    [HideInInspector] public Camera mainCamera;
    [HideInInspector] public Animator animator;
    [HideInInspector] public PlayerStats stats;
    public WeaponSphereCast weaponSphereCast;
    public GameObject crosshair;

    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float rotationSpeed = 10f;
    public float jumpHeight = 1.5f;
    public float gravityMultiplier = 2.5f;

    [Header("Ground Check Settings")]
    public bool isGrounded; 
    public float groundCheckRadius = 0.3f; 
    public Vector3 groundCheckOffset = new Vector3(0, 0.1f, 0);
    public LayerMask groundMask; 
    
    public Vector3 verticalVelocity;
    public readonly float gravity = -9.81f;
    
    [Header("Knockback Settings")]
    private Vector3 _impactVelocity;
    private float _damping = 5f;
    
    [Header("Equipment States")]
    public bool hasSword = true;  
    public bool hasBow = false;   
    public bool hasShield = false; 

    [Header("Equipment Objects")]
    public GameObject swordModel;
    public GameObject bowModel;
    public GameObject shieldModel;
    public GameObject arrowPrefab;
    
    public enum ActiveWeapon { None, Sword, Bow }
    public ActiveWeapon currentActiveWeapon = ActiveWeapon.Sword;
    
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerLocomotionInput>();
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();
        stats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        currentState = IdleState;
        currentState.EnterState(this);
        currentActiveWeapon = ActiveWeapon.Sword;

        hasSword = true;
        hasShield = true;
        
        crosshair.SetActive(false);
    }

    private void Update()
    {
        if (isDead) return; 

        currentState.UpdateState(this);
        
        if (_impactVelocity.magnitude > 0.2f)
        {
            controller.Move(_impactVelocity * Time.deltaTime);
        }
        _impactVelocity = Vector3.Lerp(_impactVelocity, Vector3.zero, _damping * Time.deltaTime);
        
        CheckGround();
        ApplyGravity(); 
        HandleAnimations();
        HandleEquipmentInput();
    }
    
    private void HandleAnimations()
    {
        float targetSpeed = 0f;
        
        if (input.moveInput.magnitude > 0.1f)
        {
            if (currentState == SprintState)
            {
                targetSpeed = 1.0f; 
            }
            else
            {
                targetSpeed = 0.5f; 
            }
        }
        else
        {
            targetSpeed = 0f; 
        }
        
        animator.SetFloat("Speed", targetSpeed, 0.1f, Time.deltaTime);
        animator.SetBool("isGrounded", isGrounded);
    }

    public void SwitchState(PlayerBaseState state)
    {
        currentState.ExitState(this);
        currentState = state;
        state.EnterState(this);
    }
    
    private void CheckGround()
    {
        isGrounded = Physics.CheckSphere(transform.position + groundCheckOffset, groundCheckRadius, groundMask);
    }

    private void ApplyGravity()
    {
        if (isGrounded && verticalVelocity.y < 0)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * gravityMultiplier * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position + groundCheckOffset, groundCheckRadius);
    }
    
    public Vector3 GetMovementDirection()
    {
        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;
        forward.y = 0; 
        right.y = 0;
        return (forward * input.moveInput.y + right * input.moveInput.x).normalized;
    }
    
    public void SetDebugState(PlayerStateEnum newState)
    {
        currentEnumState = newState;
    }
    
    public void StartAttack() 
    { 
        weaponSphereCast.StartCast();
    }

    public void EndAttack() 
    {
        weaponSphereCast.StopCast();
    }
    
    public void ExecuteArrowFire()
    {
        // Eğer şu an AimState içindeysek, o state'in içindeki asıl ateş etme kodunu çalıştır
        if (currentState is PlayerAimState aimState)
        {
            aimState.FirePhysicalArrow(this);
        }
    }
    
    public void ApplyKnockback(Vector3 direction, float force)
    {
        _impactVelocity = direction * force;
    }
    
    public void SwitchWeapon(ActiveWeapon targetWeapon)
    {
        if (currentActiveWeapon == targetWeapon) return;

        StartCoroutine(SwitchWeaponRoutine(targetWeapon));
    }

    IEnumerator SwitchWeaponRoutine(ActiveWeapon targetWeapon)
    {
        yield return new WaitForSeconds(0.15f);
        
        currentActiveWeapon = targetWeapon;
        UpdateEquipmentVisuals();
        
        string targetAnimState = (targetWeapon == ActiveWeapon.Bow) ? "Bow_Locomotion" : "Sword_Locomotion";
        
        animator.CrossFade(targetAnimState, 0.25f);
    }
    
    void HandleEquipmentInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EquipSword();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EquipBow();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ToggleShield();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            UseHealthPotion();
        }
    }

    void EquipSword()
    { 
        currentActiveWeapon = ActiveWeapon.Sword;
        
        hasSword = true;   
        hasBow = false;    
    
        UpdateEquipmentVisuals();
    }

    void EquipBow()
    {
        currentActiveWeapon = ActiveWeapon.Bow;
        
        hasBow = true;     
        hasSword = false;  
        hasShield = false;

        UpdateEquipmentVisuals();
    }

    void ToggleShield()
    {
        if (currentActiveWeapon == ActiveWeapon.Bow)
        {
            currentActiveWeapon = ActiveWeapon.Sword;
            hasBow = false;     
            hasSword = true;    
            hasShield = true;   
        }
        else 
        {
            hasShield = !hasShield; 
        }
        
        UpdateEquipmentVisuals();
    }

    void UseHealthPotion()
    {
        stats.Heal(25f);
    }
    
    public void UpdateEquipmentVisuals()
    {
        if (swordModel != null) swordModel.SetActive(currentActiveWeapon == ActiveWeapon.Sword);
        if (bowModel != null) bowModel.SetActive(currentActiveWeapon == ActiveWeapon.Bow);
        if (shieldModel != null) shieldModel.SetActive(hasShield);
        
        animator.SetInteger("WeaponType", (int)currentActiveWeapon - 1);
        animator.SetBool("isShielding", hasShield);
    }
}