using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Game Sounds")]
    public AudioClip levelStartClip;
    public AudioClip treasureFoundClip;
    public AudioClip timeOutClip;
    public AudioClip wallOpenedClip;
    public AudioClip teleportedClip;
    public AudioClip gameOverClip;
    public AudioClip gameCompleteClip;
    public AudioClip footstepClip;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        audioSource = GetComponent<AudioSource>();
        audioSource.volume = 1f;
        audioSource.spatialBlend = 0f;
        AudioListener.volume = 1f;
    }

    public void PlayLevelStart() => Play(levelStartClip);
    public void PlayTreasureFound() => Play(treasureFoundClip);
    public void PlayTimeOut() => Play(timeOutClip);
    public void PlayWallOpened() => Play(wallOpenedClip);
    public void PlayTeleported() => Play(teleportedClip);
    public void PlayGameOver() => Play(gameOverClip);
    public void PlayGameComplete() => Play(gameCompleteClip);
    public void PlayFootstep() => Play(footstepClip);

    void Play(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager : clip manquant");
            return;
        }
        audioSource.PlayOneShot(clip);
    }
}