
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float damage;
    public DamageType damageType;

    private bool hasHit;

    void OnTriggerEnter(Collider other)
    {
        if (hasHit)
        {
            return;
        }

        EnemyHealth enemyHealth =
            other.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null &&
            enemyHealth.CompareTag("Enemy"))
        {
            if (!enemyHealth.isDead)
            {
                DamageSystem damageSystem =
                    enemyHealth.GetComponent<DamageSystem>();

                if (damageSystem != null)
                {
                    damageSystem.ApplyDamage(damage, damageType);
                }
                else
                {
                    enemyHealth.TakeDamage(damage);
                }

                Debug.Log("Projectile dealt " +
                    damageType + " damage!");
            }

            DestroyProjectile();
            return;
        }

        if (!other.isTrigger)
        {
            DestroyProjectile();
        }
    }

    void DestroyProjectile()
    {
        if (hasHit)
        {
            return;
        }

        hasHit = true;
        Destroy(gameObject);
    }
}
