using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class PlayerStats : MonoBehaviour, IDamageable
{
    [Header("References")] 
    private PlayerStateManager player;
    public Volume volume;

    [Header("Health")] 
    public float maxHealth = 100f;
    public float currentHealth;
    public Image healthBarImage;
    
    private Vignette _vignette;
    public float maxIntensity = 0.5f; 

    [Header("Stamina")] 
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaRegenRate = 15f;
    public Image staminaBarImage;

    private float _regenTimer;
    private const float RegenDelay = 1.5f;
    
    [Header("VFX Settings")]
    public GameObject bloodVFXPrefab;
    public GameObject healEffectPrefab;


    private void Awake()
    {
        player = GetComponent<PlayerStateManager>();

        currentHealth = maxHealth;
        currentStamina = maxStamina;
        
        if (volume.profile.TryGet(out _vignette))
        {
            _vignette.intensity.value = 0;
        }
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

        if (_vignette ==null || player == null) return;

        float healthPercent = currentHealth / maxHealth;
        float targetIntensity = (1f - healthPercent) * maxIntensity;
        if (healthPercent > 0.4f) targetIntensity = 0;
        _vignette.intensity.value = Mathf.Lerp(_vignette.intensity.value, targetIntensity, Time.deltaTime * 2f);
        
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
    
    public void Heal(float healAmount)
    {
        if (currentHealth >= maxHealth) return;
       
        currentHealth += healAmount;
        
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        if (healthBarImage != null)
        {
            healthBarImage.fillAmount = currentHealth / maxHealth;
        }

        if (healEffectPrefab != null)
        {
            GameObject effect = Instantiate(healEffectPrefab, transform.position, Quaternion.identity);
            effect.transform.SetParent(this.transform);
            Destroy(effect, 1.5f);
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

        if (player.currentState == player.ShieldState)
        {
            Vector3 playerPos = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 enemyHitPos = new Vector3(hitPosition.x, 0, hitPosition.z);
            Vector3 dirToEnemy = (enemyHitPos - playerPos).normalized;
            
            float dotProduct = Vector3.Dot(transform.forward, dirToEnemy);
            
            if (dotProduct > -0.9f) 
            {
                player.animator.SetTrigger("BlockHit");
                
                player.ApplyKnockback(dirToEnemy * -1, knockbackForce * 0.2f);
            
                return;
            }
        }
        
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); 
        
        if (healthBarImage != null)
        {
            healthBarImage.fillAmount = currentHealth / maxHealth;
        }
        
        if (bloodVFXPrefab != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * Random.Range(1.0f, 1.5f);
            
            GameObject blood = Instantiate(bloodVFXPrefab, spawnPos, Quaternion.identity);
            
            Vector3 lookDir = (hitPosition - transform.position).normalized;
            blood.transform.forward = lookDir;
            
            Destroy(blood, 2f);
        }
        
        Vector3 knockbackDir = (transform.position - hitPosition).normalized;
        knockbackDir.y = 0; 

        player.ApplyKnockback(knockbackDir, knockbackForce);
        player.animator.SetTrigger("GetHit");
        
        if (currentHealth <= 0)
        {
            player.SwitchState(player.DieState);
        }
    

        currentHealth -= damageAmount;
        UpdateUI();

        if (currentHealth <= 0)
        {
            player.SwitchState(player.DieState);
        }
        else
        {
            player.animator.SetTrigger("GetHit"); 
        }
    }

    public void PlayerDie()
    {
        Destroy(gameObject,2f);
    }
    
    private void UpdateUI()
    {
        if (healthBarImage != null)
            healthBarImage.fillAmount = currentHealth / maxHealth;

        if (staminaBarImage != null)
            staminaBarImage.fillAmount = currentStamina / maxStamina;
    }
}