using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonScene : MonoBehaviour
{
    public enum TipoBoton
    {
        Jugar,
        MenuPrincipal,
        Looby,
        Exit,
        Creditos,
        SeleccionPersonajes
    }

    public TipoBoton tipo;

    private bool ignoreInitialRelease;

    private void Awake()
    {
        if (Mouse.current != null && (Mouse.current.leftButton.isPressed || Mouse.current.leftButton.wasReleasedThisFrame))
        {
            ignoreInitialRelease = true;
        }
    }

    private void Update()
    {
        if (ignoreInitialRelease && (Mouse.current == null ||
            (!Mouse.current.leftButton.isPressed && !Mouse.current.leftButton.wasReleasedThisFrame)))
        {
            ignoreInitialRelease = false;
        }
    }

    public void EjecutarAccion()
    {
        // Ignora un release residual del clic que trajo al usuario desde otra escena (p. ej. Menu -> Looby).
        if (ignoreInitialRelease || (Time.timeSinceLevelLoad < 0.05f && Mouse.current != null &&
            Mouse.current.leftButton.wasReleasedThisFrame && !Mouse.current.leftButton.wasPressedThisFrame))
        {
            return;
        }

        switch (tipo)
        {
            case TipoBoton.Jugar:
                SceneEvents.Jugar();
                break;

            case TipoBoton.Looby:
                SceneEvents.Lobby();
                break;

            case TipoBoton.MenuPrincipal:
                SceneEvents.VolverMenu();
                break;

            case TipoBoton.Exit:
                SceneEvents.Exit();
                break;
            case TipoBoton.Creditos:
                SceneEvents.Creditos();
                break;
            case TipoBoton.SeleccionPersonajes:
                SceneEvents.SeleccionPersonajes();
                break;

            default:
                Debug.LogWarning("El tipo de boton no esta configurado");
                break;
        }
    }
}
