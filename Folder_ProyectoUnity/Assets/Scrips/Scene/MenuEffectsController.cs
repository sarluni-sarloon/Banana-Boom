using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Efectos visuales de la escena Menu: respiracion del logo con resplandor,
/// pulso de "Press Any Button", particulas luminosas e iluminacion ambiental.
/// </summary>
public class MenuEffectsController : MonoBehaviour
{
    [Header("Referencias de escena")]
    [SerializeField] private RectTransform logoTransform;
    [SerializeField] private Image pressAnyButtonImage;
    [SerializeField] private Light ambientDirectionalLight;
    [SerializeField] private Material particleMaterial;

    [Header("Logo")]
    [SerializeField] private float logoBreathScale = 1.045f;
    [SerializeField] private float logoBreathDuration = 2.2f;
    [SerializeField] private Color glowColor = new Color(1f, 0.86f, 0.28f, 0.48f);

    [Header("Press Any Button")]
    [SerializeField] private float pressPulseScale = 1.06f;
    [SerializeField] private float pressPulseDuration = 0.9f;
    [SerializeField] private Color pressBrightColor = new Color(1f, 0.96f, 0.65f, 1f);

    [Header("Iluminacion y particulas")]
    [SerializeField] private float lightPulseDelta = 0.18f;
    [SerializeField] private float lightPulseDuration = 2.8f;

    private Texture2D runtimeGlowTexture;
    private Sprite runtimeGlowSprite;
    private Material runtimeParticleMaterial;
    private Vector3 pressBaseScale = Vector3.one;

    private void Start()
    {
        SetupLogoAnimation();
        SetupLogoGlow();
        SetupPressAnyButtonPulse();
        SetupAmbientLighting();
        SetupAmbientParticles();
    }

    private void OnDestroy()
    {
        if (runtimeGlowSprite != null) Destroy(runtimeGlowSprite);
        if (runtimeGlowTexture != null) Destroy(runtimeGlowTexture);
        if (runtimeParticleMaterial != null) Destroy(runtimeParticleMaterial);
    }

    private void SetupLogoAnimation()
    {
        if (logoTransform == null) return;

        Vector3 baseScale = logoTransform.localScale;
        logoTransform.DOScale(baseScale * logoBreathScale, logoBreathDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(logoTransform.gameObject);
    }

    private void SetupLogoGlow()
    {
        if (logoTransform == null || logoTransform.parent == null) return;

        runtimeGlowSprite = CreateRadialGlowSprite();

        GameObject glowGo = new GameObject("LogoGlow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        glowGo.transform.SetParent(logoTransform.parent, false);
        glowGo.transform.SetSiblingIndex(logoTransform.GetSiblingIndex());

        RectTransform glowRt = glowGo.GetComponent<RectTransform>();
        glowRt.anchorMin = logoTransform.anchorMin;
        glowRt.anchorMax = logoTransform.anchorMax;
        glowRt.pivot = logoTransform.pivot;
        glowRt.anchoredPosition = logoTransform.anchoredPosition;
        glowRt.sizeDelta = logoTransform.sizeDelta * 1.45f;
        glowRt.localScale = logoTransform.localScale;
        glowRt.localRotation = logoTransform.localRotation;

        Image glowImg = glowGo.GetComponent<Image>();
        glowImg.sprite = runtimeGlowSprite;
        glowImg.color = glowColor;
        glowImg.raycastTarget = false;

        Vector3 baseGlowScale = glowRt.localScale;
        glowRt.DOScale(baseGlowScale * 1.12f, logoBreathDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(glowGo);

        glowImg.DOFade(glowColor.a * 0.45f, logoBreathDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(glowGo);
    }

    private void SetupPressAnyButtonPulse()
    {
        if (pressAnyButtonImage == null) return;

        RectTransform rt = pressAnyButtonImage.rectTransform;
        pressBaseScale = rt.localScale;
        rt.DOScale(pressBaseScale * pressPulseScale, pressPulseDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(pressAnyButtonImage.gameObject);

        pressAnyButtonImage.DOColor(pressBrightColor, pressPulseDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(pressAnyButtonImage.gameObject);
    }

    public void PlayPressConfirmEffect(System.Action onComplete = null)
    {
        if (pressAnyButtonImage == null)
        {
            onComplete?.Invoke();
            return;
        }

        RectTransform rt = pressAnyButtonImage.rectTransform;
        rt.DOKill();
        pressAnyButtonImage.DOKill();

        Sequence seq = DOTween.Sequence().SetUpdate(true).SetLink(pressAnyButtonImage.gameObject);
        seq.Append(rt.DOScale(pressBaseScale * 0.90f, 0.06f).SetEase(Ease.OutQuad));
        seq.Join(pressAnyButtonImage.DOColor(new Color(1f, 0.90f, 0.25f, 1f), 0.06f));
        seq.Append(rt.DOScale(pressBaseScale * 1.14f, 0.12f).SetEase(Ease.OutBack));
        seq.Join(pressAnyButtonImage.DOColor(Color.white, 0.12f));
        seq.OnComplete(() => onComplete?.Invoke());
    }

    private void SetupAmbientLighting()
    {
        if (ambientDirectionalLight != null)
        {
            float baseIntensity = ambientDirectionalLight.intensity;
            DOTween.To(
                    () => ambientDirectionalLight.intensity,
                    v => ambientDirectionalLight.intensity = v,
                    baseIntensity + lightPulseDelta,
                    lightPulseDuration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine)
                .SetUpdate(true)
                .SetLink(ambientDirectionalLight.gameObject);
        }
    }

    private void SetupAmbientParticles()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        GameObject psGo = new GameObject("MenuAmbientParticles");
        psGo.transform.SetParent(cam.transform, false);
        psGo.transform.localPosition = new Vector3(0f, -1.5f, 8f);

        ParticleSystem ps = psGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 6.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.92f, 0.4f, 0.55f),
            new Color(0.65f, 1f, 0.45f, 0.45f));
        main.maxParticles = 45;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;

        var emission = ps.emission;
        emission.rateOverTime = 7f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(14f, 6f, 2f);

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.y = 0.35f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.25f), new GradientAlphaKey(0.8f, 0.75f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = grad;

        ParticleSystemRenderer psRenderer = psGo.GetComponent<ParticleSystemRenderer>();
        psRenderer.sharedMaterial = GetParticleMaterial();
        ps.Play();
    }

    private Material GetParticleMaterial()
    {
        if (particleMaterial != null) return particleMaterial;
        if (runtimeParticleMaterial != null) return runtimeParticleMaterial;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        runtimeParticleMaterial = new Material(shader);
        runtimeParticleMaterial.color = Color.white;
        return runtimeParticleMaterial;
    }

    private Sprite CreateRadialGlowSprite()
    {
        const int size = 128;
        runtimeGlowTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float dist = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float alpha = Mathf.Pow(1f - dist, 2.2f);
                runtimeGlowTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        runtimeGlowTexture.Apply();

        return Sprite.Create(runtimeGlowTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }
}
