using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public interface IthrowAble
{
    void Throw();
}

public class PlayerControler : MonoBehaviour, IthrowAble
{
    [Header("HealthPoints")]
    [SerializeField] private float _maxHealth = 50;
    [SerializeField] private GameObject _deathEffect, hitEffect;
    private float _currentHealth;
    [SerializeField] private Healthbar _healthbar;
    //destello rojo del HUD de este jugador (cada prefab tiene el suyo, dentro de su propio UICanvas)
    [SerializeField] private UIHitEffect _hitFlash;

    [Header("Movement Player")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float runSpeed = 8f;
    private bool isRun;
    private Vector2 moveInput;

    [Header("Jump Player")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private int maxJump = 2;
    //vacio hasta tener el clip
    [SerializeField] private AudioClip jumpClip;
    private int jumpCount;
    private Rigidbody rb;
    private bool canJump;

    [Header("Raycast Ground Check")]
    [SerializeField] private float distance = 0.3f;
    [SerializeField] private LayerMask layer;

    [Header("Physics")]
    [SerializeField] private float normalMass = 1f;
    [SerializeField] private float airMass = 1.5f;

    [Header("Jump Pad")]
    [SerializeField] private float jumpPadMultiplier = 3f;

    private bool isKnockback;
    public float knockbackDuration;

    //aturdimiento (Coco): sin movimiento, salto, ataque ni cambio de arma (estos dos ultimos los bloquea WeaponManager)
    private bool isStunned;
    public bool IsStunned => isStunned;
    private Coroutine stunCoroutine;
    private StunVisualEffect stunVisual;

    private bool isGrounded;
    private RaycastHit hit;

    [Header("Unity Event")]
    public UnityEvent OnDieEvent;

    //un jugador muerto no se destruye de golpe: queda inmovil e invisible mientras se ve su efecto de muerte (ver Die)
    private bool _isDead;
    public bool IsDead => _isDead;

    //se lee al usarlo: PlayerInitialScript asigna el ID despues de Instantiate, cuando Awake ya paso
    private int playerID => GetComponent<PlayerID>().playerID;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stunVisual = GetComponent<StunVisualEffect>();
    }

    private void Start()
    {
        _currentHealth = _maxHealth;
        _healthbar?.UpdateHealthbar(_maxHealth, _currentHealth);

        rb.mass = normalMass;
    }

    private void FixedUpdate()
    {
        if (_isDead) return;

        GroundCheck();

        if (!isKnockback)
            MovePlayer();

        HandleJump();

        if (rb.linearVelocity.y < 0)
            rb.AddForce(Vector3.down * 25f * Time.deltaTime, ForceMode.Acceleration);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jumpers"))
        {
            JumpPadBounce();
        }
    }

    // ---------------------- MOVEMENT ----------------------
    void MovePlayer()
    {
        //aturdido: se trata como si no hubiera input (frena el movimiento horizontal)
        Vector3 inputDir = isStunned ? Vector3.zero : new Vector3(moveInput.x, 0, moveInput.y).normalized;

        if (inputDir.magnitude > 0.1f)
        {
            float currentSpeed = isRun ? runSpeed : speed;
            Vector3 worldDir = transform.TransformDirection(inputDir) * currentSpeed;

            rb.linearVelocity = new Vector3(worldDir.x, rb.linearVelocity.y, worldDir.z);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    // ---------------------- GROUND CHECK ----------------------
    void GroundCheck()
    {
        isGrounded = false;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, distance, layer))
        {
            if (hit.collider.CompareTag("Jumpers"))
            {
                canJump = true;
            }
            else
            {
                isGrounded = true;
            }
        }
        //las islas estan en la capa Default y la mascara solo mira Ground: si no hubo suelo por capa,
        //se acepta geometria estatica solida (sin Rigidbody y que no sea trigger)
        else if (Physics.Raycast(transform.position, Vector3.down, out hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                 && hit.collider.attachedRigidbody == null)
        {
            isGrounded = true;
        }

        rb.mass = isGrounded ? normalMass : airMass;

        if (isGrounded)
            jumpCount = 0;

        Debug.DrawRay(transform.position, Vector3.down * distance, isGrounded ? Color.green : Color.red);
    }

    // ---------------------- JUMP ----------------------
    void HandleJump()
    {
        if (canJump)
        {
            if (isGrounded || jumpCount < maxJump)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
                rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
                jumpCount++;

                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(jumpClip);
            }

            canJump = false;
        }
    }
    void JumpPadBounce()
    {
        //fuerza mas alta que el salto normal
        float jumpPadForce = jumpForce * jumpPadMultiplier;

        //resetea velocidad Y antes de rebotar
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        //impulso fuerte hacia arriba
        rb.AddForce(Vector3.up * jumpPadForce, ForceMode.VelocityChange);

        //para resetear saltos si quieres hacer doble salto luego
        jumpCount = 0;
    }

    // ---------------------- INPUTS ----------------------
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && !isStunned)
            canJump = true;
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        isRun = context.ReadValue<float>() > 0.5f;
    }

    // ---------------------- VIDA ----------------------
    //showHitEffect = false para el dano continuo (DeathZone): un efecto por cada tick saldria unas 10 veces por segundo
//showHitEffect = false para el dano continuo (DeathZone): ni el efecto en el mundo ni el destello del HUD
    //se repetirian cada 0,1 s. Con true (golpes y proyectiles) salen ambos: el efecto y el destello de este jugador
    public void TakeDamage(float damage, bool showHitEffect = true)
    {
        if (_isDead || damage <= 0) return;

        _currentHealth -= damage;
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maxHealth);

        if (showHitEffect)
        {
            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            if (_hitFlash != null)
                _hitFlash.ShowDamage();
        }

        _healthbar?.UpdateHealthbar(_maxHealth, _currentHealth);

        if (_currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        Debug.Log("GM instance -> " + GameManager.Instance);

        _isDead = true;
        CancelStun();

        if (_deathEffect != null)
            Instantiate(_deathEffect, transform.position, Quaternion.identity);

        //el jugador no se destruye ni pierde su camara de inmediato: queda inmovil, invisible y sin controles para que
        //su mitad de pantalla muestre el efecto de muerte. GameManager retira despues su camara (RemoveCamera)
        Freeze();

        OnDieEvent?.Invoke();

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerDied(playerID);
        else
            Destroy(gameObject);
    }

    private void Freeze()
    {
        PlayerInput input = GetComponent<PlayerInput>();
        if (input != null)
            input.DeactivateInput();

        //la camara se queda fija donde murio el jugador
        CameraController look = GetComponentInChildren<CameraController>();
        if (look != null)
            look.enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;
        foreach (Canvas c in GetComponentsInChildren<Canvas>())
            c.enabled = false;
    }

    //GameManager: retira la camara del jugador caido (con ella desaparece su AudioListener)
    public void RemoveCamera()
    {
        Camera cam = GetComponentInChildren<Camera>(true);
        if (cam != null)
            cam.gameObject.SetActive(false);
    }

    //GameManager: el superviviente ocupa toda la pantalla y pasa a ser el unico AudioListener activo
    public void TakeFullScreen()
    {
        Camera cam = GetComponentInChildren<Camera>();
        if (cam == null) return;

        cam.rect = new Rect(0f, 0f, 1f, 1f);

        AudioListener listener = cam.GetComponent<AudioListener>();
        if (listener != null)
            listener.enabled = true;
    }

    // ---------------------- STUN ----------------------
    //un golpe nuevo no reinicia ni alarga un aturdimiento en curso: asi el Coco no permite dejar a un rival bloqueado sin fin
    public void Stun(float duration)
    {
        if (_isDead || isStunned || duration <= 0f)
            return;

        isStunned = true;
        canJump = false; //cancela un salto que estuviera pendiente
        stunVisual?.Play(duration);
        stunCoroutine = StartCoroutine(StunCoroutine(duration));
    }

    private IEnumerator StunCoroutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        isStunned = false;
        stunCoroutine = null;
        stunVisual?.Stop();
    }

    private void CancelStun()
    {
        if (stunCoroutine != null) { StopCoroutine(stunCoroutine); stunCoroutine = null; }
        isStunned = false;
        stunVisual?.Stop();
    }

    // ---------------------- KNOCKBACK ----------------------
    public void Throw()
    {
        isKnockback = true;
        CancelInvoke(nameof(DisableKnockback));
        Invoke(nameof(DisableKnockback), knockbackDuration);
    }

    public void DisableKnockback()
    {
        isKnockback = false;
    }
}