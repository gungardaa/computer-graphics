using UnityEngine;

[DisallowMultipleComponent]
public sealed class PondWaterAnimator : MonoBehaviour
{
    private static readonly int BumpMapId = Shader.PropertyToID("_BumpMap");

    [SerializeField] private Vector2 waveFlow = new Vector2(-0.061f, 0.043f);

    private Material animatedMaterial;
    private Mesh animatedMesh;
    private Vector3[] baseVertices;
    private Vector3[] waveVertices;
    private Vector2 waveStart;

    private void Awake()
    {
        Renderer waterRenderer = GetComponent<Renderer>();
        if (waterRenderer == null)
            return;

        animatedMaterial = waterRenderer.material;
        waveStart = animatedMaterial.GetTextureOffset(BumpMapId);

        MeshFilter waterFilter = GetComponent<MeshFilter>();
        if (waterFilter != null)
        {
            animatedMesh = waterFilter.mesh;
            baseVertices = animatedMesh.vertices;
            waveVertices = new Vector3[baseVertices.Length];
        }
    }

    private void Update()
    {
        if (animatedMaterial == null)
            return;

        float elapsed = Time.time;
        animatedMaterial.SetTextureOffset(BumpMapId, waveStart + waveFlow * elapsed);

        if (animatedMesh == null || baseVertices == null || waveVertices == null)
            return;

        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 vertex = baseVertices[i];
            float wave = Mathf.Sin((vertex.x * 0.78f + vertex.z * 0.54f) * 1.75f + elapsed * 1.22f) * 0.016f
                       + Mathf.Sin((vertex.x * -0.34f + vertex.z * 1.05f) * 2.7f - elapsed * 1.08f) * 0.009f
                       + Mathf.Sin((vertex.x * 1.24f - vertex.z * 0.22f) * 4.25f + elapsed * 1.68f) * 0.0045f
                       + Mathf.Sin((vertex.x * 0.74f + vertex.z * 1.31f) * 7.1f - elapsed * 2.3f) * 0.0018f
                       + Mathf.Sin((vertex.x * 1.3f + vertex.z * 0.7f) * 11.2f + elapsed * 3.05f) * 0.001f;
            vertex.y += wave;
            waveVertices[i] = vertex;
        }

        animatedMesh.vertices = waveVertices;
        animatedMesh.RecalculateNormals();
        animatedMesh.RecalculateTangents();
        animatedMesh.RecalculateBounds();
    }

    private void OnDestroy()
    {
        if (!Application.isPlaying)
            return;
        if (animatedMaterial != null)
            Destroy(animatedMaterial);
        if (animatedMesh != null)
            Destroy(animatedMesh);
    }
}
