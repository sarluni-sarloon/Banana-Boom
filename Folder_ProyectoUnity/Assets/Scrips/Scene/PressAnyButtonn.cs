using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PressAnyButtonn : MonoBehaviour
{
    [Header("Opcional")]
    [SerializeField] private AudioClip confirmClip;
    [SerializeField] private MenuEffectsController menuEffects;

    private bool waitingRelease = false;
    private bool confirmAnimDone = false;
    private bool loaded = false;

    private void Awake()
    {
        if (menuEffects == null)
            menuEffects = FindFirstObjectByType<MenuEffectsController>();
    }

    private void Update()
    {
        if (loaded || Time.timeSinceLevelLoad < 0.15f)
            return;

        if (!waitingRelease)
        {
            if (Input.anyKeyDown || AnyGamepadButtonPressedThisFrame())
            {
                waitingRelease = true;
                PlayConfirmSound();

                if (menuEffects != null)
                {
                    menuEffects.PlayPressConfirmEffect(() => confirmAnimDone = true);
                }
                else
                {
                    confirmAnimDone = true;
                }
            }
            return;
        }

        if (!confirmAnimDone)
            return;

        // Esperar a que se suelte la tecla, boton del mouse o mando
        // para que no llegue ningun release residual al primer frame de Looby.
        bool mouseBusy = Mouse.current != null &&
            (Mouse.current.leftButton.isPressed || Mouse.current.leftButton.wasReleasedThisFrame ||
             Mouse.current.rightButton.isPressed || Mouse.current.rightButton.wasReleasedThisFrame);

        bool gamepadBusy = AnyGamepadButtonHeld();

        if (!Input.anyKey && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2)
            && !mouseBusy && !gamepadBusy)
        {
            loaded = true;
            SceneTransition.LoadSceneWithFade("Looby", 0.28f, 0.28f);
        }
    }

    private void PlayConfirmSound()
    {
        if (confirmClip == null) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(confirmClip);
        }
        else if (Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(confirmClip, Camera.main.transform.position);
        }
    }

    private static bool AnyGamepadButtonPressedThisFrame()
    {
        foreach (Gamepad gp in Gamepad.all)
        {
            foreach (InputControl control in gp.allControls)
            {
                if (control is ButtonControl btn && !btn.synthetic && btn.wasPressedThisFrame)
                    return true;
            }
        }
        return false;
    }

    private static bool AnyGamepadButtonHeld()
    {
        foreach (Gamepad gp in Gamepad.all)
        {
            foreach (InputControl control in gp.allControls)
            {
                if (control is ButtonControl btn && !btn.synthetic && (btn.isPressed || btn.wasReleasedThisFrame))
                    return true;
            }
        }
        return false;
    }
}
