using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 50f;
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

    void Die()
{
    if (isDead)
    {
        return;
    }

    isDead = true;
    currentHealth = 0;

    // Stop enemy movement
    Rigidbody rb = GetComponent<Rigidbody>();

    if (rb != null)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    // Disable enemy movement
    EnemyMovement movement = GetComponent<EnemyMovement>();

    if (movement != null)
    {
        movement.enabled = false;
    }

    onDeath.Invoke();

    Debug.Log(gameObject.name + " has died.");
}

    public float GetHealthPercentage()
    {
        if (maxHealth <= 0)
        {
            return 0;
        }

        return currentHealth / maxHealth;
    }
    void Update()
{
    if (Keyboard.current != null &&
        Keyboard.current.kKey.wasPressedThisFrame)
    {
        TakeDamage(10);
    }
}
}
