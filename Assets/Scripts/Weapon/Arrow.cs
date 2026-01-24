using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float damage = 25f;     
    public float speed = 60f;       
    public float knockback = 5f;    
    
    private Rigidbody _rb;
    private bool _hasHit = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.linearVelocity = -transform.forward * speed;
        _rb.useGravity = false; 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit || other.CompareTag("Player")) return;

        _hasHit = true;

        StopAndStick(other.transform);
        
        IDamageable health = other.GetComponentInParent<IDamageable>();
        
        if (health != null)
        {
            health.TakeDamage(damage, knockback, transform.position);
        }

        Destroy(gameObject, 10f);
    }
    
    private void StopAndStick(Transform parentTransform)
    {
        _rb.isKinematic = true;
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        
        GetComponent<Collider>().enabled = false;
        
        transform.SetParent(parentTransform);
    }
}