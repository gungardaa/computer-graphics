using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private Light targetLight;
    [SerializeField] private Light[] additionalLights = new Light[0];
    [SerializeField] private Renderer[] emissiveRenderers = new Renderer[0];
    [SerializeField] private Renderer[] stateRenderers = new Renderer[0];
    [SerializeField] private bool startsOn;
    [SerializeField] private string interactionPrompt = "Toggle light";
    [SerializeField, Min(0.7f)] private float emissionIntensityLimit = 0.7f;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private bool isOn;
    private Color[][] emissionColorsWhenOn = new Color[0][];

    public string InteractionPrompt => string.IsNullOrWhiteSpace(interactionPrompt)
        ? "Turn the light on or off"
        : interactionPrompt;

    private void Awake()
    {
        CacheEmissionColors();
        SetState(startsOn);
    }

    public void Configure(Light primaryLight, Light[] otherLights, Renderer[] glowRenderers,
        bool initialState, string prompt, float maxEmissionIntensity = 0.7f,
        Renderer[] renderersVisibleWhenOn = null)
    {
        targetLight = primaryLight;
        additionalLights = otherLights ?? new Light[0];
        emissiveRenderers = glowRenderers ?? new Renderer[0];
        stateRenderers = renderersVisibleWhenOn ?? new Renderer[0];
        startsOn = initialState;
        interactionPrompt = prompt;
        emissionIntensityLimit = Mathf.Max(0.7f, maxEmissionIntensity);

        CacheEmissionColors();
        SetState(startsOn);
    }

    public void Interact()
    {
        SetState(!isOn);
    }

    private void SetState(bool enabled)
    {
        isOn = enabled;

        if (targetLight != null)
            targetLight.enabled = enabled;

        if (additionalLights != null)
        {
            foreach (Light lightSource in additionalLights)
            {
                if (lightSource != null && lightSource != targetLight)
                    lightSource.enabled = enabled;
            }
        }

        if (stateRenderers != null)
        {
            foreach (Renderer stateRenderer in stateRenderers)
            {
                if (stateRenderer != null)
                    stateRenderer.enabled = enabled;
            }
        }

        ApplyEmission(enabled);
    }

    private void CacheEmissionColors()
    {
        emissionColorsWhenOn = new Color[emissiveRenderers.Length][];

        for (int rendererIndex = 0; rendererIndex < emissiveRenderers.Length; rendererIndex++)
        {
            Renderer targetRenderer = emissiveRenderers[rendererIndex];
            if (targetRenderer == null)
                continue;

            Material[] materials = targetRenderer.sharedMaterials;
            emissionColorsWhenOn[rendererIndex] = new Color[materials.Length];

            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];
                if (material == null || !material.HasProperty(EmissionColorId))
                    continue;

                Color emission = material.GetColor(EmissionColorId);
                float brightestChannel = Mathf.Max(emission.r, Mathf.Max(emission.g, emission.b));
                if (brightestChannel > emissionIntensityLimit)
                    emission *= emissionIntensityLimit / brightestChannel;

                emission.a = 1f;
                emissionColorsWhenOn[rendererIndex][materialIndex] = emission;
            }
        }
    }

    private void ApplyEmission(bool enabled)
    {
        if (emissiveRenderers == null)
            return;

        for (int rendererIndex = 0; rendererIndex < emissiveRenderers.Length; rendererIndex++)
        {
            Renderer targetRenderer = emissiveRenderers[rendererIndex];
            if (targetRenderer == null || emissionColorsWhenOn == null ||
                rendererIndex >= emissionColorsWhenOn.Length || emissionColorsWhenOn[rendererIndex] == null)
                continue;

            Material[] materials = targetRenderer.sharedMaterials;
            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];
                if (material == null || !material.HasProperty(EmissionColorId) ||
                    materialIndex >= emissionColorsWhenOn[rendererIndex].Length)
                    continue;

                MaterialPropertyBlock block = new MaterialPropertyBlock();
                targetRenderer.GetPropertyBlock(block, materialIndex);
                block.SetColor(EmissionColorId,
                    enabled ? emissionColorsWhenOn[rendererIndex][materialIndex] : Color.black);
                targetRenderer.SetPropertyBlock(block, materialIndex);
            }
        }
    }
}
