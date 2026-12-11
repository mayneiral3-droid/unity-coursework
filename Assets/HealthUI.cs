using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    private Slider slider;
    private PlayerHealth playerHealth;

    void Start()
    {
        slider = GetComponent<Slider>();
        playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null)
        {
            slider.maxValue = playerHealth.GetMaxHealth();
            slider.value = playerHealth.GetHealth();
        }
    }

    void Update()
    {
        if (playerHealth != null && slider != null)
        {
            slider.value = playerHealth.GetHealth();
        }
    }
}