using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    public AudioClip musicClip;

    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("SceneMusic: no hay AudioManager (la escena no se inicio desde Looby). Se omite la musica.");
            return;
        }

        if (AudioManager.Instance.musicSource.clip != musicClip)
        {
            AudioManager.Instance.musicSource.clip = musicClip;
            AudioManager.Instance.musicSource.loop = true;
            AudioManager.Instance.PlayMusic();
        }
    }
}
