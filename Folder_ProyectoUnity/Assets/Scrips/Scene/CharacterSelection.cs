using UnityEngine;

/// <summary>
/// Resultado de la escena CharacterSelect para que GamePlay sepa que personaje eligio cada jugador.
/// Indice 0 = personaje del prefab Player1 de PlayerInitialScript (Mono), 1 = el del prefab Player2 (Capucha).
/// Si nadie ha elegido (por ejemplo, se abre GamePlay directamente) HasSelection es false y GamePlay usa sus valores por defecto.
/// </summary>
public static class CharacterSelection
{
    public const int SlotCount = 2;

    private static readonly int[] choices = new int[SlotCount];

    public static bool HasSelection { get; private set; }

    public static int GetCharacter(int slot)
    {
        if (slot < 0 || slot >= SlotCount) return slot;
        return choices[slot];
    }

    public static void Set(int character1, int character2)
    {
        choices[0] = character1;
        choices[1] = character2;
        HasSelection = true;
    }

    public static void Clear()
    {
        for (int i = 0; i < SlotCount; i++) choices[i] = i;
        HasSelection = false;
    }

    //con "Enter Play Mode" sin recargar dominio los estaticos sobrevivirian entre partidas
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        Clear();
    }
}
