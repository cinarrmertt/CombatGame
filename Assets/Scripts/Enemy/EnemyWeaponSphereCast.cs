
using UnityEngine;
using System.Collections.Generic;

public class EnemyWeaponSphereCast : MonoBehaviour
{
    [Header("Cast Settings")]
    public Transform castBase; 
    public Transform castTip;  
    public float radius = 0.4f; 
    public LayerMask playerLayer; // Sadece "Player" katmanını seç

    [Header("Damage Settings")]
    public float damage = 15f;
    public float knockbackForce = 8f;

    private List<IDamageable> _hitList = new List<IDamageable>();
    private bool _isAttacking = false;

    public void StartCast()
    {
        _hitList.Clear();
        _isAttacking = true;
        Debug.Log("Düşman saldırısı başladı!");
    }

    public void StopCast()
    {
        _isAttacking = false;
    }

    private void Update()
    {
        if (_isAttacking) CheckForHits();
    }

    private void CheckForHits()
    {
        Vector3 direction = castTip.position - castBase.position;
        float distance = direction.magnitude;

        // 
        RaycastHit[] hits = Physics.SphereCastAll(castBase.position, radius, direction.normalized, distance, playerLayer);

        foreach (var hit in hits)
        {
            IDamageable player = hit.collider.GetComponent<IDamageable>();

            if (player != null && !_hitList.Contains(player))
            {
                player.TakeDamage(damage, knockbackForce, transform.position);
                _hitList.Add(player); 
                
                Debug.Log("Düşman sana vurdu!");
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (castBase == null || castTip == null) return;
        Gizmos.color = _isAttacking ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(castBase.position, radius);
        Gizmos.DrawWireSphere(castTip.position, radius);
    }
}