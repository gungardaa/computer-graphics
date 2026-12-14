using UnityEngine;

public sealed class FireflyWander : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int GlowColorId = Shader.PropertyToID("_GlowColor");

    [SerializeField] private Transform glowVisual;
    [SerializeField] private Renderer glowRenderer;
    [SerializeField] private Light glowLight;
    [SerializeField, Min(0f)] private float movementSpeed = 0.9f;
    [SerializeField, Min(0f)] private float wanderRadius = 3f;
    [SerializeField, Min(0f)] private float verticalWander = 0.35f;
    [SerializeField, Min(0f)] private float lightIntensity = 16f;
    [SerializeField, Min(0f)] private float lightRange = 12f;
    [SerializeField] private float phase;

    private Vector3 homePosition;
    private Vector3 currentPosition;
    private Vector3 targetPosition;
    private Color glowColor;
    [SerializeField, Min(0f)] private float glowSize = 0.35f;
    private float nextTargetTime;
    private float bobAmount = 0.08f;
    private float bobFrequency = 2.1f;
    private float currentMovementSpeed;
    private float targetMovementSpeed;
    private bool configured;
    private Camera viewCamera;
    private MaterialPropertyBlock properties;

    public void Configure(Transform visual, Renderer visualRenderer, Light pointLight,
        Color color, float size, float speed, float radius, float heightRange,
        float intensity, float range, float animationPhase)
    {
        glowVisual = visual;
        glowRenderer = visualRenderer;
        glowLight = pointLight;
        glowColor = color;
        glowSize = size;
        movementSpeed = speed;
        currentMovementSpeed = movementSpeed * 0.85f;
        targetMovementSpeed = currentMovementSpeed;
        wanderRadius = radius;
        verticalWander = heightRange;
        lightIntensity = intensity;
        lightRange = range;
        phase = animationPhase;
        homePosition = transform.localPosition;
        currentPosition = homePosition;
        targetPosition = homePosition;
        configured = true;
        ApplyGlow(1f);
    }

    private void Awake()
    {
        if (glowLight == null)
            glowLight = GetComponent<Light>();
        if (glowVisual == null)
            glowVisual = transform.Find("Soft glow");
        if (glowRenderer == null && glowVisual != null)
            glowRenderer = glowVisual.GetComponent<Renderer>();

        if (!configured)
        {
            homePosition = transform.localPosition;
            currentPosition = homePosition;
            targetPosition = homePosition;
            currentMovementSpeed = movementSpeed;
            targetMovementSpeed = movementSpeed;
            glowColor = glowLight != null ? glowLight.color : new Color(0.7f, 1f, 0.35f);
            if (glowLight != null)
            {
                lightIntensity = glowLight.intensity;
                lightRange = glowLight.range;
            }
        }

        bobAmount = Mathf.Lerp(0.05f, 0.12f, Mathf.Repeat(phase * 0.37f, 1f));
        bobFrequency = Mathf.Lerp(2.4f, 4f, Mathf.Repeat(phase * 0.17f, 1f));

        viewCamera = Camera.main;
        properties = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        nextTargetTime = Time.time + Random.Range(0.1f, 0.8f);
    }

    private void Update()
    {
        if ((currentPosition - targetPosition).sqrMagnitude < 0.04f)
        {
            currentPosition = targetPosition;
            if (Time.time >= nextTargetTime)
                ChooseNextTarget();
        }
        else if (Time.time >= nextTargetTime)
        {
            currentMovementSpeed = Mathf.MoveTowards(currentMovementSpeed,
                targetMovementSpeed, movementSpeed * 2.5f * Time.deltaTime);
            currentPosition = Vector3.MoveTowards(currentPosition, targetPosition,
                currentMovementSpeed * Time.deltaTime);
            if ((currentPosition - targetPosition).sqrMagnitude < 0.04f)
            {
                currentPosition = targetPosition;
                nextTargetTime = Time.time + Random.Range(0.08f, 0.32f);
            }
        }

        float hover = Mathf.Sin(Time.time * bobFrequency + phase) * bobAmount;
        transform.localPosition = currentPosition + Vector3.up * hover;

        float pulse = Mathf.PerlinNoise(Time.time * 1.8f + phase, phase * 0.17f);
        float brightness = Mathf.Lerp(0.72f, 1.35f, pulse);
        if (glowLight != null)
            glowLight.intensity = lightIntensity * brightness;
        ApplyGlow(brightness);

        if (viewCamera == null)
            viewCamera = Camera.main;
        if (glowVisual != null && viewCamera != null)
        {
            Vector3 towardCamera = viewCamera.transform.position - glowVisual.position;
            if (towardCamera.sqrMagnitude > 0.001f)
                glowVisual.rotation = Quaternion.LookRotation(towardCamera, viewCamera.transform.up);
        }
    }

    private void ChooseNextTarget()
    {
        Vector3 offset = Random.insideUnitSphere;
        offset.y *= verticalWander;
        offset.x *= wanderRadius;
        offset.z *= wanderRadius;
        targetPosition = homePosition + offset;
        targetPosition.y = Mathf.Max(1.05f, targetPosition.y);
        targetMovementSpeed = movementSpeed * Random.Range(0.75f, 1.35f);
        nextTargetTime = Time.time;
    }

    private void ApplyGlow(float brightness)
    {
        if (glowRenderer == null)
            return;

        if (properties == null)
            properties = new MaterialPropertyBlock();
        glowRenderer.GetPropertyBlock(properties);
        properties.SetColor(BaseColorId, new Color(
            glowColor.r * 3f * brightness,
            glowColor.g * 3f * brightness,
            glowColor.b * 3f * brightness,
            1f));
        Material sharedMaterial = glowRenderer.sharedMaterial;
        if (sharedMaterial != null && sharedMaterial.HasProperty(GlowColorId))
        {
            properties.SetColor(GlowColorId, new Color(
                glowColor.r * brightness,
                glowColor.g * brightness,
                glowColor.b * brightness,
                1f));
        }
        glowRenderer.SetPropertyBlock(properties);

        if (glowVisual != null)
            glowVisual.localScale = Vector3.one * glowSize * Mathf.Lerp(0.88f, 1.08f, brightness / 1.35f);
    }
}
