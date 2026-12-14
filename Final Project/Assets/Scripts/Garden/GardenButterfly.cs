using UnityEngine;

public sealed class GardenButterfly : MonoBehaviour
{
    [SerializeField] private Transform leftWing;
    [SerializeField] private Transform rightWing;
    [SerializeField] private float phase;

    private Vector3 homePosition;
    private Quaternion homeRotation;

    public void Configure(Transform left, Transform right, float animationPhase)
    {
        leftWing = left;
        rightWing = right;
        phase = animationPhase;
        homePosition = transform.localPosition;
        homeRotation = transform.localRotation;
    }

    private void Awake()
    {
        homePosition = transform.localPosition;
        homeRotation = transform.localRotation;
    }

    private void Update()
    {
        float time = Time.time * 2.2f + phase;
        Vector3 drift = new Vector3(
            Mathf.Sin(time * 0.37f + phase) * 0.58f,
            Mathf.Sin(time) * 0.14f + Mathf.Sin(time * 0.61f + phase) * 0.12f,
            Mathf.Cos(time * 0.31f + phase * 0.8f) * 0.52f);
        transform.localPosition = homePosition + drift;
        transform.localRotation = homeRotation * Quaternion.Euler(0f, Mathf.Sin(time * 0.43f) * 16f, 0f);

        float flap = Mathf.Sin(time * 8f) * 35f;
        if (leftWing != null)
            leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
        if (rightWing != null)
            rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
    }
}
