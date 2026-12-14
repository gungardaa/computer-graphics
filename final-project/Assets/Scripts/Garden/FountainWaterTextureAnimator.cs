using UnityEngine;

[DisallowMultipleComponent]
public sealed class FountainWaterTextureAnimator : MonoBehaviour
{
    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int BumpMapId = Shader.PropertyToID("_BumpMap");

    [SerializeField] private Vector2 surfaceFlow = new Vector2(0.014f, 0.021f);
    [SerializeField] private Vector2 normalFlow = new Vector2(-0.034f, 0.027f);

    private Material animatedMaterial;
    private Vector2 surfaceOffset;
    private Vector2 normalOffset;

    public void Configure(Vector2 newSurfaceFlow, Vector2 newNormalFlow)
    {
        surfaceFlow = newSurfaceFlow;
        normalFlow = newNormalFlow;
    }

    private void Awake()
    {
        Renderer waterRenderer = GetComponent<Renderer>();
        if (waterRenderer == null)
            return;

        animatedMaterial = waterRenderer.material;
        surfaceOffset = animatedMaterial.GetTextureOffset(BaseMapId);
        normalOffset = animatedMaterial.GetTextureOffset(BumpMapId);
    }

    private void Update()
    {
        if (animatedMaterial == null)
            return;

        float deltaTime = Time.deltaTime;
        surfaceOffset += surfaceFlow * deltaTime;
        normalOffset += normalFlow * deltaTime;
        surfaceOffset = new Vector2(Mathf.Repeat(surfaceOffset.x, 1f), Mathf.Repeat(surfaceOffset.y, 1f));
        normalOffset = new Vector2(Mathf.Repeat(normalOffset.x, 1f), Mathf.Repeat(normalOffset.y, 1f));
        animatedMaterial.SetTextureOffset(BaseMapId, surfaceOffset);
        animatedMaterial.SetTextureOffset(BumpMapId, normalOffset);
    }

    private void OnDestroy()
    {
        if (Application.isPlaying && animatedMaterial != null)
            Destroy(animatedMaterial);
    }
}
