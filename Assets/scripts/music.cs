using UnityEngine;
using UnityEngine.SceneManagement;

public class music : MonoBehaviour
{
    public static music instance;

    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip deathmusic;

    private AudioSource source;

    public bool death = false;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "main menu" || scene.name == "Settings" || scene.name == "advancements" || scene.name == "reset")
        {
            PlayMusic(menuMusic);
        }
        else if (scene.name == "SampleScene")
        {
            PlayMusic(gameMusic);
        }

        if (death)
        {
            PlayMusic(deathmusic);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (source.clip == clip) return;

        source.clip = clip;
        source.Play();
    }
}
