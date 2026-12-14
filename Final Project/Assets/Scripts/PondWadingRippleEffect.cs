using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public sealed class PondWadingRippleEffect : MonoBehaviour
{
    private const int RippleArcCount = 3;
    private const int PointsPerArc = 20;
    private const float RippleLifetime = 1.05f;
    private Material rippleMaterial;

    private sealed class RippleArc
    {
        public LineRenderer line;
        public float startAngle;
        public float sweepAngle;
        public float radiusScale;
        public float axisX;
        public float axisZ;
        public float phase;
        public float brightness;
    }

    private void Awake()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");
        if (shader == null)
            return;

        rippleMaterial = new Material(shader);
        if (rippleMaterial.HasProperty("_Surface"))
            rippleMaterial.SetFloat("_Surface", 1f);
        if (rippleMaterial.HasProperty("_SrcBlend"))
            rippleMaterial.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        if (rippleMaterial.HasProperty("_DstBlend"))
            rippleMaterial.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        if (rippleMaterial.HasProperty("_ZWrite"))
            rippleMaterial.SetInt("_ZWrite", 0);
        if (rippleMaterial.HasProperty("_BaseColor"))
            rippleMaterial.SetColor("_BaseColor", Color.white);
        rippleMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        rippleMaterial.renderQueue = (int)RenderQueue.Transparent;
    }

    public void Emit(Vector3 worldPosition, float waterSurfaceY, Vector3 travelDirection)
    {
        if (rippleMaterial == null)
            return;

        GameObject rippleObject = new GameObject("Pond wading ripple");
        RippleArc[] arcs = new RippleArc[RippleArcCount];
        Vector3 direction = Vector3.ProjectOnPlane(travelDirection, Vector3.up);
        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;
        direction.Normalize();

        float[] sweeps = { 1.45f * Mathf.PI, 1.08f * Mathf.PI, 0.78f * Mathf.PI };
        float[] sizes = { 1f, 0.72f, 0.48f };
        for (int i = 0; i < RippleArcCount; i++)
        {
            GameObject arcObject = new GameObject("Broken ripple arc " + (i + 1).ToString("00"));
            arcObject.transform.SetParent(rippleObject.transform, false);
            LineRenderer line = arcObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.loop = false;
            line.alignment = LineAlignment.View;
            line.positionCount = PointsPerArc;
            line.sharedMaterial = rippleMaterial;
            line.startWidth = 0.032f;
            line.endWidth = 0.032f;
            line.widthCurve = new AnimationCurve(
                new Keyframe(0f, 0.12f), new Keyframe(0.12f, 0.88f),
                new Keyframe(0.86f, 0.7f), new Keyframe(1f, 0.08f));
            line.numCapVertices = 3;
            line.numCornerVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;

            arcs[i] = new RippleArc
            {
                line = line,
                startAngle = Random.Range(0f, Mathf.PI * 2f),
                sweepAngle = sweeps[i] * Random.Range(0.88f, 1.08f),
                radiusScale = sizes[i] * Random.Range(0.86f, 1.12f),
                axisX = Random.Range(0.86f, 1.12f),
                axisZ = Random.Range(0.62f, 0.92f),
                phase = Random.Range(0f, Mathf.PI * 2f),
                brightness = Random.Range(0.78f, 1.12f)
            };
        }

        worldPosition.y = waterSurfaceY;
        StartCoroutine(AnimateRipple(rippleObject, arcs, worldPosition, direction));
    }

    private IEnumerator AnimateRipple(GameObject rippleObject, RippleArc[] arcs, Vector3 center,
        Vector3 direction)
    {
        float startedAt = Time.time;
        Vector3 across = Vector3.Cross(Vector3.up, direction).normalized;
        while (Time.time - startedAt < RippleLifetime && rippleObject != null)
        {
            float t = Mathf.Clamp01((Time.time - startedAt) / RippleLifetime);
            float expansion = Mathf.SmoothStep(0f, 1f, t);
            for (int arcIndex = 0; arcIndex < arcs.Length; arcIndex++)
            {
                RippleArc arc = arcs[arcIndex];
                if (arc.line == null)
                    continue;

                float radius = Mathf.Lerp(0.035f, 0.76f * arc.radiusScale, expansion);
                float alpha = Mathf.Pow(1f - t, 1.25f) * 0.48f * arc.brightness;
                float width = Mathf.Lerp(0.031f, 0.005f, t) * Mathf.Lerp(0.78f, 1f, arc.radiusScale);
                arc.line.startWidth = width;
                arc.line.endWidth = width;
                Color glint = new Color(0.73f, 0.91f, 0.9f, alpha);
                arc.line.startColor = glint;
                arc.line.endColor = glint;

                for (int i = 0; i < PointsPerArc; i++)
                {
                    float alongArc = i / (float)(PointsPerArc - 1);
                    float angle = arc.startAngle + alongArc * arc.sweepAngle;
                    float swell = 1f
                        + Mathf.Sin(angle * 2f + arc.phase - t * 2.2f) * 0.065f
                        + Mathf.Sin(angle * 5f - arc.phase + t * 1.8f) * 0.035f
                        + Mathf.Sin(angle * 9f + arc.phase * 0.7f - t * 3.1f) * 0.018f;
                    float x = Mathf.Cos(angle) * radius * arc.axisX * swell;
                    float z = Mathf.Sin(angle) * radius * arc.axisZ * swell;
                    Vector3 position = center + across * x + direction * z;
                    position.y += Mathf.Sin(angle * 3f + arc.phase + t * 7f) * 0.004f;
                    arc.line.SetPosition(i, position);
                }
            }

            yield return null;
        }

        if (rippleObject != null)
            Destroy(rippleObject);
    }

    private void OnDestroy()
    {
        if (rippleMaterial != null)
            Destroy(rippleMaterial);
    }
}
