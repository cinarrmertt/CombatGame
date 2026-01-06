using UnityEngine;

public enum PlayerStateEnum
{
    Idle,
    Walk,
    Sprint,
    Jump,
    Attack,
    Shield,
}
public class PlayerStateManager : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField] private PlayerStateEnum currentEnumState; 
    
    [Header("States")]
    public PlayerBaseState currentState;
    public PlayerIdleState IdleState = new PlayerIdleState();
    public PlayerWalkState WalkState = new PlayerWalkState();
    public PlayerSprintState SprintState = new PlayerSprintState();
    public PlayerJumpState JumpState = new PlayerJumpState();
    public PlayerAttackState AttackState = new PlayerAttackState();
    public PlayerShieldState ShieldState = new PlayerShieldState();
    
    [Header("References")]
    [HideInInspector] public CharacterController controller;
    [HideInInspector] public PlayerLocomotionInput input;
    [HideInInspector] public Camera mainCamera;
    [HideInInspector] public Animator animator;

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

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerLocomotionInput>();
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentState = IdleState;
        currentState.EnterState(this);
    }

    private void Update()
    {
        CheckGround();
        currentState.UpdateState(this); 
        ApplyGravity(); 
        HandleAnimations(); 
    }
    
    private void HandleAnimations()
    {
        float targetSpeed = input.moveInput.magnitude;

        if (currentState == ShieldState)
        {
            targetSpeed = (targetSpeed > 0.1f) ? 0.5f : 0f;
        }
        
        if (currentState == ShieldState && targetSpeed > 0.1f) 
        {
            targetSpeed = 0.5f; 
        }
        else if (targetSpeed > 0.1f)
        {
            targetSpeed = input.isSprinting ? 1.0f : 0.5f;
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
}