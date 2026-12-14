using UnityEngine;

public sealed class ArcheryBowStand : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private ArcheryRangeRuntime range;
    [SerializeField] private ArcheryBowInteractable bow;

    public string InteractionPrompt
    {
        get
        {
            if (range == null)
                return "Practice bow";
            return range.HeldBow == null ? "Take the practice bow" : "Return the bow to its stand";
        }
    }

    public void Configure(ArcheryRangeRuntime owner, ArcheryBowInteractable practiceBow)
    {
        range = owner;
        bow = practiceBow;
    }

    public void Interact()
    {
        if (range != null)
            range.InteractWithBowStand(this, bow);
    }
}
