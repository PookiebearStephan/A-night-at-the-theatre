using UnityEngine;
using System.Collections;

public class AmbientSoundPlayer : MonoBehaviour
{
    public enum StartOption
    {
        Immediately,
        AfterDelay
    }

    [Header("Audio Settings")]
    public AudioClip[] ambientSounds;      // Add your sounds here in the Inspector
    public float minDelay = 5f;            // Minimum seconds between sounds
    public float maxDelay = 15f;           // Maximum seconds between sounds
    public bool playSequentially = false;  // If true, plays in order instead of random

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float volume = 0.6f;

    [Header("Start Options")]
    public StartOption startOption = StartOption.Immediately;
    public float startDelay = 180f; // Delay in seconds if "AfterDelay" is selected

    private AudioSource audioSource;
    private int currentIndex = 0;

    void Start()
    {
        // Create an AudioSource automatically if not present
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 0 = 2D sound
        audioSource.volume = volume;

        if (ambientSounds.Length == 0)
        {
            Debug.LogWarning("AmbientSoundPlayer: No sounds assigned!");
            return;
        }

        // Handle menu start option
        if (startOption == StartOption.Immediately)
        {
            StartCoroutine(PlayAmbientSounds());
        }
        else if (startOption == StartOption.AfterDelay)
        {
            StartCoroutine(StartAfterDelay(startDelay));
        }
    }

    IEnumerator StartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(PlayAmbientSounds());
    }

    IEnumerator PlayAmbientSounds()
    {
        while (true)
        {
            AudioClip clip = null;
            if (playSequentially)
            {
                clip = ambientSounds[currentIndex];
                currentIndex = (currentIndex + 1) % ambientSounds.Length;
            }
            else
            {
                clip = ambientSounds[Random.Range(0, ambientSounds.Length)];
            }

            audioSource.PlayOneShot(clip, volume);

            float waitTime = clip.length + Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);
        }
    }
}
