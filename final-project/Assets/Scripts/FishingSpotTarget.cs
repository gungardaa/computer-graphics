using UnityEngine;

public sealed class FishingSpotTarget : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private FishingSpotInteractable fishingSpot;

    public string InteractionPrompt => fishingSpot != null
        ? fishingSpot.InteractionPrompt
        : "Cast the fishing rod";

    public void Configure(FishingSpotInteractable target)
    {
        fishingSpot = target;
    }

    public void Interact()
    {
        if (fishingSpot != null)
            fishingSpot.Interact();
    }
}
