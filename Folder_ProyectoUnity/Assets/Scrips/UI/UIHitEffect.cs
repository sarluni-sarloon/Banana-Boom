using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UIHitEffect : MonoBehaviour
{
    //imagen roja a pantalla completa del HUD de ESTE jugador (empieza transparente); cada jugador tiene su propio destello
    [SerializeField] private Image damagePanel;
    [SerializeField] private float peakAlpha = 0.4f;
    [SerializeField] private float fadeInTime = 0.1f;
    [SerializeField] private float fadeOutTime = 0.3f;

    private Sequence flash;

    public void ShowDamage()
    {
        if (damagePanel == null)
            return;

        //un golpe seguido de otro reinicia el destello en vez de acumular tweens que se pisan
        flash?.Kill();

        flash = DOTween.Sequence().SetLink(damagePanel.gameObject);
        flash.Append(damagePanel.DOFade(peakAlpha, fadeInTime));
        flash.Append(damagePanel.DOFade(0f, fadeOutTime));
    }

    private void OnDisable()
    {
        //si el HUD se desactiva a mitad del destello (por ejemplo al morir), no queda un tinte rojo fijo
        flash?.Kill();

        if (damagePanel != null)
        {
            Color c = damagePanel.color;
            c.a = 0f;
            damagePanel.color = c;
        }
    }
}
