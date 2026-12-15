using System.Collections;
using UnityEngine;

public interface Iweapon
{
    void Fire();
    void Reload();
    void Equip();
}

public abstract class Weapon : MonoBehaviour, Iweapon
{
    [Header("Datos del Arma")]
    [SerializeField] public WeaponData weaponData;

    [Header("Estado")]
    [SerializeField] public int currentAmmo;
    [SerializeField] public bool canFire = true;
    protected bool isReloading = false;
    private bool ammoInitialized = false;

    public Sprite weaponIcon => weaponData != null ? weaponData.WeaponIcon : null;

    protected virtual void Awake()
    {
        EnsureAmmoInitialized();
    }

    protected virtual void Start()
    {
        EnsureAmmoInitialized();
    }

    private void EnsureAmmoInitialized()
    {
        if (ammoInitialized || weaponData == null) return;
        currentAmmo = weaponData.MaxAmmo;
        ammoInitialized = true;
    }

    private void OnEnable()
    {
        canFire = true;
        isReloading = false;
    }

    protected void IgnoreOwnerCollisions(GameObject projectileObj)
    {
        if (projectileObj == null) return;
        Collider projCol = projectileObj.GetComponentInChildren<Collider>();
        if (projCol == null) return;

        foreach (Collider col in transform.root.GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(projCol, col, true);
        }
    }

    public abstract void Fire();

    public virtual void Reload()
    {
        if (isReloading || weaponData == null || currentAmmo >= weaponData.MaxAmmo) return;

        isReloading = true;
        Debug.Log(weaponData.WeaponName + " recargando...");

        //recarga con delay usando Coroutine
        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        yield return new WaitForSeconds(weaponData.ReloadTime);
        currentAmmo = weaponData.MaxAmmo;
        isReloading = false;
        Debug.Log(weaponData.WeaponName + " recargada");
    }

    public virtual void Equip()
    {
        if (weaponData != null)
        {
            Debug.Log(weaponData.WeaponName + " equipada");
        }
    }

    protected IEnumerator FireCooldown(float fireRate)
    {
        canFire = false;
        yield return new WaitForSeconds(fireRate);
        canFire = true;
    }
}
