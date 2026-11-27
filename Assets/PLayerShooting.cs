using UnityEngine;

public class PlayerShooting: MonoBehaviour
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private float range = 100f;
    [SerializeField] private Camera fpsCam;

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
        
    }
    void Shoot()
    {
        RaycastHit hit;
        if(Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range)){
            Debug.Log("Попали в:" + hit.transform.name);
            IDamageable target = hit.transform.GetComponent<IDamageable>();
            if(target!= null)
            {
                target.TakeDamage(damage);
            }
        }
    }
}
