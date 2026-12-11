using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log("Здоровье игрока: " + currentHealth);
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        GameOverManager.instance.ShowGameOver();
        Time.timeScale = 0f;
    }

 
    public float GetHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
}