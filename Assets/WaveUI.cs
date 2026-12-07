using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    private TextMeshPro textCompanent;
    private GameManager gm;


    void Start()
    {
        textCompanent = GetComponent<TextMeshPro>();
        gm = FindObjectOfType<GameManager>();


    }


    void Update()
    {
        if (gm != null && textCompanent != null)
        {
            textCompanent.text = "Волна: " + gm.CurrentWave;

        }

    }
}
