using UnityEngine;

public sealed class GardenSwingInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private Transform[] swingPivots = new Transform[0];
    [SerializeField] private Transform dismountAnchor;
    [SerializeField] private float swingAngle = 23f;
    [SerializeField] private float cyclesPerSecond = 0.34f;

    private Quaternion[] restRotations = new Quaternion[0];
    private FirstPersonController rider;
    private bool isSwinging;
    private bool riderIsSeated;
    private float swingStartTime;
    private float releaseTime;

    public bool IsSwinging => isSwinging;
    public string InteractionPrompt => riderIsSeated ? "Stand up" : "Sit on this swing";

    public void Configure(Transform[] pivots, Transform exitAnchor)
    {
        swingPivots = pivots ?? new Transform[0];
        dismountAnchor = exitAnchor;
        CaptureRestRotations();
    }

    private void Awake()
    {
        CaptureRestRotations();
    }

    private void OnDisable()
    {
        FirstPersonController previousRider = rider;
        rider = null;
        riderIsSeated = false;
        if (previousRider != null && previousRider.IsSeatedOnSwing)
            previousRider.ExitGardenSwing();

        RestoreRestRotations();
        isSwinging = false;
    }

    public void Interact()
    {
        FirstPersonController player = FindAnyObjectByType<FirstPersonController>();
        if (player != null && player.TryGetInteractionHit(out RaycastHit hit) &&
            hit.collider.GetComponentInParent<GardenSwingInteractable>() == this)
        {
            InteractAt(hit.collider.transform, hit.point);
            return;
        }
        Vector3 targetPoint = player != null ? player.transform.position : transform.position;
        InteractAt(null, targetPoint);
    }

    public void InteractAt(Transform hitTransform, Vector3 hitPoint)
    {
        if (rider != null && rider.IsSeatedOnSwing)
        {
            rider.ExitGardenSwing();
            return;
        }

        FirstPersonController player = FindAnyObjectByType<FirstPersonController>();
        if (player == null || swingPivots == null || swingPivots.Length == 0)
            return;

        Transform selectedPivot = FindTargetPivot(hitTransform, hitPoint);
        if (selectedPivot == null)
            return;

        Vector3 dismountOffset = transform.TransformVector(
            new Vector3(selectedPivot.localPosition.x, 0f, 0f));
        if (!player.TrySitOnGardenSwing(this, selectedPivot, dismountAnchor, dismountOffset))
            return;

        rider = player;
        riderIsSeated = true;
        isSwinging = true;
        swingStartTime = Time.time;
    }

    private Transform FindTargetPivot(Transform hitTransform, Vector3 hitPoint)
    {
        Transform nearestPivot = null;
        float nearestDistanceSquared = float.PositiveInfinity;

        for (int i = 0; i < swingPivots.Length; i++)
        {
            Transform pivot = swingPivots[i];
            if (pivot == null)
                continue;

            // Seat and slat colliders are descendants of their own pivot, so this
            // selects the exact swing the player's ray actually struck.
            if (hitTransform != null && (hitTransform == pivot || hitTransform.IsChildOf(pivot)))
                return pivot;

            float distanceSquared = (pivot.position - hitPoint).sqrMagnitude;
            if (distanceSquared < nearestDistanceSquared)
            {
                nearestPivot = pivot;
                nearestDistanceSquared = distanceSquared;
            }
        }

        return nearestPivot;
    }

    public void NotifyPlayerDismounted(FirstPersonController player)
    {
        if (rider != player)
            return;

        rider = null;
        riderIsSeated = false;
        releaseTime = Time.time;
    }

    private void Update()
    {
        if (!isSwinging || swingPivots == null)
            return;

        float phase = (Time.time - swingStartTime) * Mathf.PI * 2f * cyclesPerSecond;
        float damping = riderIsSeated ? 1f : Mathf.Exp(-(Time.time - releaseTime) * 1.6f);
        float angle = Mathf.Sin(phase) * swingAngle * damping;
        for (int i = 0; i < swingPivots.Length; i++)
        {
            Transform pivot = swingPivots[i];
            if (pivot != null)
                pivot.localRotation = restRotations[i] * Quaternion.Euler(angle, 0f, 0f);
        }

        if (!riderIsSeated && damping < 0.015f)
        {
            isSwinging = false;
            RestoreRestRotations();
        }
    }

    private void CaptureRestRotations()
    {
        int count = swingPivots != null ? swingPivots.Length : 0;
        if (restRotations == null || restRotations.Length != count)
            restRotations = new Quaternion[count];

        for (int i = 0; i < count; i++)
            restRotations[i] = swingPivots[i] != null ? swingPivots[i].localRotation : Quaternion.identity;
    }

    private void RestoreRestRotations()
    {
        if (swingPivots == null || restRotations == null)
            return;

        int count = Mathf.Min(swingPivots.Length, restRotations.Length);
        for (int i = 0; i < count; i++)
        {
            if (swingPivots[i] != null)
                swingPivots[i].localRotation = restRotations[i];
        }
    }
}
