using UnityEngine;

public class CoconutThrown : MonoBehaviour
{
    [HideInInspector] public Transform owner;
    [HideInInspector] public float stunDuration = 2.5f;
    [HideInInspector] public AudioClip impactClip;

    [SerializeField] private float maxLifetime = 5f;
    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, maxLifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        if (owner != null && collision.transform.root == owner)
            return;

        hasHit = true;

        PlayerControler pc = collision.collider.GetComponentInParent<PlayerControler>();
        if (pc != null && (owner == null || pc.transform != owner))
        {
            pc.Stun(stunDuration);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(impactClip);
        }

        Destroy(gameObject);
    }
}
