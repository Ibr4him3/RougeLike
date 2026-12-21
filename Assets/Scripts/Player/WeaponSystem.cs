
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    [Header("Equipped Weapon")]
    public WeaponData currentWeapon;

    private float nextAttackTime;

    public float damage
    {
        get
        {
            return currentWeapon != null ? currentWeapon.damage : 0;
        }
    }

    public float attackRange
    {
        get
        {
            return currentWeapon != null ? currentWeapon.attackRange : 0;
        }
    }

    public float attackCooldown
    {
        get
        {
            return currentWeapon != null ? currentWeapon.attackCooldown : 0;
        }
    }

    public bool CanAttack()
    {
        return currentWeapon != null &&
               Time.time >= nextAttackTime;
    }

    public bool TryUseWeapon()
    {
        if (!CanAttack())
        {
            return false;
        }

        nextAttackTime = Time.time + currentWeapon.attackCooldown;

        return true;
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null)
        {
            return;
        }

        currentWeapon = newWeapon;
        nextAttackTime = 0;

        Debug.Log("Equipped " + currentWeapon.weaponName);
    }
}
