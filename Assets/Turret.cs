using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private float range = 10f;
    [SerializeField] private float fireRate = 1f; // Выстрел раз в секунду
    [SerializeField] private float damage = 20f;

    private float nextFireTime = 0f;
    private Transform target;

    void Update()
    {
        FindTarget();

        if (target != null)
        {
            // Поворачиваемся к цели
            Vector3 dir = target.position - transform.position;
            Quaternion lookRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

            // Стреляем, если прошло достаточно времени
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + 1f / fireRate;
            }
        }
    }

    void FindTarget()
    {
        // Ищем всех врагов на сцене
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        float shortestDistance = Mathf.Infinity;
        EnemyHealth nearestEnemy = null;

        foreach (EnemyHealth enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance && distanceToEnemy <= range)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
            target = nearestEnemy.transform;
        else
            target = null;
    }

    void Shoot()
    {
        // Наносим урон (временно без пуль, просто луч)
        Debug.DrawRay(transform.position, target.position - transform.position, Color.red, 0.5f);

        IDamageable damageable = target.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            Debug.Log("Турель выстрелила!");
        }
    }
}