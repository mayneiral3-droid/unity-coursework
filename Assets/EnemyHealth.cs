using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxhealth = 100f;
    float current_health;
    public float CurrentHealth => current_health;
    void Start()
    {
        current_health = maxhealth;
    }
    public void TakeDamage(float amount)
    {
        current_health -= amount;
        Debug.Log($"Враг ранен! Осталось:{current_health}/{maxhealth}");

        if (current_health <= 0f)
        {
            // Даем деньги
            if (PlayerMoney.Instance != null)
            {
                PlayerMoney.Instance.AddMoney(10);
                Debug.Log("Начислено 10 монет!");
            }
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
                gm.OnEnemyDied();


            Destroy(gameObject);

        }
    }
}


