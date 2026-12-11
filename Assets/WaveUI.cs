using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    private TextMeshProUGUI textComponent;
    private GameManager gm;

    void Start()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        gm = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gm != null && textComponent != null)
        {
            textComponent.text = "Волна: " + gm.currentWave;
        }
    }
}