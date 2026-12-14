using UnityEngine;

public sealed class ArcheryTarget : MonoBehaviour
{
    [SerializeField] private string targetName = "Practice target";
    [SerializeField, Range(1, 3)] private int scoreMultiplier = 1;
    [SerializeField, Min(0.1f)] private float boardRadius = 0.75f;

    public string TargetName => targetName;

    public void Configure(string label, int multiplier, float radius)
    {
        targetName = label;
        scoreMultiplier = Mathf.Clamp(multiplier, 1, 3);
        boardRadius = Mathf.Max(0.1f, radius);
    }

    public int ScoreAt(Vector3 worldImpact)
    {
        Vector3 localImpact = transform.InverseTransformPoint(worldImpact);
        float radius = new Vector2(localImpact.x, localImpact.y).magnitude;
        float normalizedRadius = radius / boardRadius;

        int points;
        if (normalizedRadius <= 0.12f)
            points = 10;
        else if (normalizedRadius <= 0.25f)
            points = 8;
        else if (normalizedRadius <= 0.41f)
            points = 6;
        else if (normalizedRadius <= 0.59f)
            points = 4;
        else if (normalizedRadius <= 0.82f)
            points = 2;
        else if (normalizedRadius <= 1f)
            points = 1;
        else
            points = 0;

        return points * scoreMultiplier;
    }
}
