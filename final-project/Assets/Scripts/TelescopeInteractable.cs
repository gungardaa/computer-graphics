using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class TelescopeInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    private const int StarCount = 54;
    private const float LensRadius = 0.46f;

    [SerializeField] private Transform eyePoint;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private CabinLightingController lightingController;
    [SerializeField] private CabinInteractionHUD interactionHud;
    [SerializeField, Range(8f, 30f)] private float zoomFieldOfView = 17f;
    [SerializeField, Min(0.05f)] private float zoomDuration = 0.38f;

    private readonly Vector2[] starPositions = new Vector2[StarCount];
    private readonly float[] starPhases = new float[StarCount];
    private Texture2D scopeMask;
    private int maskWidth;
    private int maskHeight;
    private bool scopeActive;
    private bool controllerWasEnabled;
    private bool hudWasEnabled;
    private Vector3 savedCameraPosition;
    private Quaternion savedCameraRotation;
    private float savedCameraFieldOfView;
    private float zoomStartFieldOfView;
    private float zoomElapsed;
    private float nextShootingStarTime;
    private float shootingStarStartTime = -1f;
    private Vector2 shootingStarOrigin;
    private readonly System.Random starRandom = new System.Random(6137);

    public string InteractionPrompt => "Look through telescope";

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
        if (playerController == null)
            playerController = FindAnyObjectByType<FirstPersonController>();
        if (lightingController == null)
            lightingController = FindAnyObjectByType<CabinLightingController>();
        if (interactionHud == null)
            interactionHud = FindAnyObjectByType<CabinInteractionHUD>();

        for (int i = 0; i < StarCount; i++)
        {
            float angle = (float)starRandom.NextDouble() * Mathf.PI * 2f;
            float radius = Mathf.Sqrt((float)starRandom.NextDouble()) * 0.415f;
            starPositions[i] = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
            starPhases[i] = (float)starRandom.NextDouble() * Mathf.PI * 2f;
        }
    }

    private void Update()
    {
        if (!scopeActive)
            return;

        if (playerCamera != null)
        {
            zoomElapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(zoomElapsed / zoomDuration);
            t = t * t * (3f - 2f * t);
            playerCamera.fieldOfView = Mathf.Lerp(zoomStartFieldOfView, zoomFieldOfView, t);
        }

        if (IsNight && Time.unscaledTime >= nextShootingStarTime)
        {
            shootingStarStartTime = Time.unscaledTime;
            shootingStarOrigin = new Vector2(
                Mathf.Lerp(0.15f, 0.24f, (float)starRandom.NextDouble()),
                Mathf.Lerp(-0.25f, -0.14f, (float)starRandom.NextDouble()));
            nextShootingStarTime = Time.unscaledTime +
                Mathf.Lerp(6f, 11f, (float)starRandom.NextDouble());
        }

        bool exitPressed = Keyboard.current != null &&
            (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame);
        bool rightClick = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        if (exitPressed || rightClick)
            ExitScope();
    }

    public void Configure(Camera camera, FirstPersonController controller,
        CabinLightingController lighting, CabinInteractionHUD hud,
        Transform viewOrigin, Transform viewTarget)
    {
        playerCamera = camera;
        playerController = controller;
        lightingController = lighting;
        interactionHud = hud;
        eyePoint = viewOrigin;
        aimPoint = viewTarget;
    }

    public void Interact()
    {
        if (scopeActive)
            ExitScope();
        else
            EnterScope();
    }

    private void EnterScope()
    {
        if (playerCamera == null || eyePoint == null || aimPoint == null)
            return;

        Transform cameraTransform = playerCamera.transform;
        savedCameraPosition = cameraTransform.localPosition;
        savedCameraRotation = cameraTransform.localRotation;
        savedCameraFieldOfView = playerCamera.fieldOfView;
        zoomStartFieldOfView = savedCameraFieldOfView;
        zoomElapsed = 0f;

        controllerWasEnabled = playerController != null && playerController.enabled;
        if (playerController != null)
            playerController.enabled = false;

        hudWasEnabled = interactionHud != null && interactionHud.enabled;
        if (interactionHud != null)
            interactionHud.enabled = false;

        Vector3 direction = (aimPoint.position - eyePoint.position).normalized;
        cameraTransform.SetPositionAndRotation(eyePoint.position,
            Quaternion.LookRotation(direction, Vector3.up));
        scopeActive = true;
        nextShootingStarTime = Time.unscaledTime + 2.5f;
        shootingStarStartTime = -1f;
    }

    private void ExitScope()
    {
        if (!scopeActive)
            return;

        scopeActive = false;
        if (playerCamera != null)
        {
            playerCamera.transform.localPosition = savedCameraPosition;
            playerCamera.transform.localRotation = savedCameraRotation;
            playerCamera.fieldOfView = savedCameraFieldOfView;
        }

        if (playerController != null)
            playerController.enabled = controllerWasEnabled;
        if (interactionHud != null)
            interactionHud.enabled = hudWasEnabled;
    }

    private bool IsNight => lightingController != null && lightingController.IsNight;

    private void OnGUI()
    {
        if (!scopeActive)
            return;

        EnsureScopeMask();
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), scopeMask,
            ScaleMode.StretchToFill, true);

        if (IsNight)
            DrawNightSky();
        else
            DrawDaytimeBirds();

        DrawReticle();
        DrawScopeLabel();
    }

    private void EnsureScopeMask()
    {
        int width = Mathf.Clamp(Screen.width / 2, 320, 768);
        int height = Mathf.Max(180, Mathf.RoundToInt(width * Screen.height / (float)Mathf.Max(1, Screen.width)));
        if (scopeMask != null && maskWidth == width && maskHeight == height)
            return;

        if (scopeMask != null)
            Destroy(scopeMask);

        maskWidth = width;
        maskHeight = height;
        scopeMask = new Texture2D(width, height, TextureFormat.RGBA32, false, true)
        {
            name = "Telescope Scope Mask",
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        Color[] pixels = new Color[width * height];
        float screenAspect = Screen.width / (float)Mathf.Max(1, Screen.height);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            float nx = ((x + 0.5f) / width - 0.5f) * screenAspect;
            float ny = (y + 0.5f) / height - 0.5f;
            float radius = Mathf.Sqrt(nx * nx + ny * ny);
            Color pixel;
            if (radius < LensRadius - 0.018f)
                pixel = new Color(0.035f, 0.05f, 0.07f, 0.08f);
            else if (radius < LensRadius + 0.006f)
                pixel = new Color(0.36f, 0.26f, 0.14f, 0.97f);
            else
            {
                float vignette = Mathf.InverseLerp(LensRadius + 0.006f, LensRadius + 0.045f, radius);
                pixel = new Color(0.006f, 0.009f, 0.014f, Mathf.Lerp(0.97f, 1f, vignette));
            }
            pixels[y * width + x] = pixel;
        }

        scopeMask.SetPixels(pixels);
        scopeMask.Apply(false, false);
    }

    private void DrawNightSky()
    {
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        float scale = Screen.height;

        DrawLine(center + new Vector2(-0.25f, -0.13f) * scale,
            center + new Vector2(-0.13f, -0.05f) * scale, new Color(0.48f, 0.65f, 0.88f, 0.24f), 1f);
        DrawLine(center + new Vector2(-0.13f, -0.05f) * scale,
            center + new Vector2(-0.02f, -0.16f) * scale, new Color(0.48f, 0.65f, 0.88f, 0.24f), 1f);
        DrawLine(center + new Vector2(0.12f, 0.07f) * scale,
            center + new Vector2(0.22f, 0.15f) * scale, new Color(0.48f, 0.65f, 0.88f, 0.24f), 1f);
        DrawLine(center + new Vector2(0.22f, 0.15f) * scale,
            center + new Vector2(0.31f, 0.05f) * scale, new Color(0.48f, 0.65f, 0.88f, 0.24f), 1f);

        for (int i = 0; i < starPositions.Length; i++)
        {
            float twinkle = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 2.1f + starPhases[i]);
            float size = i % 9 == 0 ? 3.2f : 1.8f;
            Vector2 position = center + starPositions[i] * scale;
            DrawDot(position, size, new Color(0.82f, 0.9f, 1f, twinkle));
            if (i % 9 == 0)
            {
                DrawLine(position + Vector2.left * 5f, position + Vector2.right * 5f,
                    new Color(0.72f, 0.84f, 1f, twinkle * 0.45f), 1f);
            }
        }

        if (shootingStarStartTime < 0f)
            return;

        float progress = (Time.unscaledTime - shootingStarStartTime) / 0.72f;
        if (progress < 0f || progress > 1f)
            return;

        Vector2 direction = new Vector2(-0.34f, 0.22f).normalized;
        Vector2 head = center + (shootingStarOrigin + direction * progress * 0.44f) * scale;
        Vector2 tail = head - direction * (0.13f * scale);
        float alpha = Mathf.Sin(progress * Mathf.PI);
        DrawLine(tail, head, new Color(0.7f, 0.82f, 1f, alpha * 0.32f), 4f);
        DrawLine(tail, head, new Color(0.94f, 0.97f, 1f, alpha), 1.5f);
    }

    private void DrawDaytimeBirds()
    {
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        float scale = Screen.height;
        DrawBird(center + new Vector2(Mathf.Sin(Time.unscaledTime * 0.34f) * 0.22f - 0.08f,
            Mathf.Sin(Time.unscaledTime * 0.7f) * 0.05f - 0.08f) * scale, 0.7f);
        DrawBird(center + new Vector2(Mathf.Sin(Time.unscaledTime * 0.25f + 2.1f) * 0.26f + 0.14f,
            Mathf.Sin(Time.unscaledTime * 0.56f + 1.2f) * 0.04f + 0.12f) * scale, 2.3f);
    }

    private void DrawBird(Vector2 center, float phase)
    {
        float flap = Mathf.Sin(Time.unscaledTime * 7f + phase) * 2.2f;
        Color color = new Color(0.09f, 0.13f, 0.16f, 0.72f);
        DrawLine(center + new Vector2(-7f, -1f), center + new Vector2(0f, 2f + flap), color, 1.5f);
        DrawLine(center + new Vector2(0f, 2f + flap), center + new Vector2(7f, -1f), color, 1.5f);
    }

    private void DrawReticle()
    {
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Color reticleColor = IsNight
            ? new Color(0.67f, 0.78f, 0.96f, 0.48f)
            : new Color(0.10f, 0.17f, 0.14f, 0.42f);
        DrawLine(center + Vector2.left * 11f, center + Vector2.left * 4f, reticleColor, 1f);
        DrawLine(center + Vector2.right * 4f, center + Vector2.right * 11f, reticleColor, 1f);
        DrawLine(center + Vector2.up * 11f, center + Vector2.up * 4f, reticleColor, 1f);
        DrawLine(center + Vector2.down * 4f, center + Vector2.down * 11f, reticleColor, 1f);
    }

    private void DrawScopeLabel()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 58, 12, 18),
            fontStyle = FontStyle.Bold
        };
        style.normal.textColor = new Color(0.88f, 0.82f, 0.68f, 0.95f);
        string title = IsNight ? "NIGHT SKY  STARS AND CONSTELLATIONS" : "DAYTIME  BIRDS IN VIEW";
        GUI.Label(new Rect(0f, Screen.height - 58f, Screen.width, 24f), title, style);
        GUI.Label(new Rect(0f, Screen.height - 34f, Screen.width, 22f),
            "Press E, Esc or right click to exit the telescope", style);
    }

    private static void DrawDot(Vector2 center, float size, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(center.x - size * 0.5f, center.y - size * 0.5f, size, size),
            Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private static void DrawLine(Vector2 start, Vector2 end, Color color, float width)
    {
        Vector2 delta = end - start;
        float length = delta.magnitude;
        if (length < 0.1f)
            return;

        Vector2 center = (start + end) * 0.5f;
        Matrix4x4 previousMatrix = GUI.matrix;
        Color previousColor = GUI.color;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, center);
        GUI.color = color;
        GUI.DrawTexture(new Rect(center.x - length * 0.5f, center.y - width * 0.5f,
            length, width), Texture2D.whiteTexture);
        GUI.matrix = previousMatrix;
        GUI.color = previousColor;
    }

    private void OnDisable()
    {
        if (scopeActive)
            ExitScope();
    }

    private void OnDestroy()
    {
        if (scopeMask != null)
            Destroy(scopeMask);
    }
}
