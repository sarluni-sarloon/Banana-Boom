using UnityEngine;
using DG.Tweening;

public class WeaponEffects : MonoBehaviour
{
    [Header("Switch Animation")]
    [SerializeField] private float animDuration = 0.25f;
    [SerializeField] private Vector3 hiddenOffset = new Vector3(0.5f, -0.5f, 0);

    private Vector3 originalPos;
    private bool hasOrigin;
    private Tween switchTween;

    private void Awake()
    {
        if (!hasOrigin)
        {
            originalPos = transform.localPosition;
            hasOrigin = true;
        }
    }

    public void SetOrigin(Vector3 origin)
    {
        originalPos = origin;
        hasOrigin = true;
    }

    public void PlaySwitchTween()
    {
        if (!hasOrigin)
        {
            originalPos = transform.localPosition;
            hasOrigin = true;
        }

        switchTween?.Kill();
        transform.localPosition = originalPos + hiddenOffset;
        switchTween = transform.DOLocalMove(originalPos, animDuration)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        switchTween?.Kill();
        if (hasOrigin)
        {
            transform.localPosition = originalPos;
        }
    }
}