using System.Collections;
using UnityEngine;

public sealed class GreenhousePlantInteractable : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private string plantName = "plant";
    [SerializeField] private Renderer soilPatch;
    [SerializeField] private Material drySoilMaterial;
    [SerializeField] private Material wetSoilMaterial;
    [SerializeField] private Renderer[] foliageRenderers = new Renderer[0];
    [SerializeField] private Transform foliageRoot;
    [SerializeField] private TextMesh feedbackText;

    private bool isWatered;
    private bool isWatering;
    private Vector3 originalFoliageScale = Vector3.one;
    private Coroutine feedbackRoutine;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    public Transform WaterTarget => transform;
    public bool IsWatered => isWatered;
    public bool IsWatering => isWatering;

    public string InteractionPrompt
    {
        get
        {
            WateringCanInteractable can = WateringCanInteractable.HeldCan;
            if (can == null)
                return string.Empty;
            if (isWatering)
                return "Watering...";
            if (isWatered)
                return "Already watered";
            return can.HasWater
                ? "Water " + plantName
                : "Refill watering can at the rain barrel";
        }
    }

    public void Configure(string displayName, Renderer soil, Material drySoil,
        Material wetSoil, Renderer[] foliage, Transform lushRoot, TextMesh feedback)
    {
        plantName = displayName;
        soilPatch = soil;
        drySoilMaterial = drySoil;
        wetSoilMaterial = wetSoil;
        foliageRenderers = foliage ?? new Renderer[0];
        foliageRoot = lushRoot;
        feedbackText = feedback;
        originalFoliageScale = foliageRoot != null ? foliageRoot.localScale : Vector3.one;
        if (soilPatch != null && drySoilMaterial != null)
            soilPatch.sharedMaterial = drySoilMaterial;
        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
    }

    private void Awake()
    {
        if (foliageRoot != null)
            originalFoliageScale = foliageRoot.localScale;
        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (feedbackText == null || !feedbackText.gameObject.activeSelf)
            return;

        Camera camera = Camera.main;
        if (camera != null)
            feedbackText.transform.rotation = Quaternion.LookRotation(
                camera.transform.position - feedbackText.transform.position, Vector3.up);
    }

    public void Interact()
    {
        WateringCanInteractable can = WateringCanInteractable.HeldCan;
        if (can != null)
            can.TryWaterPlant(this);
    }

    public bool TryBeginWatering()
    {
        if (isWatered || isWatering)
            return false;

        isWatering = true;
        return true;
    }

    public void CompleteWatering()
    {
        if (!isWatering)
            return;

        isWatering = false;
        isWatered = true;

        if (soilPatch != null && wetSoilMaterial != null)
            soilPatch.sharedMaterial = wetSoilMaterial;

        if (foliageRoot != null)
            foliageRoot.localScale = originalFoliageScale * 1.045f;
        ApplyFreshColor();
        ShowFeedback();
    }

    private void ApplyFreshColor()
    {
        foreach (Renderer foliage in foliageRenderers)
        {
            if (foliage == null || foliage.sharedMaterial == null)
                continue;

            Material material = foliage.sharedMaterial;
            int colorId = material.HasProperty(BaseColorId) ? BaseColorId : ColorId;
            if (!material.HasProperty(colorId))
                continue;

            Color original = material.GetColor(colorId);
            Color fresh = Color.Lerp(original, new Color(0.39f, 0.72f, 0.30f, original.a), 0.34f);
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            foliage.GetPropertyBlock(block);
            block.SetColor(colorId, fresh);
            foliage.SetPropertyBlock(block);
        }
    }

    private void ShowFeedback()
    {
        if (feedbackText == null)
            return;

        feedbackText.text = "WATERED!";
        feedbackText.color = new Color(0.78f, 1f, 0.68f, 1f);
        feedbackText.gameObject.SetActive(true);
        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(HideFeedbackAfterDelay());
    }

    private IEnumerator HideFeedbackAfterDelay()
    {
        yield return new WaitForSeconds(1.25f);
        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
        feedbackRoutine = null;
    }
}
