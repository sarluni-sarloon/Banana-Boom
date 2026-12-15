using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Manejo del lobby con mando o teclado (los clics de raton siguen igual, no se toca ButtonScene ni SceneEvents).
/// - Elige el boton inicial: con mando conectado se selecciona Play al entrar; sin mando, al primer movimiento de cruceta, stick o flechas.
/// - Navegacion explicita entre los botones y, con el panel de opciones abierto, entre sus sliders y su boton de cerrar.
/// - Panel abierto: la seleccion pasa al primer slider; al cerrarlo vuelve al boton Options.
/// - B (mando) o Esc: cierra el panel si esta abierto; si no, vuelve al menu (igual que pulsar Volver al menu).
/// </summary>
public class LobbyMenuController : MonoBehaviour
{
    [Header("Botones del lobby")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button optionsButton;

    [Header("Panel de opciones")]
    [SerializeField] private GameObject optionsPanel;
    [Tooltip("De arriba a abajo: sliders de volumen y, al final, el boton de cerrar el panel")]
    [SerializeField] private Selectable[] panelItems;

    [Header("Opciones")]
    [Tooltip("Ignora B/Esc justo al cargar la escena para no heredar la pulsacion que abrio esta pantalla")]
    [SerializeField] private float inputDelay = 0.3f;

    private bool panelWasOpen;

    private void Start()
    {
        SetupNavigation();
        panelWasOpen = IsPanelOpen();

        if (Gamepad.all.Count > 0)
            Select(playButton);
    }

    private void Update()
    {
        if (EventSystem.current == null) return;

        bool open = IsPanelOpen();
        if (open != panelWasOpen)
        {
            panelWasOpen = open;
            Select(open ? FirstPanelItem() : optionsButton);
        }

        if (Time.timeSinceLevelLoad < inputDelay) return;

        if (CancelPressed())
        {
            if (open) optionsPanel.SetActive(false);
            else if (backButton != null) backButton.onClick.Invoke();
            return;
        }

        //si no hay nada seleccionado (p. ej. tras un clic en el fondo), el primer movimiento recupera la seleccion
        GameObject current = EventSystem.current.currentSelectedGameObject;
        if ((current == null || !current.activeInHierarchy) && NavigationPressed())
            Select(open ? FirstPanelItem() : playButton);
    }

    // ---------------------------------------------------------------- navegacion

    private void SetupNavigation()
    {
        //lobby: Play y Creditos a la derecha, Volver y Exit abajo a la izquierda, Options arriba a la derecha
        Link(playButton, optionsButton, creditsButton, backButton, null);
        Link(creditsButton, playButton, null, backButton, null);
        Link(optionsButton, null, playButton, playButton, null);
        Link(backButton, null, exitButton, null, playButton);
        Link(exitButton, backButton, null, null, creditsButton);

        //panel: lista vertical. Izquierda y derecha quedan libres para que los sliders cambien de valor
        if (panelItems == null) return;
        for (int i = 0; i < panelItems.Length; i++)
        {
            Selectable up = i > 0 ? panelItems[i - 1] : null;
            Selectable down = i < panelItems.Length - 1 ? panelItems[i + 1] : null;
            Link(panelItems[i], up, down, null, null);
        }
    }

    private static void Link(Selectable s, Selectable up, Selectable down, Selectable left, Selectable right)
    {
        if (s == null) return;
        Navigation nav = new Navigation();
        nav.mode = Navigation.Mode.Explicit;
        nav.selectOnUp = up;
        nav.selectOnDown = down;
        nav.selectOnLeft = left;
        nav.selectOnRight = right;
        s.navigation = nav;
    }

    private bool IsPanelOpen()
    {
        return optionsPanel != null && optionsPanel.activeSelf;
    }

    private Selectable FirstPanelItem()
    {
        return panelItems != null && panelItems.Length > 0 ? panelItems[0] : null;
    }

    private static void Select(Selectable s)
    {
        if (s == null || !s.gameObject.activeInHierarchy || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(s.gameObject);
    }

    // ---------------------------------------------------------------- entradas

    private static bool CancelPressed()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null && pad.buttonEast.wasPressedThisFrame) return true;

        Keyboard kb = Keyboard.current;
        return kb != null && kb.escapeKey.wasPressedThisFrame;
    }

    private static bool NavigationPressed()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null &&
            (pad.dpad.up.wasPressedThisFrame || pad.dpad.down.wasPressedThisFrame ||
             pad.dpad.left.wasPressedThisFrame || pad.dpad.right.wasPressedThisFrame ||
             pad.leftStick.ReadValue().sqrMagnitude > 0.36f))
            return true;

        Keyboard kb = Keyboard.current;
        return kb != null &&
               (kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame ||
                kb.leftArrowKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame ||
                kb.wKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame ||
                kb.sKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame);
    }
}
