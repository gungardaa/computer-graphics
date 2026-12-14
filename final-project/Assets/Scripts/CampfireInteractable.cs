using UnityEngine;

public sealed class CampfireInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private Light fireLight;
    [SerializeField] private ParticleSystem flames;
    [SerializeField] private ParticleSystem sparks;
    [SerializeField] private ParticleSystem smoke;
    [SerializeField] private Renderer emberRenderer;
    [SerializeField] private bool startsLit;
    [SerializeField, Min(0f)] private float lightIntensity = 8.5f;
    [SerializeField, Min(0f)] private float flickerAmount = 1.1f;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private bool isLit;

    public string InteractionPrompt => isLit ? "Extinguish campfire" : "Light campfire";

    private void Awake()
    {
        SetLit(startsLit);
    }

    private void Update()
    {
        if (!isLit || fireLight == null)
            return;

        float flicker = Mathf.PerlinNoise(Time.time * 9f, 0.37f) - 0.5f;
        fireLight.intensity = lightIntensity + flicker * flickerAmount;
    }

    public void Configure(Light lightSource, ParticleSystem flameParticles,
        ParticleSystem sparkParticles, ParticleSystem smokeParticles,
        Renderer ember, bool initialState)
    {
        fireLight = lightSource;
        flames = flameParticles;
        sparks = sparkParticles;
        smoke = smokeParticles;
        emberRenderer = ember;
        startsLit = initialState;

        if (fireLight != null)
            lightIntensity = fireLight.intensity;

        SetLit(startsLit);
    }

    public void Interact()
    {
        SetLit(!isLit);
    }

    private void SetLit(bool lit)
    {
        isLit = lit;

        if (fireLight != null)
        {
            fireLight.enabled = lit;
            fireLight.intensity = lightIntensity;
        }

        SetParticleState(flames, lit);
        SetParticleState(sparks, lit);
        SetParticleState(smoke, lit);

        if (emberRenderer != null)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            emberRenderer.GetPropertyBlock(block);
            block.SetColor(EmissionColorId,
                lit ? new Color(2.4f, 0.25f, 0.025f, 1f) : Color.black);
            emberRenderer.SetPropertyBlock(block);
        }
    }

    private static void SetParticleState(ParticleSystem particles, bool playing)
    {
        if (particles == null)
            return;

        if (playing)
        {
            particles.Clear(true);
            particles.Play(true);
        }
        else
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
