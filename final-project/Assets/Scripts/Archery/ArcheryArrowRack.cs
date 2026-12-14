using UnityEngine;

public sealed class ArcheryArrowRack : MonoBehaviour, IInteractable, IInteractionPrompt
{
    public const int RackCapacity = 5;

    [SerializeField] private ArcheryRangeRuntime range;
    [SerializeField] private GameObject[] visibleArrows = new GameObject[0];
    [SerializeField, Range(0, RackCapacity)] private int availableArrows = RackCapacity;

    public int AvailableArrows => availableArrows;

    public string InteractionPrompt
    {
        get
        {
            if (range == null)
                return "Arrow rack";
            if (range.HeldArrow != null)
                return "Return the arrow to the quiver";
            if (!range.CanTakeArrow)
                return "Five-shot round complete";
            return availableArrows > 0 ? "Take a practice arrow" : "Quiver empty";
        }
    }

    public void Configure(ArcheryRangeRuntime owner, GameObject[] arrowModels)
    {
        range = owner;
        visibleArrows = arrowModels ?? new GameObject[0];
        availableArrows = RackCapacity;
        RefreshVisuals();
    }

    public void Interact()
    {
        if (range != null)
            range.InteractWithArrowRack(this);
    }

    public bool TakeOne()
    {
        if (availableArrows <= 0)
            return false;

        availableArrows--;
        RefreshVisuals();
        return true;
    }

    public void ReturnOne()
    {
        availableArrows = Mathf.Min(RackCapacity, availableArrows + 1);
        RefreshVisuals();
    }

    public void ResetStock()
    {
        availableArrows = RackCapacity;
        RefreshVisuals();
    }

    private void RefreshVisuals()
    {
        if (visibleArrows == null)
            return;

        for (int i = 0; i < visibleArrows.Length; i++)
        {
            if (visibleArrows[i] != null)
                visibleArrows[i].SetActive(i < availableArrows);
        }
    }
}
