using System.Collections.Generic;
using UnityEngine;

public class PapayaThrown : MonoBehaviour
{
    [SerializeField] private float fuseTime = 2f;
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float explosionForce = 15f;
    [SerializeField] private float upwardLift = 0.35f;
    [SerializeField] private GameObject explosionEffect;

    [HideInInspector] public AudioClip impactClip;

    private bool exploded;

    public void Configure(float fuse, float radius, float dmg, float force, AudioClip clip)
    {
        fuseTime = fuse;
        explosionRadius = radius;
        damage = dmg;
        explosionForce = force;
        impactClip = clip;
    }

    private void Start()
    {
        Invoke(nameof(Explode), fuseTime);
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(impactClip);

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, ~0, QueryTriggerInteraction.Ignore);
        HashSet<PlayerControler> affectedPlayers = new HashSet<PlayerControler>();

        foreach (Collider col in hits)
        {
            PlayerControler pc = col.GetComponentInParent<PlayerControler>();
            if (pc != null && !pc.IsDead)
            {
                affectedPlayers.Add(pc);
            }
        }

        foreach (PlayerControler pc in affectedPlayers)
        {
            pc.Throw();

            Rigidbody playerRb = pc.GetComponent<Rigidbody>();
            if (playerRb != null && !playerRb.isKinematic)
            {
                Vector3 dir = pc.transform.position - transform.position;
                dir.y = 0f;
                Vector3 pushDir = dir.sqrMagnitude > 0.001f
                    ? (dir.normalized + Vector3.up * upwardLift).normalized
                    : Vector3.up;

                playerRb.AddForce(pushDir * explosionForce, ForceMode.Impulse);
            }

            pc.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
