using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Camera fpsCam;
    [SerializeField] private GameObject weaponModel; // Перетащите сюда пистолет из Hierarchy

    private IWeapon currentWeapon;

    public IWeapon CurrentWeapon => currentWeapon;
    public string CurrentWeaponName { get; private set; }

    void Start() { SwitchWeapon("Pistol"); }

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && currentWeapon != null) currentWeapon.Shoot(fpsCam);
        if (Input.GetKeyDown(KeyCode.R) && currentWeapon != null) currentWeapon.Reload();
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon("Pistol");
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon("Shotgun");
    }

    void SwitchWeapon(string weaponName)
    { 
        foreach (Transform child in transform)
        {
            if (child.GetComponent<IWeapon>() != null) Destroy(child.gameObject);
        }

     
        GameObject weaponObj = new GameObject(weaponName);
        weaponObj.transform.SetParent(transform);

        if (weaponName == "Pistol") currentWeapon = weaponObj.AddComponent<Pistol>();
        else if (weaponName == "Shotgun") currentWeapon = weaponObj.AddComponent<Shotgun>();
 
        if (weaponModel != null)
        {
            weaponModel.SetActive(weaponName == "Pistol");
        }

      
        if (weaponModel != null)
        {
            WeaponRecoil recoil = weaponModel.GetComponentInChildren<WeaponRecoil>();
            if (recoil != null)
            {
                if (currentWeapon is Pistol pistol) pistol.SetRecoil(recoil);
                if (currentWeapon is Shotgun shotgun) shotgun.SetRecoil(recoil);
            }
        }

        CurrentWeaponName = weaponName;
        Debug.Log("Взято оружие: " + weaponName);
    }
}