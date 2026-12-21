
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damage = 10f;
    public float attackCooldown = 1.5f;

    private float attackTimer;

    void Update()
    {
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Damage trigger touched the player!");
        }
    }

    void OnTriggerStay(Collider other)
    {
        // Check that the trigger is touching the player
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // Find the player's health system
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        // Stop attacking if the player has died
        if (playerHealth.isDead)
        {
            return;
        }

        // Check whether the enemy can attack again
        if (attackTimer > 0)
        {
            return;
        }

        // Deal damage and start the cooldown
        playerHealth.TakeDamage(damage);
        attackTimer = attackCooldown;

        Debug.Log("Enemy dealt " + damage + " damage to the player!");
    }
}
