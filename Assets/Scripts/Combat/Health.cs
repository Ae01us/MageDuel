using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    private UIManager ui;
    private GameOverUI gameOverUI;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        ui = FindFirstObjectByType<UIManager>();
        gameOverUI = FindFirstObjectByType<GameOverUI>();

        ui?.SetHP(currentHealth, maxHealth);

        if (gameOverUI == null)
            Debug.LogWarning("GameOverUI not found in the scene.");
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        ui?.SetHP(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player died!");

        // Freeze the game
        Time.timeScale = 0f;

        // Unlock and show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gameOverUI.Show();
    }
}