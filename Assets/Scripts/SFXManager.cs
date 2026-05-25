using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float sfxVolume = 0.3f;

    [Header("Player")]
    public AudioClip jump;
    public AudioClip damage;
    public AudioClip hit;

    [Header("Interactions")]
    public AudioClip collect;
    public AudioClip buttonPress;
    public AudioClip buttonRelease;

    [Header("Objects")]
    public AudioClip blockMove;
    public AudioClip bounce;

    [Header("Level")]
    public AudioClip levelFinish;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }
}