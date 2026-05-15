using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int pointsOnDeath = 100;

    private int currentHealth;
    private bool isDead = false;

    [HideInInspector] public GameManager manager;
    [HideInInspector] public EndlessGameManager endlessManager;

    void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log($"{name} took {amount} damage. HP left: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (manager != null)
        {
            manager.OnEnemyKilled(pointsOnDeath);
        }
        else if (endlessManager != null)
        {
            endlessManager.OnEnemyKilled(pointsOnDeath);
        }
        else
        {
            Debug.LogWarning($"{name} died but has no manager assigned.");
        }

        Destroy(gameObject);
    }
}