using UnityEngine;
using System.Collections.Generic;

public class WeaponSphereCast : MonoBehaviour
{
    [Header("Cast Settings")]
    public Transform castBase; 
    public Transform castTip;  
    public float radius = 0.5f; 
    public LayerMask enemyLayer;
    
    [Header("Damage Settings")]
    public float damage = 25f;
    public float knockbackForce = 12f;

    private List<IDamageable> _hitList = new List<IDamageable>();
    private bool _isAttacking = false;

    public void StartCast()
    {
        _hitList.Clear();
        _isAttacking = true;
    }

    public void StopCast()
    {
        _isAttacking = false;
    }

    private void Update()
    {
        if (_isAttacking)
        {
            CheckForHits();
        }
    }

    private void CheckForHits()
    {
        Vector3 direction = castTip.position - castBase.position;
        float distance = direction.magnitude;

        // 
        RaycastHit[] hits = Physics.SphereCastAll(castBase.position, radius, direction.normalized, distance, enemyLayer);

        foreach (var hit in hits)
        {
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();

            if (damageable != null && !_hitList.Contains(damageable))
            {
                damageable.TakeDamage(damage, knockbackForce, transform.position);
                _hitList.Add(damageable);
                
                Debug.Log("SphereCast ile vuruldu: " + hit.collider.name);
            }
        }
    }
    
    private void OnDrawGizmos()
    {
        if (castBase == null || castTip == null) return;

        Gizmos.color = _isAttacking ? Color.red : Color.green;
        Gizmos.DrawWireSphere(castBase.position, radius);
        Gizmos.DrawWireSphere(castTip.position, radius);
        Gizmos.DrawLine(castBase.position, castTip.position);
    }
}