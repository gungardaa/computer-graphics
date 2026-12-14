using UnityEngine;

public sealed class FireflySwarm : MonoBehaviour
{
    [SerializeField] private ParticleSystem fireflies;
    [SerializeField] private Light groundGlow;
    [SerializeField, Min(0f)] private float driftRadius = 2f;
    [SerializeField, Min(0f)] private float lightIntensity = 5f;
    [SerializeField, Min(0f)] private float movementSpeed = 0.12f;
    [SerializeField] private float phase;

    private Vector3 homePosition;

    private void Awake()
    {
        homePosition = transform.localPosition;
    }

    private void OnEnable()
    {
        if (fireflies != null && !fireflies.isPlaying)
            fireflies.Play(true);
    }

    private void OnDisable()
    {
        if (fireflies != null)
            fireflies.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void Configure(ParticleSystem particleSystem, Light glow, float radius,
        float intensity, float speed, float startPhase)
    {
        fireflies = particleSystem;
        groundGlow = glow;
        driftRadius = radius;
        lightIntensity = intensity;
        movementSpeed = speed;
        phase = startPhase;
        homePosition = transform.localPosition;
    }

    private void Update()
    {
        float time = Time.time * movementSpeed + phase;
        transform.localPosition = homePosition + new Vector3(
            Mathf.Cos(time) * driftRadius,
            Mathf.Sin(time * 1.27f + phase) * 0.24f,
            Mathf.Sin(time * 0.88f) * driftRadius);

        if (groundGlow != null)
            groundGlow.intensity = lightIntensity * (0.78f + 0.22f * Mathf.Sin(Time.time * 2.1f + phase));
    }
}
