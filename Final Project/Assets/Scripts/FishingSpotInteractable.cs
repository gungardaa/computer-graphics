using System.Collections;
using UnityEngine;

public sealed class FishingSpotInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private Transform rodPivot;
    [SerializeField] private Transform rodTip;
    [SerializeField] private LineRenderer fishingLine;
    [SerializeField] private Transform bobber;
    [SerializeField] private Material fishMaterial;
    [SerializeField] private Material fishEyeMaterial;
    [SerializeField] private Material trashMaterial;
    [SerializeField, Range(0f, 1f)] private float fishChance = 0.72f;
    [SerializeField, Min(0.2f)] private float waitForBite = 1.6f;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Collider rodCollider;
    [SerializeField] private Vector3 heldLocalPosition = new Vector3(0.08f, -0.28f, 0.72f);
    // The model is built along local +X; yaw -90 points it down the camera's +Z axis.
    [SerializeField] private Vector3 heldLocalEuler = new Vector3(0f, -90f, 0f);
    [SerializeField, Range(0.2f, 1f)] private float heldScale = 0.6f;
    [SerializeField, Min(0.5f)] private float returnDistance = 2.5f;
    [SerializeField, Min(1f)] private float castDistance = 4.8f;
    [SerializeField] private Vector2 safePondRadius = new Vector2(4.6f, 3.05f);
    [SerializeField] private float waterSurfaceOffset = 0.205f;

    private bool isFishing;
    private int completedCastsSincePickup;
    private string catchMessage;
    private float catchMessageExpiry;
    private Transform originalParent;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;
    private Vector3 originalWorldPosition;
    private Vector3 originalWorldScale;
    private bool originalPoseCaptured;

    public static FishingSpotInteractable HeldRod { get; private set; }
    public bool IsHeld => HeldRod == this;
    public bool IsFishing => isFishing;
    public bool CanReturnToOrigin => IsHeld && !isFishing && completedCastsSincePickup > 0 &&
        playerCamera != null && Vector3.Distance(playerCamera.position, originalWorldPosition) <= returnDistance;

    public string InteractionPrompt
    {
        get
        {
            if (!IsHeld)
                return "Pick up the fishing rod";
            if (isFishing)
                return "Waiting for a bite";
            if (completedCastsSincePickup == 0)
                return "Start fishing";
            return CanReturnToOrigin
                ? "Return the fishing rod to its stand"
                : "Fish again or get closer to return the rod";
        }
    }

    private void Awake()
    {
        if (rodPivot == null)
            rodPivot = transform;
        if (rodTip == null)
        {
            Transform tip = transform.Find("Fishing rod tip point");
            if (tip != null)
                rodTip = tip;
        }
        if (rodCollider == null)
            rodCollider = GetComponent<Collider>();
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
        CaptureOriginalPose();
    }

    private void OnDisable()
    {
        if (HeldRod == this)
            HeldRod = null;
        if (fishingLine != null)
            fishingLine.enabled = false;
        if (bobber != null)
            bobber.gameObject.SetActive(false);
    }

    public void Configure(Transform rod, Transform tip, LineRenderer line, Transform floatObject,
        Material fishBody, Material fishEyes, Material trash)
    {
        rodPivot = rod;
        rodTip = tip;
        fishingLine = line;
        bobber = floatObject;
        fishMaterial = fishBody;
        fishEyeMaterial = fishEyes;
        trashMaterial = trash;
    }

    public void Interact()
    {
        if (isFishing)
            return;

        if (!IsHeld)
        {
            PickUp();
            return;
        }

        if (CanReturnToOrigin)
        {
            ReturnToOrigin();
            return;
        }

        if (rodPivot == null || rodTip == null || bobber == null || fishingLine == null)
            return;

        completedCastsSincePickup++;
        StartCoroutine(FishOnce());
    }

    private void CaptureOriginalPose()
    {
        if (originalPoseCaptured)
            return;

        originalParent = transform.parent;
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;
        originalLocalScale = transform.localScale;
        originalWorldPosition = transform.position;
        originalWorldScale = transform.lossyScale;
        originalPoseCaptured = true;
    }

    private void PickUp()
    {
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
        if (playerCamera == null || HeldRod != null)
            return;

        HeldRod = this;
        completedCastsSincePickup = 0;
        if (rodCollider != null)
            rodCollider.enabled = false;

        rodPivot.SetParent(playerCamera, false);
        rodPivot.localPosition = heldLocalPosition;
        rodPivot.localRotation = Quaternion.Euler(heldLocalEuler);
        rodPivot.localScale = originalWorldScale * heldScale;
    }

    private void ReturnToOrigin()
    {
        if (!CanReturnToOrigin)
            return;

        rodPivot.SetParent(originalParent, false);
        rodPivot.localPosition = originalLocalPosition;
        rodPivot.localRotation = originalLocalRotation;
        rodPivot.localScale = originalLocalScale;
        HeldRod = null;
        completedCastsSincePickup = 0;
        if (rodCollider != null)
            rodCollider.enabled = true;
    }

    private IEnumerator FishOnce()
    {
        isFishing = true;
        catchMessage = null;

        Quaternion idleRotation = rodPivot.localRotation;
        Quaternion castRotation = idleRotation * Quaternion.Euler(0f, 0f, -22f);
        bobber.position = rodTip.position;
        bobber.gameObject.SetActive(true);
        fishingLine.enabled = true;
        UpdateFishingLine();

        yield return AnimateRod(idleRotation, castRotation, 0.3f);
        Vector3 bobberTarget = GetPondCastTarget();
        Vector3 castStart = rodTip.position;
        bobber.position = castStart;
        UpdateFishingLine();
        yield return MoveBobber(castStart, bobberTarget, 0.72f, 0.85f);
        yield return AnimateRod(castRotation, idleRotation, 0.32f);

        float biteStart = Time.unscaledTime;
        while (Time.unscaledTime - biteStart < waitForBite)
        {
            bobber.position = bobberTarget + Vector3.up *
                (0.03f + Mathf.Sin(Time.unscaledTime * 4.2f) * 0.025f);
            UpdateFishingLine();
            yield return null;
        }

        float tugStart = Time.unscaledTime;
        while (Time.unscaledTime - tugStart < 0.32f)
        {
            float tug = Mathf.Sin((Time.unscaledTime - tugStart) / 0.32f * Mathf.PI);
            bobber.position = bobberTarget + Vector3.up * (0.03f - tug * 0.2f);
            rodPivot.localRotation = Quaternion.Slerp(idleRotation,
                idleRotation * Quaternion.Euler(0f, 0f, -42f), tug);
            UpdateFishingLine();
            yield return null;
        }

        bool caughtFish = Random.value < fishChance;
        string itemName;
        if (caughtFish)
        {
            string[] fishNames = { "tilapia", "small fish" };
            itemName = fishNames[Random.Range(0, fishNames.Length)];
        }
        else
        {
            itemName = "rusty can";
        }

        GameObject caughtItem = CreateCatchVisual(caughtFish, itemName);
        Vector3 catchStart = bobber.position;
        Vector3 catchEnd = rodPivot.position - rodPivot.right * 0.88f + Vector3.up * 0.72f;
        float reelStart = Time.unscaledTime;
        const float reelDuration = 0.95f;
        while (Time.unscaledTime - reelStart < reelDuration)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - reelStart) / reelDuration);
            float eased = t * t * (3f - 2f * t);
            caughtItem.transform.position = Vector3.Lerp(catchStart, catchEnd, eased) +
                Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.9f;
            caughtItem.transform.Rotate(Vector3.up, 300f * Time.unscaledDeltaTime, Space.World);
            rodPivot.localRotation = Quaternion.Slerp(idleRotation,
                idleRotation * Quaternion.Euler(0f, 0f, -35f), 1f - eased);
            bobber.position = Vector3.Lerp(catchStart, catchEnd, eased);
            UpdateFishingLine();
            yield return null;
        }

        Destroy(caughtItem);
        catchMessage = "You reeled in a " + itemName;
        catchMessageExpiry = Time.unscaledTime + 3.2f;

        yield return new WaitForSecondsRealtime(0.15f);
        fishingLine.enabled = false;
        bobber.gameObject.SetActive(false);
        rodPivot.localRotation = idleRotation;
        isFishing = false;
    }

    private IEnumerator AnimateRod(Quaternion from, Quaternion to, float duration)
    {
        float start = Time.unscaledTime;
        while (Time.unscaledTime - start < duration)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - start) / duration);
            rodPivot.localRotation = Quaternion.Slerp(from, to, t);
            UpdateFishingLine();
            yield return null;
        }

        rodPivot.localRotation = to;
        UpdateFishingLine();
    }

    private Vector3 GetPondCastTarget()
    {
        Transform pondRoot = bobber != null ? bobber.parent : transform.parent;
        if (pondRoot == null)
            return bobber != null ? bobber.position : rodTip.position + Vector3.forward * castDistance;

        Vector3 flatDirection = playerCamera != null
            ? Vector3.ProjectOnPlane(playerCamera.forward, Vector3.up)
            : pondRoot.position - rodTip.position;
        if (flatDirection.sqrMagnitude < 0.001f)
            flatDirection = pondRoot.position - rodTip.position;
        flatDirection.Normalize();

        Vector3 localStart = pondRoot.InverseTransformPoint(rodTip.position);
        Vector3 localDirection = pondRoot.InverseTransformDirection(flatDirection).normalized;
        Vector3 targetLocal = localStart + localDirection * castDistance;

        // Keep the bobber inside the shallow-safe part of the water mesh, even if
        // the camera is aimed slightly away from the pond.
        float radiusX = Mathf.Max(0.1f, safePondRadius.x);
        float radiusZ = Mathf.Max(0.1f, safePondRadius.y);
        Vector2 ellipsePoint = new Vector2(targetLocal.x / radiusX, targetLocal.z / radiusZ);
        if (ellipsePoint.sqrMagnitude > 0.92f * 0.92f)
        {
            ellipsePoint = ellipsePoint.normalized * 0.92f;
            targetLocal.x = ellipsePoint.x * radiusX;
            targetLocal.z = ellipsePoint.y * radiusZ;
        }

        targetLocal.y = waterSurfaceOffset;
        return pondRoot.TransformPoint(targetLocal);
    }

    private IEnumerator MoveBobber(Vector3 start, Vector3 end, float duration, float arcHeight)
    {
        float startedAt = Time.unscaledTime;
        while (Time.unscaledTime - startedAt < duration)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - startedAt) / duration);
            float eased = t * t * (3f - 2f * t);
            bobber.position = Vector3.Lerp(start, end, eased) +
                Vector3.up * Mathf.Sin(t * Mathf.PI) * arcHeight;
            UpdateFishingLine();
            yield return null;
        }

        bobber.position = end;
        UpdateFishingLine();
    }

    private void UpdateFishingLine()
    {
        if (fishingLine == null || rodTip == null || bobber == null)
            return;

        fishingLine.SetPosition(0, rodTip.position);
        fishingLine.SetPosition(1, bobber.position);
    }

    private GameObject CreateCatchVisual(bool caughtFish, string itemName)
    {
        GameObject item = new GameObject("Temporary catch - " + itemName);
        if (caughtFish)
        {
            AddVisualPart(item.transform, "Fish body", PrimitiveType.Sphere,
                Vector3.zero, new Vector3(0.56f, 0.25f, 0.22f), fishMaterial, Vector3.zero);
            AddVisualPart(item.transform, "Fish tail", PrimitiveType.Cube,
                new Vector3(-0.34f, 0.015f, 0f), new Vector3(0.28f, 0.06f, 0.25f),
                fishMaterial, new Vector3(0f, 0f, 42f));
            AddVisualPart(item.transform, "Fish top fin", PrimitiveType.Sphere,
                new Vector3(-0.02f, 0.115f, 0f), new Vector3(0.2f, 0.08f, 0.12f),
                fishMaterial, Vector3.zero);
            AddVisualPart(item.transform, "Fish eye", PrimitiveType.Sphere,
                new Vector3(0.19f, 0.045f, -0.095f), new Vector3(0.045f, 0.045f, 0.035f),
                fishEyeMaterial, Vector3.zero);
        }
        else
        {
            AddVisualPart(item.transform, "Discarded can", PrimitiveType.Cylinder,
                Vector3.zero, new Vector3(0.16f, 0.24f, 0.16f), trashMaterial,
                new Vector3(0f, 0f, 74f));
            AddVisualPart(item.transform, "Can label", PrimitiveType.Cylinder,
                new Vector3(0f, 0.06f, 0f), new Vector3(0.163f, 0.025f, 0.163f),
                fishEyeMaterial, new Vector3(0f, 0f, 74f));
        }

        return item;
    }

    private static void AddVisualPart(Transform parent, string objectName, PrimitiveType primitive,
        Vector3 localPosition, Vector3 localScale, Material material, Vector3 localEuler)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = objectName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.transform.localRotation = Quaternion.Euler(localEuler);
        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null)
            partCollider.enabled = false;

        Renderer partRenderer = part.GetComponent<Renderer>();
        if (partRenderer != null && material != null)
            partRenderer.sharedMaterial = material;
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(catchMessage) || Time.unscaledTime > catchMessageExpiry)
            return;

        float width = Mathf.Min(460f, Screen.width * 0.78f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height * 0.16f, width, 56f);
        Color previousColor = GUI.color;
        GUI.color = new Color(0.055f, 0.12f, 0.085f, 0.92f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 50, 16, 24),
            fontStyle = FontStyle.Bold
        };
        style.normal.textColor = new Color(0.96f, 0.88f, 0.67f);
        GUI.Label(panel, catchMessage, style);
        GUI.color = previousColor;
    }
}
