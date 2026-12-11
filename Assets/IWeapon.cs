using UnityEngine;

public interface IWeapon
{
    void Shoot(Camera cam);
    void Reload();
    int CurrentAmmo { get; }
    int MaxAmmo { get; }
}