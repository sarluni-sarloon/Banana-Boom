using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Transicion suave por fundido (DOTween) al iniciar partida desde el menu.
/// </summary>
public class SceneTransition : MonoBehaviour
{
    private static SceneTransition instance;
    private CanvasGroup canvasGroup;
    private bool isTransitioning;

    public static void LoadSceneWithFade(string sceneName, float fadeOutDuration = 0.35f, float fadeInDuration = 0.3f)
    {
        EnsureInstance();
        instance.StartFadeTransition(sceneName, fadeOutDuration, fadeInDuration);
    }

    private static void EnsureInstance()
    {
        if (instance != null) return;

        GameObject go = new GameObject("SceneTransitionOverlay", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        DontDestroyOnLoad(go);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        GameObject imgGo = new GameObject("FadePanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imgGo.transform.SetParent(go.transform, false);
        RectTransform rt = imgGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = imgGo.GetComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = true;

        instance = go.AddComponent<SceneTransition>();
        instance.canvasGroup = cg;
    }

    private void StartFadeTransition(string sceneName, float fadeOutDuration, float fadeInDuration)
    {
        if (isTransitioning) return;
        isTransitioning = true;

        canvasGroup.DOKill();
        canvasGroup.blocksRaycasts = true;
        canvasGroup.DOFade(1f, fadeOutDuration)
            .SetEase(Ease.InOutQuad)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                SceneManager.LoadScene(sceneName);
                canvasGroup.DOFade(0f, fadeInDuration)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .OnComplete(() =>
                    {
                        canvasGroup.blocksRaycasts = false;
                        isTransitioning = false;
                    });
            });
    }
}
