using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private bool gameEnded = false;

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

        if (playerID == 1)
            SceneManager.LoadScene("Win P1");
        else
            SceneManager.LoadScene("Win P2");
    }
}
