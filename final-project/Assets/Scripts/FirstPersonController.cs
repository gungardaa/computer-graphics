using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpHeight = 1f;
    [SerializeField] private float gravity = -16f;

    [Header("Pond Wading")]
    [SerializeField, Range(0.2f, 1f)] private float pondMoveSpeedMultiplier = 0.42f;
    [SerializeField] private Vector2 pondWadingRadius = new Vector2(4.9f, 3.4f);

    [Header("Camera")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float mouseSensitivity = 0.1f;

    [Header("Interaction")]
    [SerializeField] private float interactDistance = 3f; // Jarak jangkauan tangan player

    private CharacterController controller;
    private float verticalVelocity;
    private float xRotation;
    private bool skipNextLook;
    private Transform fishingPondRoot;
    private bool isSeatedOnSwing;
    private GardenSwingInteractable seatedSwing;
    private Transform swingSeatPivot;
    private Transform swingDismountAnchor;
    private Vector3 swingDismountOffset;
    private Transform originalPlayerParent;
    private Vector3 originalCameraLocalPosition;
    private Quaternion originalCameraLocalRotation;
    private float originalCameraPitch;
    private float originalGroundY;
    private Vector3 originalSwingEntryPosition;

    public bool IsSeatedOnSwing => isSeatedOnSwing;
    public float InteractionDistance => interactDistance;

    // The HUD and input use the same distance and trigger policy.
    public bool TryGetInteractionHit(out RaycastHit hit)
    {
        hit = default;
        return playerCamera != null && Physics.Raycast(playerCamera.position, playerCamera.forward,
            out hit, interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        FindPondReferences();
        LockCursor();
    }

    private void Update()
    {
        bool cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            UnlockCursor();
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.None)
            LockCursor();

        if (isSeatedOnSwing)
        {
            bool standWithKey = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
            bool standWithClick = cursorWasLocked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            if (standWithKey || standWithClick)
                ExitGardenSwing();
            return;
        }

        Move();
        Look();
        HandleInteraction(); // Panggil fungsi interaksi
    }

    public bool TrySitOnGardenSwing(GardenSwingInteractable swing, Transform seatPivot,
        Transform dismountAnchor, Vector3 dismountOffset)
    {
        if (isSeatedOnSwing || swing == null || seatPivot == null)
            return false;

        if (controller == null)
            controller = GetComponent<CharacterController>();
        if (playerCamera == null)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
                mainCamera = GetComponentInChildren<Camera>();
            if (mainCamera != null)
                playerCamera = mainCamera.transform;
        }
        if (playerCamera == null)
            return false;

        seatedSwing = swing;
        swingSeatPivot = seatPivot;
        swingDismountAnchor = dismountAnchor;
        swingDismountOffset = dismountOffset;
        originalPlayerParent = transform.parent;
        originalCameraLocalPosition = playerCamera.localPosition;
        originalCameraLocalRotation = playerCamera.localRotation;
        originalCameraPitch = xRotation;
        originalGroundY = transform.position.y;
        originalSwingEntryPosition = transform.position;

        if (controller != null)
            controller.enabled = false;

        transform.SetParent(seatPivot, false);
        transform.localPosition = new Vector3(0f, -1.48f, 0f);
        transform.localRotation = Quaternion.identity;
        playerCamera.localPosition = new Vector3(0f, 0.55f, 0f);
        playerCamera.localRotation = Quaternion.identity;
        verticalVelocity = 0f;
        xRotation = 0f;
        isSeatedOnSwing = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        return true;
    }

    public void ExitGardenSwing()
    {
        if (!isSeatedOnSwing)
            return;

        FirstPersonController self = this;
        GardenSwingInteractable swing = seatedSwing;
        Transform exitAnchor = swingDismountAnchor;
        Transform seatPivot = swingSeatPivot;

        transform.SetParent(originalPlayerParent, true);
        if (exitAnchor != null)
        {
            Vector3 requestedLanding = exitAnchor.position + swingDismountOffset;
            transform.position = FindSafeSwingLanding(requestedLanding, exitAnchor.right);
            transform.rotation = Quaternion.Euler(0f, exitAnchor.eulerAngles.y, 0f);
        }
        else if (seatPivot != null)
        {
            transform.position = seatPivot.position + seatPivot.forward * 1.4f;
            Vector3 fallbackPosition = transform.position;
            fallbackPosition.y = originalGroundY;
            transform.position = fallbackPosition;
        }

        if (playerCamera != null)
        {
            playerCamera.localPosition = originalCameraLocalPosition;
            playerCamera.localRotation = originalCameraLocalRotation;
        }
        xRotation = originalCameraPitch;
        verticalVelocity = -2f;
        isSeatedOnSwing = false;
        seatedSwing = null;
        swingSeatPivot = null;
        swingDismountAnchor = null;
        swingDismountOffset = Vector3.zero;
        originalPlayerParent = null;

        if (controller != null)
        {
            controller.enabled = true;
            controller.Move(Vector3.down * 0.08f);
        }
        if (swing != null)
            swing.NotifyPlayerDismounted(self);
    }

    private float GetControllerRootHeightAboveFeet()
    {
        if (controller == null)
            return 0f;

        float localRootOffset = controller.height * 0.5f - controller.center.y;
        return Mathf.Max(0f, localRootOffset) * Mathf.Abs(transform.lossyScale.y);
    }

    private Vector3 FindSafeSwingLanding(Vector3 requested, Vector3 right)
    {
        Vector3[] candidates = { requested, requested + right * 0.65f,
            requested - right * 0.65f, requested + Vector3.forward * 0.7f,
            originalSwingEntryPosition };
        float radius = controller != null ? controller.radius * Mathf.Abs(transform.lossyScale.x) : 0.3f;
        float height = controller != null ? controller.height * Mathf.Abs(transform.lossyScale.y) : 1.8f;
        foreach (Vector3 candidate in candidates)
        {
            RaycastHit[] hits = Physics.RaycastAll(candidate + Vector3.up * 2f, Vector3.down, 6f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit ground in hits)
            {
                if (ground.normal.y < 0.7f || ground.collider.transform.IsChildOf(transform) ||
                    ground.collider.GetComponentInParent<GardenSwingInteractable>() != null)
                    continue;
                Vector3 feet = ground.point + Vector3.up * 0.025f;
                if (Physics.CheckCapsule(feet + Vector3.up * radius,
                    feet + Vector3.up * Mathf.Max(radius, height - radius), radius * 0.94f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    continue;
                return feet + Vector3.up * GetControllerRootHeightAboveFeet();
            }
        }
        return originalSwingEntryPosition;
    }

    private void HandleInteraction()
    {
        // Hanya bisa berinteraksi jika kursor terkunci (sedang main)
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // Cek jika tombol E atau Klik Kiri ditekan
        if ((Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
        {
            // A held basketball has no collider while it is attached to the camera.
            // Let the same interaction input throw it instead of raycasting through it.
            if (BasketballBallInteractable.HeldBall != null)
            {
                BasketballBallInteractable.HeldBall.Interact();
                return;
            }

            // A held rod owns E/click: cast again, or return it at its original stand.
            if (FishingSpotInteractable.HeldRod != null)
            {
                FishingSpotInteractable.HeldRod.Interact();
                return;
            }

            // While holding the watering can, E/click uses a greenhouse target;
            // away from those targets it only returns at the original stand.
            WateringCanInteractable heldWateringCan = WateringCanInteractable.HeldCan;
            if (heldWateringCan != null)
            {
                if (playerCamera != null)
                {
                    if (TryGetInteractionHit(out RaycastHit wateringHit))
                    {
                        IInteractable greenhouseTarget = wateringHit.collider.GetComponentInParent<IInteractable>();
                        if (greenhouseTarget is GreenhousePlantInteractable ||
                            greenhouseTarget is GreenhouseRainBarrelInteractable ||
                            greenhouseTarget is DoorInteractable)
                        {
                            greenhouseTarget.Interact();
                            return;
                        }
                    }
                }

                heldWateringCan.Interact();
                return;
            }

            // Tembakkan Raycast dari kamera ke depan
            if (playerCamera == null)
                return;

            BasketballBallInteractable basketballBall = FindAnyObjectByType<BasketballBallInteractable>();
            if (basketballBall != null && basketballBall.IsWithinPickupAim(
                    playerCamera,
                    BasketballBallInteractable.PickupAssistDistance,
                    BasketballBallInteractable.PickupAimRadius))
            {
                basketballBall.Interact();
                return;
            }

            RaycastHit hit;

            // Jika mengenai objek dalam jarak tertentu
            if (TryGetInteractionHit(out hit))
            {
                // Cari script IInteractable di objek yang terkena raycast
                // (GetComponentInParent memastikan jika yang kena collider anak pintu, script di induknya tetap terpanggil)
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                
                if (interactable != null)
                {
                    if (interactable is GardenSwingInteractable gardenSwing)
                        gardenSwing.InteractAt(hit.collider.transform, hit.point);
                    else
                        interactable.Interact(); // Jalankan aksinya!
                }
            }
        }
    }

    private void Move()
    {
        if (Keyboard.current == null) return;

        float x = 0f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;

        float z = 0f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.wKey.isPressed) z += 1f;

        Vector3 movement = transform.right * x + transform.forward * z;
        if (movement.magnitude > 1f) movement.Normalize();

        bool isWading = IsPlayerWading();
        float speed = moveSpeed * (isWading ? pondMoveSpeedMultiplier : 1f);

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                verticalVelocity = Mathf.Sqrt(Mathf.Max(0f, jumpHeight) * Mathf.Max(0f, -2f * gravity));
        }

        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(movement * speed * Time.deltaTime);
        controller.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
    }

    private void FindPondReferences()
    {
        GameObject pond = GameObject.Find("Interactive Fishing Pond");
        fishingPondRoot = pond != null ? pond.transform : null;
    }

    private bool IsPlayerWading()
    {
        if (fishingPondRoot == null)
            FindPondReferences();
        if (fishingPondRoot == null || controller == null)
            return false;

        Vector3 localPosition = fishingPondRoot.InverseTransformPoint(transform.position);
        float normalizedX = localPosition.x / Mathf.Max(0.1f, pondWadingRadius.x);
        float normalizedZ = localPosition.z / Mathf.Max(0.1f, pondWadingRadius.y);
        bool insidePondFootprint = normalizedX * normalizedX + normalizedZ * normalizedZ <= 1f;
        bool belowSurface = controller.bounds.min.y < fishingPondRoot.position.y + 0.06f;
        return insidePondFootprint && belowSurface;
    }

    private void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked || Mouse.current == null) return;

        // The click that captures the cursor can report a large one-frame delta.
        if (skipNextLook)
        {
            skipNextLook = false;
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseDelta.x);

        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        skipNextLook = true;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
