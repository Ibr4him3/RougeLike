
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponInventory : MonoBehaviour
{
    [Header("Weapon Slots")]
    public WeaponData[] weaponSlots = new WeaponData[2];

    [Header("Weapon System")]
    public WeaponSystem weaponSystem;

    private int currentSlot;

    void Start()
    {
        if (weaponSystem == null)
        {
            weaponSystem = GetComponent<WeaponSystem>();
        }

        EquipWeapon(0);
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            EquipWeapon(0);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            EquipWeapon(1);
        }
    }

    public void EquipWeapon(int slot)
    {
        if (slot < 0 || slot >= weaponSlots.Length)
        {
            return;
        }

        if (weaponSlots[slot] == null)
        {
            Debug.Log("Weapon slot " + (slot + 1) + " is empty.");
            return;
        }

        currentSlot = slot;

        if (weaponSystem != null)
        {
            weaponSystem.EquipWeapon(weaponSlots[currentSlot]);
        }

        Debug.Log("Switched to " + weaponSlots[currentSlot].weaponName);
    }

    public void AddWeapon(WeaponData newWeapon, int slot)
    {
        if (newWeapon == null || slot < 0 || slot >= weaponSlots.Length)
        {
            return;
        }

        weaponSlots[slot] = newWeapon;

        if (slot == currentSlot)
        {
            EquipWeapon(slot);
        }
    }

    public WeaponData GetCurrentWeapon()
    {
        return weaponSlots[currentSlot];
    }
}
