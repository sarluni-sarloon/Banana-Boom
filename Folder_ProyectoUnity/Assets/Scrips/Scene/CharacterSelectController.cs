using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

/// <summary>
/// Seleccion local de personajes para 2 jugadores (Looby -> CharacterSelect -> GamePlay).
/// Reparte los dispositivos igual que PlayerInitialScript en GamePlay para que cada jugador conserve su mando:
/// 2 o mas mandos: P1 = primer mando, P2 = segundo. 1 mando: P1 teclado, P2 el mando. Sin mandos: solo P1 con teclado.
/// Controles (los mismos del esquema existente): stick/cruceta (A/D o flechas en teclado) cambian, A (Espacio/Enter) confirma, B (Esc) cancela.
/// </summary>
public class CharacterSelectController : MonoBehaviour
{
    [Serializable]
    public class PlayerSlot
    {
        public string label = "P1";
        [Tooltip("Vista previa de cada personaje, en el mismo orden que characterNames")]
        public GameObject[] previews;
        [Tooltip("Mensaje 'pulsa un boton' mientras el jugador no se ha unido")]
        public GameObject joinPrompt;
        [Tooltip("Flechas y placa de nombre, visibles cuando el jugador se une")]
        public GameObject selectionGroup;
        public TMP_Text nameLabel;
        public RectTransform namePlate;
        public RectTransform arrowLeft;
        public RectTransform arrowRight;
        public GameObject readyBadge;

        [NonSerialized] public bool joined;
        [NonSerialized] public bool ready;
        [NonSerialized] public int index;
        [NonSerialized] public Gamepad pad;
        [NonSerialized] public bool keyboard;
        [NonSerialized] public bool stickHeld;
        [NonSerialized] public Vector3[] basePos;
        [NonSerialized] public Quaternion[] baseRot;
        [NonSerialized] public Vector3[] baseScale;
    }

    [Header("Personajes (indice 0 = Mono, 1 = Capucha; mismo orden que los prefabs de PlayerInitialScript)")]
    [SerializeField] private string[] characterNames = { "Mono", "Capucha" };
    [SerializeField] private PlayerSlot[] slots = new PlayerSlot[2];

    [Header("UI")]
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text hintLabel;

    [Header("Escenas")]
    [SerializeField] private string gameplayScene = "GamePlay";
    [SerializeField] private string lobbyScene = "Looby";

    [Header("Opciones")]
    [Tooltip("Si esta activo, GamePlay carga solo cuando ambos confirman; si no, hay que pulsar COMENZAR (clic o A)")]
    [SerializeField] private bool autoStartWhenReady = false;
    [Tooltip("Ignora entradas justo al cargar la escena para no heredar la pulsacion que abrio esta pantalla")]
    [SerializeField] private float inputDelay = 0.3f;

    private bool loading;
    private Tween startPulse;
    private string lastHint;

    private void Awake()
    {
        Clear();
        for (int i = 0; i < slots.Length; i++)
        {
            PlayerSlot s = slots[i];
            int n = s.previews.Length;
            s.basePos = new Vector3[n];
            s.baseRot = new Quaternion[n];
            s.baseScale = new Vector3[n];
            for (int p = 0; p < n; p++)
            {
                Transform t = s.previews[p].transform;
                s.basePos[p] = t.localPosition;
                s.baseRot[p] = t.localRotation;
                s.baseScale[p] = t.localScale;
                s.previews[p].SetActive(false);
            }
        }
    }

    private void Clear()
    {
        CharacterSelection.Clear();
    }

    private void Start()
    {
        foreach (PlayerSlot s in slots)
        {
            if (s.joinPrompt != null) s.joinPrompt.SetActive(true);
            if (s.selectionGroup != null) s.selectionGroup.SetActive(false);
            if (s.readyBadge != null) s.readyBadge.SetActive(false);
        }

        if (startButton != null)
        {
            startButton.interactable = false;
            startButton.onClick.AddListener(StartGame);
        }
        RefreshHint();
    }

    private void Update()
    {
        if (loading) return;

        AssignDevices();
        AnimatePreviews();
        RefreshHint();

        if (Time.timeSinceLevelLoad < inputDelay) return;

        bool allReadyAtFrameStart = AllReady();

        for (int i = 0; i < slots.Length; i++)
        {
            PlayerSlot s = slots[i];

            //un mando que se desconecta libera su puesto
            if (s.joined && s.pad != null && !s.pad.added)
            {
                Leave(i);
                continue;
            }

            if (!s.joined)
            {
                if (HasDevice(s) && AnyButtonPressed(s)) Join(i);
                continue;
            }

            if (s.ready)
            {
                if (BackPressed(s)) Unconfirm(i);
                else if (allReadyAtFrameStart && ConfirmPressed(s))
                {
                    StartGame();
                    return;
                }
                continue;
            }

            int dir = ReadNavigation(s);
            if (dir != 0) ChangeCharacter(i, dir);

            if (ConfirmPressed(s)) Confirm(i);
            else if (BackPressed(s)) Back(i);
        }
    }

    // ---------------------------------------------------------------- dispositivos

    private void AssignDevices()
    {
        var pads = Gamepad.all;
        bool kb = Keyboard.current != null;

        if (pads.Count >= 2)
        {
            Bind(slots[0], pads[0], false);
            Bind(slots[1], pads[1], false);
        }
        else if (pads.Count == 1)
        {
            Bind(slots[0], null, kb);
            Bind(slots[1], pads[0], false);
        }
        else
        {
            Bind(slots[0], null, kb);
            Bind(slots[1], null, false);
        }
    }

    private static void Bind(PlayerSlot s, Gamepad pad, bool keyboard)
    {
        if (s.joined) return; //una vez unido, el jugador conserva su dispositivo
        s.pad = pad;
        s.keyboard = keyboard;
    }

    private static bool HasDevice(PlayerSlot s)
    {
        return s.pad != null || s.keyboard;
    }

    private static bool AnyButtonPressed(PlayerSlot s)
    {
        if (s.pad != null)
        {
            foreach (InputControl control in s.pad.allControls)
            {
                if (control is ButtonControl btn && !btn.synthetic && btn.wasPressedThisFrame)
                    return true;
            }
            return false;
        }
        return s.keyboard && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
    }

    private static bool ConfirmPressed(PlayerSlot s)
    {
        if (s.pad != null) return s.pad.buttonSouth.wasPressedThisFrame;
        Keyboard kb = Keyboard.current;
        return s.keyboard && kb != null &&
               (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
    }

    private static bool BackPressed(PlayerSlot s)
    {
        if (s.pad != null) return s.pad.buttonEast.wasPressedThisFrame;
        Keyboard kb = Keyboard.current;
        return s.keyboard && kb != null &&
               (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame);
    }

    private static int ReadNavigation(PlayerSlot s)
    {
        int dir = 0;
        if (s.pad != null)
        {
            Gamepad p = s.pad;
            if (p.dpad.left.wasPressedThisFrame) dir = -1;
            else if (p.dpad.right.wasPressedThisFrame) dir = 1;

            float x = p.leftStick.x.ReadValue();
            if (dir == 0 && !s.stickHeld && Mathf.Abs(x) > 0.6f)
            {
                dir = x < 0f ? -1 : 1;
                s.stickHeld = true;
            }
            if (Mathf.Abs(x) < 0.3f) s.stickHeld = false;
        }
        else if (s.keyboard && Keyboard.current != null)
        {
            Keyboard kb = Keyboard.current;
            if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame) dir = -1;
            else if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame) dir = 1;
        }
        return dir;
    }

    // ---------------------------------------------------------------- estados

    private void Join(int i)
    {
        PlayerSlot s = slots[i];
        s.joined = true;
        s.ready = false;
        s.stickHeld = true; //evita que el stick que sigue inclinado cambie de personaje al unirse

        if (s.joinPrompt != null) s.joinPrompt.SetActive(false);
        if (s.selectionGroup != null) s.selectionGroup.SetActive(true);
        if (s.readyBadge != null) s.readyBadge.SetActive(false);

        s.index = -1;
        SetCharacter(i, PickFreeIndex(i, i % characterNames.Length));
        RefreshStartState();
    }

    private void Leave(int i)
    {
        PlayerSlot s = slots[i];
        if (s.index >= 0 && s.index < s.previews.Length) s.previews[s.index].SetActive(false);
        s.joined = false;
        s.ready = false;
        if (s.joinPrompt != null) s.joinPrompt.SetActive(true);
        if (s.selectionGroup != null) s.selectionGroup.SetActive(false);
        if (s.readyBadge != null) s.readyBadge.SetActive(false);
        RefreshStartState();
    }

    private void Back(int i)
    {
        //si el otro jugador sigue unido, B solo suelta el puesto de este; si es el ultimo, se vuelve al Lobby
        for (int j = 0; j < slots.Length; j++)
        {
            if (j != i && slots[j].joined)
            {
                Leave(i);
                return;
            }
        }
        ReturnToLobby();
    }

    private void Confirm(int i)
    {
        PlayerSlot s = slots[i];
        if (TakenByOther(i, s.index))
        {
            if (s.namePlate != null)
            {
                s.namePlate.DOComplete();
                s.namePlate.DOShakeAnchorPos(0.25f, 14f, 30).SetLink(gameObject);
            }
            return;
        }

        s.ready = true;
        if (s.readyBadge != null)
        {
            s.readyBadge.SetActive(true);
            Transform t = s.readyBadge.transform;
            t.DOKill();
            t.localScale = Vector3.one * 0.6f;
            t.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        //si el otro jugador seguia mirando este mismo personaje, se le mueve a uno libre
        for (int j = 0; j < slots.Length; j++)
        {
            PlayerSlot o = slots[j];
            if (j != i && o.joined && !o.ready && o.index == s.index)
                SetCharacter(j, PickFreeIndex(j, (s.index + 1) % characterNames.Length));
        }
        RefreshStartState();
    }

    private void Unconfirm(int i)
    {
        PlayerSlot s = slots[i];
        s.ready = false;
        if (s.readyBadge != null) s.readyBadge.SetActive(false);
        RefreshStartState();
    }

    private void ChangeCharacter(int i, int dir)
    {
        PlayerSlot s = slots[i];
        int n = characterNames.Length;
        for (int step = 1; step < n; step++)
        {
            int candidate = (((s.index + dir * step) % n) + n) % n;
            if (TakenByOther(i, candidate)) continue;

            SetCharacter(i, candidate);
            RectTransform arrow = dir < 0 ? s.arrowLeft : s.arrowRight;
            if (arrow != null)
            {
                arrow.DOComplete();
                arrow.DOPunchScale(Vector3.one * 0.25f, 0.2f).SetLink(gameObject);
            }
            return;
        }
    }

    private void SetCharacter(int i, int newIndex)
    {
        PlayerSlot s = slots[i];
        if (s.index >= 0 && s.index < s.previews.Length) s.previews[s.index].SetActive(false);
        s.index = newIndex;

        GameObject preview = s.previews[newIndex];
        preview.SetActive(true);
        Transform t = preview.transform;
        t.DOKill();
        t.localScale = s.baseScale[newIndex] * 0.8f;
        t.DOScale(s.baseScale[newIndex], 0.28f).SetEase(Ease.OutBack).SetLink(gameObject);

        if (s.nameLabel != null) s.nameLabel.text = characterNames[newIndex];
        if (s.namePlate != null)
        {
            s.namePlate.DOComplete();
            s.namePlate.DOPunchScale(Vector3.one * 0.08f, 0.2f).SetLink(gameObject);
        }
    }

    private bool TakenByOther(int i, int character)
    {
        for (int j = 0; j < slots.Length; j++)
        {
            if (j != i && slots[j].joined && slots[j].ready && slots[j].index == character) return true;
        }
        return false;
    }

    private int PickFreeIndex(int i, int preferred)
    {
        int n = characterNames.Length;
        for (int k = 0; k < n; k++)
        {
            int candidate = (preferred + k) % n;
            if (!TakenByOther(i, candidate)) return candidate;
        }
        return preferred;
    }

    private bool AllReady()
    {
        foreach (PlayerSlot s in slots)
        {
            if (!s.joined || !s.ready) return false;
        }
        return true;
    }

    // ---------------------------------------------------------------- COMENZAR y salidas

    private void RefreshStartState()
    {
        bool all = AllReady();
        if (startButton != null)
        {
            startButton.interactable = all;
            startPulse?.Kill();
            startButton.transform.localScale = Vector3.one;
            if (all)
            {
                startPulse = startButton.transform.DOScale(1.06f, 0.55f)
                    .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
            }
        }
        RefreshHint();

        if (all && autoStartWhenReady) StartGame();
    }

    private void StartGame()
    {
        if (loading || !AllReady()) return;
        loading = true;

        CharacterSelection.Set(slots[0].index, slots[1].index);
        if (startButton != null) startButton.interactable = false;
        SceneTransition.LoadSceneWithFade(gameplayScene);
    }

    private void ReturnToLobby()
    {
        if (loading) return;
        loading = true;

        CharacterSelection.Clear();
        SceneTransition.LoadSceneWithFade(lobbyScene, 0.28f, 0.28f);
    }

    private void RefreshHint()
    {
        if (hintLabel == null) return;

        string text = string.Empty;
        if (AllReady()) text = "Pulsa A o haz clic en COMENZAR";
        else if (!HasDevice(slots[1]) && !slots[1].joined) text = "Conecta un mando para el jugador 2";

        if (text != lastHint)
        {
            lastHint = text;
            hintLabel.text = text;
        }
    }

    private void AnimatePreviews()
    {
        float time = Time.time;
        for (int i = 0; i < slots.Length; i++)
        {
            PlayerSlot s = slots[i];
            if (!s.joined || s.index < 0) continue;

            Transform t = s.previews[s.index].transform;
            t.localPosition = s.basePos[s.index] + Vector3.up * (Mathf.Sin(time * 2f + i) * 0.04f);
            t.localRotation = Quaternion.Euler(0f, Mathf.Sin(time * 0.9f + i) * 10f, 0f) * s.baseRot[s.index];
        }
    }
}
