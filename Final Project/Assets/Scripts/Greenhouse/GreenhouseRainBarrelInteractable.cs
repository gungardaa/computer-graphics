using UnityEngine;

public sealed class GreenhouseRainBarrelInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    public string InteractionPrompt
    {
        get
        {
            WateringCanInteractable can = WateringCanInteractable.HeldCan;
            if (can == null)
                return string.Empty;
            return can.WaterRemaining >= can.WaterCapacity
                ? "Watering can is full"
                : "Refill watering can";
        }
    }

    public void Interact()
    {
        WateringCanInteractable can = WateringCanInteractable.HeldCan;
        if (can != null)
            can.Refill();
    }
}
