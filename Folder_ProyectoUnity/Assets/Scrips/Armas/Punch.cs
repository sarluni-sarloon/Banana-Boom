using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

//arma cuerpo a cuerpo. Reutiliza Weapon (cooldown), WeaponData (dano, cadencia y fuerza), PlayerControler.TakeDamage
//y IthrowAble.Throw() + impulso al Rigidbody, igual que el empujon del gorila.
public class Punch : Weapon
{
    [SerializeField] private Transform punchModel;

    [Header("Ataque cuerpo a cuerpo")]
    //distancia hacia delante que alcanza el golpe, medida desde la posicion de esta arma
    [SerializeField] private float attackReach = 2f;
    //angulo maximo (grados, en horizontal) entre la mirada del jugador y el objetivo
    [SerializeField] private float attackAngle = 80f;
    //componente vertical del empuje respecto al horizontal
    [SerializeField] private float knockbackLift = 0.25f;

    [Header("Valores si no hay WeaponData asignado (mismos de DataPunch)")]
    [SerializeField] private float defaultDamage = 5f;
    [SerializeField] private float defaultCooldown = 0.5f;
    [SerializeField] private float defaultPunchForce = 15f;

    [Header("Animacion del punetazo")]
    [SerializeField] private float fistSize = 0.3f;
    [SerializeField] private float fistTravel = 0.9f;
    [SerializeField] private float extendTime = 0.08f;
    [SerializeField] private float retractTime = 0.14f;
    [SerializeField] private Color fistColor = new Color(1f, 0.85f, 0.2f);

    private PlayerControler ownerPlayer;
    private Transform fist;
    private Tween punchTween;

    private float Damage => weaponData != null ? weaponData.Damage : defaultDamage;
    private float Cooldown => weaponData != null ? weaponData.FireRate : defaultCooldown;
    private float PunchForce => weaponData != null ? weaponData.PunchForce : defaultPunchForce;
    private AudioClip FireClip => weaponData != null ? weaponData.FireClip : null;
    private AudioClip ImpactClip => weaponData != null ? weaponData.ImpactClip : null;

    public override void Fire()
    {
        if (!canFire)
            return;

        if (ownerPlayer == null)
            ownerPlayer = GetComponentInParent<PlayerControler>();

        StartCoroutine(FireCooldown(Cooldown));

        PlayPunchAnimation();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(FireClip);

        HitTargets();
    }

    //el punetazo no usa municion
    public override void Reload()
    {
    }

    private void OnDisable()
    {
        //se cambio de arma a mitad del golpe
        punchTween?.Kill();

        if (fist != null)
            fist.gameObject.SetActive(false);
    }

    // ---------------------- ATAQUE ----------------------
    private void HitTargets()
    {
        //el jugador gira sobre su raiz (CameraController), asi que su forward horizontal es la direccion del golpe
        Transform root = ownerPlayer != null ? ownerPlayer.transform : transform.root;
        Vector3 forward = root.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
            forward = transform.forward;

        forward.Normalize();

        Vector3 origin = transform.position;
        Vector3 center = origin + forward * (attackReach * 0.5f);

        Collider[] colliders = Physics.OverlapSphere(center, attackReach * 0.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        HashSet<PlayerControler> alreadyHit = new HashSet<PlayerControler>();

        foreach (Collider col in colliders)
        {
            //buscar componente en el PADRE del collider (igual que BananaProjectile)
            PlayerControler target = col.GetComponentInParent<PlayerControler>();

            if (target == null || target == ownerPlayer || !alreadyHit.Add(target))
                continue;

            Vector3 toTarget = target.transform.position - origin;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude > 0.01f && Vector3.Angle(forward, toTarget) > attackAngle)
                continue;

            ApplyHit(target, forward);
        }
    }

    private void ApplyHit(PlayerControler target, Vector3 forward)
    {
        Debug.Log("PUNCH a: " + target.name);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(ImpactClip);

        //empuje primero: si el golpe mata, TakeDamage destruye al jugador
        target.Throw();

        Rigidbody rb = target.GetComponent<Rigidbody>();

        if (rb != null && !rb.isKinematic)
        {
            Vector3 pushDir = (forward + Vector3.up * knockbackLift).normalized;
            rb.AddForce(pushDir * PunchForce, ForceMode.Impulse);
        }

        target.TakeDamage(Damage);
    }

    // ---------------------- ANIMACION (DOTween, como WeaponEffects) ----------------------
    private void PlayPunchAnimation()
    {
        if (fist == null)
            CreateFist();

        punchTween?.Kill();

        fist.localPosition = Vector3.zero;
        fist.gameObject.SetActive(true);

        punchTween = DOTween.Sequence()
            .Append(fist.DOLocalMove(Vector3.forward * fistTravel, extendTime).SetEase(Ease.OutQuad))
            .Append(fist.DOLocalMove(Vector3.zero, retractTime).SetEase(Ease.InQuad))
            .OnComplete(() => fist.gameObject.SetActive(false))
            .SetLink(gameObject);
    }

    //el prefab no tiene modelo para Punch: se crea un punio simple, solo visual (sin collider)
    private void CreateFist()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "PunchFist";

        //sin collider para que no empuje ni golpee por si solo
        DestroyImmediate(go.GetComponent<Collider>());

        go.transform.SetParent(punchModel != null ? punchModel : transform, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localScale = Vector3.one * fistSize;

        Renderer rend = go.GetComponent<Renderer>();
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", fistColor);
        block.SetColor("_Color", fistColor);
        rend.SetPropertyBlock(block);

        go.SetActive(false);
        fist = go.transform;
    }
}
