using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private bool gameEnded = false;

    [Header("Final de partida")]
    //tiempo que se ve el efecto de muerte en la mitad del jugador caido (el efecto dura unos 1,6 s)
    [SerializeField] private float deathEffectTime = 1.6f;
    //tiempo con el superviviente a pantalla completa antes de la pantalla de victoria
    [SerializeField] private float fullScreenTime = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Este objeto persiste entre escenas: se reinicia el estado en cada carga para que cada partida pueda terminar
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        gameEnded = false;
    }

    public void PlayerDied(int playerID)
    {
        if (gameEnded) return;
        gameEnded = true;

        //playerID es el jugador que murio: gana el otro
        StartCoroutine(EndMatch(playerID == 1 ? "Win P2" : "Win P1"));
    }

    //este objeto persiste entre escenas, asi que la secuencia sigue aunque el jugador caido ya no este activo
private IEnumerator EndMatch(string winScene)
    {
        //1) se ve el efecto de muerte en la mitad del jugador caido (inmovil, su camara sigue activa)
        yield return new WaitForSeconds(deathEffectTime);

        //2) primero se retira la camara de los caidos (con ella desaparece su AudioListener) y despues el superviviente
        //ocupa toda la pantalla y activa el suyo: asi nunca hay dos AudioListener activos a la vez, sea cual sea el orden
        PlayerControler[] players = FindObjectsByType<PlayerControler>(FindObjectsSortMode.None);

        foreach (PlayerControler player in players)
        {
            if (player.IsDead)
                player.RemoveCamera();
        }

        foreach (PlayerControler player in players)
        {
            if (!player.IsDead)
                player.TakeFullScreen();
        }

        yield return new WaitForSeconds(fullScreenTime);

        //3) pantalla de victoria
        SceneManager.LoadScene(winScene);
    }
}
