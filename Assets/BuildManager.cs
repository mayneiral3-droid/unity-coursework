using UnityEngine;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private GameObject turretPrefab;
    [SerializeField] private int turretCost = 50;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            TryBuild();
        }
    }

    void TryBuild()
    {
        // 1. Ищем скрипт PlayerMoney на сцене (это надежнее, чем Instance)
        PlayerMoney money = FindObjectOfType<PlayerMoney>();

        // Если кошелек не найден, выводим ошибку
        if (money == null)
        {
            Debug.LogError("Не найден PlayerMoney на сцене!");
            return;
        }

        // 2. Проверяем, хватает ли денег
        if (money.GetMoney() >= turretCost)
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f))
            {
                if (hit.collider.CompareTag("Ground"))
                {
                    Instantiate(turretPrefab, hit.point, Quaternion.identity);
                    money.AddMoney(-turretCost); // Забираем деньги
                    Debug.Log("Турель построена!");
                }
            }
        }
        else
        {
            // Выводим, сколько денег есть на самом деле
            Debug.Log("Не хватает денег на турель! У вас: " + money.GetMoney());
        }
    }
}