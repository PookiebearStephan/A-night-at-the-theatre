using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioClip backgroundTrack;   // Drag your music file here
    [Range(0f, 1f)]
    public float volume = 0.5f;
    public bool loop = true;
    public bool playOnStart = true;

    private static BackgroundMusic instance;
    private AudioSource audioSource;

    void Awake()
    {
        // Singleton: ensure only one music player persists between scenes
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Setup AudioSource
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = backgroundTrack;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound

        if (playOnStart && backgroundTrack != null)
            audioSource.Play();
    }

    // Optionally call this from other scripts to control music
    public void Play()
    {
        if (backgroundTrack != null && !audioSource.isPlaying)
            audioSource.Play();
    }

    public void Stop()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }

    public void ChangeTrack(AudioClip newTrack, bool autoPlay = true)
    {
        audioSource.Stop();
        audioSource.clip = newTrack;
        if (autoPlay)
            audioSource.Play();
    }
}
