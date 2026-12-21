
using UnityEngine;

public enum WeaponType
{
    Melee,
    Projectile,
    Hitscan
}

public enum DamageType
{
    Physical,
    Fire,
    Ice,
    Poison,
    Lightning
}

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Weapon Information")]
    public string weaponName;
    public WeaponType weaponType;
    public DamageType damageType;

    [Header("Combat Settings")]
    [Min(0)]
    public float damage = 25f;

    [Min(0)]
    public float attackRange = 3f;

    [Min(0)]
    public float attackCooldown = 0.8f;

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;

    [Min(0)]
    public float projectileSpeed = 20f;

    [Min(0)]
    public float projectileLifetime = 5f;
}
