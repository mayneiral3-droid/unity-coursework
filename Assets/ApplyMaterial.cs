using UnityEngine;

public class ApplyMaterial : MonoBehaviour
{
    // Перетащите сюда ваш материал
    public Material myMaterial;

    void Start()
    {
        // Находим все дочерние объекты (детали пистолета)
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            // Применяем материал к каждой детали
            r.material = myMaterial;
        }
        Debug.Log("Материал применен к " + renderers.Length + " деталям!");
    }
}
