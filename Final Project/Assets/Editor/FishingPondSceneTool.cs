using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class FishingPondSceneTool
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string RootName = "Interactive Fishing Pond";
    private const string VersionMarker = "Fishing Pond Build 5";
    private const string FireflyMaterialPath = "Assets/Art/Generated/DistantLandscape/M_FireflyIndividualGlow.mat";
    private const string GeneratedFolder = "Assets/Art/Generated/FishingPond";
    private const float CenterX = 19.5f;
    private const float CenterZ = -12f;

    [InitializeOnLoadMethod]
    private static void RegisterAutoBuild()
    {
        EditorApplication.delayCall += BuildIfMissing;
        EditorSceneManager.sceneOpened += (scene, mode) =>
        {
            if (scene.path == ScenePath)
                EditorApplication.delayCall += BuildIfMissing;
        };
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += BuildIfMissing;
        };
    }

    private static void BuildIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            SceneManager.GetActiveScene().path != ScenePath)
            return;

        GameObject existing = GameObject.Find(RootName);
        if (existing == null || existing.transform.Find(VersionMarker) == null)
            Build();
    }

    [MenuItem("Cabin/Build Interactive Fishing Pond")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Open Cabin_Main in Edit Mode before building the fishing pond.");
            return;
        }

        EnsureFolder("Assets/Art");
        EnsureFolder("Assets/Art/Generated");
        EnsureFolder(GeneratedFolder);

        Material water = CreateMaterial("M_FishingPond_Water", new Color(0.67f, 0.83f, 0.85f, 0.72f), 0.04f, 0.96f);
        ConfigureWaterMaterial(water);
        Material shore = CreateMaterial("M_FishingPond_Shore", Color.white, 0f, 0.22f);
        ConfigurePondSurfaceMaterial(shore, "FishingPond_ShoreTexture.asset", false, new Vector2(0.68f, 0.68f));
        Material deepBed = CreateMaterial("M_FishingPond_DeepBed", new Color(0.035f, 0.105f, 0.115f), 0.02f, 0.18f);
        Material silt = CreateMaterial("M_FishingPond_Silt", new Color(0.12f, 0.2f, 0.17f), 0f, 0.22f);
        Material shallowBed = CreateMaterial("M_FishingPond_ShallowBed", new Color(0.34f, 0.32f, 0.22f), 0f, 0.2f);
        Material rock = CreateMaterial("M_FishingPond_Rock", Color.white, 0.06f, 0.31f);
        ConfigurePondSurfaceMaterial(rock, "FishingPond_RockTexture.asset", true, new Vector2(0.82f, 0.82f));
        Material rodWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat",
            new Color(0.28f, 0.16f, 0.09f));
        Material honeyWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_HoneyWood.mat",
            new Color(0.57f, 0.35f, 0.17f));
        Material pathStone = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_PathStone.mat",
            new Color(0.43f, 0.42f, 0.36f));
        Material reed = CreateMaterial("M_FishingPond_Reeds", new Color(0.26f, 0.39f, 0.18f), 0f, 0.2f);
        Material cattail = CreateMaterial("M_FishingPond_Cattail", new Color(0.38f, 0.19f, 0.09f), 0f, 0.19f);
        Material lily = CreateMaterial("M_FishingPond_Lily", new Color(0.18f, 0.36f, 0.18f), 0f, 0.25f);
        Material flower = CreateMaterial("M_FishingPond_Flower", new Color(0.92f, 0.83f, 0.62f), 0f, 0.42f);
        Material lotusPetal = CreateMaterial("M_FishingPond_LotusPetal", new Color(0.94f, 0.57f, 0.47f), 0f, 0.36f);
        Material line = CreateMaterial("M_FishingPond_Line", new Color(0.78f, 0.82f, 0.72f), 0.05f, 0.45f,
            "Universal Render Pipeline/Unlit");
        Material bobberMaterial = CreateMaterial("M_FishingPond_Bobber", new Color(0.92f, 0.34f, 0.11f), 0f, 0.4f);
        Material fish = CreateMaterial("M_FishingPond_Fish", new Color(0.93f, 0.68f, 0.27f), 0.03f, 0.58f);
        Material fishSilver = CreateMaterial("M_FishingPond_FishSilver", new Color(0.78f, 0.91f, 0.83f), 0.05f, 0.65f);
        Material fishCopper = CreateMaterial("M_FishingPond_FishCopper", new Color(0.98f, 0.47f, 0.2f), 0.03f, 0.56f);
        Material fishFin = CreateMaterial("M_FishingPond_FishFin", new Color(0.83f, 0.51f, 0.16f), 0.01f, 0.45f);
        ConfigureFishEmission(fish, new Color(0.16f, 0.085f, 0.012f));
        ConfigureFishEmission(fishSilver, new Color(0.07f, 0.13f, 0.1f));
        ConfigureFishEmission(fishCopper, new Color(0.17f, 0.035f, 0.008f));
        Material fishEye = CreateMaterial("M_FishingPond_DarkDetail", new Color(0.06f, 0.075f, 0.065f), 0f, 0.25f);
        Material trash = CreateMaterial("M_FishingPond_Trash", new Color(0.56f, 0.62f, 0.58f), 0.65f, 0.62f);
        Material fireflyGlow = AssetDatabase.LoadAssetAtPath<Material>(FireflyMaterialPath);

        GameObject old = GameObject.Find(RootName);
        if (old != null)
            UnityEngine.Object.DestroyImmediate(old);

        Transform root = new GameObject(RootName).transform;
        SceneManager.MoveGameObjectToScene(root.gameObject, scene);
        root.position = new Vector3(CenterX, 0f, CenterZ);
        new GameObject(VersionMarker).transform.SetParent(root, false);

        CutGroundForPond();
        BuildWaterAndShore(root, water, shore, deepBed, silt, shallowBed);
        BuildBankDecorations(root, rock, reed, cattail, lily, flower, lotusPetal);
        BuildFish(root, new[] { fish, fishSilver, fishCopper }, fishFin, fishEye);
        if (fireflyGlow != null)
            BuildPondFireflies(root, fireflyGlow);
        BuildDockAndApproach(root, rodWood, honeyWood, pathStone);
        BuildFishingPoint(root, rodWood, honeyWood, line, bobberMaterial, fish, fishEye, trash);
        SetNightTransitionDuration(3f);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Interactive fishing pond saved east of the backyard terrace. Existing scene object positions were left unchanged.");
    }

    private static void BuildWaterAndShore(Transform root, Material water, Material shore,
        Material deepBed, Material silt, Material shallowBed)
    {
        GameObject shoreObject = new GameObject("Irregular grassy pond bank", typeof(MeshFilter), typeof(MeshRenderer));
        shoreObject.transform.SetParent(root, false);
        shoreObject.GetComponent<MeshFilter>().sharedMesh = CreateShoreMesh();
        shoreObject.GetComponent<MeshRenderer>().sharedMaterial = shore;
        shoreObject.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        shoreObject.GetComponent<MeshRenderer>().receiveShadows = false;
        MeshCollider bankCollider = shoreObject.AddComponent<MeshCollider>();
        bankCollider.sharedMesh = shoreObject.GetComponent<MeshFilter>().sharedMesh;

        BuildBasin(root, deepBed, silt, shallowBed);

        GameObject waterObject = new GameObject("Small pond water", typeof(MeshFilter), typeof(MeshRenderer));
        waterObject.transform.SetParent(root, false);
        waterObject.transform.localPosition = new Vector3(0f, 0.16f, 0f);
        waterObject.GetComponent<MeshFilter>().sharedMesh = CreateWaterMesh();
        waterObject.GetComponent<MeshRenderer>().sharedMaterial = water;
        waterObject.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        waterObject.GetComponent<MeshRenderer>().receiveShadows = true;
        waterObject.AddComponent<PondWaterAnimator>();
    }

    private static void CutGroundForPond()
    {
        GameObject ground = GameObject.Find("Plane");
        if (ground == null)
        {
            Debug.LogWarning("Could not find the ground Plane; the pond will not have a walk-in depression.");
            return;
        }

        MeshFilter filter = ground.GetComponent<MeshFilter>();
        MeshCollider collider = ground.GetComponent<MeshCollider>();
        if (filter == null || collider == null)
        {
            Debug.LogWarning("The ground Plane needs a MeshFilter and MeshCollider for the pond cutout.");
            return;
        }

        Bounds bounds = filter.sharedMesh != null ? filter.sharedMesh.bounds : new Bounds();
        if (bounds.size.x < 1f || bounds.size.z < 1f)
        {
            // Recover from a previously assigned empty cutout mesh. Unity's built-in
            // Plane is 10x10 in local space, matching the ground object used here.
            Mesh sourcePlane = Resources.GetBuiltinResource<Mesh>("New-Plane.fbx");
            bounds = sourcePlane != null
                ? sourcePlane.bounds
                : new Bounds(Vector3.zero, new Vector3(10f, 0f, 10f));
        }
        float scaleX = Mathf.Abs(ground.transform.lossyScale.x);
        float scaleZ = Mathf.Abs(ground.transform.lossyScale.z);
        Vector3 localCenter3 = ground.transform.InverseTransformPoint(
            new Vector3(CenterX, ground.transform.position.y, CenterZ));
        Vector2 localCenter = new Vector2(localCenter3.x, localCenter3.z);
        const float holeRadiusX = 5.42f;
        const float holeRadiusZ = 3.84f;
        float denseExtraX = 0.75f / Mathf.Max(scaleX, 0.01f);
        float denseExtraZ = 0.65f / Mathf.Max(scaleZ, 0.01f);

        List<float> xCoordinates = BuildGroundAxis(bounds.min.x, bounds.max.x, 0.2f,
            localCenter.x - (holeRadiusX / scaleX) - denseExtraX,
            localCenter.x + (holeRadiusX / scaleX) + denseExtraX, 0.0025f);
        List<float> zCoordinates = BuildGroundAxis(bounds.min.z, bounds.max.z, 0.2f,
            localCenter.y - (holeRadiusZ / scaleZ) - denseExtraZ,
            localCenter.y + (holeRadiusZ / scaleZ) + denseExtraZ, 0.0025f);

        int zCount = zCoordinates.Count;
        Vector3[] vertices = new Vector3[xCoordinates.Count * zCount];
        Vector2[] uv = new Vector2[vertices.Length];
        for (int x = 0; x < xCoordinates.Count; x++)
        for (int z = 0; z < zCount; z++)
        {
            int index = x * zCount + z;
            float px = xCoordinates[x];
            float pz = zCoordinates[z];
            vertices[index] = new Vector3(px, 0f, pz);
            uv[index] = new Vector2(
                Mathf.InverseLerp(bounds.min.x, bounds.max.x, px),
                Mathf.InverseLerp(bounds.min.z, bounds.max.z, pz));
        }

        List<int> triangles = new List<int>(xCoordinates.Count * zCount * 6);
        for (int x = 0; x < xCoordinates.Count - 1; x++)
        for (int z = 0; z < zCount - 1; z++)
        {
            float cellX = (xCoordinates[x] + xCoordinates[x + 1]) * 0.5f;
            float cellZ = (zCoordinates[z] + zCoordinates[z + 1]) * 0.5f;
            float worldX = (cellX - localCenter.x) * scaleX;
            float worldZ = (cellZ - localCenter.y) * scaleZ;
            float normalizedX = worldX / holeRadiusX;
            float normalizedZ = worldZ / holeRadiusZ;
            float angle = Mathf.Atan2(normalizedZ, normalizedX);
            float normalizedRadiusSquared = normalizedX * normalizedX + normalizedZ * normalizedZ;
            float irregularRadius = BankIrregularity(angle);
            if (normalizedRadiusSquared < irregularRadius * irregularRadius)
                continue;

            int a = x * zCount + z;
            int b = a + 1;
            int c = (x + 1) * zCount + z;
            int d = c + 1;
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
            triangles.Add(b);
            triangles.Add(d);
            triangles.Add(c);
        }

        if (triangles.Count < 3)
        {
            Debug.LogError("Pond ground cutout generated no triangles; the original ground collider was kept.");
            return;
        }

        Mesh cutGround = SaveMeshAsset(GeneratedFolder + "/FishingPond_GroundWithCutout.asset",
            "Cabin grass ground with pond cutout", vertices, triangles.ToArray(), uv);
        cutGround.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        filter.sharedMesh = cutGround;
        collider.sharedMesh = null;
        collider.sharedMesh = cutGround;
        EditorUtility.SetDirty(filter);
        EditorUtility.SetDirty(collider);
    }

    private static List<float> BuildGroundAxis(float min, float max, float coarseStep,
        float denseMin, float denseMax, float denseStep)
    {
        List<float> values = new List<float>();
        AddGroundAxisRange(values, min, max, coarseStep);
        AddGroundAxisRange(values, Mathf.Max(min, denseMin), Mathf.Min(max, denseMax), denseStep);
        values.Sort();
        for (int i = values.Count - 1; i > 0; i--)
        {
            if (Mathf.Abs(values[i] - values[i - 1]) < 0.00005f)
                values.RemoveAt(i);
        }
        return values;
    }

    private static void AddGroundAxisRange(List<float> values, float min, float max, float step)
    {
        if (max < min)
            return;
        for (float value = min; value < max; value += step)
            values.Add(value);
        values.Add(max);
    }

    private static Mesh CreateWaterMesh()
    {
        const int sides = 64;
        const int rings = 12;
        Vector3[] vertices = new Vector3[1 + sides * rings];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[sides * 3 + sides * 6 * (rings - 1)];
        vertices[0] = Vector3.zero;
        uv[0] = new Vector2(0.5f, 0.5f);

        for (int ring = 1; ring <= rings; ring++)
        {
            float radius = ring / (float)rings;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                float irregularity = BankIrregularity(angle);
                int index = 1 + (ring - 1) * sides + i;
                vertices[index] = new Vector3(
                    Mathf.Cos(angle) * 5.15f * irregularity * radius,
                    0f,
                    Mathf.Sin(angle) * 3.62f * irregularity * radius);
                uv[index] = new Vector2(0.5f + vertices[index].x * 0.28f,
                    0.5f + vertices[index].z * 0.28f);
            }
        }

        int triangleIndex = 0;
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            triangles[triangleIndex++] = 0;
            triangles[triangleIndex++] = 1 + next;
            triangles[triangleIndex++] = 1 + i;
        }

        for (int ring = 1; ring < rings; ring++)
        {
            int innerStart = 1 + (ring - 1) * sides;
            int outerStart = 1 + ring * sides;
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                int inner = innerStart + i;
                int innerNext = innerStart + next;
                int outer = outerStart + i;
                int outerNext = outerStart + next;
                triangles[triangleIndex++] = inner;
                triangles[triangleIndex++] = outerNext;
                triangles[triangleIndex++] = outer;
                triangles[triangleIndex++] = inner;
                triangles[triangleIndex++] = innerNext;
                triangles[triangleIndex++] = outerNext;
            }
        }

        return SaveMeshAsset(GeneratedFolder + "/FishingPond_Water.asset", "Fishing pond water", vertices, triangles, uv);
    }

    private static void BuildBasin(Transform root, Material deepBed, Material silt, Material shallowBed)
    {
        CreateBasinDisk(root, "Deep pond floor", 2.18f, 1.46f, -0.83f, deepBed);
        CreateBasinRing(root, "Inner submerged slope", 2.16f, 1.44f, -0.82f,
            3.2f, 2.18f, -0.61f, silt);
        CreateBasinRing(root, "Outer submerged slope", 3.18f, 2.16f, -0.61f,
            4.48f, 3.12f, -0.15f, silt);
        CreateBasinRing(root, "Shallow sandy shelf", 4.46f, 3.1f, -0.15f,
            5.42f, 3.84f, -0.08f, shallowBed);

        Vector3[] pebbles =
        {
            new Vector3(-1.78f, -0.79f, -0.72f), new Vector3(-2.75f, -0.64f, 1.18f),
            new Vector3(2.65f, -0.57f, 0.72f), new Vector3(4.48f, -0.11f, -0.58f),
            new Vector3(-0.62f, -0.82f, -1.34f), new Vector3(0.92f, -0.77f, 1.18f)
        };
        for (int i = 0; i < pebbles.Length; i++)
        {
            GameObject pebble = CreatePrimitive("Underwater pebble " + (i + 1).ToString("00"),
                PrimitiveType.Sphere, root, pebbles[i],
                new Vector3(0.3f + (i % 3) * 0.08f, 0.1f, 0.2f + (i % 2) * 0.07f),
                i % 2 == 0 ? silt : shallowBed, false);
            pebble.transform.localRotation = Quaternion.Euler(i * 13f, i * 37f, i * 9f);
        }
    }

    private static void CreateBasinDisk(Transform root, string name, float radiusX,
        float radiusZ, float y, Material material)
    {
        const int sides = 64;
        Vector3[] vertices = new Vector3[sides + 1];
        int[] triangles = new int[sides * 3];
        vertices[0] = new Vector3(0f, y, 0f);
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float irregularity = BankIrregularity(angle) * 0.99f;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle) * radiusX * irregularity,
                y + Mathf.Sin(angle * 4f + 0.6f) * 0.009f,
                Mathf.Sin(angle) * radiusZ * irregularity);
            int next = (i + 1) % sides;
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = next + 1;
            triangles[i * 3 + 2] = i + 1;
        }

        Mesh mesh = SaveMeshAsset(GeneratedFolder + "/FishingPond_DeepBed.asset",
            "Fishing pond deep bed", vertices, triangles);
        CreateMeshObject(name, root, mesh, material, true);
    }

    private static void CreateBasinRing(Transform root, string name,
        float innerX, float innerZ, float innerY, float outerX, float outerZ, float outerY,
        Material material)
    {
        const int sides = 64;
        Vector3[] vertices = new Vector3[sides * 2];
        int[] triangles = new int[sides * 6];
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float irregularity = BankIrregularity(angle);
            float ripple = Mathf.Sin(angle * 7f + 0.8f) * 0.012f;
            vertices[i * 2] = new Vector3(Mathf.Cos(angle) * innerX * irregularity,
                innerY + ripple, Mathf.Sin(angle) * innerZ * irregularity);
            vertices[i * 2 + 1] = new Vector3(Mathf.Cos(angle) * outerX * irregularity,
                outerY + ripple, Mathf.Sin(angle) * outerZ * irregularity);

            int next = (i + 1) % sides;
            int inner = i * 2;
            int outer = inner + 1;
            int nextInner = next * 2;
            int nextOuter = nextInner + 1;
            int t = i * 6;
            triangles[t] = inner;
            triangles[t + 1] = nextOuter;
            triangles[t + 2] = outer;
            triangles[t + 3] = inner;
            triangles[t + 4] = nextInner;
            triangles[t + 5] = nextOuter;
        }

        Mesh mesh = SaveMeshAsset(GeneratedFolder + "/FishingPond_" + name.Replace(" ", "") + ".asset",
            "Fishing pond " + name, vertices, triangles);
        CreateMeshObject(name, root, mesh, material, true);
    }

    private static GameObject CreateMeshObject(string name, Transform root, Mesh mesh, Material material,
        bool addMeshCollider = false)
    {
        GameObject meshObject = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        meshObject.transform.SetParent(root, false);
        meshObject.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = meshObject.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = true;
        if (addMeshCollider)
        {
            MeshCollider meshCollider = meshObject.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = mesh;
        }
        return meshObject;
    }

    private static Mesh CreateShoreMesh()
    {
        const int sides = 64;
        const int rings = 3;
        Vector3[] vertices = new Vector3[sides * rings];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[sides * (rings - 1) * 6];

        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float irregularity = BankIrregularity(angle);
            int next = (i + 1) % sides;
            float[] radiusX = { 5.04f, 5.66f, 6.28f };
            float[] radiusZ = { 3.51f, 4.06f, 4.62f };
            float[] height = { 0.075f, 0.155f, 0.018f };
            for (int ring = 0; ring < rings; ring++)
            {
                int index = i * rings + ring;
                float x = Mathf.Cos(angle) * radiusX[ring] * irregularity;
                float z = Mathf.Sin(angle) * radiusZ[ring] * irregularity;
                float bankWave = Mathf.Sin(angle * 4f + 0.7f) * 0.014f + Mathf.Cos(angle * 7f) * 0.008f;
                vertices[index] = new Vector3(x, height[ring] + (ring == 1 ? bankWave : 0f), z);
                uv[index] = new Vector2(x * 0.72f, z * 0.72f);
            }

            for (int ring = 0; ring < rings - 1; ring++)
            {
                int inner = i * rings + ring;
                int outer = inner + 1;
                int nextInner = next * rings + ring;
                int nextOuter = nextInner + 1;
                int t = (i * (rings - 1) + ring) * 6;
                triangles[t] = inner;
                triangles[t + 1] = nextInner;
                triangles[t + 2] = outer;
                triangles[t + 3] = nextInner;
                triangles[t + 4] = nextOuter;
                triangles[t + 5] = outer;
            }
        }

        return SaveMeshAsset(GeneratedFolder + "/FishingPond_Shore.asset", "Fishing pond shore", vertices, triangles, uv);
    }

    private static float BankIrregularity(float angle)
    {
        return 1f + Mathf.Sin(angle * 3f + 0.55f) * 0.045f + Mathf.Cos(angle * 5f - 0.4f) * 0.025f;
    }

    private static void BuildFish(Transform root, Material[] bodyMaterials, Material finMaterial,
        Material eyeMaterial)
    {
        Vector3[] centers =
        {
            new Vector3(-0.8f, 0.025f, 0.35f),
            new Vector3(1.45f, 0.012f, -0.42f),
            new Vector3(-0.1f, 0.03f, 1.25f)
        };
        Vector2[] radii =
        {
            new Vector2(1.38f, 0.78f),
            new Vector2(1.02f, 0.72f),
            new Vector2(1.15f, 0.48f)
        };
        float[] speeds = { 0.43f, 0.56f, 0.37f };
        Mesh tailMesh = SaveMeshAsset(GeneratedFolder + "/FishingPond_FishTail.asset",
            "Low profile fish tail", new[]
            {
                Vector3.zero, new Vector3(-0.43f, 0f, 0.31f),
                new Vector3(-0.25f, 0f, 0f), new Vector3(-0.43f, 0f, -0.31f)
            }, new[] { 0, 2, 1, 0, 3, 2 });
        Mesh sideFinMesh = SaveMeshAsset(GeneratedFolder + "/FishingPond_FishSideFin.asset",
            "Low profile fish side fin", new[]
            {
                Vector3.zero, new Vector3(-0.28f, 0f, 0.04f), new Vector3(0.12f, 0f, 0.19f)
            }, new[] { 0, 1, 2 });

        for (int i = 0; i < centers.Length; i++)
        {
            Transform fish = new GameObject("Swimming fish " + (i + 1).ToString("00")).transform;
            fish.SetParent(root, false);
            fish.localPosition = centers[i];
            fish.localScale = Vector3.one * 1.22f;

            CreatePrimitive("Fish body", PrimitiveType.Sphere, fish, Vector3.zero,
                new Vector3(0.92f + (i % 2) * 0.08f, 0.19f, 0.31f), bodyMaterials[i], false);
            CreatePrimitive("Fish back sheen", PrimitiveType.Sphere, fish,
                new Vector3(-0.015f, 0.077f, 0f), new Vector3(0.42f, 0.035f, 0.22f),
                finMaterial, false);

            Transform tail = new GameObject("Wagging tail").transform;
            tail.SetParent(fish, false);
            tail.localPosition = new Vector3(-0.37f, 0f, 0f);
            CreateMeshChild("Tail fin", tail, tailMesh, finMaterial);

            Transform leftFin = new GameObject("Left pectoral fin").transform;
            leftFin.SetParent(fish, false);
            leftFin.localPosition = new Vector3(0.03f, -0.018f, 0.035f);
            CreateMeshChild("Pectoral fin", leftFin, sideFinMesh, finMaterial);
            Transform rightFin = new GameObject("Right pectoral fin").transform;
            rightFin.SetParent(fish, false);
            rightFin.localPosition = new Vector3(0.03f, -0.018f, -0.035f);
            rightFin.localRotation = Quaternion.Euler(0f, 180f, 0f);
            CreateMeshChild("Pectoral fin", rightFin, sideFinMesh, finMaterial);

            foreach (float side in new[] { -1f, 1f })
            {
                CreatePrimitive("Fish eye", PrimitiveType.Sphere, fish,
                    new Vector3(0.255f, 0.025f, side * 0.118f),
                    new Vector3(0.043f, 0.043f, 0.043f), eyeMaterial, false);
                CreatePrimitive("Gill mark", PrimitiveType.Sphere, fish,
                    new Vector3(0.105f, 0.045f, side * 0.132f),
                    new Vector3(0.018f, 0.05f, 0.012f), finMaterial, false);
            }

            PondFishSwimmer swimmer = fish.gameObject.AddComponent<PondFishSwimmer>();
            swimmer.Configure(centers[i], radii[i], speeds[i], i * 2.1f, tail);
            EditorUtility.SetDirty(swimmer);
        }
    }

    private static void CreateMeshChild(string name, Transform parent, Mesh mesh, Material material)
    {
        GameObject meshObject = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        meshObject.transform.SetParent(parent, false);
        meshObject.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = meshObject.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = true;
    }

    private static void BuildBankDecorations(Transform root, Material rock, Material reed,
        Material cattail, Material lily, Material flower, Material lotusPetal)
    {
        for (int i = 0; i < 22; i++)
        {
            float angle = i * Mathf.PI * 2f / 22f;
            if (Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 180f)) < 22f)
                continue;

            float variation = 1f + (i % 3 - 1) * 0.08f;
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * 6.08f * variation,
                0.17f,
                Mathf.Sin(angle) * 4.35f * variation);
            GameObject stone = CreatePrimitive("Pond edge stone " + (i + 1).ToString("00"),
                PrimitiveType.Sphere, root, position,
                new Vector3(0.48f + (i % 3) * 0.12f, 0.26f + (i % 2) * 0.1f, 0.42f + (i % 4) * 0.08f),
                rock, false);
            stone.transform.localRotation = Quaternion.Euler(i * 11f, i * 23f, i * 7f);
        }

        BuildReedClump(root, "West shallows reeds", new Vector3(-4.62f, 0f, 1.0f), reed, cattail);
        BuildReedClump(root, "North bank reeds", new Vector3(0.2f, 0f, 4.12f), reed, cattail);
        BuildReedClump(root, "East bank reeds", new Vector3(5.32f, 0f, 1.8f), reed, cattail);
        BuildReedClump(root, "South bank reeds", new Vector3(1.9f, 0f, -4.02f), reed, cattail);

        Vector3[] pads =
        {
            new Vector3(-1.8f, 0.19f, 1.5f), new Vector3(1.8f, 0.19f, 1.12f),
            new Vector3(1.0f, 0.19f, -1.72f), new Vector3(-3.05f, 0.19f, -0.85f),
            new Vector3(3.18f, 0.19f, -0.52f)
        };
        for (int i = 0; i < pads.Length; i++)
        {
            GameObject pad = CreatePrimitive("Lily pad " + (i + 1).ToString("00"), PrimitiveType.Sphere,
                root, pads[i], new Vector3(0.68f, 0.055f, 0.48f), lily, false);
            pad.transform.localRotation = Quaternion.Euler(0f, i * 37f, 0f);
            if (i == 1 || i == 3)
                BuildLotusBloom(root, pads[i] + Vector3.up * 0.072f, flower, lotusPetal, i * 29f);
        }
    }

    private static void BuildLotusBloom(Transform root, Vector3 center, Material centerMaterial,
        Material petalMaterial, float rotation)
    {
        Transform bloom = new GameObject("Lotus bloom").transform;
        bloom.SetParent(root, false);
        bloom.localPosition = center;
        bloom.localRotation = Quaternion.Euler(0f, rotation, 0f);
        CreatePrimitive("Lotus seed center", PrimitiveType.Sphere, bloom,
            new Vector3(0f, 0.055f, 0f), new Vector3(0.105f, 0.065f, 0.105f), centerMaterial, false);

        for (int i = 0; i < 7; i++)
        {
            float angle = i * Mathf.PI * 2f / 7f;
            Vector3 position = new Vector3(Mathf.Cos(angle) * 0.08f, 0.06f,
                Mathf.Sin(angle) * 0.08f);
            GameObject petal = CreatePrimitive("Lotus petal", PrimitiveType.Sphere, bloom,
                position, new Vector3(0.105f, 0.035f, 0.065f), petalMaterial, false);
            petal.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 17f);
        }
    }

    private static void BuildPondFireflies(Transform root, Material glowMaterial)
    {
        Transform swarm = new GameObject("Pond Night Fireflies").transform;
        swarm.SetParent(root, false);
        Vector3[] positions =
        {
            new Vector3(-3.9f, 1.15f, 0.8f), new Vector3(-2.5f, 1.4f, -2.15f),
            new Vector3(-1.25f, 1.2f, 2.75f), new Vector3(0.6f, 1.45f, -2.85f),
            new Vector3(2.45f, 1.15f, 2.1f), new Vector3(3.9f, 1.5f, -0.55f),
            new Vector3(0.45f, 1.35f, 0.2f)
        };
        Color[] colors =
        {
            new Color(0.72f, 1f, 0.39f), new Color(0.91f, 1f, 0.48f),
            new Color(0.63f, 1f, 0.35f), new Color(0.88f, 1f, 0.43f),
            new Color(0.72f, 1f, 0.38f), new Color(0.96f, 1f, 0.55f),
            new Color(0.68f, 1f, 0.4f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            Transform firefly = new GameObject("Pond firefly " + (i + 1).ToString("00")).transform;
            firefly.SetParent(swarm, false);
            firefly.localPosition = positions[i];

            Light glow = firefly.gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = colors[i];
            glow.intensity = 0.8f;
            glow.range = 2.1f;
            glow.shadows = LightShadows.None;

            GameObject visual = CreatePrimitive("Soft glow", PrimitiveType.Quad, firefly,
                Vector3.zero, Vector3.one * 0.105f, glowMaterial, false);
            Renderer glowRenderer = visual.GetComponent<Renderer>();
            glowRenderer.shadowCastingMode = ShadowCastingMode.Off;
            glowRenderer.receiveShadows = false;

            FireflyWander wander = firefly.gameObject.AddComponent<FireflyWander>();
            wander.Configure(visual.transform, glowRenderer, glow, colors[i],
                0.105f, 0.34f + (i % 3) * 0.04f, 0.58f, 0.18f,
                0.8f, 2.1f, i * 1.57f);
        }

        // CabinLightingController activates this group after dusk and hides it during daytime.
        swarm.gameObject.SetActive(false);
    }

    private static void SetNightTransitionDuration(float seconds)
    {
        CabinLightingController lighting = Object.FindAnyObjectByType<CabinLightingController>();
        if (lighting == null)
            return;

        SerializedObject settings = new SerializedObject(lighting);
        SerializedProperty duration = settings.FindProperty("transitionDurationSeconds");
        if (duration == null)
            return;

        duration.floatValue = seconds;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(lighting);
    }

    private static void BuildReedClump(Transform root, string name, Vector3 center,
        Material reed, Material cattail)
    {
        Transform clump = new GameObject(name).transform;
        clump.SetParent(root, false);
        clump.localPosition = center;

        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * 0.16f;
            float z = (i % 2 == 0 ? 0.11f : -0.13f);
            float height = 0.72f + (i % 3) * 0.14f;
            CreatePrimitive("Reed stem", PrimitiveType.Cylinder, clump,
                new Vector3(x, height * 0.5f, z), new Vector3(0.035f, height * 0.5f, 0.035f), reed, false);
            CreateBeam("Reed leaf", clump, new Vector3(x, 0.25f, z),
                new Vector3(x + (i % 2 == 0 ? 0.23f : -0.22f), height * 0.73f, z), 0.03f, reed);
            if (i % 2 == 0)
                CreatePrimitive("Cattail seed head", PrimitiveType.Sphere, clump,
                    new Vector3(x, height + 0.08f, z), new Vector3(0.09f, 0.2f, 0.09f), cattail, false);
        }
    }

    private static void BuildDockAndApproach(Transform root, Material wood, Material honeyWood, Material stone)
    {
        for (int i = 0; i < 9; i++)
        {
            float x = -8.05f + i * 0.65f;
            CreatePrimitive("Dock board " + (i + 1).ToString("00"), PrimitiveType.Cube, root,
                new Vector3(x, 0.13f, 0f), new Vector3(0.61f, 0.14f, 1.95f),
                i % 4 == 0 ? honeyWood : wood, true,
                Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 0.4f : -0.4f)));
        }

        foreach (float z in new[] { -0.82f, 0.82f })
        {
            CreatePrimitive("Dock support beam", PrimitiveType.Cube, root,
                new Vector3(-5.35f, 0.025f, z), new Vector3(5.55f, 0.15f, 0.13f), wood, true);
            foreach (float x in new[] { -7.9f, -5.3f, -2.75f })
                CreatePrimitive("Dock post", PrimitiveType.Cube, root,
                    new Vector3(x, -0.17f, z), new Vector3(0.15f, 0.5f, 0.15f), honeyWood, true);
        }

        float[] pathX = { -10.75f, -10.0f, -9.25f, -8.5f };
        for (int i = 0; i < pathX.Length; i++)
            CreatePrimitive("Pond approach stone " + (i + 1).ToString("00"), PrimitiveType.Cube,
                root, new Vector3(pathX[i], 0.04f, 0.18f + (i % 2) * 0.08f),
                new Vector3(0.62f, 0.08f, 0.78f), stone, true,
                Quaternion.Euler(0f, (i % 2 == 0 ? -5f : 4f), 0f));

        BuildBench(root, wood, honeyWood);
    }

    private static void BuildBench(Transform root, Material wood, Material honeyWood)
    {
        const float x = 6.0f;
        const float z = -0.1f;
        CreatePrimitive("Pond bench seat", PrimitiveType.Cube, root,
            new Vector3(x, 0.52f, z), new Vector3(0.55f, 0.16f, 1.7f), honeyWood, true);
        CreatePrimitive("Pond bench back", PrimitiveType.Cube, root,
            new Vector3(x + 0.23f, 1.03f, z), new Vector3(0.13f, 0.82f, 1.7f), wood, true,
            Quaternion.Euler(0f, 0f, -5f));
        foreach (float dz in new[] { -0.65f, 0.65f })
        {
            CreatePrimitive("Pond bench leg", PrimitiveType.Cube, root,
                new Vector3(x, 0.27f, z + dz), new Vector3(0.14f, 0.5f, 0.14f), wood, true);
            CreatePrimitive("Pond bench back post", PrimitiveType.Cube, root,
                new Vector3(x + 0.23f, 0.69f, z + dz), new Vector3(0.13f, 1.22f, 0.13f), wood, true,
                Quaternion.Euler(0f, 0f, -5f));
        }
    }

    private static void BuildFishingPoint(Transform root, Material wood, Material honeyWood,
        Material lineMaterial, Material bobberMaterial, Material fishMaterial, Material fishEyeMaterial,
        Material trashMaterial)
    {
        // The sign is also an explicit target so the player can interact from either visual cue.
        GameObject sign = CreatePrimitive("Fishing point - press E or click", PrimitiveType.Cube, root,
            new Vector3(-7.15f, 1.44f, -1.02f), new Vector3(1.18f, 0.84f, 0.12f), honeyWood, true,
            Quaternion.Euler(0f, -90f, 0f));
        CreatePrimitive("Fishing sign post left", PrimitiveType.Cube, root,
            new Vector3(-7.15f, 0.72f, -1.55f), new Vector3(0.12f, 1.48f, 0.12f), wood, false);
        CreatePrimitive("Fishing sign post right", PrimitiveType.Cube, root,
            new Vector3(-7.15f, 0.72f, -0.49f), new Vector3(0.12f, 1.48f, 0.12f), wood, false);

        GameObject signTextObject = new GameObject("Fishing point sign text");
        signTextObject.transform.SetParent(sign.transform, false);
        signTextObject.transform.localPosition = new Vector3(0f, 0.03f, 0.073f);
        signTextObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh signText = signTextObject.AddComponent<TextMesh>();
        signText.text = "FISHING\nPOND";
        signText.anchor = TextAnchor.MiddleCenter;
        signText.alignment = TextAlignment.Center;
        signText.fontSize = 36;
        signText.characterSize = 0.044f;
        signText.color = new Color(0.96f, 0.89f, 0.7f);

        Transform rodPivot = new GameObject("Animated fishing rod pivot").transform;
        rodPivot.SetParent(root, false);
        rodPivot.localPosition = new Vector3(-7.35f, 0.24f, 0.22f);
        CreatePrimitive("Fishing rod handle", PrimitiveType.Cylinder, rodPivot,
            new Vector3(0.12f, 0.12f, 0f), new Vector3(0.085f, 0.19f, 0.085f), honeyWood, false,
            Quaternion.Euler(0f, 0f, 80f));
        CreateBeam("Fishing rod lower", rodPivot, Vector3.zero,
            new Vector3(0.82f, 0.6f, 0f), 0.052f, wood);
        CreateBeam("Fishing rod middle", rodPivot, new Vector3(0.82f, 0.6f, 0f),
            new Vector3(1.64f, 1.13f, 0f), 0.036f, wood);
        CreateBeam("Fishing rod tip", rodPivot, new Vector3(1.64f, 1.13f, 0f),
            new Vector3(2.38f, 1.5f, 0f), 0.021f, honeyWood);
        Transform rodTip = new GameObject("Fishing rod tip point").transform;
        rodTip.SetParent(rodPivot, false);
        rodTip.localPosition = new Vector3(2.38f, 1.5f, 0f);

        GameObject lineObject = new GameObject("Animated fishing line");
        lineObject.transform.SetParent(root, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.startWidth = 0.018f;
        line.endWidth = 0.012f;
        line.numCapVertices = 2;
        line.sharedMaterial = lineMaterial;
        line.startColor = new Color(0.88f, 0.91f, 0.82f);
        line.endColor = line.startColor;
        line.enabled = false;

        GameObject bobberObject = CreatePrimitive("Fishing float", PrimitiveType.Sphere, root,
            new Vector3(-3.15f, 0.205f, 0.22f), new Vector3(0.16f, 0.14f, 0.16f),
            bobberMaterial, false);
        bobberObject.SetActive(false);

        BoxCollider rodTarget = rodPivot.gameObject.AddComponent<BoxCollider>();
        rodTarget.center = new Vector3(0.92f, 0.74f, 0f);
        rodTarget.size = new Vector3(2.45f, 1.52f, 0.32f);
        rodTarget.isTrigger = false;

        FishingSpotInteractable fishing = rodPivot.gameObject.AddComponent<FishingSpotInteractable>();
        fishing.Configure(rodPivot, rodTip, line, bobberObject.transform,
            fishMaterial, fishEyeMaterial, trashMaterial);
        EditorUtility.SetDirty(fishing);

        FishingSpotTarget signTarget = sign.AddComponent<FishingSpotTarget>();
        signTarget.Configure(fishing);
        EditorUtility.SetDirty(signTarget);
    }

    private static void CreateBeam(string name, Transform parent, Vector3 start, Vector3 end,
        float radius, Material material)
    {
        Vector3 direction = end - start;
        CreatePrimitive(name, PrimitiveType.Cylinder, parent,
            (start + end) * 0.5f, new Vector3(radius, direction.magnitude * 0.5f, radius),
            material, false, Quaternion.FromToRotation(Vector3.up, direction.normalized));
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material, bool keepCollider,
        Quaternion? localRotation = null)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPosition;
        instance.transform.localRotation = localRotation ?? Quaternion.identity;
        instance.transform.localScale = localScale;

        Collider collider = instance.GetComponent<Collider>();
        if (collider != null)
            collider.enabled = keepCollider;

        Renderer renderer = instance.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;

        return instance;
    }

    private static Mesh SaveMeshAsset(string path, string meshName, Vector3[] vertices,
        int[] triangles, Vector2[] uv = null)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
            mesh = new Mesh { name = meshName };
        else
            mesh.Clear();

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        if (uv != null)
            mesh.uv = uv;
        mesh.RecalculateNormals();
        if (uv != null)
            mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        if (!AssetDatabase.Contains(mesh))
            AssetDatabase.CreateAsset(mesh, path);
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness,
        string shaderName = "Universal Render Pipeline/Lit")
    {
        string path = GeneratedFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find(shaderName);
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        material.shader = shader;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void ConfigureWaterMaterial(Material material)
    {
        Texture2D surface = BuildWaterTexture(GeneratedFolder + "/FishingPond_WaterSurface.asset",
            "Fishing pond water surface", false);
        Texture2D normal = BuildWaterTexture(GeneratedFolder + "/FishingPond_WaterNormal.asset",
            "Fishing pond water normals", true);

        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", surface);
        if (material.HasProperty("_BumpMap")) material.SetTexture("_BumpMap", normal);
        if (material.HasProperty("_BumpScale")) material.SetFloat("_BumpScale", 0.26f);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", new Color(0.77f, 0.9f, 0.92f, 0.68f));
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.05f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.97f);
        if (material.HasProperty("_EnvironmentReflections")) material.SetFloat("_EnvironmentReflections", 1f);
        if (material.HasProperty("_SpecularHighlights")) material.SetFloat("_SpecularHighlights", 1f);

        material.SetOverrideTag("RenderType", "Transparent");
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
        if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
        if (material.HasProperty("_Cull")) material.SetFloat("_Cull", (float)CullMode.Off);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.EnableKeyword("_NORMALMAP");
        material.DisableKeyword("_ALPHATEST_ON");
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
    }

    private static void ConfigurePondSurfaceMaterial(Material material, string textureFileName,
        bool stone, Vector2 textureScale)
    {
        Texture2D texture = BuildPondSurfaceTexture(GeneratedFolder + "/" + textureFileName,
            stone ? "Fishing pond stone texture" : "Fishing pond soil texture", stone);
        string normalFileName = textureFileName.Replace("Texture", "Normal");
        Texture2D normal = BuildPondSurfaceNormalTexture(GeneratedFolder + "/" + normalFileName,
            stone ? "Fishing pond stone normals" : "Fishing pond soil normals", stone);
        if (material.HasProperty("_BaseMap"))
        {
            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", textureScale);
        }
        if (material.HasProperty("_BumpMap"))
        {
            material.SetTexture("_BumpMap", normal);
            material.SetTextureScale("_BumpMap", textureScale);
            material.SetFloat("_BumpScale", stone ? 0.24f : 0.16f);
            material.EnableKeyword("_NORMALMAP");
        }
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", Color.white);
        EditorUtility.SetDirty(material);
    }

    private static Texture2D BuildPondSurfaceTexture(string path, string textureName, bool stone)
    {
        const int size = 128;
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
            texture = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { name = textureName };

        Color[] pixels = new Color[texture.width * texture.height];
        for (int y = 0; y < texture.height; y++)
        for (int x = 0; x < texture.width; x++)
        {
            float u = x / (float)texture.width;
            float v = y / (float)texture.height;
            float broad = TileablePondNoise(u, v, 4, 5, 17);
            float patch = TileablePondNoise(u, v, 9, 11, 31);
            float grain = TileablePondNoise(u, v, 23, 21, 47);
            float fine = TileablePondNoise(u, v, 61, 59, 73);
            Color color;
            if (stone)
            {
                float value = Mathf.Clamp01(broad * 0.45f + patch * 0.3f + grain * 0.19f + fine * 0.06f);
                Color charcoal = new Color(0.2f, 0.23f, 0.22f);
                Color warmGray = new Color(0.55f, 0.56f, 0.51f);
                color = Color.Lerp(charcoal, warmGray, value);
                float ironTint = Mathf.SmoothStep(0.68f, 0.92f,
                    TileablePondNoise(u, v, 5, 8, 83));
                color = Color.Lerp(color, new Color(0.42f, 0.36f, 0.29f), ironTint * 0.2f);
                float mineralSpeck = Mathf.SmoothStep(0.77f, 0.94f, fine);
                color = Color.Lerp(color, new Color(0.68f, 0.67f, 0.61f), mineralSpeck * 0.28f);
            }
            else
            {
                float value = Mathf.Clamp01(broad * 0.43f + patch * 0.31f + grain * 0.19f + fine * 0.07f);
                Color darkEarth = new Color(0.12f, 0.095f, 0.056f);
                Color dryEarth = new Color(0.4f, 0.31f, 0.19f);
                color = Color.Lerp(darkEarth, dryEarth, value);
                float dampness = Mathf.SmoothStep(0.67f, 0.9f,
                    TileablePondNoise(u, v, 5, 7, 97));
                color = Color.Lerp(color, new Color(0.075f, 0.071f, 0.046f), dampness * 0.38f);
                float moss = Mathf.SmoothStep(0.7f, 0.92f,
                    TileablePondNoise(u, v, 7, 6, 109));
                color = Color.Lerp(color, new Color(0.17f, 0.21f, 0.105f), moss * 0.31f);
                float grit = Mathf.SmoothStep(0.78f, 0.95f,
                    TileablePondNoise(u, v, 47, 43, 127));
                color = Color.Lerp(color, new Color(0.48f, 0.4f, 0.27f), grit * 0.22f);
            }
            pixels[y * texture.width + x] = color;
        }

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;
        texture.anisoLevel = 4;
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        if (!AssetDatabase.Contains(texture))
            AssetDatabase.CreateAsset(texture, path);
        EditorUtility.SetDirty(texture);
        return texture;
    }

    private static Texture2D BuildPondSurfaceNormalTexture(string path, string textureName, bool stone)
    {
        const int size = 128;
        const float sampleOffset = 1f / size;
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false, true) { name = textureName };

        Color[] pixels = new Color[size * size];
        float strength = stone ? 8f : 6f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = x / (float)size;
            float v = y / (float)size;
            float left = PondSurfaceHeight(u - sampleOffset, v, stone);
            float right = PondSurfaceHeight(u + sampleOffset, v, stone);
            float down = PondSurfaceHeight(u, v - sampleOffset, stone);
            float up = PondSurfaceHeight(u, v + sampleOffset, stone);
            Vector3 normal = new Vector3(-(right - left) * strength,
                -(up - down) * strength, 1f).normalized;
            pixels[y * size + x] = new Color(normal.x * 0.5f + 0.5f,
                normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, 1f);
        }

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;
        texture.SetPixels(pixels);
        texture.Apply(false, false);
        if (!AssetDatabase.Contains(texture))
            AssetDatabase.CreateAsset(texture, path);
        EditorUtility.SetDirty(texture);
        return texture;
    }

    private static float PondSurfaceHeight(float u, float v, bool stone)
    {
        float low = TileablePondNoise(u, v, stone ? 4 : 5, stone ? 5 : 4, stone ? 37 : 43);
        float mid = TileablePondNoise(u, v, stone ? 11 : 9, stone ? 9 : 12, stone ? 59 : 61);
        float detail = TileablePondNoise(u, v, stone ? 29 : 27, stone ? 31 : 23, stone ? 79 : 83);
        return low * 0.54f + mid * 0.31f + detail * 0.15f;
    }

    private static float TileablePondNoise(float u, float v, int cellsX, int cellsY, int seed)
    {
        u = Mathf.Repeat(u, 1f);
        v = Mathf.Repeat(v, 1f);
        float px = u * cellsX;
        float py = v * cellsY;
        int x0 = Mathf.FloorToInt(px);
        int y0 = Mathf.FloorToInt(py);
        int x1 = (x0 + 1) % cellsX;
        int y1 = (y0 + 1) % cellsY;
        float tx = px - x0;
        float ty = py - y0;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);

        float a = Mathf.Lerp(PondNoiseHash(x0, y0, seed), PondNoiseHash(x1, y0, seed), tx);
        float b = Mathf.Lerp(PondNoiseHash(x0, y1, seed), PondNoiseHash(x1, y1, seed), tx);
        return Mathf.Lerp(a, b, ty);
    }

    private static float PondNoiseHash(int x, int y, int seed)
    {
        float value = Mathf.Sin(x * 127.1f + y * 311.7f + seed * 74.7f) * 43758.5453f;
        return Mathf.Repeat(value, 1f);
    }

    private static void ConfigureFishEmission(Material material, Color emission)
    {
        if (material == null || !material.HasProperty("_EmissionColor"))
            return;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(material);
    }

    private static Texture2D BuildWaterTexture(string path, string textureName, bool linear)
    {
        const int size = 128;
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
            texture = new Texture2D(size, size, TextureFormat.RGBA32, true, linear) { name = textureName };

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = x / (float)size;
            float v = y / (float)size;
            if (linear)
            {
                float hX = WaterWaveHeight(u + 0.004f, v) - WaterWaveHeight(u - 0.004f, v);
                float hY = WaterWaveHeight(u, v + 0.004f) - WaterWaveHeight(u, v - 0.004f);
                Vector3 n = new Vector3(-hX * 13f, -hY * 13f, 1f).normalized;
                pixels[y * size + x] = new Color(n.x * 0.5f + 0.5f,
                    n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                continue;
            }

            float wave = WaterWaveHeight(u, v);
            float shimmer = Mathf.Pow(Mathf.Clamp01(wave * 0.5f + 0.5f), 18f);
            Color baseColor = Color.Lerp(new Color(0.45f, 0.68f, 0.7f),
                new Color(0.83f, 0.92f, 0.88f), Mathf.Clamp01(wave * 0.34f + 0.5f));
            baseColor += new Color(0.22f, 0.25f, 0.2f) * shimmer;
            pixels[y * size + x] = baseColor;
        }

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;
        texture.anisoLevel = 4;
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        if (!AssetDatabase.Contains(texture))
            AssetDatabase.CreateAsset(texture, path);
        EditorUtility.SetDirty(texture);
        return texture;
    }

    private static float WaterWaveHeight(float u, float v)
    {
        float tau = Mathf.PI * 2f;
        return Mathf.Sin(tau * (u * 5.5f + v * 1.7f)) * 0.48f
             + Mathf.Sin(tau * (v * 7.2f - u * 1.4f) + 0.8f) * 0.32f
             + Mathf.Sin(tau * (u * 13f + v * 11f) + 1.6f) * 0.12f;
    }

    private static Material LoadMaterial(string path, Color fallbackColor)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
            return material;

        return CreateMaterial(System.IO.Path.GetFileNameWithoutExtension(path), fallbackColor, 0f, 0.25f);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string folder = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
