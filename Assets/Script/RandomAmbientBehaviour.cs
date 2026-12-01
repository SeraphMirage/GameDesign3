using UnityEngine;
using System.Collections;

public class RandomAmbientBehaviour : MonoBehaviour
{
    
    [Header("Audio")]
    public AudioSource ambientSource;

    [Header("Time Between Sounds")]
    public float minDelay = 10f;
    public float maxDelay = 40f;

    [Header("Playback Duration")]
    public float minDuration = 2f;
    public float maxDuration = 6f;

    [Header("Pitch Variation")]
    public float minPitch = 0.85f;
    public float maxPitch = 1.05f;

    [Header("Volume Variation")]
    public float minVolume = 0.2f;
    public float maxVolume = 0.5f;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    void Start()
    {
        if (ambientSource != null &&
            ambientSource.clip != null)
        {
            StartCoroutine(RandomAmbientRoutine());
        }
    }

    private IEnumerator RandomAmbientRoutine()
    {
        while (true)
        {
            // Wait a random amount of time.
            yield return new WaitForSeconds(
                Random.Range(minDelay, maxDelay)
            );

            // Randomize pitch and volume.
            ambientSource.pitch = Random.Range(
                minPitch, maxPitch
            );

            float targetVolume = Random.Range(
                minVolume, maxVolume
            );

            // Choose a random playback duration.
            float playDuration = Random.Range(
                minDuration, maxDuration
            );

            playDuration = Mathf.Min(
                playDuration,
                ambientSource.clip.length /
                ambientSource.pitch
            );

            // Choose a random starting position.
            float maxStart = Mathf.Max(
                0f,
                ambientSource.clip.length -
                playDuration * ambientSource.pitch
            );

            ambientSource.time = Random.Range(
                0f, maxStart
            );

            ambientSource.volume = 0f;
            ambientSource.Play();

            float elapsed = 0f;

            float fade = Mathf.Min(
                fadeDuration, playDuration / 2f
            );

            // Play with smooth fade-in and fade-out.
            while (elapsed < playDuration &&
                   ambientSource.isPlaying)
            {
                elapsed += Time.deltaTime;

                float fadeIn = Mathf.Clamp01(
                    elapsed / Mathf.Max(fade, 0.01f)
                );

                float fadeOut = Mathf.Clamp01(
                    (playDuration - elapsed) /
                    Mathf.Max(fade, 0.01f)
                );

                ambientSource.volume =
                    targetVolume *
                    Mathf.Min(fadeIn, fadeOut);

                yield return null;
            }

            ambientSource.Stop();
        }
    }
}
