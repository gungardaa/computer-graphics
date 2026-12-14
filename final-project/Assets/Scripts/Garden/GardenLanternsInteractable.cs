using UnityEngine;

public sealed class GardenLanternsInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private Light[] lanternLights = new Light[0];
    [SerializeField] private GameObject[] glowVisuals = new GameObject[0];
    [SerializeField] private GameObject nightFireflyRoot;
    [SerializeField] private CabinLightingController lightingController;
    [SerializeField] private bool startsOn;

    private bool isOn;
    private bool hasAppliedState;
    private bool isManuallyOverridden;
    private bool lastNightState;

    public bool IsOn => isOn;
    public string InteractionPrompt => isOn ? "Turn the garden lights off" : "Turn the garden lights on";

    public void Configure(Light[] lights, GameObject[] glows, bool initialState, GameObject fireflyRoot)
    {
        lanternLights = lights ?? new Light[0];
        glowVisuals = glows ?? new GameObject[0];
        startsOn = initialState;
        nightFireflyRoot = fireflyRoot;
    }

    private void Awake()
    {
        if (lightingController == null)
            lightingController = FindAnyObjectByType<CabinLightingController>();

        lastNightState = lightingController != null && lightingController.IsNight;
        SetFirefliesActive(lastNightState);
        SetOn(lightingController != null ? lastNightState : startsOn);
    }

    private void Update()
    {
        if (lightingController == null)
            lightingController = FindAnyObjectByType<CabinLightingController>();

        bool night = lightingController != null && lightingController.IsNight;
        if (night != lastNightState)
        {
            lastNightState = night;
            isManuallyOverridden = false;
        }

        SetFirefliesActive(night);
        if (!isManuallyOverridden)
            SetOn(lightingController != null ? night : startsOn);
    }

    public void Interact()
    {
        isManuallyOverridden = true;
        SetOn(!isOn);
    }

    public void SetOn(bool enabled)
    {
        if (hasAppliedState && isOn == enabled)
            return;

        hasAppliedState = true;
        isOn = enabled;

        if (lanternLights != null)
        {
            foreach (Light lanternLight in lanternLights)
            {
                if (lanternLight != null)
                    lanternLight.enabled = enabled;
            }
        }

        if (glowVisuals != null)
        {
            foreach (GameObject glowVisual in glowVisuals)
            {
                if (glowVisual != null)
                    glowVisual.SetActive(enabled);
            }
        }
    }

    private void SetFirefliesActive(bool active)
    {
        if (nightFireflyRoot != null && nightFireflyRoot.activeSelf != active)
            nightFireflyRoot.SetActive(active);
    }
}
