using UnityEngine;

[DisallowMultipleComponent]
public sealed class PondFishSwimmer : MonoBehaviour
{
    [SerializeField] private Transform tailPivot;
    [SerializeField] private Vector3 pathCenter;
    [SerializeField] private Vector2 pathRadius = new Vector2(1f, 0.7f);
    [SerializeField, Min(0.05f)] private float swimSpeed = 0.55f;
    [SerializeField] private float phaseOffset;

    public void Configure(Vector3 center, Vector2 radius, float speed, float phase, Transform tail)
    {
        pathCenter = center;
        pathRadius = radius;
        swimSpeed = speed;
        phaseOffset = phase;
        tailPivot = tail;
        transform.localPosition = center;
    }

    private void Update()
    {
        float angle = Time.time * swimSpeed + phaseOffset;
        float sine = Mathf.Sin(angle);
        float cosine = Mathf.Cos(angle);
        float bob = Mathf.Sin(Time.time * 2.6f + phaseOffset) * 0.018f;

        transform.localPosition = pathCenter + new Vector3(
            sine * pathRadius.x,
            bob,
            cosine * pathRadius.y);

        Vector3 swimDirection = new Vector3(
            cosine * pathRadius.x,
            0f,
            -sine * pathRadius.y).normalized;
        if (swimDirection.sqrMagnitude > 0.001f)
            transform.localRotation = Quaternion.FromToRotation(Vector3.right, swimDirection);

        if (tailPivot != null)
            tailPivot.localRotation = Quaternion.Euler(0f,
                Mathf.Sin(Time.time * 13f + phaseOffset) * 28f, 0f);
    }
}
