using UnityEngine;
using System.Collections;

public class Shotgun : MonoBehaviour, IWeapon
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float range = 50f;
    [SerializeField] private int pellets = 5;

    public int MaxAmmo => 2;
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

        for (int i = 0; i < pellets; i++)
        {
            // Добавляем разброс для дробинок
            Vector3 spread = new Vector3(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f), 0);
            Ray ray = new Ray(cam.transform.position, cam.transform.forward + spread);

            RaycastHit hit;
            // ВАЖНО: Игнорируем слой "Ignore Raycast" (слой 2), чтобы не попадать в себя
            if (Physics.Raycast(ray, out hit, range, ~(1 << 2)))
            {
                IDamageable target = hit.transform.GetComponent<IDamageable>();
                if (target != null)
                {
                    target.TakeDamage(damage);
                }
            }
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
        Debug.Log("Дробовик перезаряжается...");
        yield return new WaitForSeconds(2.5f);
        currentAmmo = MaxAmmo;
        isReloading = false;
        Debug.Log("Дробовик перезаряжен!");
    }
}