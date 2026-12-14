using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class ArcheryRangeRuntime : MonoBehaviour
{
    public const int ShotsPerRound = 5;
    public const int GoalScore = 30;

    [SerializeField] private ArcheryBowStand bowStand;
    [SerializeField] private ArcheryBowInteractable practiceBow;
    [SerializeField] private ArcheryArrowRack arrowRack;
    [SerializeField] private GameObject arrowPrototype;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text goalText;
    [SerializeField] private TMP_Text shotsText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Image chargeFill;
    [SerializeField] private float drawSeconds = 1.15f;
    [SerializeField] private float minimumArrowSpeed = 24f;
    [SerializeField] private float maximumArrowSpeed = 37f;
    [SerializeField] private float arrowGravity = 3.9f;

    private readonly HashSet<ArcheryArrowProjectile> activeArrows = new HashSet<ArcheryArrowProjectile>();
    private FirstPersonController player;
    private Transform playerCamera;
    private bool playerInRange;
    private bool hasEnteredRange;
    private bool isDrawing;
    private bool roundFinished;
    private float drawStartedAt;
    private float drawAmount;
    private int score;
    private int shotsTaken;
    private int pendingShots;
    private string currentMessage = "Pick up the bow and an arrow to get started";
    private float messageExpiry;

    public ArcheryBowInteractable HeldBow { get; private set; }
    public ArcheryArrowProjectile HeldArrow { get; private set; }
    public bool CanTakeArrow => !roundFinished && shotsTaken < ShotsPerRound;
    public Transform PlayerTransform => player != null ? player.transform : null;

    public void Configure(ArcheryBowStand stand, ArcheryBowInteractable bow,
        ArcheryArrowRack rack, GameObject arrow, GameObject panel, TMP_Text scoreLabel,
        TMP_Text goalLabel, TMP_Text shotsLabel, TMP_Text statusLabel, Image drawFill)
    {
        bowStand = stand;
        practiceBow = bow;
        arrowRack = rack;
        arrowPrototype = arrow;
        hudPanel = panel;
        scoreText = scoreLabel;
        goalText = goalLabel;
        shotsText = shotsLabel;
        messageText = statusLabel;
        chargeFill = drawFill;
        if (arrowRack != null)
            arrowRack.Configure(this, GetRackVisuals());
        RefreshHud();
    }

    private GameObject[] rackVisuals = new GameObject[0];

    public void SetRackVisuals(GameObject[] visuals)
    {
        rackVisuals = visuals ?? new GameObject[0];
        if (arrowRack != null)
            arrowRack.Configure(this, rackVisuals);
    }

    private GameObject[] GetRackVisuals() => rackVisuals;

    private void Awake()
    {
        ResolvePlayerCamera();
        if (arrowRack != null && rackVisuals.Length > 0)
            arrowRack.Configure(this, rackVisuals);
        RefreshHud();
    }

    private void OnDisable()
    {
        if (isDrawing && HeldBow != null)
            HeldBow.SetDrawAmount(0f);
        isDrawing = false;
    }

    private void Update()
    {
        ResolvePlayerCamera();

        UpdateRangePresence();
        HandleRoundReset();
        HandleDrawInput();
        UpdateCharge();
        UpdateArrowAimGuide();
        RefreshHud();
    }

    private void ResolvePlayerCamera()
    {
        if (player == null)
            player = FindAnyObjectByType<FirstPersonController>();
        if (playerCamera == null && player != null)
        {
            Camera cameraInPlayer = player.GetComponentInChildren<Camera>(true);
            if (cameraInPlayer != null)
                playerCamera = cameraInPlayer.transform;
        }
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
    }

    public bool IsInsideArrowEnvelope(Vector3 worldPosition)
    {
        Vector3 localPosition = transform.InverseTransformPoint(worldPosition);
        return Mathf.Abs(localPosition.x) <= 7.36f &&
               localPosition.z >= -7.08f && localPosition.z <= 24.78f &&
               localPosition.y >= -0.35f && localPosition.y <= 8.1f;
    }

    private void UpdateRangePresence()
    {
        if (player == null)
            return;

        Vector3 local = transform.InverseTransformPoint(player.transform.position);
        bool inside = Mathf.Abs(local.x) <= 8.15f && local.z >= -8.4f && local.z <= 26.3f;
        if (inside && !playerInRange && !hasEnteredRange)
        {
            hasEnteredRange = true;
            ResetRound();
        }
        playerInRange = inside;
        if (hudPanel != null && hudPanel.activeSelf != playerInRange)
            hudPanel.SetActive(playerInRange);
    }

    private void HandleRoundReset()
    {
        if (playerInRange && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            ResetRound();
    }

    private void HandleDrawInput()
    {
        if (!playerInRange || Cursor.lockState != CursorLockMode.Locked ||
            HeldBow == null || HeldArrow == null || Mouse.current == null)
            return;

        if (!roundFinished && shotsTaken < ShotsPerRound &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            isDrawing = true;
            drawStartedAt = Time.unscaledTime;
            drawAmount = 0f;
        }

        if (isDrawing && Mouse.current.rightButton.wasReleasedThisFrame)
            ReleaseArrow();
    }

    private void UpdateCharge()
    {
        if (!isDrawing)
            return;

        drawAmount = Mathf.Clamp01((Time.unscaledTime - drawStartedAt) / Mathf.Max(0.1f, drawSeconds));
        if (HeldBow != null)
            HeldBow.SetDrawAmount(drawAmount);
        if (chargeFill != null)
            chargeFill.fillAmount = drawAmount;
    }

    private void UpdateArrowAimGuide()
    {
        if (HeldArrow == null)
            return;

        if (!playerInRange || HeldBow == null || playerCamera == null || roundFinished)
        {
            HeldArrow.HideAimGuide();
            return;
        }

        float previewCharge = isDrawing ? drawAmount : 0.7f;
        float previewSpeed = Mathf.Lerp(minimumArrowSpeed, maximumArrowSpeed, previewCharge);
        Vector3 direction = (playerCamera.forward + Vector3.up * 0.035f).normalized;
        HeldArrow.SetAimGuide(direction, previewSpeed, arrowGravity);
    }

    private void ReleaseArrow()
    {
        isDrawing = false;
        if (HeldBow != null)
            HeldBow.SetDrawAmount(0f);
        if (chargeFill != null)
            chargeFill.fillAmount = 0f;

        ArcheryArrowProjectile arrow = HeldArrow;
        HeldArrow = null;
        if (arrow == null || playerCamera == null)
            return;

        float charge = Mathf.Clamp01(drawAmount);
        float speed = Mathf.Lerp(minimumArrowSpeed, maximumArrowSpeed, charge);
        Vector3 direction = (playerCamera.forward + Vector3.up * 0.035f).normalized;
        shotsTaken++;
        pendingShots++;
        currentMessage = "Arrow released. Watch the target";
        messageExpiry = Time.unscaledTime + 1.8f;
        arrow.Launch(direction, speed, arrowGravity);
    }

    public void InteractWithBowStand(ArcheryBowStand stand, ArcheryBowInteractable bow)
    {
        if (stand == null || bow == null || !playerInRange || player == null)
            return;

        if (HeldBow == null)
        {
            if (bow == practiceBow && playerCamera != null)
            {
                HeldBow = bow;
                bow.Equip(playerCamera);
                SetMessage("Bow picked up. Get an arrow from the rack");
            }
            return;
        }

        if (Vector3.Distance(player.transform.position, stand.transform.position) > 3.1f)
        {
            SetMessage("Get closer to the stand to put the bow back");
            return;
        }

        if (isDrawing)
        {
            isDrawing = false;
            HeldBow.SetDrawAmount(0f);
        }
        HeldBow.ReturnToStand();
        HeldBow = null;
        SetMessage("Bow returned to the stand");
    }

    public void InteractWithArrowRack(ArcheryArrowRack rack)
    {
        if (rack == null || !playerInRange || player == null)
            return;

        if (HeldArrow != null)
        {
            if (Vector3.Distance(player.transform.position, rack.transform.position) > 3.1f)
            {
                SetMessage("Get closer to the rack to return the arrow");
                return;
            }

            StowHeldArrow(rack);
            return;
        }

        if (!CanTakeArrow)
        {
            SetMessage("Round over. Press R to play again");
            return;
        }
        if (!rack.TakeOne())
        {
            SetMessage("The rack is empty. Pick up an arrow or press R");
            return;
        }
        if (playerCamera == null || arrowPrototype == null)
        {
            rack.ReturnOne();
            return;
        }

        GameObject arrowObject = Instantiate(arrowPrototype, playerCamera.position, playerCamera.rotation);
        arrowObject.name = "Practice Arrow";
        arrowObject.SetActive(true);
        ArcheryArrowProjectile arrow = arrowObject.GetComponent<ArcheryArrowProjectile>();
        if (arrow == null)
        {
            rack.ReturnOne();
            Destroy(arrowObject);
            return;
        }

        arrow.Configure(this);
        HeldArrow = arrow;
        activeArrows.Add(arrow);
        arrow.AttachToCamera(playerCamera, new Vector3(0.05f, -0.19f, 0.94f));
        SetMessage(HeldBow != null
            ? "Arrow ready. Hold the right mouse button to draw, then release to shoot"
            : "Arrow picked up. Get the bow from the stand");
    }

    public void TryRetrieveArrow(ArcheryArrowProjectile arrow)
    {
        if (!playerInRange || playerCamera == null || arrow == null || HeldArrow != null)
            return;

        HeldArrow = arrow;
        arrow.AttachToCamera(playerCamera, new Vector3(0.05f, -0.19f, 0.94f));
        SetMessage("Arrow retrieved. Return it to the rack or shoot again");
    }

    private void StowHeldArrow(ArcheryArrowRack rack)
    {
        if (HeldArrow == null)
            return;

        ArcheryArrowProjectile arrow = HeldArrow;
        HeldArrow = null;
        activeArrows.Remove(arrow);
        rack.ReturnOne();
        arrow.ReturnToRack();
        SetMessage("Arrow returned to the rack");
    }

    public void ReportArrowLanded(ArcheryArrowProjectile arrow, ArcheryTarget target, int points)
    {
        if (pendingShots > 0)
            pendingShots--;

        if (target != null && points > 0)
        {
            score += points;
            currentMessage = target.TargetName + "  +" + points;
        }
        else if (target != null)
            currentMessage = target.TargetName + "  0 points";
        else
            currentMessage = "Missed. The safety net stopped the arrow";

        messageExpiry = Time.unscaledTime + 2.8f;

        if (shotsTaken >= ShotsPerRound && pendingShots == 0)
        {
            roundFinished = true;
            currentMessage = score >= GoalScore
                ? "Goal reached. Press R to start a new round"
                : "Round over. Press R to try again";
            messageExpiry = Time.unscaledTime + 10f;
        }
    }

    public void IgnorePlayerCollision(Collider projectileCollider)
    {
        if (projectileCollider == null || player == null)
            return;

        Collider[] playerColliders = player.GetComponentsInChildren<Collider>();
        foreach (Collider playerCollider in playerColliders)
        {
            if (playerCollider != null && playerCollider != projectileCollider)
                Physics.IgnoreCollision(projectileCollider, playerCollider, true);
        }
    }

    private void ResetRound()
    {
        isDrawing = false;
        drawAmount = 0f;
        pendingShots = 0;
        shotsTaken = 0;
        score = 0;
        roundFinished = false;
        currentMessage = "Pick up the bow and an arrow to get started";
        messageExpiry = Time.unscaledTime + 5f;
        if (HeldBow != null)
            HeldBow.SetDrawAmount(0f);
        if (HeldArrow != null)
            activeArrows.Add(HeldArrow);
        HeldArrow = null;

        ArcheryArrowProjectile[] arrows = new ArcheryArrowProjectile[activeArrows.Count];
        activeArrows.CopyTo(arrows);
        activeArrows.Clear();
        foreach (ArcheryArrowProjectile arrow in arrows)
        {
            if (arrow != null)
                arrow.ResetForRound();
        }

        if (arrowRack != null)
            arrowRack.ResetStock();
        if (chargeFill != null)
            chargeFill.fillAmount = 0f;
    }

    private void SetMessage(string message)
    {
        currentMessage = message;
        messageExpiry = Time.unscaledTime + 3f;
    }

    private void RefreshHud()
    {
        if (scoreText != null)
            scoreText.text = score.ToString("00");
        if (goalText != null)
            goalText.text = "TARGET  " + GoalScore + " POINTS";
        if (shotsText != null)
            shotsText.text = "SHOTS  " + shotsTaken + " / " + ShotsPerRound;

        if (messageText == null)
            return;

        if (isDrawing)
            messageText.text = "DRAW  " + Mathf.RoundToInt(drawAmount * 100f) + "%  RELEASE TO SHOOT";
        else if (roundFinished)
            messageText.text = currentMessage;
        else if (Time.unscaledTime <= messageExpiry)
            messageText.text = currentMessage;
        else if (HeldBow == null && HeldArrow == null)
            messageText.text = "Pick up the bow and an arrow to get started";
        else if (HeldBow == null)
            messageText.text = "Pick up the bow at the stand";
        else if (HeldArrow == null && CanTakeArrow)
            messageText.text = "Pick up an arrow from the rack";
        else if (shotsTaken >= ShotsPerRound)
            messageText.text = pendingShots > 0
                ? "The last arrow is still in the air"
                : "Press R to start a new round";
        else
            messageText.text = "Hold the right mouse button to draw and release to shoot";
    }
}
