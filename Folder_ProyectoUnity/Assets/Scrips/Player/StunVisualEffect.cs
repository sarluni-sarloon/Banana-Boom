using UnityEngine;

/// <summary>
/// Efecto visual de aturdimiento (Coco): estrellitas orbitando sobre la cabeza,
/// particulas de mareo y ligero balanceo del modelo visual sin afectar camara ni movimiento.
/// </summary>
public class StunVisualEffect : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform swayTarget;
    [SerializeField] private Mesh starMesh;
    [SerializeField] private Material starMaterial;

    [Header("Estrellitas sobre la cabeza")]
    [SerializeField] private Vector3 headOffset = new Vector3(0f, 1.35f, 0f);
    [SerializeField] private int starCount = 4;
    [SerializeField] private float orbitRadius = 0.45f;
    [SerializeField] private float orbitSpeed = 240f;
    [SerializeField] private float starScale = 0.22f;
    [SerializeField] private float starBobAmplitude = 0.06f;
    [SerializeField] private float starBobFrequency = 6f;

    [Header("Balanceo del personaje")]
    [SerializeField] private float swayAngle = 9f;
    [SerializeField] private float swayFrequency = 7f;

    private Transform starsPivot;
    private Transform[] stars;
    private ParticleSystem dizzyParticles;
    private Material runtimeStarMaterial;

    private Quaternion baseSwayRotation;
    private bool hasBaseSwayRotation;
    private bool isPlaying;
    private float elapsed;
    private float targetDuration;

    public bool IsPlaying => isPlaying;

    private void Awake()
    {
        ResolveSwayTarget();
    }

    private void Update()
    {
        if (!isPlaying) return;

        elapsed += Time.deltaTime;
        if (targetDuration > 0f && elapsed >= targetDuration)
        {
            Stop();
            return;
        }

        UpdateStars();
        UpdateSway();
    }

    public void Play(float duration)
    {
        if (duration <= 0f) return;

        EnsureVisualsBuilt();
        ResolveSwayTarget();

        if (swayTarget != null)
        {
            if (!hasBaseSwayRotation)
            {
                baseSwayRotation = swayTarget.localRotation;
                hasBaseSwayRotation = true;
            }
            swayTarget.localRotation = baseSwayRotation;
        }

        elapsed = 0f;
        targetDuration = duration;
        isPlaying = true;

        if (starsPivot != null)
            starsPivot.gameObject.SetActive(true);

        if (dizzyParticles != null)
            dizzyParticles.Play();
    }

    public void Stop()
    {
        if (!isPlaying && !hasBaseSwayRotation) return;

        isPlaying = false;
        elapsed = 0f;
        targetDuration = 0f;

        if (starsPivot != null)
            starsPivot.gameObject.SetActive(false);

        if (dizzyParticles != null)
            dizzyParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (swayTarget != null && hasBaseSwayRotation)
            swayTarget.localRotation = baseSwayRotation;
    }

    private void OnDisable()
    {
        Stop();
    }

    private void OnDestroy()
    {
        if (runtimeStarMaterial != null)
            Destroy(runtimeStarMaterial);
    }

    private void ResolveSwayTarget()
    {
        if (swayTarget != null) return;

        CameraController camCtrl = GetComponentInChildren<CameraController>(true);
        if (camCtrl != null && camCtrl.visualRoot != null)
        {
            swayTarget = camCtrl.visualRoot.childCount > 0
                ? camCtrl.visualRoot.GetChild(0)
                : camCtrl.visualRoot;
        }
    }

    private void EnsureVisualsBuilt()
    {
        if (starsPivot != null) return;

        GameObject pivotGo = new GameObject("StunVisualPivot");
        pivotGo.transform.SetParent(transform, false);
        pivotGo.transform.localPosition = headOffset;
        starsPivot = pivotGo.transform;

        Material mat = GetStarMaterial();
        stars = new Transform[starCount];

        for (int i = 0; i < starCount; i++)
        {
            GameObject starGo;
            if (starMesh != null)
            {
                starGo = new GameObject($"StunStar_{i}");
                starGo.AddComponent<MeshFilter>().sharedMesh = starMesh;
                starGo.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
            else
            {
                starGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
                starGo.name = $"StunStar_{i}";
                Collider col = starGo.GetComponent<Collider>();
                if (col != null) Destroy(col);
                starGo.GetComponent<Renderer>().sharedMaterial = mat;
            }

            starGo.transform.SetParent(starsPivot, false);
            float angle = (i / (float)starCount) * Mathf.PI * 2f;
            starGo.transform.localPosition = new Vector3(Mathf.Cos(angle) * orbitRadius, 0f, Mathf.Sin(angle) * orbitRadius);
            starGo.transform.localScale = Vector3.one * starScale;
            stars[i] = starGo.transform;
        }

        BuildDizzyParticles(starsPivot, mat);
        starsPivot.gameObject.SetActive(false);
    }

    private Material GetStarMaterial()
    {
        if (starMaterial != null) return starMaterial;
        if (runtimeStarMaterial != null) return runtimeStarMaterial;

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Standard");

        runtimeStarMaterial = new Material(shader);
        runtimeStarMaterial.color = new Color(1f, 0.88f, 0.15f, 1f);
        return runtimeStarMaterial;
    }

    private void BuildDizzyParticles(Transform parent, Material mat)
    {
        GameObject psGo = new GameObject("StunDizzyParticles");
        psGo.transform.SetParent(parent, false);
        psGo.transform.localPosition = Vector3.zero;

        dizzyParticles = psGo.AddComponent<ParticleSystem>();
        var main = dizzyParticles.main;
        main.loop = true;
        main.playOnAwake = false;
        main.duration = 1f;
        main.startLifetime = 0.7f;
        main.startSpeed = 0.25f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.25f, 0.95f), new Color(1f, 0.65f, 0.1f, 0.95f));
        main.simulationSpace = ParticleSystemSimulationSpace.Local;

        var emission = dizzyParticles.emission;
        emission.rateOverTime = 14f;

        var shape = dizzyParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = orbitRadius * 0.9f;
        shape.rotation = new Vector3(90f, 0f, 0f);

        var velocity = dizzyParticles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.orbitalY = 3.5f;

        var sizeOverLifetime = dizzyParticles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

        ParticleSystemRenderer psRenderer = psGo.GetComponent<ParticleSystemRenderer>();
        psRenderer.sharedMaterial = mat;
    }

    private void UpdateStars()
    {
        if (starsPivot == null || stars == null) return;

        starsPivot.Rotate(Vector3.up, orbitSpeed * Time.deltaTime, Space.Self);

        for (int i = 0; i < stars.Length; i++)
        {
            Transform star = stars[i];
            if (star == null) continue;

            float angle = (i / (float)stars.Length) * Mathf.PI * 2f;
            float bob = Mathf.Sin(elapsed * starBobFrequency + i * 1.5f) * starBobAmplitude;
            star.localPosition = new Vector3(Mathf.Cos(angle) * orbitRadius, bob, Mathf.Sin(angle) * orbitRadius);
            star.Rotate(Vector3.up, orbitSpeed * 0.75f * Time.deltaTime, Space.Self);
        }
    }

    private void UpdateSway()
    {
        if (swayTarget == null || !hasBaseSwayRotation) return;

        float roll = Mathf.Sin(elapsed * swayFrequency) * swayAngle;
        float pitch = Mathf.Cos(elapsed * swayFrequency * 0.7f) * (swayAngle * 0.45f);
        swayTarget.localRotation = baseSwayRotation * Quaternion.Euler(pitch, 0f, roll);
    }
}
