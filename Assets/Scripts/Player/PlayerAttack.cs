
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public WeaponSystem weapon;
    public Transform attackPoint;

    [Header("Ranged Attack Settings")]
    public Camera playerCamera;

    [Header("Movement Settings")]
    public CharacterController playerController;
    public float attackHeightOffset = 0.2f;

    void Update()
    {
        UpdateAttackPoint();

        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Attack();
        }
    }

    void UpdateAttackPoint()
    {
        if (attackPoint == null || playerController == null)
        {
            return;
        }

        Vector3 position = attackPoint.localPosition;
        position.y = playerController.center.y + attackHeightOffset;
        attackPoint.localPosition = position;
    }

    void Attack()
    {
        if (weapon == null || weapon.currentWeapon == null)
        {
            return;
        }

        if (!weapon.TryUseWeapon())
        {
            return;
        }

        switch (weapon.currentWeapon.weaponType)
        {
            case WeaponType.Melee:
                MeleeAttack();
                break;

            case WeaponType.Projectile:
                ProjectileAttack();
                break;

            case WeaponType.Hitscan:
                HitscanAttack();
                break;
        }
    }

    void DealDamage(EnemyHealth enemyHealth)
    {
        if (enemyHealth == null || enemyHealth.isDead)
        {
            return;
        }

        DamageSystem damageSystem =
            enemyHealth.GetComponent<DamageSystem>();

        if (damageSystem != null)
        {
            damageSystem.ApplyDamage(
                weapon.damage,
                weapon.currentWeapon.damageType
            );
        }
        else
        {
            enemyHealth.TakeDamage(weapon.damage);
        }
    }

    void MeleeAttack()
    {
        if (attackPoint == null)
        {
            return;
        }

        Collider[] hitEnemies = Physics.OverlapSphere(
            attackPoint.position,
            weapon.attackRange
        );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider enemy in hitEnemies)
        {
            EnemyHealth enemyHealth =
                enemy.GetComponentInParent<EnemyHealth>();

            if (enemyHealth == null ||
                !enemyHealth.CompareTag("Enemy") ||
                enemyHealth.isDead ||
                damagedEnemies.Contains(enemyHealth))
            {
                continue;
            }

            DealDamage(enemyHealth);
            damagedEnemies.Add(enemyHealth);

            Debug.Log("Enemy hit with " +
                weapon.currentWeapon.damageType + " damage!");
        }
    }

    void ProjectileAttack()
    {
        WeaponData currentWeapon = weapon.currentWeapon;

        if (playerCamera == null ||
            attackPoint == null ||
            currentWeapon.projectilePrefab == null)
        {
            Debug.LogWarning("Missing camera, attack point or projectile prefab!");
            return;
        }

        Vector3 direction = playerCamera.transform.forward;

        GameObject projectile = Instantiate(
            currentWeapon.projectilePrefab,
            attackPoint.position,
            Quaternion.LookRotation(direction)
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.damage = currentWeapon.damage;
            projectileScript.damageType = currentWeapon.damageType;
        }

        Rigidbody projectileRb =
            projectile.GetComponent<Rigidbody>();

        if (projectileRb != null)
        {
            projectileRb.linearVelocity =
                direction * currentWeapon.projectileSpeed;
        }
        else
        {
            Debug.LogWarning("Projectile needs a Rigidbody!");
        }

        Destroy(projectile, currentWeapon.projectileLifetime);
    }

    void HitscanAttack()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("Player camera has not been assigned!");
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            weapon.attackRange))
        {
            EnemyHealth enemyHealth =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null &&
                enemyHealth.CompareTag("Enemy") &&
                !enemyHealth.isDead)
            {
                DealDamage(enemyHealth);

                Debug.Log("Gun hit enemy with " +
                    weapon.currentWeapon.damageType + " damage!");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null || weapon == null)
        {
            return;
        }

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            weapon.attackRange
        );
    }
}
