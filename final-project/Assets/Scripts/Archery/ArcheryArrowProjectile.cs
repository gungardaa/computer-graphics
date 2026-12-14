using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public sealed class ArcheryArrowProjectile : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private float customGravity = 3.9f;
    [SerializeField] private float maximumTravelDistance = 32f;
    [SerializeField] private float maximumFlightTime = 2.6f;

    private ArcheryRangeRuntime range;
    private Rigidbody body;
    private CapsuleCollider arrowCollider;
    private LineRenderer[] trajectoryDashes;
    private readonly RaycastHit[] aimGuideHits = new RaycastHit[24];
    private Transform heldCamera;
    private Vector3 heldLocalPosition;
    private Vector3 guideDirection;
    private float guideSpeed;
    private float guideGravity;
    private bool showAimGuide;
    private bool isHeld;
    private bool isFlying;
    private bool isStuck;
    private bool resultReported;
    private float flightStartedAt;
    private Vector3 launchPosition;
    private Vector3 lastSafePosition;
    private Vector3 lastFlightDirection;

    private const float TrajectoryDashFraction = 0.72f;
    private const float PreviewFlightSeconds = 1.55f;
    private const float ArrowTipForwardOffset = 0.825f;

    public bool IsHeld => isHeld;
    public string InteractionPrompt => isStuck ? "Recover the practice arrow" : string.Empty;

    public void Configure(ArcheryRangeRuntime owner)
    {
        range = owner;
        CacheComponents();
    }

    private void Awake()
    {
        CacheComponents();
        trajectoryDashes = GetComponentsInChildren<LineRenderer>(true);
    }

    private void CacheComponents()
    {
        if (body == null)
            body = GetComponent<Rigidbody>();
        if (arrowCollider == null)
            arrowCollider = GetComponent<CapsuleCollider>();
    }

    public void AttachToCamera(Transform cameraTransform, Vector3 heldLocalPosition)
    {
        if (cameraTransform == null)
            return;

        CacheComponents();
        isFlying = false;
        isStuck = false;
        isHeld = true;
        resultReported = false;
        body.isKinematic = true;
        body.useGravity = false;
        body.detectCollisions = false;
        arrowCollider.enabled = false;
        heldCamera = cameraTransform;
        this.heldLocalPosition = heldLocalPosition;
        showAimGuide = false;
        transform.SetParent(null, true);
        transform.localScale = Vector3.one * 0.72f;
        UpdateHeldPose();
        SetTrajectoryVisible(false);
    }

    public void SetAimGuide(Vector3 direction, float speed, float gravity)
    {
        if (!isHeld)
            return;

        guideDirection = direction.normalized;
        guideSpeed = speed;
        guideGravity = gravity;
        showAimGuide = true;
    }

    public void HideAimGuide()
    {
        showAimGuide = false;
        SetTrajectoryVisible(false);
    }

    public void Launch(Vector3 direction, float speed, float gravity)
    {
        CacheComponents();
        transform.SetParent(null, true);
        isHeld = false;
        isStuck = false;
        isFlying = true;
        heldCamera = null;
        showAimGuide = false;
        SetTrajectoryVisible(false);
        resultReported = false;
        customGravity = gravity;
        flightStartedAt = Time.time;
        launchPosition = transform.position;
        lastSafePosition = launchPosition;

        body.isKinematic = false;
        body.useGravity = false;
        body.detectCollisions = true;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        arrowCollider.enabled = true;
        direction.Normalize();
        lastFlightDirection = direction;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        body.position = transform.position;
        body.rotation = transform.rotation;
        body.linearVelocity = direction * speed;

        if (range != null)
            range.IgnorePlayerCollision(arrowCollider);
    }

    private void FixedUpdate()
    {
        if (!isFlying || body == null)
            return;

        Vector3 preStepVelocity = body.linearVelocity;
        if (preStepVelocity.sqrMagnitude > 0.04f)
            lastFlightDirection = preStepVelocity.normalized;

        body.AddForce(Vector3.down * customGravity, ForceMode.Acceleration);
        bool insideSafeEnvelope = range == null || range.IsInsideArrowEnvelope(body.position);

        if (!insideSafeEnvelope ||
            Vector3.Distance(launchPosition, body.position) >= maximumTravelDistance ||
            Time.time - flightStartedAt >= maximumFlightTime)
        {
            body.position = lastSafePosition;
            transform.position = lastSafePosition;
            Stick(null, 0);
            return;
        }

        lastSafePosition = body.position;
        Vector3 velocity = body.linearVelocity;
        if (velocity.sqrMagnitude > 0.04f)
            body.MoveRotation(Quaternion.LookRotation(velocity.normalized, Vector3.up));
    }

    private void LateUpdate()
    {
        if (!isHeld || heldCamera == null)
            return;

        UpdateHeldPose();
        if (showAimGuide)
            DrawTrajectoryGuide();
        else
            SetTrajectoryVisible(false);
    }

    private void UpdateHeldPose()
    {
        if (heldCamera == null)
            return;

        Vector3 position = heldCamera.TransformPoint(heldLocalPosition);
        Quaternion rotation = heldCamera.rotation;
        body.position = position;
        body.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
    }

    private void DrawTrajectoryGuide()
    {
        if (trajectoryDashes == null || trajectoryDashes.Length == 0 || guideSpeed <= 0f)
            return;

        Vector3 origin = transform.position + transform.forward * 0.74f;
        Vector3 velocity = guideDirection * guideSpeed;
        float flightTime = Mathf.Min(maximumFlightTime,
            Mathf.Min(PreviewFlightSeconds, maximumTravelDistance / guideSpeed));
        float interval = flightTime / trajectoryDashes.Length;
        bool stopAfterDash = false;

        for (int i = 0; i < trajectoryDashes.Length; i++)
        {
            LineRenderer line = trajectoryDashes[i];
            if (line == null)
                continue;
            if (stopAfterDash)
            {
                line.enabled = false;
                continue;
            }

            float startTime = interval * i;
            float endTime = Mathf.Min(startTime + interval * TrajectoryDashFraction, flightTime);
            Vector3 start = GetTrajectoryPoint(origin, velocity, startTime, guideGravity);
            Vector3 end = GetTrajectoryPoint(origin, velocity, endTime, guideGravity);
            if (range != null && !range.IsInsideArrowEnvelope(start))
            {
                line.enabled = false;
                stopAfterDash = true;
                continue;
            }

            if (range != null && !range.IsInsideArrowEnvelope(end))
            {
                float safeTime = startTime;
                float unsafeTime = endTime;
                for (int attempt = 0; attempt < 7; attempt++)
                {
                    float middle = (safeTime + unsafeTime) * 0.5f;
                    Vector3 middlePoint = GetTrajectoryPoint(origin, velocity, middle, guideGravity);
                    if (range.IsInsideArrowEnvelope(middlePoint))
                        safeTime = middle;
                    else
                        unsafeTime = middle;
                }
                endTime = safeTime;
                end = GetTrajectoryPoint(origin, velocity, endTime, guideGravity);
                stopAfterDash = true;
            }

            Vector3 segment = end - start;
            if (segment.sqrMagnitude <= 0.0025f)
            {
                line.enabled = false;
                continue;
            }

            if (TryGetAimGuideBlocker(start, segment.normalized, segment.magnitude,
                    out RaycastHit hit))
            {
                end = hit.point;
                stopAfterDash = true;
            }

            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.enabled = true;
        }
    }

    private bool TryGetAimGuideBlocker(Vector3 origin, Vector3 direction, float distance,
        out RaycastHit nearestHit)
    {
        int hitCount = Physics.RaycastNonAlloc(origin, direction, aimGuideHits, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float nearestDistance = float.PositiveInfinity;
        Transform playerRoot = range != null ? range.PlayerTransform : null;
        nearestHit = default;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit candidate = aimGuideHits[i];
            Collider hitCollider = candidate.collider;
            if (hitCollider == null)
                continue;

            Transform hitTransform = hitCollider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                continue;
            if (playerRoot != null &&
                (hitTransform == playerRoot || hitTransform.IsChildOf(playerRoot)))
                continue;
            if (candidate.distance >= nearestDistance)
                continue;

            nearestDistance = candidate.distance;
            nearestHit = candidate;
        }

        return nearestDistance < float.PositiveInfinity;
    }

    private static Vector3 GetTrajectoryPoint(Vector3 origin, Vector3 velocity,
        float time, float gravity)
    {
        return origin + velocity * time + Vector3.down * (0.5f * gravity * time * time);
    }

    private void SetTrajectoryVisible(bool visible)
    {
        if (trajectoryDashes == null)
            return;

        foreach (LineRenderer line in trajectoryDashes)
            if (line != null)
                line.enabled = visible;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isFlying)
            return;

        ContactPoint contact = collision.GetContact(0);
        ArcheryTarget target = collision.collider.GetComponentInParent<ArcheryTarget>();
        int points = target != null ? target.ScoreAt(contact.point) : 0;
        Vector3 impactDirection = lastFlightDirection.sqrMagnitude > 0.01f
            ? lastFlightDirection.normalized
            : -contact.normal.normalized;
        Stick(contact.point, points, target, impactDirection);
    }

    private void Stick(Vector3? contactPoint, int points, ArcheryTarget target = null,
        Vector3? impactDirection = null)
    {
        if (!isFlying)
            return;

        Vector3 incoming = impactDirection.HasValue && impactDirection.Value.sqrMagnitude > 0.01f
            ? impactDirection.Value.normalized
            : body.linearVelocity.sqrMagnitude > 0.01f
            ? body.linearVelocity.normalized
            : transform.forward;
        if (contactPoint.HasValue)
        {
            Vector3 upReference = Mathf.Abs(Vector3.Dot(incoming, Vector3.up)) > 0.98f
                ? Vector3.forward
                : Vector3.up;
            Quaternion impactRotation = Quaternion.LookRotation(incoming, upReference);
            float tipOffset = ArrowTipForwardOffset * Mathf.Abs(transform.lossyScale.z);
            transform.SetPositionAndRotation(contactPoint.Value - incoming * tipOffset,
                impactRotation);
        }

        isFlying = false;
        isHeld = false;
        isStuck = true;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        body.useGravity = false;
        body.detectCollisions = true;
        body.position = transform.position;
        body.rotation = transform.rotation;
        arrowCollider.enabled = true;

        if (!resultReported && range != null)
        {
            resultReported = true;
            range.ReportArrowLanded(this, target, points);
        }
    }

    public void Interact()
    {
        if (isStuck && range != null)
            range.TryRetrieveArrow(this);
    }

    public void ReturnToRack()
    {
        isFlying = false;
        isHeld = false;
        isStuck = false;
        heldCamera = null;
        showAimGuide = false;
        SetTrajectoryVisible(false);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    public void ResetForRound()
    {
        isFlying = false;
        isHeld = false;
        isStuck = false;
        heldCamera = null;
        showAimGuide = false;
        SetTrajectoryVisible(false);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
