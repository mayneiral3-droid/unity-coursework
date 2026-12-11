using UnityEngine;
using TMPro;

public class AmmoText : MonoBehaviour
{
    private TextMeshProUGUI text;
    private PlayerShooting playerShooting;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        playerShooting = FindObjectOfType<PlayerShooting>();
    }

    void Update()
    {
        if (playerShooting != null && playerShooting.CurrentWeapon != null)
        {
            IWeapon w = playerShooting.CurrentWeapon;
            text.text = $"{playerShooting.CurrentWeaponName}: {w.CurrentAmmo}/{w.MaxAmmo}";
        }
    }
}