
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip collectSFX;
    [SerializeField] private AudioClip winSFX;
    [SerializeField] private AudioClip loseSFX;

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayCollectSFX()
    {
        audioSource.PlayOneShot(collectSFX);
    }

    public void PlayWinSFX()
    {
        audioSource.PlayOneShot(winSFX);
    }

    public void PlayLoseSFX()
    {
        audioSource.PlayOneShot(loseSFX);
    }
}
