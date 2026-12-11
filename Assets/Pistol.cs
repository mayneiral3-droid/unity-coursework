using UnityEngine;
using System.Collections;

public class Pistol : MonoBehaviour, IWeapon
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private float range = 500f;

    public int MaxAmmo => 12;
    private int currentAmmo;
    private bool isReloading = false;
    private WeaponRecoil recoilScript;

    void Start() { currentAmmo = MaxAmmo; }
    public int CurrentAmmo => currentAmmo;

    public void SetRecoil(WeaponRecoil recoil) { recoilScript = recoil; }

    public void Shoot(Camera cam)
    {
        if (isReloading || currentAmmo <= 0) return;
        currentAmmo--;

        if (recoilScript != null) recoilScript.ApplyRecoil();

        RaycastHit hit;
        // Добавил ~(1 << 2) — это значит "игнорировать слой Ignore Raycast" (слой 2)
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range, ~(1 << 2)))
        {
            // ЭТА СТРОКА ПОКАЖЕТ, ВО ЧТО ВЫ ПОПАЛИ
            Debug.Log("Луч попал в: " + hit.transform.name + " | Слой: " + LayerMask.LayerToName(hit.transform.gameObject.layer));

            IDamageable target = hit.transform.GetComponent<IDamageable>();
            if (target != null) target.TakeDamage(damage);
        }
    }

    public void Reload()
    {
        if (isReloading || currentAmmo == MaxAmmo) return;
        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        Debug.Log("Пистолет перезаряжается...");
        yield return new WaitForSeconds(1.5f);
        currentAmmo = MaxAmmo;
        isReloading = false;
        Debug.Log("Пистолет перезаряжен!");
    }
}