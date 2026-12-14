using UnityEngine;

public sealed class GardenFountainInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private ParticleSystem waterJet;
    [SerializeField] private ParticleSystem waterMist;
    [SerializeField] private ParticleSystem[] bowlSpillJets = new ParticleSystem[0];
    [SerializeField] private Light accentLight;
    [SerializeField] private bool startsOn = true;

    private bool isOn;

    public bool IsOn => isOn;
    public string InteractionPrompt => isOn ? "Turn the fountain off" : "Turn the fountain on";

    public void Configure(ParticleSystem jet, ParticleSystem mist, Light glow, bool initialState,
        ParticleSystem[] spillJets)
    {
        waterJet = jet;
        waterMist = mist;
        accentLight = glow;
        startsOn = initialState;
        bowlSpillJets = spillJets ?? new ParticleSystem[0];
    }

    private void Awake()
    {
        SetRunning(startsOn);
    }

    public void Interact()
    {
        SetRunning(!isOn);
    }

    public void SetRunning(bool running)
    {
        isOn = running;

        if (accentLight != null)
            accentLight.enabled = running;

        SetParticleState(waterJet, running);
        SetParticleState(waterMist, running);

        if (bowlSpillJets == null)
            return;

        foreach (ParticleSystem spillJet in bowlSpillJets)
            SetParticleState(spillJet, running);
    }

    private static void SetParticleState(ParticleSystem particleSystem, bool running)
    {
        if (particleSystem == null)
            return;

        if (running)
        {
            if (!particleSystem.isPlaying)
                particleSystem.Play(true);
        }
        else if (particleSystem.isPlaying || particleSystem.particleCount > 0)
        {
            particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
