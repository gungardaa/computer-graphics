using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Rebuild with Cabin > Build Distant Landscape. All objects live outside the playable plane.
public static class DistantLandscapeTool
{
    private const string Folder = "Assets/Art/Generated/DistantLandscape";
    private const string RootName = "Distant Landscape";
    private const string VersionMarker = "natural mountain ranges and grounded landscape v19";

    [InitializeOnLoadMethod]
    private static void ApplyOnceAfterCompilation()
    {
        EditorApplication.delayCall += ApplyIfMissing;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += ApplyIfMissing;
        };
        EditorSceneManager.sceneOpened += (scene, mode) => EditorApplication.delayCall += ApplyIfMissing;
    }

    private static void ApplyIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene scene = SceneManager.GetActiveScene();
        GameObject existing = GameObject.Find(RootName);
        if (scene.path == "Assets/Scenes/Cabin_Main.unity" &&
            (existing == null || existing.transform.Find(VersionMarker) == null))
            Build();
    }

    [MenuItem("Cabin/Build Distant Landscape")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/Cabin_Main.unity")
        {
            Debug.LogWarning("Open Cabin_Main before building the distant landscape.");
            return;
        }

        EnsureFolder("Assets/Art/Generated");
        EnsureFolder(Folder);
        GameObject old = GameObject.Find(RootName);
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        Transform root = new GameObject(RootName).transform;
        new GameObject(VersionMarker).transform.SetParent(root, false);

        GameObject ground = GameObject.Find("Plane");
        if (ground != null)
        {
            ground.transform.localScale = new Vector3(62f, ground.transform.localScale.y, 62f);
            Material lawn = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Cabin/M_Cabin_Grass.mat");
            if (lawn != null)
            {
                lawn.SetTexture("_BaseMap", GrassTexture());
                lawn.SetTextureScale("_BaseMap", new Vector2(125f, 125f));
                EditorUtility.SetDirty(lawn);
            }
        }

        Material nearHill = MaterialAsset("M_ForestRidge", new Color(0.20f, 0.30f, 0.29f));
        Material farHill = MaterialAsset("M_BlueRidge", new Color(0.30f, 0.39f, 0.48f));
        Material farthestHill = MaterialAsset("M_HazyRidge", new Color(0.46f, 0.53f, 0.59f));
        Material pine = MaterialAsset("M_PineDeep", new Color(0.13f, 0.27f, 0.21f));
        Material pineLight = MaterialAsset("M_PineSoft", new Color(0.23f, 0.36f, 0.28f));
        Material bark = MaterialAsset("M_Bark", new Color(0.28f, 0.22f, 0.18f));
        Material wall = MaterialAsset("M_DistantWalls", new Color(0.52f, 0.48f, 0.40f));
        Material roof = MaterialAsset("M_DistantRoof", new Color(0.24f, 0.27f, 0.29f));
        Material window = MaterialAsset("M_DistantWindows", new Color(0.13f, 0.18f, 0.19f), true);
        window.SetColor("_EmissionColor", Color.black);
        EditorUtility.SetDirty(window);

        Transform mountains = new GameObject("Mountain ridges - no colliders").transform;
        mountains.SetParent(root);
        Ridge(mountains, "Distant blue peaks", 258f, 286f, 63f, farthestHill, 1147);
        Ridge(mountains, "Broken middle ridge", 194f, 225f, 39f, farHill, 2309);
        Ridge(mountains, "Wooded foothills", 125f, 155f, 15f, nearHill, 3413);

        Transform forest = new GameObject("Sparse distant pines - 360-degree ring").transform;
        forest.SetParent(root);
        System.Random random = new System.Random(7291);
        Mesh pineMesh = PineTreeMesh();
        const int treeCount = 38;
        for (int i = 0; i < treeCount; i++)
        {
            // Uneven groves, with clear gaps, occupy the lawn rather than the mountain face.
            float angle = ((i / 8) * 74f + 18f +
                (float)(random.NextDouble() - 0.5) * 27f) * Mathf.Deg2Rad;
            float radius = 53f + (float)random.NextDouble() * 58f;
            float x = Mathf.Sin(angle) * radius;
            float z = 12f + Mathf.Cos(angle) * radius;
            float height = 6.5f + (float)random.NextDouble() * 5.5f;
            float width = height * (0.42f + (float)random.NextDouble() * 0.16f);
            float yaw = (float)random.NextDouble() * 360f;
            Material foliage = random.Next(4) == 0 ? pineLight : pine;
            Pine(forest, pineMesh, new Vector3(x, -0.1f, z), height, width, yaw, foliage, bark);
        }
        Material broadleaf = MaterialAsset("M_Broadleaf", new Color(0.27f, 0.39f, 0.24f));
        for (int i = 0; i < 12; i++)
        {
            float angle = ((i / 3) * 88f + 25f + (float)random.NextDouble() * 24f) * Mathf.Deg2Rad;
            float radius = 58f + (float)random.NextDouble() * 46f;
            DeciduousTree(forest, new Vector3(Mathf.Sin(angle) * radius, -0.1f,
                12f + Mathf.Cos(angle) * radius), 6f + (float)random.NextDouble() * 3f,
                bark, broadleaf);
        }

        Transform hamlet = new GameObject("Distant homes - all sides").transform;
        hamlet.SetParent(root);
        Vector3 backdropCenter = new Vector3(0f, 0f, 12f);
        const int homeCount = 6;
        for (int i = 0; i < homeCount; i++)
        {
            float angle = (i * 60f + (i % 3 - 1) * 13f) * Mathf.Deg2Rad;
            Vector3 radial = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            float radius = 78f + (i * 17 % 29);
            float yaw = angle * Mathf.Rad2Deg;
            float heightOnHills = -0.1f;
            Vector3 housePosition = backdropCenter + radial * radius + Vector3.up * heightOnHills;
            House(hamlet, housePosition, 0.85f + (i % 3) * 0.12f, yaw, wall, roof, window);
        }

        BuildFireflies(root, FireflyIndividualMaterial());

        Clouds(root);
        GroundMist(root);
        SetPlayerWalkSpeed();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Natural 360-degree landscape saved: broken mountain ranges, grounded groves and homes, grass, local mist and clouds.");
    }

    private static void Ridge(Transform parent, string name, float innerRadius, float outerRadius,
        float height, Material material, int seed)
    {
        const int segments = 96;
        const int rings = 3;
        Vector3[] vertices = new Vector3[segments * rings];
        int[] triangles = new int[segments * 12];
        Color[] colors = new Color[vertices.Length];
        float[] heights = new float[segments];
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            float broad = 0.67f + 0.20f * Mathf.Sin(a * 3f + seed * 0.013f)
                + 0.10f * Mathf.Sin(a * 7f + seed * 0.021f)
                + 0.055f * Mathf.Sin(a * 11f + seed * 0.007f);
            heights[i] = height * Mathf.Clamp(broad, 0.37f, 1f);
        }
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            float ridge = (heights[(i + segments - 1) % segments] + heights[i] * 2f + heights[(i + 1) % segments]) * 0.25f;
            float range = Mathf.Sin(a * 4f + seed * 0.011f)
                + 0.35f * Mathf.Sin(a * 7f + seed * 0.017f);
            float rise = innerRadius >= 250f ? 1f : innerRadius < 170f
                ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.02f, 0.55f, range))
                : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.55f, 0.10f, range));
            float top = -3f + ridge * rise;
            int index = i * rings;
            float footRadius = innerRadius - (innerRadius < 170f ? 18f : 25f);
            vertices[index] = new Vector3(Mathf.Sin(a) * footRadius, -3f, 12f + Mathf.Cos(a) * footRadius);
            vertices[index + 1] = new Vector3(Mathf.Sin(a) * innerRadius, top, 12f + Mathf.Cos(a) * innerRadius);
            vertices[index + 2] = new Vector3(Mathf.Sin(a) * outerRadius, -3f, 12f + Mathf.Cos(a) * outerRadius);
            for (int r = 0; r < rings; r++) colors[index + r] = Color.white;
            int next = ((i + 1) % segments) * rings;
            int k = i * 12;
            // Neighboring quarter boundaries share vertices in one closed ring, so no cracks form.
            triangles[k] = index; triangles[k + 1] = index + 1; triangles[k + 2] = next;
            triangles[k + 3] = index + 1; triangles[k + 4] = next + 1; triangles[k + 5] = next;
            triangles[k + 6] = index + 1; triangles[k + 7] = index + 2; triangles[k + 8] = next + 1;
            triangles[k + 9] = index + 2; triangles[k + 10] = next + 2; triangles[k + 11] = next + 1;
        }

        string meshName = name.Replace(' ', '_') + "_Continuous_Ring";
        Mesh generated = new Mesh { name = meshName, vertices = vertices,
            triangles = triangles, colors = colors };
        generated.RecalculateNormals();
        generated.RecalculateBounds();
        string path = Folder + "/" + meshName + ".asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            EditorUtility.CopySerialized(generated, existing);
            EditorUtility.SetDirty(existing);
            UnityEngine.Object.DestroyImmediate(generated);
        }
        else AssetDatabase.CreateAsset(generated, path);

        GameObject go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(parent);
        go.GetComponent<MeshFilter>().sharedMesh = existing != null ? existing : generated;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    private static Texture2D GrassTexture()
    {
        const string path = Folder + "/GrassVariation.png";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;
        const int size = 128;
        Texture2D generated = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var rng = new System.Random(4819);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float patch = Mathf.PerlinNoise(x * 0.075f, y * 0.075f);
            float grain = (float)rng.NextDouble() * 0.19f;
            float shade = 0.67f + patch * 0.30f + grain;
            generated.SetPixel(x, y, new Color(shade * 0.91f, shade, shade * 0.76f));
        }
        generated.Apply();
        System.IO.File.WriteAllBytes(path, generated.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(generated);
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.filterMode = FilterMode.Trilinear;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void Clouds(Transform root)
    {
        Transform group = new GameObject("Scattered clouds").transform;
        group.SetParent(root);
        Material cloud = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/M_Cloud.mat");
        if (cloud == null)
        {
            cloud = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(cloud, Folder + "/M_Cloud.mat");
        }
        cloud.SetFloat("_Surface", 1f);
        cloud.SetFloat("_Blend", 0f);
        cloud.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        cloud.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        cloud.SetInt("_ZWrite", 0);
        cloud.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        cloud.renderQueue = (int)RenderQueue.Transparent;
        cloud.SetColor("_BaseColor", new Color(0.88f, 0.92f, 0.94f, 0.46f));
        EditorUtility.SetDirty(cloud);
        var rng = new System.Random(9012);
        for (int i = 0; i < 7; i++)
        {
            float a = (i * 51f + 17f) * Mathf.Deg2Rad;
            Vector3 center = new Vector3(Mathf.Sin(a) * 176f, 53f + i % 3 * 8f,
                12f + Mathf.Cos(a) * 176f);
            Vector3 tangent = new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a));
            for (int j = 0; j < 2; j++)
            {
                GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                puff.name = "Cloud puff";
                puff.transform.SetParent(group);
                puff.transform.position = center + tangent * ((j - 0.5f) * 9f)
                    + Vector3.up * ((float)rng.NextDouble() * 2.5f);
                puff.transform.rotation = Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f);
                puff.transform.localScale = new Vector3(28f + (float)rng.NextDouble() * 9f,
                    4f + (float)rng.NextDouble() * 2f, 9f);
                puff.GetComponent<Renderer>().sharedMaterial = cloud;
                puff.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                UnityEngine.Object.DestroyImmediate(puff.GetComponent<Collider>());
            }
        }
    }

    private static void GroundMist(Transform root)
    {
        Material cloud = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/M_Cloud.mat");
        Material fog = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/M_LocalFog.mat");
        if (fog == null)
        {
            fog = new Material(cloud);
            AssetDatabase.CreateAsset(fog, Folder + "/M_LocalFog.mat");
        }
        fog.SetColor("_BaseColor", new Color(0.72f, 0.78f, 0.79f, 0.13f));
        EditorUtility.SetDirty(fog);
        Transform group = new GameObject("Small valley fog banks").transform;
        group.SetParent(root);
        for (int i = 0; i < 5; i++)
        {
            float a = (i * 73f + 31f) * Mathf.Deg2Rad;
            GameObject patch = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            patch.name = "Local mist";
            patch.transform.SetParent(group);
            patch.transform.position = new Vector3(Mathf.Sin(a) * 155f, 3.5f,
                12f + Mathf.Cos(a) * 155f);
            patch.transform.localScale = new Vector3(25f + i % 3 * 7f, 5f, 12f);
            patch.GetComponent<Renderer>().sharedMaterial = fog;
            patch.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            UnityEngine.Object.DestroyImmediate(patch.GetComponent<Collider>());
        }
    }

    private static void Pine(Transform parent, Mesh mesh, Vector3 position, float height,
        float width, float yaw, Material needles, Material bark)
    {
        Transform tree = new GameObject("Distant pine - volumetric", typeof(MeshFilter), typeof(MeshRenderer)).transform;
        tree.SetParent(parent, false);
        tree.localPosition = position;
        tree.localRotation = Quaternion.Euler(0f, yaw, 0f);
        tree.localScale = new Vector3(width, height, width);
        tree.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = tree.GetComponent<MeshRenderer>();
        renderer.sharedMaterials = new[] { bark, needles };
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        CapsuleCollider trunk = tree.gameObject.AddComponent<CapsuleCollider>();
        trunk.direction = 1;
        trunk.center = new Vector3(0f, 0.31f, 0f);
        trunk.height = 0.62f;
        trunk.radius = 0.07f;
    }

    private static void DeciduousTree(Transform parent, Vector3 position, float height,
        Material bark, Material leaves)
    {
        Transform tree = new GameObject("Distant broadleaf tree").transform;
        tree.SetParent(parent);
        tree.position = position;
        Primitive(tree, PrimitiveType.Cylinder, new Vector3(0f, height * 0.38f, 0f),
            new Vector3(0.21f, height * 0.38f, 0.21f), bark);
        Primitive(tree, PrimitiveType.Sphere, new Vector3(0f, height * 0.72f, 0f),
            new Vector3(height * 0.58f, height * 0.48f, height * 0.55f), leaves);
        Primitive(tree, PrimitiveType.Sphere, new Vector3(-height * 0.16f, height * 0.62f, 0f),
            new Vector3(height * 0.38f, height * 0.34f, height * 0.37f), leaves);

        CapsuleCollider trunk = tree.gameObject.AddComponent<CapsuleCollider>();
        trunk.direction = 1;
        trunk.center = new Vector3(0f, height * 0.38f, 0f);
        trunk.height = height * 0.76f;
        trunk.radius = 0.24f;
    }

    private static Mesh PineTreeMesh()
    {
        const string path = Folder + "/PineTree_Volumetric.asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        const int sides = 12;
        var vertices = new List<Vector3>(160);
        var trunkTriangles = new List<int>(48);
        var foliageTriangles = new List<int>(240);

        float trunkBottom = 0f;
        float trunkTop = 0.62f;
        float trunkRadius = 0.035f;
        int trunkStart = vertices.Count;
        for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides;
            float x = Mathf.Cos(a) * trunkRadius;
            float z = Mathf.Sin(a) * trunkRadius;
            vertices.Add(new Vector3(x, trunkBottom, z));
            vertices.Add(new Vector3(x, trunkTop, z));
        }
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            int bottom = trunkStart + i * 2;
            int top = bottom + 1;
            int nextBottom = trunkStart + next * 2;
            int nextTop = nextBottom + 1;
            trunkTriangles.Add(bottom); trunkTriangles.Add(top); trunkTriangles.Add(nextBottom);
            trunkTriangles.Add(nextBottom); trunkTriangles.Add(top); trunkTriangles.Add(nextTop);
        }

        float[] bases = { 0.08f, 0.21f, 0.35f, 0.49f, 0.63f };
        float[] tips = { 0.53f, 0.66f, 0.79f, 0.92f, 1.0f };
        float[] radii = { 0.34f, 0.29f, 0.235f, 0.18f, 0.12f };
        for (int tier = 0; tier < bases.Length; tier++)
        {
            int ringStart = vertices.Count;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides + tier * 0.11f;
                float irregularity = 1f + 0.075f * Mathf.Sin(i * 2.1f + tier * 1.7f);
                float radius = radii[tier] * irregularity;
                vertices.Add(new Vector3(Mathf.Cos(angle) * radius, bases[tier], Mathf.Sin(angle) * radius));
            }
            int tipIndex = vertices.Count;
            vertices.Add(new Vector3(0f, tips[tier], 0f));
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                foliageTriangles.Add(ringStart + i);
                foliageTriangles.Add(tipIndex);
                foliageTriangles.Add(ringStart + next);
            }
        }

        Mesh generated = new Mesh { name = "PineTree_Volumetric" };
        generated.SetVertices(vertices);
        generated.subMeshCount = 2;
        generated.SetTriangles(trunkTriangles, 0);
        generated.SetTriangles(foliageTriangles, 1);
        generated.RecalculateNormals();
        generated.RecalculateBounds();
        if (existing != null)
        {
            EditorUtility.CopySerialized(generated, existing);
            UnityEngine.Object.DestroyImmediate(generated);
            EditorUtility.SetDirty(existing);
            return existing;
        }
        AssetDatabase.CreateAsset(generated, path);
        return generated;
    }

    private static void House(Transform parent, Vector3 position, float scale, float yaw,
        Material wall, Material roof, Material window)
    {
        Transform house = new GameObject("Distant cabin").transform;
        house.SetParent(parent);
        house.position = position;
        house.rotation = Quaternion.Euler(0f, yaw, 0f);
        house.localScale = Vector3.one * scale;
        Primitive(house, PrimitiveType.Cube, new Vector3(0f, 1.65f, 0f), new Vector3(5f, 3.3f, 3.7f), wall);
        BoxCollider body = house.gameObject.AddComponent<BoxCollider>();
        body.center = new Vector3(0f, 1.65f, 0f);
        body.size = new Vector3(5f, 3.3f, 3.7f);

        Transform leftRoof = Primitive(house, PrimitiveType.Cube,
            new Vector3(-1.25f, 4.05f, 0f), new Vector3(3.05f, 0.26f, 4.3f), roof);
        leftRoof.localRotation = Quaternion.Euler(0f, 0f, 25f);
        leftRoof.gameObject.AddComponent<BoxCollider>();
        Transform rightRoof = Primitive(house, PrimitiveType.Cube,
            new Vector3(1.25f, 4.05f, 0f), new Vector3(3.05f, 0.26f, 4.3f), roof);
        rightRoof.localRotation = Quaternion.Euler(0f, 0f, -25f);
        rightRoof.gameObject.AddComponent<BoxCollider>();

        for (int i = -1; i <= 1; i += 2)
        {
            Transform windowObject = Primitive(house, PrimitiveType.Cube,
                new Vector3(i * 1.35f, 1.9f, -1.865f), new Vector3(0.95f, 1.05f, 0.04f), window);
            windowObject.name = "Distant cabin window";
        }

        GameObject spillObject = new GameObject("Distant house light spill");
        spillObject.transform.SetParent(house, false);
        spillObject.transform.localPosition = new Vector3(0f, 2.1f, -2.35f);
        Light spill = spillObject.AddComponent<Light>();
        spill.type = LightType.Point;
        spill.color = new Color(1f, 0.55f, 0.25f);
        spill.intensity = 6f;
        spill.range = 18f;
        spill.shadows = LightShadows.None;
        spill.enabled = false;
    }

    private static void BuildFireflies(Transform parent, Material material)
    {
        Transform fireflies = new GameObject("Night Fireflies").transform;
        fireflies.SetParent(parent, false);
        fireflies.gameObject.SetActive(false);

        // Scatter individual lights through the dark outer area, clear of the lit paths.
        const int fireflyCount = 48;
        const float minimumRadius = 50f;
        const float maximumRadius = 92f;
        Vector3 fieldCenter = new Vector3(0f, 0f, 12f);
        var random = new System.Random(80731);
        Color[] glowColors =
        {
            new Color(0.62f, 1f, 0.28f), new Color(0.88f, 1f, 0.40f),
            new Color(1f, 0.88f, 0.35f), new Color(0.48f, 1f, 0.34f)
        };

        for (int i = 0; i < fireflyCount; i++)
        {
            float angle = (float)(i * Mathf.PI * 2f / fireflyCount +
                (random.NextDouble() - 0.5) * 0.18);
            float areaSample = (float)random.NextDouble();
            float radius = Mathf.Sqrt(minimumRadius * minimumRadius +
                areaSample * (maximumRadius * maximumRadius - minimumRadius * minimumRadius));
            Vector3 position = fieldCenter + new Vector3(Mathf.Sin(angle) * radius,
                Mathf.Lerp(1.2f, 3.2f, (float)random.NextDouble()), Mathf.Cos(angle) * radius);

            GameObject firefly = new GameObject("Individual firefly " + (i + 1).ToString("00"));
            firefly.transform.SetParent(fireflies, false);
            firefly.transform.localPosition = position;

            GameObject glowObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            glowObject.name = "Soft glow";
            glowObject.transform.SetParent(firefly.transform, false);
            float glowSize = Mathf.Lerp(0.28f, 0.44f, (float)random.NextDouble());
            glowObject.transform.localScale = Vector3.one * glowSize;
            Collider glowCollider = glowObject.GetComponent<Collider>();
            if (glowCollider != null) UnityEngine.Object.DestroyImmediate(glowCollider);
            Renderer glowRenderer = glowObject.GetComponent<Renderer>();
            glowRenderer.sharedMaterial = material;
            glowRenderer.shadowCastingMode = ShadowCastingMode.Off;
            glowRenderer.receiveShadows = false;

            Light glow = firefly.AddComponent<Light>();
            glow.type = LightType.Point;
            Color glowColor = glowColors[i % glowColors.Length];
            glow.color = glowColor;
            float lightRange = Mathf.Lerp(11f, 14f, (float)random.NextDouble());
            float lightIntensity = Mathf.Lerp(14f, 20f, (float)random.NextDouble());
            glow.intensity = lightIntensity;
            glow.range = lightRange;
            glow.shadows = LightShadows.None;
            FireflyWander wander = firefly.AddComponent<FireflyWander>();
            wander.Configure(glowObject.transform, glowRenderer, glow, glowColor, glowSize,
                Mathf.Lerp(0.65f, 1.25f, (float)random.NextDouble()),
                Mathf.Lerp(2f, 4.5f, (float)random.NextDouble()),
                Mathf.Lerp(0.2f, 0.55f, (float)random.NextDouble()),
                lightIntensity, lightRange, (float)random.NextDouble() * 100f);
        }
    }

    private static void SetPlayerWalkSpeed()
    {
        GameObject player = GameObject.Find("Player");
        FirstPersonController controller = player != null ? player.GetComponent<FirstPersonController>() : null;
        if (controller == null) return;

        SerializedObject settings = new SerializedObject(controller);
        SerializedProperty speed = settings.FindProperty("moveSpeed");
        if (speed == null) return;
        speed.floatValue = 6f;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Material FireflyIndividualMaterial()
    {
        string texturePath = Folder + "/T_FireflyGlow.png";
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture == null)
        {
            const int resolution = 64;
            Texture2D generatedTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true);
            Color[] pixels = new Color[resolution * resolution];
            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                float dx = (x + 0.5f) / resolution * 2f - 1f;
                float dy = (y + 0.5f) / resolution * 2f - 1f;
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - radius), 2.4f);
                pixels[y * resolution + x] = new Color(1f, 1f, 1f, alpha);
            }
            generatedTexture.SetPixels(pixels);
            generatedTexture.Apply(false, false);
            File.WriteAllBytes(texturePath, generatedTexture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(generatedTexture);
            AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        }

        string materialPath = Folder + "/M_FireflyIndividualGlow.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            material = new Material(shader) { name = "M_FireflyIndividualGlow" };
            AssetDatabase.CreateAsset(material, materialPath);
        }
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        Color brightWhite = new Color(2.4f, 2.4f, 2.4f, 1f);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", brightWhite);
        if (material.HasProperty("_Color")) material.SetColor("_Color", brightWhite);
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 2f);
        if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)BlendMode.One);
        if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
        if (material.HasProperty("_Cull")) material.SetFloat("_Cull", (float)CullMode.Off);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void AddExistingStreetLamp(Transform parent, Vector3 position)
    {
        const string path = "Assets/Sat Productions/G-01/Street Lights Pack 01/Prefabs/Street_Light_A_01.prefab";
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null) return;
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        instance.name = "Distant street lamp (external prefab)";
        instance.transform.SetParent(parent);
        instance.transform.position = position;
        instance.transform.localScale = Vector3.one * 0.8f;
        foreach (Collider collider in instance.GetComponentsInChildren<Collider>(true))
            UnityEngine.Object.DestroyImmediate(collider);
        foreach (Light light in instance.GetComponentsInChildren<Light>(true))
            light.enabled = false; // The emissive windows carry the distant evening glow.
    }

    private static Transform Primitive(Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        return go.transform;
    }

    private static void MistPatch(Transform parent, Vector3 centre, float width, float height,
        Material material, int seed, float yaw)
    {
        const int count = 12;
        var rng = new System.Random(seed);
        Vector3[] v = new Vector3[(count + 1) * 2];
        Color[] c = new Color[v.Length];
        int[] t = new int[count * 6];
        for (int i = 0; i <= count; i++)
        {
            float x = width * (i / (float)count - 0.5f);
            float jitter = (float)rng.NextDouble() * 1.5f;
            v[2 * i] = new Vector3(x, -height * 0.5f + jitter, 0f);
            v[2 * i + 1] = new Vector3(x, height * 0.5f + jitter, 0f);
            float edge = Mathf.Sin(Mathf.PI * i / count);
            c[2 * i] = new Color(0.78f, 0.81f, 0.85f, 0.31f * edge);
            c[2 * i + 1] = new Color(0.78f, 0.81f, 0.85f, 0f);
            if (i == count) continue;
            int k = i * 6;
            t[k] = i * 2; t[k + 1] = i * 2 + 1; t[k + 2] = i * 2 + 2;
            t[k + 3] = i * 2 + 1; t[k + 4] = i * 2 + 3; t[k + 5] = i * 2 + 2;
        }
        Mesh mesh = new Mesh { name = "Mist_" + seed, vertices = v, colors = c, triangles = t };
        mesh.RecalculateNormals();
        string path = Folder + "/Mist_" + seed + ".asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null) EditorUtility.CopySerialized(mesh, existing);
        else AssetDatabase.CreateAsset(mesh, path);
        GameObject go = new GameObject("Mist patch " + seed, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(parent);
        go.transform.position = centre;
        go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        go.GetComponent<MeshFilter>().sharedMesh = existing != null ? existing : mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    private static Material HazeMaterial()
    {
        string path = Folder + "/M_ValleyMist.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.SetFloat("_Cull", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)RenderQueue.Transparent;
        mat.SetColor("_BaseColor", Color.white);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material MaterialAsset(string name, Color color, bool emissive = false)
    {
        string path = Folder + "/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.08f);
        mat.SetFloat("_Cull", 2f);
        if (emissive)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 1.4f);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }
}
