using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour,IDamageable
{
    [Header("References")]
    private PlayerStateManager player;
    
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;
    public Image healthBarImage;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaRegenRate = 15f;
    public Image staminaBarImage;

    private float _regenTimer;
    private const float RegenDelay = 1.5f; 

    private void Awake()
    {
        player = GetComponent<PlayerStateManager>();
        
        currentHealth = maxHealth;
        currentStamina = maxStamina;
    }

    private void Update()
    {
        if (_regenTimer > 0)
        {
            _regenTimer -= Time.deltaTime;
        }
        else
        {
            RegenerateStamina();
        }

        UpdateUI();
    }

    private void RegenerateStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
    }

    public void UseStamina(float amount)
    {
        currentStamina -= amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        
        _regenTimer = RegenDelay; 
    }

    public void TakeDamage(float damageAmount, float knockbackForce, Vector3 hitPosition)
    {
        if (player.isDead) return;

        currentHealth -= damageAmount;
        UpdateUI();

        if (currentHealth <= 0)
        {
            Debug.Log("Karakter öldü, State değişiyor!"); 
            player.SwitchState(player.DieState);
        }
        else
        {
            player.animator.SetTrigger("GetHit"); 
        }
    }

    public void PlayerDie()
    {
        Debug.Log("Karakter Öldü! Sahne Yeniden Başlatılıyor...");
        Destroy(gameObject,1.25f);
    }
    
    private void UpdateUI()
    {
        if (healthBarImage != null)
            healthBarImage.fillAmount = currentHealth / maxHealth;

        if (staminaBarImage != null)
            staminaBarImage.fillAmount = currentStamina / maxStamina;
    }
}