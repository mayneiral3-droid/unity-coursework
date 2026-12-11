using UnityEngine;

public class WeaponRecoil : MonoBehaviour
{
    [SerializeField] private float recoilAmount = 5f;
    [SerializeField] private float recoilSpeed = 10f;
    [SerializeField] private float maxRecoil = 10f;

    private Quaternion originalRotation;
    private float currentRecoil = 0f;

    void Start()
    {
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        if (currentRecoil > 0f)
        {
            currentRecoil -= Time.deltaTime * recoilSpeed;
            if (currentRecoil < 0f) currentRecoil = 0f;
        }

        Quaternion targetRotation = originalRotation * Quaternion.Euler(-currentRecoil, 0f, 0f);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * 15f);
    }

    public void ApplyRecoil()
    {
        currentRecoil += recoilAmount;
        if (currentRecoil > maxRecoil) currentRecoil = maxRecoil;
    }
}