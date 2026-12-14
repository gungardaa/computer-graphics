using System.Collections;
using UnityEngine;

public sealed class WateringCanInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform spout;
    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private Collider pickupCollider;
    [SerializeField, Min(1)] private int waterCapacity = 4;
    [SerializeField, Min(0)] private int waterRemaining = 4;
    [SerializeField] private Vector3 heldLocalPosition = new Vector3(0.48f, -0.43f, 0.82f);
    // The spout is built along local +X. Rotate it to camera-forward and slightly down
    // so it points toward plants instead of jutting across the right side of the view.
    [SerializeField] private Vector3 heldLocalEuler = new Vector3(18f, -90f, 0f);
    [SerializeField, Range(0.2f, 1f)] private float heldScale = 0.4f;
    [SerializeField, Min(0.5f)] private float returnDistance = 2.5f;

    private bool isPouring;
    private Quaternion heldRotation;
    private Vector3 originalWorldScale;
    private Transform originalParent;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;
    private Vector3 originalWorldPosition;
    private bool originalPoseCaptured;

    public static WateringCanInteractable HeldCan { get; private set; }
    public bool IsHeld => HeldCan == this;
    public bool IsPouring => isPouring;
    public bool HasWater => waterRemaining > 0;
    public int WaterRemaining => waterRemaining;
    public int WaterCapacity => waterCapacity;
    public bool CanReturnToOrigin => IsHeld && !isPouring && playerCamera != null &&
        Vector3.Distance(playerCamera.position, originalWorldPosition) <= returnDistance;

    public string InteractionPrompt => IsHeld
        ? CanReturnToOrigin ? "Return the watering can to its stand" : "Set down the watering can"
        : "Pick up the watering can";

    public void Configure(Transform cameraTransform, Transform spoutTransform,
        ParticleSystem spray, Collider collider, int capacity = 4)
    {
        playerCamera = cameraTransform;
        spout = spoutTransform;
        waterParticles = spray;
        pickupCollider = collider;
        waterCapacity = Mathf.Max(1, capacity);
        waterRemaining = waterCapacity;
        heldRotation = Quaternion.Euler(heldLocalEuler);
        CaptureOriginalPose();
    }

    private void Awake()
    {
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
        if (pickupCollider == null)
            pickupCollider = GetComponent<Collider>();
        originalWorldScale = transform.lossyScale;
        CaptureOriginalPose();
        heldRotation = Quaternion.Euler(heldLocalEuler);
        waterRemaining = Mathf.Clamp(waterRemaining, 0, waterCapacity);
    }

    private void OnDisable()
    {
        if (HeldCan == this)
            HeldCan = null;
    }

    public void Interact()
    {
        if (IsHeld)
            PutDown();
        else
            PickUp();
    }

    public bool TryWaterPlant(GreenhousePlantInteractable plant)
    {
        if (!IsHeld || !HasWater || isPouring || plant == null || !plant.TryBeginWatering())
            return false;

        waterRemaining--;
        isPouring = true;
        StartCoroutine(PourRoutine(plant));
        return true;
    }

    public void Refill()
    {
        if (!IsHeld || isPouring)
            return;

        waterRemaining = waterCapacity;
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
        originalPoseCaptured = true;
    }

    private void PickUp()
    {
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
        if (playerCamera == null || isPouring)
            return;

        if (HeldCan != null && HeldCan != this)
            return;

        HeldCan = this;
        if (pickupCollider != null)
            pickupCollider.enabled = false;

        transform.SetParent(playerCamera, false);
        transform.localPosition = heldLocalPosition;
        transform.localRotation = heldRotation;
        transform.localScale = originalWorldScale * heldScale;
    }

    private void PutDown()
    {
        if (!CanReturnToOrigin)
            return;

        transform.SetParent(originalParent, false);
        transform.localPosition = originalLocalPosition;
        transform.localRotation = originalLocalRotation;
        transform.localScale = originalLocalScale;
        HeldCan = null;
        if (pickupCollider != null)
            pickupCollider.enabled = true;
    }

    private IEnumerator PourRoutine(GreenhousePlantInteractable plant)
    {
        Quaternion startRotation = transform.localRotation;
        Quaternion pourRotation = startRotation * Quaternion.Euler(8f, 0f, 48f);

        if (waterParticles != null)
        {
            if (spout != null)
                waterParticles.transform.position = spout.position;
            Vector3 direction = plant.WaterTarget.position - waterParticles.transform.position;
            if (direction.sqrMagnitude > 0.001f)
                waterParticles.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
            waterParticles.Play(true);
        }

        yield return RotateOverTime(startRotation, pourRotation, 0.28f);
        yield return new WaitForSeconds(0.92f);

        if (plant != null)
            plant.CompleteWatering();
        if (waterParticles != null)
            waterParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        yield return RotateOverTime(pourRotation, startRotation, 0.22f);
        isPouring = false;
    }

    private IEnumerator RotateOverTime(Quaternion from, Quaternion to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.localRotation = to;
    }
}
