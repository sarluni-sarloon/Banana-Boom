using UnityEngine;

public class PapayaBomb : Weapon
{
    [Header("Prefabs y Puntos")]
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float fuseTime = 2f;
    [SerializeField] private float defaultThrowUpwardForce = 5f;
    [SerializeField] private float defaultExplosionRadius = 3f;
    [SerializeField] private float defaultDamage = 15f;
    [SerializeField] private float defaultExplosionForce = 15f;

    public override void Fire()
    {
        if (!canFire || isReloading || currentAmmo <= 0)
            return;

        if (weaponData == null || weaponData.ProjectilePrefab == null)
        {
            Debug.LogWarning("PapayaBomb: falta WeaponData o ProjectilePrefab");
            return;
        }

        Transform spawnPoint = shootPoint != null ? shootPoint : transform;
        GameObject papaya = Instantiate(weaponData.ProjectilePrefab, spawnPoint.position, spawnPoint.rotation);
        IgnoreOwnerCollisions(papaya);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(weaponData.FireClip);

        PapayaThrown thrown = papaya.GetComponent<PapayaThrown>();
        if (thrown == null)
            thrown = papaya.AddComponent<PapayaThrown>();

        float radius = weaponData.ExplosionRadius > 0f ? weaponData.ExplosionRadius : defaultExplosionRadius;
        float dmg = weaponData.Damage > 0 ? weaponData.Damage : defaultDamage;
        float force = weaponData.PunchForce > 0f ? weaponData.PunchForce : defaultExplosionForce;
        thrown.Configure(fuseTime, radius, dmg, force, weaponData.ImpactClip);

        Rigidbody rb = papaya.GetComponent<Rigidbody>();
        if (rb != null)
        {
            float upward = weaponData.ThrowUpwardForce > 0f ? weaponData.ThrowUpwardForce : defaultThrowUpwardForce;
            rb.linearVelocity = spawnPoint.forward * weaponData.ShootForce + Vector3.up * upward;
        }

        currentAmmo--;
        StartCoroutine(FireCooldown(weaponData.FireRate));

        if (currentAmmo <= 0)
            Reload();
    }
}
