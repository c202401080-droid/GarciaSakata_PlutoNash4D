using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SparkBurstZap : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip zapClip;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;

    // Set this slightly above your particle system's loop/restart time so a new loop
    // doesn't get blocked, while preventing accidental double-triggers on the same burst
    [SerializeField] private float cooldown = 0.2f;

    private ParticleSystem _ps;
    private int _previousCount;
    private float _nextAllowedTime;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        _previousCount = 0;
        _nextAllowedTime = 0f;
    }

    private void Update()
    {
        int currentCount = _ps.particleCount;

        if (currentCount > _previousCount && Time.time >= _nextAllowedTime)
        {
            PlayZap();
            _nextAllowedTime = Time.time + cooldown;
        }

        _previousCount = currentCount;
    }

    private void PlayZap()
    {
        if (audioSource == null || zapClip == null) return;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(zapClip);
    }
}