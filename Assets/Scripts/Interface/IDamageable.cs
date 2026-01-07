using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float damageAmount, float knockbackForce, Vector3 hitPosition);
}
