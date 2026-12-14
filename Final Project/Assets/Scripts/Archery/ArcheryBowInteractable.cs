using UnityEngine;

public sealed class ArcheryBowInteractable : MonoBehaviour
{
    [SerializeField] private Collider pickupCollider;
    [SerializeField] private LineRenderer bowstring;
    [SerializeField] private Vector3 heldPosition = new Vector3(-0.38f, -0.2f, 0.72f);
    [SerializeField] private Vector3 heldEuler = new Vector3(0f, 0f, -3f);
    [SerializeField, Range(0.2f, 1f)] private float heldScale = 0.72f;

    private Transform homeParent;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private Vector3 homeScale;
    private bool homeCaptured;

    public void Configure(LineRenderer stringRenderer)
    {
        bowstring = stringRenderer;
        if (pickupCollider == null)
            pickupCollider = GetComponent<Collider>();
        CaptureHomePose();
        SetDrawAmount(0f);
    }

    private void Awake()
    {
        if (pickupCollider == null)
            pickupCollider = GetComponent<Collider>();
        CaptureHomePose();
    }

    private void CaptureHomePose()
    {
        if (homeCaptured)
            return;

        homeParent = transform.parent;
        homePosition = transform.localPosition;
        homeRotation = transform.localRotation;
        homeScale = transform.localScale;
        homeCaptured = true;
    }

    public void Equip(Transform cameraTransform)
    {
        if (cameraTransform == null)
            return;

        CaptureHomePose();
        if (pickupCollider != null)
            pickupCollider.enabled = false;

        transform.SetParent(cameraTransform, false);
        transform.localPosition = heldPosition;
        transform.localRotation = Quaternion.Euler(heldEuler);
        transform.localScale = homeScale * heldScale;
    }

    public void ReturnToStand()
    {
        if (!homeCaptured)
            return;

        transform.SetParent(homeParent, false);
        transform.localPosition = homePosition;
        transform.localRotation = homeRotation;
        transform.localScale = homeScale;
        if (pickupCollider != null)
            pickupCollider.enabled = true;
        SetDrawAmount(0f);
    }

    public void SetDrawAmount(float amount)
    {
        if (bowstring == null)
            return;

        float pull = Mathf.Clamp01(amount) * 0.42f;
        bowstring.SetPosition(0, new Vector3(0f, 0.87f, -0.025f));
        bowstring.SetPosition(1, new Vector3(0f, 0f, -0.025f - pull));
        bowstring.SetPosition(2, new Vector3(0f, -0.87f, -0.025f));
    }
}
