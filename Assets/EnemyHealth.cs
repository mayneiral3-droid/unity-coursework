using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    // ВОТ ЭТА СТРОКА РЕШАЕТ ПРОБЛЕМУ С ИНТЕРФЕЙСОМ
    public float CurrentHealth => currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log($"Враг ранен! Осталось:{currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            isDead = true;

            if (PlayerMoney.Instance != null)
            {
                PlayerMoney.Instance.AddMoney(10);
            }

            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null) gm.OnEnemyDied();

            Destroy(gameObject);
        }
    }
}