using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class BasketballBallInteractable : MonoBehaviour, IInteractable
{
    public const float PickupAssistDistance = 4.5f;
    public const float PickupAimRadius = 0.75f;

    private const int TrajectoryDashCount = 22;
    private const float TrajectoryDashFraction = 0.55f;
    private const float ThrowForwardSpeed = 8.5f;
    private const float ThrowUpwardSpeed = 8.7f;
    private const float TrajectoryGroundCenterY = 0.17f;
    private const float MaxTrajectorySeconds = 2.1f;
    private const float FenceHalfLength = 14f;
    private const float FenceHalfWidth = 8.5f;
    private const float FallRecoveryHeight = -2f;

    private static readonly Vector3 HoldCameraOffset = new Vector3(0.38f, -0.28f, 0.82f);

    public static BasketballBallInteractable HeldBall { get; private set; }

    private Rigidbody body;
    private SphereCollider ballCollider;
    private Camera playerCamera;
    private LineRenderer[] trajectoryDashes;
    private Material trajectoryMaterial;
    private RigidbodyInterpolation originalInterpolation;
    private bool scoredThisShot;
    private Transform courtTransform;
    private Vector3 homeLocalPosition;
    private Quaternion homeLocalRotation;

    public bool IsHeld => HeldBall == this;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        ballCollider = GetComponent<SphereCollider>();
        originalInterpolation = body.interpolation;
        courtTransform = transform.parent;
        homeLocalPosition = courtTransform != null
            ? courtTransform.InverseTransformPoint(transform.position)
            : transform.position;
        homeLocalRotation = courtTransform != null
            ? Quaternion.Inverse(courtTransform.rotation) * transform.rotation
            : transform.rotation;
        CreateTrajectoryGuide();
    }

    private void FixedUpdate()
    {
        if (IsHeld || body.isKinematic)
            return;

        Vector3 localPosition = courtTransform != null
            ? courtTransform.InverseTransformPoint(body.position)
            : body.position;

        bool outsideFence = Mathf.Abs(localPosition.x) > FenceHalfLength ||
                            Mathf.Abs(localPosition.z) > FenceHalfWidth;
        if (outsideFence || body.position.y < FallRecoveryHeight)
            ReturnToCourt();
    }

    private void LateUpdate()
    {
        if (!IsHeld || playerCamera == null)
        {
            SetTrajectoryVisible(false);
            return;
        }

        UpdateHeldBallTransform();
        UpdateTrajectoryGuide();
    }

    public bool IsWithinPickupAim(Transform aimTransform, float maxDistance, float aimRadius)
    {
        if (IsHeld || aimTransform == null || ballCollider == null)
            return false;

        Vector3 origin = aimTransform.position;
        Vector3 direction = aimTransform.forward.normalized;
        Vector3 target = ballCollider.bounds.center;
        Vector3 toTarget = target - origin;
        float distanceAlongAim = Vector3.Dot(toTarget, direction);

        if (distanceAlongAim < 0f || distanceAlongAim > maxDistance)
            return false;

        Vector3 closestAimPoint = origin + direction * distanceAlongAim;
        if ((target - closestAimPoint).sqrMagnitude > aimRadius * aimRadius)
            return false;

        float targetDistance = toTarget.magnitude;
        if (targetDistance <= 0.001f)
            return true;

        if (!Physics.Raycast(origin, toTarget / targetDistance, out RaycastHit hit,
                targetDistance + 0.05f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return false;

        return hit.collider.GetComponentInParent<BasketballBallInteractable>() == this;
    }

    public void Interact()
    {
        if (IsHeld)
        {
            Throw();
            return;
        }

        if (HeldBall != null)
            return;

        playerCamera = Camera.main;
        if (playerCamera == null)
            return;

        scoredThisShot = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.useGravity = false;
        body.isKinematic = true;
        body.interpolation = RigidbodyInterpolation.None;
        body.detectCollisions = false;
        ballCollider.enabled = false;

        transform.SetParent(null, true);
        HeldBall = this;
        UpdateHeldBallTransform();
        SetTrajectoryVisible(true);
        UpdateTrajectoryGuide();
    }

    private void Throw()
    {
        Camera cameraToThrowFrom = playerCamera != null ? playerCamera : Camera.main;
        Vector3 launchPosition = transform.position;
        Quaternion launchRotation = transform.rotation;
        Vector3 launchVelocity = cameraToThrowFrom != null ? GetThrowVelocity(cameraToThrowFrom) : Vector3.zero;

        SetTrajectoryVisible(false);
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(launchPosition, launchRotation);

        HeldBall = null;
        ballCollider.enabled = true;
        body.detectCollisions = true;
        body.isKinematic = false;
        body.useGravity = true;
        body.interpolation = originalInterpolation;
        body.position = launchPosition;
        body.rotation = launchRotation;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;

        if (cameraToThrowFrom != null)
            body.AddForce(launchVelocity, ForceMode.VelocityChange);
    }

    private void ReturnToCourt()
    {
        Vector3 returnPosition = courtTransform != null
            ? courtTransform.TransformPoint(homeLocalPosition)
            : homeLocalPosition;
        Quaternion returnRotation = courtTransform != null
            ? courtTransform.rotation * homeLocalRotation
            : homeLocalRotation;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.useGravity = true;
        body.isKinematic = false;
        body.detectCollisions = true;
        body.interpolation = originalInterpolation;
        ballCollider.enabled = true;
        body.position = returnPosition;
        body.rotation = returnRotation;
        transform.SetPositionAndRotation(returnPosition, returnRotation);
    }

    private void CreateTrajectoryGuide()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Unlit/Color");
        if (shader == null)
            return;

        trajectoryMaterial = new Material(shader) { name = "Basketball Trajectory Guide (Runtime)" };
        trajectoryDashes = new LineRenderer[TrajectoryDashCount];

        Color nearColor = new Color(1f, 0.9f, 0.42f, 0.95f);
        Color farColor = new Color(1f, 0.45f, 0.12f, 0.7f);

        for (int i = 0; i < trajectoryDashes.Length; i++)
        {
            GameObject dashObject = new GameObject("Basketball trajectory dash " + (i + 1));
            dashObject.transform.SetParent(transform, false);

            LineRenderer line = dashObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.widthMultiplier = 0.032f;
            line.numCapVertices = 2;
            line.startColor = Color.Lerp(nearColor, farColor, i / (float)(trajectoryDashes.Length - 1));
            line.endColor = line.startColor;
            line.sharedMaterial = trajectoryMaterial;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            trajectoryDashes[i] = line;
        }
    }

    private void UpdateTrajectoryGuide()
    {
        if (trajectoryDashes == null || playerCamera == null)
            return;

        Vector3 origin = transform.position;
        Vector3 velocity = GetThrowVelocity(playerCamera);
        float flightTime = GetFlightTime(origin.y, velocity.y);
        float interval = flightTime / trajectoryDashes.Length;

        for (int i = 0; i < trajectoryDashes.Length; i++)
        {
            LineRenderer line = trajectoryDashes[i];
            float startTime = interval * i;
            float endTime = Mathf.Min(startTime + interval * TrajectoryDashFraction, flightTime);

            line.SetPosition(0, GetTrajectoryPoint(origin, velocity, startTime));
            line.SetPosition(1, GetTrajectoryPoint(origin, velocity, endTime));
        }
    }

    private void UpdateHeldBallTransform()
    {
        Vector3 position = playerCamera.transform.TransformPoint(HoldCameraOffset);
        Quaternion rotation = playerCamera.transform.rotation;

        body.position = position;
        body.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
    }

    private void SetTrajectoryVisible(bool visible)
    {
        if (trajectoryDashes == null)
            return;

        foreach (LineRenderer line in trajectoryDashes)
        {
            if (line != null)
                line.enabled = visible;
        }
    }

    private static Vector3 GetThrowVelocity(Camera cameraToThrowFrom)
    {
        return cameraToThrowFrom.transform.forward * ThrowForwardSpeed + Vector3.up * ThrowUpwardSpeed;
    }

    private static Vector3 GetTrajectoryPoint(Vector3 origin, Vector3 velocity, float time)
    {
        return origin + velocity * time + 0.5f * Physics.gravity * time * time;
    }

    private static float GetFlightTime(float originY, float velocityY)
    {
        float halfGravity = 0.5f * Physics.gravity.y;
        float heightAboveGround = originY - TrajectoryGroundCenterY;
        float discriminant = velocityY * velocityY - 4f * halfGravity * heightAboveGround;

        if (discriminant <= 0f || Mathf.Abs(halfGravity) < 0.001f)
            return MaxTrajectorySeconds;

        float time = (-velocityY - Mathf.Sqrt(discriminant)) / (2f * halfGravity);
        return Mathf.Clamp(time, 0.35f, MaxTrajectorySeconds);
    }

    public bool TryMarkScored()
    {
        if (scoredThisShot)
            return false;

        scoredThisShot = true;
        return true;
    }

    private void OnDestroy()
    {
        if (HeldBall == this)
            HeldBall = null;

        if (trajectoryMaterial != null)
        {
            if (Application.isPlaying)
                Destroy(trajectoryMaterial);
            else
                DestroyImmediate(trajectoryMaterial);
        }
    }
}
