
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Death Settings")]
    public bool isDead;

    [Header("Events")]
    public UnityEvent onDeath;
    public UnityEvent onHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        onHealthChanged.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0)
        {
            return;
        }

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        onHealthChanged.Invoke();
    }

   void Die()
{
    if (isDead)
    {
        return;
    }

    isDead = true;
    currentHealth = 0;

    // Stop player movement
    PlayerMovement movement = GetComponent<PlayerMovement>();

    if (movement != null)
    {
        movement.enabled = false;
    }

    onDeath.Invoke();

    Debug.Log("Player has died.");
}

    public float GetHealthPercentage()
    {
        if (maxHealth <= 0)
        {
            return 0;
        }

        return currentHealth / maxHealth;
    }
}
