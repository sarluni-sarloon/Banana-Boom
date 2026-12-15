using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInitialScript : MonoBehaviour
{
    public Transform SpawnPoint1, SpawnPoint2;
    public GameObject Player1, Player2, mainCamera;

    public static event Action<Transform> transPlayer;
    private void Start()
    {
        GameObject player1 =Instantiate(ElegirPrefab(0), SpawnPoint1.position, SpawnPoint1.rotation);
        transPlayer?.Invoke(player1.transform);
        Debug.Log("Se mando el primer Player");
        player1.GetComponent<PlayerID>().playerID = 1;

        GameObject player2 = Instantiate(ElegirPrefab(1), SpawnPoint2.position, SpawnPoint2.rotation);
        transPlayer?.Invoke(player2.transform);
        Debug.Log("Se mando el Segundo Player");
        player2.GetComponent<PlayerID>().playerID = 2;

        //Unity solo admite un AudioListener activo: se deja el del jugador 1 y, cuando termina la partida,
        //PlayerControler.TakeFullScreen activa el del superviviente
        AudioListener listener2 = player2.GetComponentInChildren<AudioListener>();
        if (listener2 != null)
            listener2.enabled = false;

        AsignarDispositivos(player1.GetComponent<PlayerInput>(), player2.GetComponent<PlayerInput>());
        mainCamera.SetActive(false);
    }

    //CharacterSelect: 0 = personaje del prefab Player1 (Mono), 1 = el del prefab Player2 (Capucha).
    //Sin seleccion previa (GamePlay abierto directamente) cada jugador usa su prefab de siempre
    private GameObject ElegirPrefab(int slot)
    {
        if (!CharacterSelection.HasSelection) return slot == 0 ? Player1 : Player2;
        return CharacterSelection.GetCharacter(slot) == 0 ? Player1 : Player2;
    }

    //BB-014: los prefabs arrancan con el esquema Gamepad y PlayerInput reparte por su cuenta los dispositivos libres,
    //asi que con teclado y raton el segundo jugador se quedaba sin controles. Aqui se asigna esquema y dispositivo a cada uno:
    //2 o mas mandos: un mando por jugador. 1 mando: J1 teclado y raton, J2 el mando. Sin mandos: solo J1 con teclado y raton
    private void AsignarDispositivos(PlayerInput input1, PlayerInput input2)
    {
        if (input1 == null || input2 == null)
        {
            Debug.LogError("Falta el componente PlayerInput en un prefab de jugador");
            return;
        }

        //se sueltan los dispositivos que PlayerInput tomo al instanciar para repartirlos desde cero
        if (input1.user.valid) input1.user.UnpairDevices();
        if (input2.user.valid) input2.user.UnpairDevices();

        var mandos = Gamepad.all;
        bool hayTecladoYRaton = Keyboard.current != null && Mouse.current != null;

        if (mandos.Count >= 2)
        {
            input1.SwitchCurrentControlScheme("Gamepad", mandos[0]);
            input2.SwitchCurrentControlScheme("Gamepad", mandos[1]);
        }
        else if (hayTecladoYRaton)
        {
            input1.SwitchCurrentControlScheme("Keyboard&&Mouse", Keyboard.current, Mouse.current);
            if (mandos.Count == 1)
                input2.SwitchCurrentControlScheme("Gamepad", mandos[0]);
            else
                Debug.LogWarning("El jugador 2 no tiene controles: solo hay teclado y raton, conecta un mando");
        }
        else
        {
            Debug.LogWarning("No hay dispositivos suficientes para los dos jugadores (mandos: " + mandos.Count + ")");
            if (mandos.Count == 1)
                input1.SwitchCurrentControlScheme("Gamepad", mandos[0]);
        }
    }
}
