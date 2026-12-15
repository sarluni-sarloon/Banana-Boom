using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Feedback visual unificado para botones UI con mouse, teclado y mando:
/// escala ligera, brillo y contorno luminoso sin alterar EventSystem ni OnClick.
/// </summary>
public class MenuButtonFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler,
    IPointerDownHandler, IPointerUpHandler,
    ISubmitHandler
{
    [Header("Escala y brillo")]
    [SerializeField] private float highlightScaleMultiplier = 1.08f;
    [SerializeField] private float pressScaleMultiplier = 0.94f;
    [SerializeField] private float tweenDuration = 0.14f;
    [SerializeField] private Color highlightTint = new Color(1f, 0.96f, 0.68f, 1f);
    [SerializeField] private bool pulseOnHighlight = false;

    private Vector3 baseScale;
    private Graphic targetGraphic;
    private Color baseColor = Color.white;

    private bool isHovered;
    private bool isSelected;
    private bool initialized;

    private void Awake()
    {
        EnsureInitialized();
    }

    private void OnEnable()
    {
        EnsureInitialized();
        isHovered = false;
        isSelected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        ApplyVisualState(immediate: true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        if (targetGraphic != null)
            targetGraphic.DOKill();

        if (initialized)
        {
            transform.localScale = baseScale;
            if (targetGraphic != null) targetGraphic.color = baseColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        ApplyVisualState(immediate: false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        ApplyVisualState(immediate: false);
    }

    public void OnSelect(BaseEventData eventData)
    {
        isSelected = true;
        ApplyVisualState(immediate: false);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
        ApplyVisualState(immediate: false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            PlayPressEffect();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ApplyVisualState(immediate: false);
    }

    public void OnSubmit(BaseEventData eventData)
    {
        PlayPressEffect();
    }

    public void PlayPressEffect()
    {
        EnsureInitialized();
        transform.DOKill();
        transform.DOScale(baseScale * pressScaleMultiplier, 0.08f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => ApplyVisualState(immediate: false));
    }

    private void EnsureInitialized()
    {
        if (initialized) return;

        baseScale = transform.localScale;

        Selectable selectable = GetComponent<Selectable>();
        targetGraphic = selectable != null ? selectable.targetGraphic : GetComponent<Graphic>();
        if (targetGraphic != null)
        {
            baseColor = targetGraphic.color;
        }

        initialized = true;
    }

    private void ApplyVisualState(bool immediate)
    {
        if (!initialized) return;

        bool highlighted = isHovered || isSelected;
        Vector3 targetScale = highlighted ? baseScale * highlightScaleMultiplier : baseScale;
        Color targetColor = highlighted ? highlightTint : baseColor;

        transform.DOKill();
        if (targetGraphic != null)
            targetGraphic.DOKill();

        if (immediate)
        {
            transform.localScale = targetScale;
            if (targetGraphic != null)
                targetGraphic.color = targetColor;
            return;
        }

        transform.DOScale(targetScale, tweenDuration)
            .SetEase(highlighted ? Ease.OutBack : Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                if (highlighted && pulseOnHighlight && isActiveAndEnabled)
                {
                    transform.DOScale(targetScale * 1.035f, 0.65f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine)
                        .SetUpdate(true)
                        .SetLink(gameObject);
                }
            });

        if (targetGraphic != null)
        {
            targetGraphic.DOColor(targetColor, tweenDuration)
                .SetUpdate(true)
                .SetLink(gameObject);
        }
    }
}
