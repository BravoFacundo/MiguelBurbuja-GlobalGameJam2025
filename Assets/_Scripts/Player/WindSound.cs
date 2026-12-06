using UnityEngine;

// Fan wind loop on the player: fades in while inside a wind area and fades out after leaving it.
public class WindSound : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] AudioClip windLoop;
    [Range(0f, 1f)] [SerializeField] float maxVolume = 0.5f;
    [SerializeField] float fadeInTime = 0.3f;
    [SerializeField] float fadeOutTime = 0.6f;

    private AudioSource audioSource;
    private float lastTimeInWind = -1f;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = windLoop;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 0f;
    }

    private void Start() => audioSource.outputAudioMixerGroup = SoundManager.SfxGroup; // SoundManager is ready by now

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Wind")) lastTimeInWind = Time.time;
    }

    private void Update()
    {
        // Inside if a wind area touched the player in the last physics steps (works even if the area is destroyed)
        bool inWind = lastTimeInWind >= 0f && Time.time - lastTimeInWind < 0.1f;
        float target = inWind ? maxVolume : 0f;
        float fadeTime = inWind ? fadeInTime : fadeOutTime;
        audioSource.volume = Mathf.MoveTowards(audioSource.volume, target, maxVolume / Mathf.Max(fadeTime, 0.01f) * Time.deltaTime);

        if (audioSource.volume > 0f && !audioSource.isPlaying) audioSource.Play();
        else if (audioSource.volume <= 0f && audioSource.isPlaying) audioSource.Pause();
    }
}
