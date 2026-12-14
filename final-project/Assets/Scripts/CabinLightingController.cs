using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public sealed class CabinLightingController : MonoBehaviour
{
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly Color NightSkyTint = new Color(0.52f, 0.57f, 0.72f);
    private static readonly Color NightGroundColor = new Color(0.40f, 0.34f, 0.34f);

    [Header("Scene references")]
    [SerializeField] private GameObject dayLighting;
    [SerializeField] private GameObject nightLighting;
    [SerializeField] private Light daySun;
    [SerializeField] private Light moonLight;
    [SerializeField] private Volume postProcessingVolume;

    [Header("Inspector experiments")]
    [SerializeField] private float dayAmbientIntensity = 1.15f;
    [SerializeField] private float nightAmbientIntensity = 1.35f;
    [SerializeField] private bool startAtNight;

    [Header("Time")]
    [SerializeField, Min(120f)] private float fullDaySeconds = 86400f;
    [SerializeField, Min(1f)] private float transitionDurationSeconds = 3f;

    private readonly List<Light> fixtureLights = new List<Light>();
    private readonly List<float> fixtureBaseIntensities = new List<float>();
    private readonly List<Renderer> lampGlowRenderers = new List<Renderer>();
    private readonly List<Renderer> distantWindowRenderers = new List<Renderer>();
    private Transform distantFireflies;
    private Transform greenhouseFireflies;
    private Transform pondFireflies;
    private MaterialPropertyBlock propertyBlock;

    private Material originalSkybox;
    private Material runtimeSkybox;
    private Color originalSkyTint = Color.gray;
    private Color originalGroundColor = Color.gray;
    private float originalSkyExposure = 1f;
    private float totalHours;
    private float transitionStartHours;
    private float transitionEndHours;
    private float transitionElapsed;
    private float lastEnvironmentUpdateBlend = -1f;
    private float lastEnvironmentUpdateTime;
    private bool transitioning;

    public bool IsNight { get; private set; }
    public float TimeOfDayHours => Mathf.Repeat(totalHours, 24f);
    public float NightBlend { get; private set; }
    public bool PostProcessingEnabled => postProcessingVolume != null && postProcessingVolume.enabled;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();

        if (daySun == null)
            daySun = FindLight(dayLighting != null ? dayLighting : GameObject.Find("Day_Lighting"));
        if (moonLight == null)
            moonLight = FindLight(nightLighting != null ? nightLighting : GameObject.Find("Night_Lighting"));

        // Both roots stay present while their directional lights fade in and out.
        if (dayLighting != null) dayLighting.SetActive(true);
        if (nightLighting != null) nightLighting.SetActive(true);

        Camera playerCamera = Camera.main;
        if (playerCamera != null)
            playerCamera.clearFlags = CameraClearFlags.Skybox;

        originalSkybox = RenderSettings.skybox;
        if (originalSkybox != null)
        {
            runtimeSkybox = new Material(originalSkybox) { name = "Runtime Day Night Sky" };
            if (runtimeSkybox.HasProperty("_SkyTint"))
                originalSkyTint = runtimeSkybox.GetColor("_SkyTint");
            if (runtimeSkybox.HasProperty("_GroundColor"))
                originalGroundColor = runtimeSkybox.GetColor("_GroundColor");
            if (runtimeSkybox.HasProperty("_Exposure"))
                originalSkyExposure = runtimeSkybox.GetFloat("_Exposure");
            RenderSettings.skybox = runtimeSkybox;
        }

        CacheFixtureLights();
        CacheLampGlowRenderers();
        CacheDistantWindows();
        CacheNightEffects();

        totalHours = startAtNight ? 22f : 7f;
        NightBlend = EvaluateNightBlend(TimeOfDayHours);
        ApplyLightingState(NightBlend, true);
    }

    private void OnDestroy()
    {
        if (runtimeSkybox != null)
        {
            if (RenderSettings.skybox == runtimeSkybox)
                RenderSettings.skybox = originalSkybox;
            Destroy(runtimeSkybox);
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        bool transitionPressed = keyboard != null && keyboard.nKey.wasPressedThisFrame;
        bool postProcessingPressed = keyboard != null && keyboard.pKey.wasPressedThisFrame;

#if ENABLE_LEGACY_INPUT_MANAGER
        transitionPressed |= Input.GetKeyDown(KeyCode.N);
        postProcessingPressed |= Input.GetKeyDown(KeyCode.P);
#endif

        if (transitionPressed)
            BeginDayNightTransition();
        if (postProcessingPressed && postProcessingVolume != null)
            postProcessingVolume.enabled = !postProcessingVolume.enabled;

        AdvanceTime(Time.deltaTime);
        NightBlend = EvaluateNightBlend(TimeOfDayHours);
        ApplyLightingState(NightBlend, false);
    }

    /// <summary>Starts the same smooth accelerated sunrise or sunset used by N.</summary>
    public void BeginDayNightTransition()
    {
        float normalizedHour = TimeOfDayHours;
        float targetHour = IsNight ? 8f : 20f;
        float hoursForward = Mathf.Repeat(targetHour - normalizedHour, 24f);
        if (hoursForward < 0.01f)
            hoursForward = 24f;

        transitionStartHours = totalHours;
        transitionEndHours = totalHours + hoursForward;
        transitionElapsed = 0f;
        transitioning = true;
    }

    /// <summary>Compatibility entry point for scene tools or other gameplay scripts.</summary>
    public void ApplyLighting(bool night)
    {
        totalHours = night ? 22f : 7f;
        transitioning = false;
        NightBlend = EvaluateNightBlend(TimeOfDayHours);
        ApplyLightingState(NightBlend, true);
    }

    private void AdvanceTime(float deltaTime)
    {
        if (transitioning)
        {
            transitionElapsed += deltaTime;
            float duration = Mathf.Max(1f, transitionDurationSeconds);
            float progress = Mathf.Clamp01(transitionElapsed / duration);
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            totalHours = Mathf.LerpUnclamped(transitionStartHours, transitionEndHours, eased);
            if (progress >= 1f)
            {
                totalHours = transitionEndHours;
                transitioning = false;
            }
            return;
        }

        totalHours += deltaTime * (24f / Mathf.Max(120f, fullDaySeconds));
    }

    private static float EvaluateNightBlend(float hour)
    {
        float dawn = 1f - SmoothRange(5.5f, 7f, hour);
        float dusk = SmoothRange(17f, 20.5f, hour);
        return Mathf.Clamp01(Mathf.Max(dawn, dusk));
    }

    private static float SmoothRange(float start, float end, float value)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, value));
    }

    private void ApplyLightingState(float nightBlend, bool forceEnvironmentUpdate)
    {
        nightBlend = Mathf.Clamp01(nightBlend);
        IsNight = nightBlend >= 0.5f;

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Color.Lerp(
            new Color(0.59f, 0.68f, 0.77f), new Color(0.43f, 0.49f, 0.62f), nightBlend);
        RenderSettings.ambientEquatorColor = Color.Lerp(
            new Color(0.53f, 0.54f, 0.51f), new Color(0.50f, 0.43f, 0.42f), nightBlend);
        RenderSettings.ambientGroundColor = Color.Lerp(
            new Color(0.25f, 0.27f, 0.23f), new Color(0.31f, 0.33f, 0.39f), nightBlend);
        RenderSettings.ambientIntensity = Mathf.Lerp(dayAmbientIntensity, nightAmbientIntensity, nightBlend);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Color.Lerp(
            new Color(0.65f, 0.70f, 0.73f), new Color(0.40f, 0.38f, 0.43f), nightBlend);
        RenderSettings.fogStartDistance = Mathf.Lerp(80f, 65f, nightBlend);
        RenderSettings.fogEndDistance = Mathf.Lerp(430f, 360f, nightBlend);

        UpdateSkybox(nightBlend);
        UpdateSunAndMoon(TimeOfDayHours, nightBlend);
        UpdateFixtureLights(nightBlend);
        UpdateLampGlow(nightBlend);
        UpdateDistantWindows(nightBlend);
        UpdateNightEffects(nightBlend);

        if (forceEnvironmentUpdate ||
            (Mathf.Abs(nightBlend - lastEnvironmentUpdateBlend) >= 0.12f &&
             Time.unscaledTime - lastEnvironmentUpdateTime >= 3f))
        {
            DynamicGI.UpdateEnvironment();
            lastEnvironmentUpdateBlend = nightBlend;
            lastEnvironmentUpdateTime = Time.unscaledTime;
        }
    }

    private void UpdateSkybox(float nightBlend)
    {
        if (runtimeSkybox == null)
            return;
        if (runtimeSkybox.HasProperty("_SkyTint"))
            runtimeSkybox.SetColor("_SkyTint", Color.Lerp(originalSkyTint, NightSkyTint, nightBlend));
        if (runtimeSkybox.HasProperty("_GroundColor"))
            runtimeSkybox.SetColor("_GroundColor", Color.Lerp(originalGroundColor, NightGroundColor, nightBlend));
        if (runtimeSkybox.HasProperty("_Exposure"))
            runtimeSkybox.SetFloat("_Exposure", Mathf.Lerp(originalSkyExposure, 0.86f, nightBlend));
    }

    private void UpdateSunAndMoon(float hour, float nightBlend)
    {
        float sunAngle = (hour - 6f) * 15f;
        float sunAltitude = Mathf.Sin(sunAngle * Mathf.Deg2Rad) * 60f;
        float azimuth = 36f + sunAngle;
        float daylight = SmoothRange(-8f, 7f, sunAltitude);

        if (daySun != null)
        {
            daySun.transform.rotation = Quaternion.Euler(sunAltitude, azimuth, 0f);
            float horizonWarmth = 1f - SmoothRange(5f, 42f, Mathf.Abs(sunAltitude));
            daySun.color = Color.Lerp(new Color(1f, 0.96f, 0.88f), new Color(1f, 0.59f, 0.34f), horizonWarmth);
            daySun.intensity = 1.25f * daylight;
            daySun.shadows = LightShadows.Soft;
            daySun.enabled = daySun.intensity > 0.005f;
        }

        if (moonLight != null)
        {
            float moonAltitude = -sunAltitude;
            moonLight.transform.rotation = Quaternion.Euler(moonAltitude, azimuth + 180f, 0f);
            moonLight.color = new Color(0.52f, 0.63f, 0.88f);
            moonLight.intensity = 0.66f * nightBlend;
            moonLight.shadows = LightShadows.Soft;
            moonLight.enabled = moonLight.intensity > 0.005f;
        }
    }

    private void CacheFixtureLights()
    {
        AddFixtureGroup("Porch Lanterns");
        AddFixtureGroup("Patio Lanterns");
        AddFixtureGroup("Street Lamps");
        AddFixtureGroup("Outdoor Night Lighting");
        AddFixtureGroup("Greenhouse Pendant Lights");
        AddFixtureGroup("Town Clock Lighting");
        AddFixtureGroup("Five Practice Targets");
        AddFixtureGroup("Connected Path Lighting");
        AddFixtureGroup("Range Shelter and Welcome Arch");
    }

    private void AddFixtureGroup(string rootName)
    {
        GameObject root = GameObject.Find(rootName);
        if (root == null)
            return;
        foreach (Light light in root.GetComponentsInChildren<Light>(true))
        {
            if (light == null || fixtureLights.Contains(light))
                continue;
            fixtureLights.Add(light);
            fixtureBaseIntensities.Add(light.intensity);
        }
    }

    private void CacheLampGlowRenderers()
    {
        AddGlowGroup("Street Lamps");
        AddGlowGroup("Patio Lanterns");
        AddGlowGroup("Outdoor Night Lighting");
        AddGlowGroup("Five Practice Targets");
        AddGlowGroup("Connected Path Lighting");
    }

    private void AddGlowGroup(string rootName)
    {
        GameObject root = GameObject.Find(rootName);
        if (root == null)
            return;
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer.name == "Light_01" || renderer.name == "Light_02" ||
                renderer.name == "Light_03" || renderer.name == "Visible flood lens" ||
                renderer.name == "Archery Target Glow" || renderer.name == "Warm glass")
                lampGlowRenderers.Add(renderer);
        }
    }

    private void CacheDistantWindows()
    {
        GameObject landscape = GameObject.Find("Distant Landscape");
        Transform homes = landscape != null ? landscape.transform.Find("Distant homes - all sides") : null;
        if (homes == null)
            return;
        foreach (Renderer renderer in homes.GetComponentsInChildren<Renderer>(true))
            if (renderer != null && renderer.name == "Distant cabin window")
                distantWindowRenderers.Add(renderer);
    }

    private void CacheNightEffects()
    {
        GameObject landscape = GameObject.Find("Distant Landscape");
        distantFireflies = landscape != null ? landscape.transform.Find("Night Fireflies") : null;
        GameObject greenhouse = GameObject.Find("Interactive Greenhouse");
        greenhouseFireflies = greenhouse != null
            ? greenhouse.transform.Find("Greenhouse Night Fireflies")
            : null;
        GameObject pond = GameObject.Find("Interactive Fishing Pond");
        pondFireflies = pond != null
            ? pond.transform.Find("Pond Night Fireflies")
            : null;
    }

    private void UpdateFixtureLights(float nightBlend)
    {
        for (int i = 0; i < fixtureLights.Count; i++)
        {
            Light light = fixtureLights[i];
            if (light == null)
                continue;
            light.enabled = true;
            light.intensity = fixtureBaseIntensities[i] * nightBlend;
        }
    }

    private void UpdateLampGlow(float nightBlend)
    {
        Color glow = new Color(2.2f, 1.8f, 1.2f) * nightBlend;
        foreach (Renderer renderer in lampGlowRenderers)
        {
            if (renderer == null)
                continue;
            renderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(EmissionColorId, glow);
            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    private void UpdateDistantWindows(float nightBlend)
    {
        for (int i = 0; i < distantWindowRenderers.Count; i++)
        {
            Renderer renderer = distantWindowRenderers[i];
            if (renderer == null)
                continue;
            float brightness = i % 3 == 1 ? 11f : i % 3 == 2 ? 9f : 7.5f;
            Color emission = new Color(1f, 0.58f, 0.24f) * (brightness * nightBlend);
            Color glass = Color.Lerp(new Color(0.08f, 0.13f, 0.16f),
                new Color(0.85f, 0.58f, 0.30f), nightBlend);
            renderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorId, glass);
            propertyBlock.SetColor(EmissionColorId, emission);
            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    private void UpdateNightEffects(float nightBlend)
    {
        SetNightEffect(distantFireflies, nightBlend);
        SetNightEffect(greenhouseFireflies, nightBlend);
        SetNightEffect(pondFireflies, nightBlend);
    }

    private static void SetNightEffect(Transform effect, float nightBlend)
    {
        if (effect != null)
        {
            bool shouldBeActive = nightBlend > 0.01f;
            if (effect.gameObject.activeSelf != shouldBeActive)
                effect.gameObject.SetActive(shouldBeActive);
        }
    }

    private static Light FindLight(GameObject root)
    {
        return root != null ? root.GetComponentInChildren<Light>(true) : null;
    }
}
