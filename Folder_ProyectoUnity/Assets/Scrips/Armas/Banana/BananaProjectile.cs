using UnityEngine;

public class BananaProjectile : MonoBehaviour
{
    public float damage = 5f;
    public float speed = 20f;

    [Tooltip("Segundos hasta que un disparo que no impacta se destruye solo (BB-013). A 20 m/s, 10 s son unos 200 m")]
    [SerializeField] private float lifeTime = 10f;

    [HideInInspector] public Transform owner;
    [HideInInspector] public AudioClip impactClip;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * speed;

        //los disparos fallados no deben vivir para siempre (BB-013)
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //evitar golpear al mismo player
        if (owner != null && collision.transform == owner)
        {
            return;
        }

        //buscar componente en el PADRE del collider
        PlayerControler pc = collision.collider.GetComponentInParent<PlayerControler>();
        if (pc != null)
        {
            Debug.Log("HIT a: " + pc.name);
            pc.TakeDamage(damage);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(impactClip);
        }

        Destroy(gameObject);
    }
}