using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] audioClips;

    public void PlaySound(int clipIndex)
    {
        if (clipIndex >= 0 && clipIndex < audioClips.Length)
        {
            audioSource.clip = audioClips[clipIndex];
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("Clip index out of range: " + clipIndex);
        }
    }

    public void PlayRandomSound()
    {
        if (audioClips.Length > 0)
        {
            int randomIndex = Random.Range(0, audioClips.Length);
            PlaySound(randomIndex);
        }
        else
        {
            Debug.LogWarning("No audio clips assigned.");
        }
    }

    public AudioClip GetRandomClip()
    {
        if (audioClips.Length > 0)
        {
            int randomIndex = Random.Range(0, audioClips.Length);
            return audioClips[randomIndex];
        }
        else
        {
            Debug.LogWarning("No audio clips assigned.");
            return null;
        }
    }
}
