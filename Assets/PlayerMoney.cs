using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
 public static PlayerMoney Instance { get; private set; }
    [SerializeField] private int startingMoney = 100;
    private int currentMoney;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        currentMoney = startingMoney;
        Debug.Log($"Начальный капитал: {currentMoney}");
    }
    public void AddMoney(int amount)
    {
        currentMoney += amount;
        Debug.Log($"Получено {amount} монет. Всего: {currentMoney}");
    }
    public int GetMoney() => currentMoney;
   

}
