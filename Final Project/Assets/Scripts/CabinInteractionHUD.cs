using UnityEngine;
using UnityEngine.UI;

public sealed class CabinInteractionHUD : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private CabinLightingController lightingController;
    [SerializeField] private Text interactionPrompt;
    [SerializeField] private Text modeLabel;
    [SerializeField] private GameObject reticle;
    [SerializeField] private float interactionRange = 3.2f;

    private BasketballBallInteractable basketballBall;
    private FirstPersonController firstPersonController;

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        basketballBall = FindAnyObjectByType<BasketballBallInteractable>();
        firstPersonController = FindAnyObjectByType<FirstPersonController>();
    }

    private void Update()
    {
        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;

        if (reticle != null)
            reticle.SetActive(cursorLocked);

        if (interactionPrompt != null)
            interactionPrompt.text = GetPrompt(cursorLocked);

        if (modeLabel != null && lightingController != null)
        {
            string timeOfDay = lightingController.IsNight ? "Night" : "Day";
            string post = lightingController.PostProcessingEnabled ? "Post FX on" : "Post FX off";
            modeLabel.text = timeOfDay + "    " + post;
        }
    }

    private string GetPrompt(bool cursorLocked)
    {
        if (!cursorLocked)
            return "Click the Game view to resume";

        if (firstPersonController != null && firstPersonController.IsSeatedOnSwing)
            return FormatPrompt("Stand up from the swing");

        if (BasketballBallInteractable.HeldBall != null)
            return FormatPrompt("Throw the basketball");

        FishingSpotInteractable heldRod = FishingSpotInteractable.HeldRod;
        if (heldRod != null)
            return FormatPrompt(heldRod.InteractionPrompt);

        WateringCanInteractable heldWateringCan = WateringCanInteractable.HeldCan;
        if (heldWateringCan != null && heldWateringCan.IsPouring)
            return "Watering the plants";

        if (playerCamera != null && basketballBall != null && basketballBall.IsWithinPickupAim(
                playerCamera.transform,
                BasketballBallInteractable.PickupAssistDistance,
                BasketballBallInteractable.PickupAimRadius))
            return FormatPrompt("Pick up the basketball");

        RaycastHit hit = default;
        bool hasHit = firstPersonController != null
            ? firstPersonController.TryGetInteractionHit(out hit)
            : playerCamera != null && Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
                out hit, interactionRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        if (!hasHit)
            return heldWateringCan != null ? FormatPrompt(heldWateringCan.InteractionPrompt) : string.Empty;

        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

        if (heldWateringCan != null &&
            !(interactable is GreenhousePlantInteractable) &&
            !(interactable is GreenhouseRainBarrelInteractable) &&
            !(interactable is DoorInteractable))
            return FormatPrompt(heldWateringCan.InteractionPrompt);

        if (interactable is DoorInteractable)
            return FormatPrompt("Open or close the door");
        if (interactable is BasketballBallInteractable)
            return FormatPrompt("Pick up the basketball");

        if (interactable is IInteractionPrompt promptedInteractable)
        {
            string prompt = promptedInteractable.InteractionPrompt;
            return FormatPrompt(prompt);
        }
        if (interactable != null)
            return FormatPrompt("Interact");

        return string.Empty;
    }

    private static string FormatPrompt(string prompt)
    {
        return string.IsNullOrWhiteSpace(prompt) ? string.Empty : "E / Click  " + prompt;
    }
}
