using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public enum EnemyState
{
    Idle,
    Run,
    Attack,
    Die
}
public class EnemyStateManager : MonoBehaviour, IDamageable
{
    [Header("References")]
    public EnemyBaseState currentState;
    public EnemyWeaponSphereCast enemyWeapon; 
    
    [Header("Debug")] 
    public EnemyState currentEnemyState;
    public EnemyIdleState IdleState = new EnemyIdleState();
    public EnemyRunState RunState = new EnemyRunState();
    public EnemyAttackState AttackState = new EnemyAttackState();
    public EnemyDieState DieState = new EnemyDieState(); 

    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isDead = false;

    [Header("Detection Settings")]
    public float detectionRange = 10f;
    public float attackRange = 1.5f;

    [HideInInspector] public Transform player;
    [HideInInspector] public Animator animator;
    [HideInInspector] public NavMeshAgent agent;
    
    private Vector3 _impactVelocity;
    private float _damping = 5f;
    
    [Header("Visuals")]
    public GameObject rangeIndicator; 
    public bool showRangeAlways = true;

    [Header("UI References")]
    public GameObject healthBarCanvas; 
    public Image healthFillImage;      
    public float displayTime = 2f;     
    
    private Coroutine hideCoroutine;
    
    void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player").transform;
    }

    void Start()
    {
        healthBarCanvas.SetActive(false);
        
        if (rangeIndicator != null)
        {
            rangeIndicator.SetActive(showRangeAlways);
            
            float scale = attackRange; 
            rangeIndicator.transform.localScale = new Vector3(scale, 1f, scale);
        }
        
        SwitchState(IdleState);
    }

    void Update()
    {
        if (isDead) return;

        currentState.UpdateState(this);
        
        if (agent != null && animator != null)
        {
            float speed = agent.velocity.magnitude / agent.speed;
            animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime);
        }
        
        if (_impactVelocity.magnitude > 0.2f)
        {
            agent.Move(_impactVelocity * Time.deltaTime);
        }
        _impactVelocity = Vector3.Lerp(_impactVelocity, Vector3.zero, _damping * Time.deltaTime);
    }

    public void SwitchState(EnemyBaseState state)
    {
        if (isDead) return;
        currentState = state;
        state.EnterState(this);
    }
    
    public void TakeDamage(float damageAmount, float knockbackForce, Vector3 hitPosition)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        UpdateHealthBar();
        healthBarCanvas.SetActive(true);
    
        animator.SetTrigger("GetHit");
    
        Vector3 knockbackDir = (transform.position - hitPosition).normalized; 
        knockbackDir.y = 0;
        _impactVelocity = knockbackDir * knockbackForce;
    
        if (currentHealth <= 0)
        { 
            SwitchState(DieState);
            Destroy(gameObject,1.25f);
        } 
    }

    void UpdateHealthBar()
    {
        healthFillImage.fillAmount = currentHealth / maxHealth;
    }

    IEnumerator HideBarAfterDelay()
    {
        yield return new WaitForSeconds(displayTime);
        healthBarCanvas.SetActive(false);
    }

    void LateUpdate()
    {
        if (healthBarCanvas.activeSelf)
        {
            healthBarCanvas.transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                Camera.main.transform.rotation * Vector3.up);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    public void SetDebugState(EnemyState newState)
    {
        currentEnemyState = newState;
    }
    
    public void StartEnemyAttack() 
    {
        if (enemyWeapon != null) enemyWeapon.StartCast();
    }

    public void EndEnemyAttack() 
    {
        if (enemyWeapon != null) enemyWeapon.StopCast();
    }
}