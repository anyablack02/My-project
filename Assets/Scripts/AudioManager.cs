using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip deathClip;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        GameEvents.OnPlayerJumped += PlayJump;
        GameEvents.OnPlayerDied += PlayDeath;
    }

    void OnDisable()
    {
        GameEvents.OnPlayerJumped -= PlayJump;
        GameEvents.OnPlayerDied -= PlayDeath;
    }

    private void PlayJump()
    {
        if (jumpClip != null)
            audioSource.PlayOneShot(jumpClip);
    }

    private void PlayDeath()
    {
        if (deathClip != null)
            audioSource.PlayOneShot(deathClip);
    }
}