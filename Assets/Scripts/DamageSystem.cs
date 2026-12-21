
using System.Collections.Generic;
using UnityEngine;

public class DamageSystem : MonoBehaviour
{
    [Header("Fire Settings")]
    public float burnDamagePerTick = 5f;
    public float burnDuration = 3f;
    public float burnTickInterval = 1f;

    [Header("Poison Settings")]
    public float poisonDamagePerTick = 3f;
    public float poisonDuration = 5f;
    public float poisonTickInterval = 1f;

    [Header("Ice Settings")]
    [Range(0f, 1f)]
    public float iceSlowMultiplier = 0.5f;
    public float iceSlowDuration = 3f;

    [Header("Lightning Settings")]
    public float lightningDamageMultiplier = 1.5f;
    public float chainRange = 6f;
    public int maxChainTargets = 3;
    [Range(0f, 1f)]
    public float chainDamageMultiplier = 0.75f;

    private EnemyHealth enemyHealth;
    private EnemyMovement enemyMovement;

    private float burnTimer;
    private float burnTickTimer;

    private float poisonTimer;
    private float poisonTickTimer;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

    void Update()
    {
        if (enemyHealth == null || enemyHealth.isDead)
        {
            return;
        }

        UpdateBurn();
        UpdatePoison();
    }

    public void ApplyDamage(float damage, DamageType damageType)
    {
        if (enemyHealth == null || enemyHealth.isDead || damage <= 0)
        {
            return;
        }

        switch (damageType)
        {
            case DamageType.Physical:
                enemyHealth.TakeDamage(damage);
                break;

            case DamageType.Fire:
                enemyHealth.TakeDamage(damage);
                ApplyBurn();
                break;

            case DamageType.Ice:
                enemyHealth.TakeDamage(damage);
                ApplyIce();
                break;

            case DamageType.Poison:
                enemyHealth.TakeDamage(damage);
                ApplyPoison();
                break;

            case DamageType.Lightning:
                enemyHealth.TakeDamage(
                    damage * lightningDamageMultiplier
                );

                ChainLightning(damage);
                break;
        }
    }

    void ChainLightning(float originalDamage)
    {
        HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

        hitEnemies.Add(enemyHealth);

        EnemyHealth currentTarget = enemyHealth;

        float chainDamage = originalDamage * chainDamageMultiplier;

        for (int i = 0; i < maxChainTargets; i++)
        {
            Collider[] nearbyColliders = Physics.OverlapSphere(
                currentTarget.transform.position,
                chainRange
            );

            EnemyHealth closestEnemy = null;
            float closestDistance = chainRange;

            foreach (Collider nearbyCollider in nearbyColliders)
            {
                EnemyHealth nearbyEnemy =
                    nearbyCollider.GetComponentInParent<EnemyHealth>();

                if (nearbyEnemy == null ||
                    nearbyEnemy.isDead ||
                    !nearbyEnemy.CompareTag("Enemy") ||
                    hitEnemies.Contains(nearbyEnemy))
                {
                    continue;
                }

                float distance = Vector3.Distance(
                    currentTarget.transform.position,
                    nearbyEnemy.transform.position
                );

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = nearbyEnemy;
                }
            }

            if (closestEnemy == null)
            {
                break;
            }

            closestEnemy.TakeDamage(chainDamage);
            hitEnemies.Add(closestEnemy);

            Debug.Log("Lightning chained to " + closestEnemy.name);

            currentTarget = closestEnemy;
        }
    }

    void ApplyBurn()
    {
        burnTimer = Mathf.Max(burnTimer, burnDuration);
        burnTickTimer = 0f;
    }

    void UpdateBurn()
    {
        if (burnTimer <= 0)
        {
            return;
        }

        burnTimer -= Time.deltaTime;
        burnTickTimer += Time.deltaTime;

        if (burnTickTimer >= burnTickInterval)
        {
            burnTickTimer -= burnTickInterval;
            enemyHealth.TakeDamage(burnDamagePerTick);
            Debug.Log("Enemy took burning damage.");
        }
    }

    void ApplyPoison()
    {
        poisonTimer = Mathf.Max(poisonTimer, poisonDuration);
        poisonTickTimer = 0f;
    }

    void UpdatePoison()
    {
        if (poisonTimer <= 0)
        {
            return;
        }

        poisonTimer -= Time.deltaTime;
        poisonTickTimer += Time.deltaTime;

        if (poisonTickTimer >= poisonTickInterval)
        {
            poisonTickTimer -= poisonTickInterval;
            enemyHealth.TakeDamage(poisonDamagePerTick);
            Debug.Log("Enemy took poison damage.");
        }
    }

    void ApplyIce()
    {
        if (enemyMovement != null)
        {
            enemyMovement.ApplySlow(
                iceSlowMultiplier,
                iceSlowDuration
            );
        }
    }
}
