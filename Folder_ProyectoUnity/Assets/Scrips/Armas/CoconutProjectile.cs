using UnityEngine;

public class CoconutProjectile : Weapon
{
    [Header("Proyectil Settings")]
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float defaultThrowUpwardForce = 5f;
    [SerializeField] private float defaultStunDuration = 2.5f;

    public override void Fire()
    {
        if (!canFire || isReloading || currentAmmo <= 0)
            return;

        if (weaponData == null || weaponData.ProjectilePrefab == null)
        {
            Debug.LogWarning("CoconutProjectile: falta WeaponData o ProjectilePrefab");
            return;
        }

        Transform spawnPoint = shootPoint != null ? shootPoint : transform;
        GameObject coconut = Instantiate(weaponData.ProjectilePrefab, spawnPoint.position, spawnPoint.rotation);
        IgnoreOwnerCollisions(coconut);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(weaponData.FireClip);

        CoconutThrown thrown = coconut.GetComponent<CoconutThrown>();
        if (thrown == null)
            thrown = coconut.AddComponent<CoconutThrown>();

        thrown.owner = transform.root;
        thrown.stunDuration = weaponData.StunDuration > 0f ? weaponData.StunDuration : defaultStunDuration;
        thrown.impactClip = weaponData.ImpactClip;

        Rigidbody rb = coconut.GetComponent<Rigidbody>();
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
