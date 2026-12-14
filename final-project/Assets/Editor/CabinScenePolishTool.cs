using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class CabinScenePolishTool
{
    private const string GeneratedFolder = "Assets/Art/Generated/Cabin";
    private const string AppliedPreference = "UnityFP.CabinScenePolish.Applied.v1";

    [InitializeOnLoadMethod]
    private static void ScheduleFirstApply()
    {
        if (EditorPrefs.GetBool(AppliedPreference, false))
            return;

        EditorApplication.delayCall += ApplyFirstTimeAutomatically;
    }

    private static void ApplyFirstTimeAutomatically()
    {
        if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.delayCall += ApplyFirstTimeAutomatically;
            return;
        }

        if (SceneManager.GetActiveScene().name != "Cabin_Main")
            return;

        ApplyScenePolishInternal(false);
    }

    [MenuItem("Cabin/Apply Scene Polish")]
    private static void ApplyScenePolish()
    {
        ApplyScenePolishInternal(true);
    }

    [MenuItem("Cabin/Create and Bake Lighting Experiment")]
    private static void CreateLightingExperiment()
    {
        const string mainPath = "Assets/Scenes/Cabin_Main.unity";
        const string experimentPath = "Assets/Scenes/Cabin_Bake_Experiment.unity";
        if (SceneManager.GetActiveScene().path != mainPath)
        {
            EditorUtility.DisplayDialog("Lighting Experiment", "Open and save Cabin_Main first.", "OK");
            return;
        }

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(experimentPath) &&
            !AssetDatabase.CopyAsset(mainPath, experimentPath))
        {
            Debug.LogError("Could not create the lighting experiment scene.");
            return;
        }

        Scene experiment = EditorSceneManager.OpenScene(experimentPath);
        GameObject dayRoot = FindSceneObject("Day_Lighting");
        GameObject nightRoot = FindSceneObject("Night_Lighting");
        if (dayRoot != null) dayRoot.SetActive(true);
        if (nightRoot != null) nightRoot.SetActive(false);

        Light sun = FindLight(dayRoot);
        if (sun != null)
        {
            sun.lightmapBakeType = LightmapBakeType.Mixed;
            EditorUtility.SetDirty(sun);
        }

        GameObject ground = FindSceneObject("Plane");
        if (ground != null)
            GameObjectUtility.SetStaticEditorFlags(ground, StaticEditorFlags.ContributeGI);

        GameObject garden = FindSceneObject("Cabin Grounds");
        if (garden != null)
        {
            foreach (Transform item in garden.GetComponentsInChildren<Transform>(true))
            {
                if (item.name.StartsWith("Walkway Stone") || item.name.StartsWith("Entry Step"))
                    GameObjectUtility.SetStaticEditorFlags(item.gameObject, StaticEditorFlags.ContributeGI);
            }
        }

        EditorSceneManager.MarkSceneDirty(experiment);
        EditorSceneManager.SaveScene(experiment);
        Lightmapping.bakeCompleted -= SaveBakedExperiment;
        Lightmapping.bakeCompleted += SaveBakedExperiment;
        Lightmapping.BakeAsync();
        Debug.Log("Mixed-light experiment scene prepared and bake started. Return to Cabin_Main for the runtime Day/Night demo.");
    }

    private static void SaveBakedExperiment()
    {
        Lightmapping.bakeCompleted -= SaveBakedExperiment;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/Cabin_Bake_Experiment.unity")
            return;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Mixed-light experiment baked and saved with its lighting data.");
    }

    private static void ApplyScenePolishInternal(bool showDialog)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Cabin_Main")
        {
            if (showDialog)
                EditorUtility.DisplayDialog("Cabin Scene Polish",
                    "Open Cabin_Main before applying the scene setup.", "OK");
            return;
        }

        EnsureFolder("Assets/Art", "Generated");
        EnsureFolder("Assets/Art/Generated", "Cabin");

        GameObject oldGarden = GameObject.Find("Cabin Grounds");
        if (oldGarden != null)
            Object.DestroyImmediate(oldGarden);

        GameObject oldHud = GameObject.Find("Cabin HUD");
        if (oldHud != null)
            Object.DestroyImmediate(oldHud);

        Material grass = CreateLitMaterial("M_Cabin_Grass", new Color(0.20f, 0.31f, 0.19f), 0f, 0.08f);
        Material stone = CreateLitMaterial("M_Cabin_PathStone", new Color(0.43f, 0.42f, 0.36f), 0f, 0.18f);
        Material wood = CreateLitMaterial("M_Cabin_WarmWood", new Color(0.28f, 0.16f, 0.09f), 0f, 0.3f);
        Material woodLight = CreateLitMaterial("M_Cabin_HoneyWood", new Color(0.57f, 0.35f, 0.17f), 0f, 0.32f);
        Material roofSlate = CreateLitMaterial("M_Cabin_RoofSlate", new Color(0.29f, 0.34f, 0.36f), 0.06f, 0.22f);
        Texture2D roofTexture = CreateRoofTexture();
        roofSlate.SetTexture("_BaseMap", roofTexture);
        roofSlate.SetTextureScale("_BaseMap", new Vector2(1.4f, 1.4f));
        EditorUtility.SetDirty(roofSlate);
        Material foliage = CreateLitMaterial("M_Cabin_Foliage", new Color(0.16f, 0.31f, 0.16f), 0f, 0.12f);
        Material foliageLight = CreateLitMaterial("M_Cabin_FoliageLight", new Color(0.31f, 0.44f, 0.20f), 0f, 0.12f);
        Material flower = CreateLitMaterial("M_Cabin_Flowers", new Color(0.88f, 0.50f, 0.32f), 0f, 0.16f);
        Material darkMetal = CreateLitMaterial("M_Cabin_BlackenedMetal", new Color(0.16f, 0.18f, 0.17f), 0.78f, 0.48f);
        Material lanternGlow = CreateLitMaterial("M_Cabin_LanternGlow", new Color(1f, 0.65f, 0.28f), 0f, 0.18f);
        SetNormalMap(stone, CreateNormalMap("Cabin_Stone_Normal", 18, 1.6f), 0.45f);
        SetNormalMap(woodLight, CreateNormalMap("Cabin_Wood_Normal", 57, 0.7f), 0.3f);
        SetNormalMap(wood, CreateNormalMap("Cabin_Wood_Normal", 57, 0.7f), 0.3f);
        lanternGlow.EnableKeyword("_EMISSION");
        lanternGlow.SetColor("_EmissionColor", new Color(1f, 0.34f, 0.08f) * 2.5f);
        EditorUtility.SetDirty(lanternGlow);

        GameObject garden = new GameObject("Cabin Grounds");
        SceneManager.MoveGameObjectToScene(garden, scene);
        garden.transform.position = Vector3.zero;

        GameObject plane = FindSceneObject("Plane");
        if (plane != null && plane.TryGetComponent(out Renderer groundRenderer))
        {
            Undo.RecordObject(groundRenderer, "Set cabin lawn material");
            groundRenderer.sharedMaterial = grass;
            groundRenderer.receiveShadows = true;
            EditorUtility.SetDirty(groundRenderer);
        }

        CreateWalkway(garden.transform, stone, woodLight);
        CreatePlanter(garden.transform, wood, foliage, foliageLight, flower, -3.45f);
        CreatePlanter(garden.transform, wood, foliage, foliageLight, flower, 3.45f);
        CreateFence(garden.transform, wood, -7.2f);
        CreateFence(garden.transform, wood, 7.2f);
        CreateTree(garden.transform, wood, foliage, foliageLight, -8.6f, -5.3f, 0);
        CreateTree(garden.transform, wood, foliage, foliageLight, 8.5f, -6.1f, 1);
        CreateTree(garden.transform, wood, foliage, foliageLight, -10.3f, -12f, 2);
        CreateTree(garden.transform, wood, foliage, foliageLight, 10.1f, -12.5f, 3);
        CreateWelcomeSign(garden.transform, wood, woodLight);
        CreateGardenAccents(garden.transform, wood, woodLight, foliage, foliageLight, flower, stone, darkMetal);
        ApplyRoofMaterial(roofSlate);

        GameObject dayRoot = FindSceneObject("Day_Lighting");
        GameObject nightRoot = FindSceneObject("Night_Lighting");
        Light daySun = FindLight(dayRoot);
        Light moonLight = FindLight(nightRoot);
        CreatePorchLanterns(garden.transform, darkMetal, lanternGlow);
        CabinInteriorTool.Apply(scene);

        GameObject lightingRoot = FindSceneObject("Lighting");
        if (lightingRoot != null)
        {
            CabinLightingController controller = lightingRoot.GetComponent<CabinLightingController>();
            if (controller == null)
                controller = Undo.AddComponent<CabinLightingController>(lightingRoot);

            Volume volume = CreateGlobalVolume();
            SetObjectReference(controller, "dayLighting", dayRoot);
            SetObjectReference(controller, "nightLighting", nightRoot);
            SetObjectReference(controller, "daySun", daySun);
            SetObjectReference(controller, "moonLight", moonLight);
            SetObjectReference(controller, "postProcessingVolume", volume);
            SetFloat(controller, "dayAmbientIntensity", 1.15f);
            SetFloat(controller, "nightAmbientIntensity", 0.8f);
            SetBool(controller, "startAtNight", false);
            if (dayRoot != null) dayRoot.SetActive(true);
            if (nightRoot != null) nightRoot.SetActive(false);
        }

        Camera camera = Camera.main;
        if (camera != null)
        {
            UniversalAdditionalCameraData cameraData = camera.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = Undo.AddComponent<UniversalAdditionalCameraData>(camera.gameObject);
            cameraData.renderPostProcessing = true;
            cameraData.volumeLayerMask = ~0;
            EditorUtility.SetDirty(cameraData);
        }

        CreateHud(camera);
        CreateCameraShots();
        TunePlayer();
        ConfigureEditorLighting(daySun, moonLight);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorPrefs.SetBool(AppliedPreference, true);
        Debug.Log("Cabin scene polish applied. Use WASD and the mouse to explore, Space to jump, E or left click to interact, N to change lighting, and P to toggle post-processing.");
        if (showDialog)
            EditorUtility.DisplayDialog("Cabin Scene Polish",
                "Scene polish applied. Use WASD and the mouse to explore, Space to jump, E or left click to interact, N to change lighting, and P to toggle post-processing.", "OK");
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static Material CreateLitMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = GeneratedFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        else if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);
        if (name == "M_Cabin_PathStone" || name == "M_Cabin_HoneyWood" || name == "M_Cabin_WarmWood")
        {
            Texture2D texture = CreateSurfaceTexture(name, name == "M_Cabin_PathStone");
            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", new Vector2(2f, 2f));
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D CreateSurfaceTexture(string name, bool stone)
    {
        string path = GeneratedFolder + "/" + name + "_Albedo.png";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;
        const int size = 128;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            float grain = stone
                ? Mathf.PerlinNoise(x * .075f + 11f, y * .075f + 9f)
                : Mathf.PerlinNoise(x * .025f + 3f, y * .19f + 7f);
            float seam = stone && (x % 64 < 3 || y % 64 < 3) ? .22f : 0f;
            float shade = Mathf.Clamp01(.68f + grain * .34f - seam);
            image.SetPixel(x, y, new Color(shade, shade, shade, 1f));
        }
        image.Apply();
        File.WriteAllBytes(path, image.EncodeToPNG());
        Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Texture2D CreateRoofTexture()
    {
        const string path = GeneratedFolder + "/Cabin_Roof_Shingles.png";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;

        const int size = 128;
        const int tile = 32;
        Texture2D image = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int row = y / tile;
            int localX = (x + (row % 2) * (tile / 2)) % tile;
            bool seam = (y % tile) < 3 || localX < 2;
            float noise = Mathf.PerlinNoise(x * 0.095f + 8f, y * 0.11f + 19f);
            float shade = seam ? 0.28f : 0.56f + noise * 0.34f;
            image.SetPixel(x, y, new Color(shade, shade, shade, 1f));
        }
        image.Apply();
        File.WriteAllBytes(path, image.EncodeToPNG());
        Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void ApplyRoofMaterial(Material material)
    {
        GameObject architecture = FindSceneObject("Architecture");
        if (architecture == null || material == null) return;
        foreach (Transform item in architecture.GetComponentsInChildren<Transform>(true))
        {
            if (!item.name.StartsWith("rooftop_")) continue;
            foreach (Renderer renderer in item.GetComponents<Renderer>())
            {
                SerializedObject serializedRenderer = new SerializedObject(renderer);
                SerializedProperty materialSlots = serializedRenderer.FindProperty("m_Materials");
                if (materialSlots == null || !materialSlots.isArray || materialSlots.arraySize == 0)
                    continue;

                Undo.RecordObject(renderer, "Apply cabin roof material");
                materialSlots.GetArrayElementAtIndex(0).objectReferenceValue = material;
                serializedRenderer.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                EditorUtility.SetDirty(renderer);
            }
        }
    }

    private static Texture2D CreateNormalMap(string name, int seed, float strength)
    {
        string path = GeneratedFolder + "/" + name + ".png";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null)
            return existing;

        const int size = 64;
        Texture2D pixels = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
        Color[] colors = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float left = Mathf.PerlinNoise((x - 1 + seed) * 0.12f, (y + seed) * 0.12f);
                float right = Mathf.PerlinNoise((x + 1 + seed) * 0.12f, (y + seed) * 0.12f);
                float down = Mathf.PerlinNoise((x + seed) * 0.12f, (y - 1 + seed) * 0.12f);
                float up = Mathf.PerlinNoise((x + seed) * 0.12f, (y + 1 + seed) * 0.12f);
                Vector3 normal = new Vector3((left - right) * strength, (down - up) * strength, 1f).normalized;
                colors[y * size + x] = new Color(normal.x * 0.5f + 0.5f,
                    normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, 1f);
            }
        }
        pixels.SetPixels(colors);
        pixels.Apply();
        File.WriteAllBytes(path, pixels.EncodeToPNG());
        Object.DestroyImmediate(pixels);
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.NormalMap;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void SetNormalMap(Material material, Texture2D normal, float scale)
    {
        if (normal == null)
            return;
        material.SetTexture("_BumpMap", normal);
        material.SetFloat("_BumpScale", scale);
        material.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(material);
    }

    private static void CreateWalkway(Transform parent, Material stone, Material accent)
    {
        for (int i = 0; i < 10; i++)
        {
            float z = -3.0f - i * 0.84f;
            float x = (i % 2 == 0 ? -0.035f : 0.035f);
            GameObject slab = CreatePrimitive("Walkway Stone " + (i + 1).ToString("00"),
                PrimitiveType.Cube, parent, new Vector3(x, -0.025f, z),
                new Vector3(2.5f, 0.13f, 0.76f), stone, true);
            slab.transform.localRotation = Quaternion.Euler(0f, i % 2 == 0 ? -0.8f : 0.8f, 0f);
        }

        for (int i = 0; i < 2; i++)
        {
            float z = -1.9f - i * 0.7f;
            CreatePrimitive("Entry Step " + (i + 1), PrimitiveType.Cube, parent,
                new Vector3(0f, -0.055f, z), new Vector3(3.1f - i * 0.25f, 0.16f, 0.42f),
                accent, true);
        }
    }

    private static void CreatePlanter(Transform parent, Material wood, Material green,
        Material greenLight, Material flower, float x)
    {
        GameObject box = CreatePrimitive("Front Flower Planter", PrimitiveType.Cube, parent,
            new Vector3(x, 0.13f, -2.65f), new Vector3(1.75f, 0.42f, 0.62f), wood, true);
        CreatePrimitive("Planter Soil", PrimitiveType.Cube, box.transform,
            new Vector3(0f, 0.51f, 0f), new Vector3(0.88f, 0.08f, 0.82f),
            CreateLitMaterial("M_Cabin_PlanterSoil", new Color(0.12f, 0.085f, 0.055f), 0f, 0.05f), false);

        for (int i = 0; i < 5; i++)
        {
            float localX = -0.68f + i * 0.34f;
            float localZ = (i % 2 == 0 ? -0.12f : 0.12f);
            CreatePrimitive("Leaf Cluster", PrimitiveType.Sphere, box.transform,
                new Vector3(localX, 0.79f, localZ), new Vector3(0.46f, 0.48f, 0.48f),
                i % 2 == 0 ? green : greenLight, false);
            if (i % 2 == 0)
                CreatePrimitive("Planter Flower", PrimitiveType.Sphere, box.transform,
                    new Vector3(localX, 1.02f, localZ - 0.06f), new Vector3(0.16f, 0.16f, 0.16f),
                    flower, false);
        }
    }

    private static void CreateFence(Transform parent, Material wood, float x)
    {
        float side = Mathf.Sign(x);
        for (int i = 0; i < 6; i++)
        {
            float z = -4f - i * 1.75f;
            CreatePrimitive("Fence Post", PrimitiveType.Cube, parent,
                new Vector3(x, 0.58f, z), new Vector3(0.18f, 1.16f, 0.18f), wood, true);
            if (i < 5)
            {
                CreatePrimitive("Fence Rail", PrimitiveType.Cube, parent,
                    new Vector3(x, 0.44f, z - 0.88f), new Vector3(0.12f, 0.12f, 1.76f), wood, true);
                CreatePrimitive("Fence Rail", PrimitiveType.Cube, parent,
                    new Vector3(x, 0.88f, z - 0.88f), new Vector3(0.12f, 0.12f, 1.76f), wood, true);
            }
        }
    }

    private static void CreateTree(Transform parent, Material trunk, Material darkGreen,
        Material lightGreen, float x, float z, int variation)
    {
        float height = 3.2f + (variation % 2) * 0.5f;
        CreatePrimitive("Pine Trunk", PrimitiveType.Cylinder, parent,
            new Vector3(x, height * 0.48f, z), new Vector3(0.34f, height * 0.5f, 0.34f), trunk, true);
        CreatePrimitive("Pine Canopy Lower", PrimitiveType.Sphere, parent,
            new Vector3(x, height + 0.1f, z), new Vector3(2.8f, 2.5f, 2.8f), darkGreen, false);
        CreatePrimitive("Pine Canopy Upper", PrimitiveType.Sphere, parent,
            new Vector3(x + (variation % 2 == 0 ? 0.22f : -0.22f), height + 1.15f, z + 0.1f),
            new Vector3(2.15f, 2.25f, 2.15f), lightGreen, false);
    }

    private static void CreateWelcomeSign(Transform parent, Material darkWood, Material honeyWood)
    {
        float x = -4.6f;
        float z = -3.6f;
        CreatePrimitive("Welcome Sign Post", PrimitiveType.Cube, parent,
            new Vector3(x, 0.88f, z), new Vector3(0.16f, 1.76f, 0.16f), darkWood, true);
        CreatePrimitive("Welcome Sign Board", PrimitiveType.Cube, parent,
            new Vector3(x, 1.58f, z), new Vector3(1.62f, 0.66f, 0.18f), honeyWood, true);

        GameObject textObject = new GameObject("Welcome Sign Text", typeof(TextMesh));
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = new Vector3(x, 1.58f, z - 0.105f);
        textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        // The sign faces the approach from -Z. A negative X scale compensates
        // for the 180-degree turn so the letters read normally from that side.
        textObject.transform.localScale = new Vector3(-0.048f, 0.048f, 0.048f);
        TextMesh text = textObject.GetComponent<TextMesh>();
        text.text = "PINEHAVEN";
        text.fontSize = 64;
        text.characterSize = 0.82f;
        text.fontStyle = FontStyle.Bold;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.24f, 0.13f, 0.07f);
        text.GetComponent<MeshRenderer>().sortingOrder = 1;
    }

    private static void CreateGardenAccents(Transform parent, Material wood, Material honeyWood,
        Material foliage, Material foliageLight, Material flower, Material stone, Material metal)
    {
        // A small mailbox and bench add human scale while keeping the front path open.
        CreatePrimitive("Mailbox Post", PrimitiveType.Cube, parent,
            new Vector3(-6.05f, 0.62f, -3.35f), new Vector3(0.13f, 1.24f, 0.13f), wood, true);
        CreatePrimitive("Pinehaven Mailbox", PrimitiveType.Cube, parent,
            new Vector3(-6.05f, 1.24f, -3.35f), new Vector3(0.66f, 0.4f, 0.46f), metal, true);
        CreatePrimitive("Mailbox Lid", PrimitiveType.Cube, parent,
            new Vector3(-6.05f, 1.46f, -3.35f), new Vector3(0.72f, 0.07f, 0.5f), honeyWood, false);
        CreatePrimitive("Mailbox Flag", PrimitiveType.Cube, parent,
            new Vector3(-5.69f, 1.32f, -3.35f), new Vector3(0.045f, 0.35f, 0.045f), flower, false);

        CreatePrimitive("Garden Bench Seat", PrimitiveType.Cube, parent,
            new Vector3(5.75f, 0.62f, -4.45f), new Vector3(1.55f, 0.13f, 0.48f), honeyWood, true);
        CreatePrimitive("Garden Bench Back", PrimitiveType.Cube, parent,
            new Vector3(5.75f, 1.02f, -4.66f), new Vector3(1.55f, 0.68f, 0.12f), wood, true);
        foreach (float x in new[] { 5.15f, 6.35f })
        {
            CreatePrimitive("Garden Bench Leg", PrimitiveType.Cube, parent,
                new Vector3(x, 0.31f, -4.45f), new Vector3(0.11f, 0.62f, 0.11f), metal, true);
            CreatePrimitive("Garden Bench Arm", PrimitiveType.Cube, parent,
                new Vector3(x, 0.82f, -4.45f), new Vector3(0.11f, 0.11f, 0.5f), honeyWood, false);
        }

        // Low planting groups fill the lawn edges; they stay clear of the approach stones.
        Vector3[] beds =
        {
            new Vector3(-2.35f, 0f, -5.75f), new Vector3(2.35f, 0f, -5.75f),
            new Vector3(-6.35f, 0f, -7.2f), new Vector3(6.45f, 0f, -7.5f),
            new Vector3(-6.2f, 0f, -10.1f), new Vector3(6.3f, 0f, -10.4f)
        };
        for (int i = 0; i < beds.Length; i++)
        {
            Vector3 bed = beds[i];
            for (int j = 0; j < 3; j++)
            {
                float offset = (j - 1) * 0.32f;
                Material leafMaterial = (i + j) % 2 == 0 ? foliage : foliageLight;
                CreatePrimitive("Garden Shrub", PrimitiveType.Sphere, parent,
                    bed + new Vector3(offset, 0.24f + (j == 1 ? 0.06f : 0f), 0f),
                    new Vector3(0.58f, 0.48f, 0.58f), leafMaterial, false);
                if (j != 1)
                    CreatePrimitive("Garden Flower", PrimitiveType.Sphere, parent,
                        bed + new Vector3(offset, 0.49f, -0.08f), new Vector3(0.13f, 0.13f, 0.13f),
                        flower, false);
            }
        }

        // Small irregular stones tie the planting groups into the existing path material.
        foreach (Vector3 position in new[]
        {
            new Vector3(-2.2f, 0.015f, -7.0f), new Vector3(2.15f, 0.015f, -7.45f),
            new Vector3(-5.3f, 0.015f, -8.75f), new Vector3(5.45f, 0.015f, -9.1f)
        })
        {
            GameObject gardenStone = CreatePrimitive("Garden Fieldstone", PrimitiveType.Sphere, parent,
                position, new Vector3(0.54f, 0.28f, 0.4f), stone, false);
            gardenStone.transform.localRotation = Quaternion.Euler(0f, 18f, 8f);
        }
    }

    private static void CreatePorchLanterns(Transform parent, Material metal, Material glow)
    {
        if (parent == null)
            return;

        Transform oldLanterns = FindSceneObject("Porch Lanterns")?.transform;
        if (oldLanterns != null)
            Undo.DestroyObjectImmediate(oldLanterns.gameObject);

        // Earlier versions placed the lantern pieces directly under Night_Lighting.
        // Remove only those generated pieces before building the reusable group.
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            if (child.name.StartsWith("Porch Lantern ") || child.name == "Warm Porch Light")
                Undo.DestroyObjectImmediate(child.gameObject);
        }

        GameObject lanterns = new GameObject("Porch Lanterns");
        lanterns.transform.SetParent(parent, false);

        GameObject template = new GameObject("Porch Lantern");
        CreateLantern(template.transform, metal, glow, 0f);
        string prefabPath = GeneratedFolder + "/Porch_Lantern.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(template, prefabPath);
        Object.DestroyImmediate(template);
        if (prefab == null)
            return;

        foreach (float x in new[] { -4.05f, 4.05f })
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.SetParent(lanterns.transform, false);
            instance.transform.localPosition = new Vector3(x, 0f, 0f);
        }
    }

    private static void CreateLantern(Transform parent, Material metal, Material glow, float x)
    {
        CreatePrimitive("Porch Lantern Bracket", PrimitiveType.Cube, parent,
            new Vector3(x, 2.45f, -1.78f), new Vector3(0.62f, 0.08f, 0.1f), metal, false);
        CreatePrimitive("Porch Lantern Frame", PrimitiveType.Cube, parent,
            new Vector3(x, 2.17f, -1.84f), new Vector3(0.34f, 0.46f, 0.3f), metal, false);
        CreatePrimitive("Porch Lantern Glass", PrimitiveType.Cube, parent,
            new Vector3(x, 2.17f, -2.01f), new Vector3(0.20f, 0.30f, 0.12f), glow, false);
        CreatePrimitive("Porch Lantern Cap", PrimitiveType.Cube, parent,
            new Vector3(x, 2.43f, -1.84f), new Vector3(0.42f, 0.08f, 0.38f), metal, false);

        GameObject lightObject = new GameObject("Warm Porch Light");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = new Vector3(x, 2.16f, -2.05f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.63f, 0.34f);
        light.intensity = 5f;
        light.range = 11.5f;
        light.shadows = LightShadows.Soft;
    }

    private static Volume CreateGlobalVolume()
    {
        GameObject volumeObject = FindSceneObject("PostProcessing");
        if (volumeObject == null)
            volumeObject = new GameObject("PostProcessing");

        Volume volume = volumeObject.GetComponent<Volume>();
        if (volume == null)
            volume = Undo.AddComponent<Volume>(volumeObject);

        string profilePath = GeneratedFolder + "/Cabin_Post_Profile.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Cabin Post Profile";
            AssetDatabase.CreateAsset(profile, profilePath);
        }

        Bloom bloom = GetOrAdd<Bloom>(profile);
        bloom.active = true;
        bloom.intensity.overrideState = true;
        bloom.intensity.value = 0.55f;
        bloom.threshold.overrideState = true;
        bloom.threshold.value = 1.15f;
        bloom.scatter.overrideState = true;
        bloom.scatter.value = 0.58f;

        ColorAdjustments color = GetOrAdd<ColorAdjustments>(profile);
        color.active = true;
        color.postExposure.overrideState = true;
        color.postExposure.value = 0.1f;
        color.contrast.overrideState = true;
        color.contrast.value = 8f;
        color.saturation.overrideState = true;
        color.saturation.value = -4f;

        Tonemapping tonemapping = GetOrAdd<Tonemapping>(profile);
        tonemapping.active = true;
        tonemapping.mode.overrideState = true;
        tonemapping.mode.value = TonemappingMode.ACES;

        Vignette vignette = GetOrAdd<Vignette>(profile);
        vignette.active = true;
        vignette.intensity.overrideState = true;
        vignette.intensity.value = 0.12f;
        vignette.smoothness.overrideState = true;
        vignette.smoothness.value = 0.35f;

        // Prepared for a close-up still shot. Keep walking/interactions sharp.
        DepthOfField depthOfField = GetOrAdd<DepthOfField>(profile);
        depthOfField.active = false;
        depthOfField.mode.overrideState = true;
        depthOfField.mode.value = DepthOfFieldMode.Gaussian;
        depthOfField.gaussianStart.overrideState = true;
        depthOfField.gaussianStart.value = 2f;
        depthOfField.gaussianEnd.overrideState = true;
        depthOfField.gaussianEnd.value = 12f;

        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;
        volume.enabled = true;
        EditorUtility.SetDirty(profile);
        EditorUtility.SetDirty(volume);
        return volume;
    }

    private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet(out T component) && component != null && AssetDatabase.IsSubAsset(component))
            return component;

        // Runtime-only components serialize as fileID 0 and vanish on reload.
        profile.components.RemoveAll(item => item == null ||
            (item is T && !AssetDatabase.IsSubAsset(item)));
        component = ScriptableObject.CreateInstance<T>();
        component.name = typeof(T).Name;
        component.active = true;
        component.hideFlags = HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(component, profile);
        profile.components.Add(component);
        EditorUtility.SetDirty(component);
        return component;
    }

    private static void CreateHud(Camera camera)
    {
        GameObject canvasObject = new GameObject("Cabin HUD",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CabinInteractionHUD));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;
        canvas.pixelPerfect = true;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject panelObject = new GameObject("Control Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.zero;
        panelRect.pivot = Vector2.zero;
        panelRect.anchoredPosition = new Vector2(20f, 18f);
        panelRect.sizeDelta = new Vector2(400f, 142f);
        panelObject.GetComponent<Image>().color = new Color(0.055f, 0.075f, 0.065f, 0.88f);

        Text title = CreateText("Title", panelObject.transform, font, 19, FontStyle.Bold,
            new Color(0.96f, 0.82f, 0.59f), TextAnchor.UpperLeft,
            new Vector2(14f, -10f), new Vector2(372f, 28f));
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(0f, 1f);
        title.rectTransform.pivot = new Vector2(0f, 1f);
        title.text = "PINEHAVEN CABIN";

        Text controls = CreateText("Controls", panelObject.transform, font, 18, FontStyle.Bold,
            new Color(0.93f, 0.94f, 0.89f), TextAnchor.UpperLeft,
            new Vector2(14f, -42f), new Vector2(372f, 88f));
        controls.rectTransform.anchorMin = new Vector2(0f, 1f);
        controls.rectTransform.anchorMax = new Vector2(0f, 1f);
        controls.rectTransform.pivot = new Vector2(0f, 1f);
        controls.text = "WASD to move   Mouse to look\nSpace to jump   E or click to interact\nN changes the time   P toggles post FX\nEsc releases the cursor";

        Text mode = CreateText("Lighting Status", canvasObject.transform, font, 18, FontStyle.Bold,
            new Color(0.96f, 0.86f, 0.68f), TextAnchor.MiddleRight,
            new Vector2(-22f, -18f), new Vector2(360f, 30f));
        RectTransform modeRect = mode.rectTransform;
        modeRect.anchorMin = new Vector2(1f, 1f);
        modeRect.anchorMax = new Vector2(1f, 1f);
        modeRect.pivot = new Vector2(1f, 1f);

        Text prompt = CreateText("Interaction Prompt", canvasObject.transform, font, 20, FontStyle.Bold,
            Color.white, TextAnchor.MiddleCenter, new Vector2(0f, -48f), new Vector2(560f, 36f));
        RectTransform promptRect = prompt.rectTransform;
        promptRect.anchorMin = new Vector2(0.5f, 0.5f);
        promptRect.anchorMax = new Vector2(0.5f, 0.5f);
        promptRect.pivot = new Vector2(0.5f, 0.5f);

        GameObject reticleObject = new GameObject("Reticle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        reticleObject.transform.SetParent(canvasObject.transform, false);
        RectTransform reticleRect = reticleObject.GetComponent<RectTransform>();
        reticleRect.anchorMin = new Vector2(0.5f, 0.5f);
        reticleRect.anchorMax = new Vector2(0.5f, 0.5f);
        reticleRect.pivot = new Vector2(0.5f, 0.5f);
        reticleRect.sizeDelta = new Vector2(6f, 6f);
        reticleObject.GetComponent<Image>().color = new Color(1f, 0.91f, 0.72f, 0.95f);

        CabinInteractionHUD hud = canvasObject.GetComponent<CabinInteractionHUD>();
        SerializedObject serialized = new SerializedObject(hud);
        serialized.FindProperty("playerCamera").objectReferenceValue = camera;
        serialized.FindProperty("lightingController").objectReferenceValue = FindSceneObject("Lighting")?.GetComponent<CabinLightingController>();
        serialized.FindProperty("interactionPrompt").objectReferenceValue = prompt;
        serialized.FindProperty("modeLabel").objectReferenceValue = mode;
        serialized.FindProperty("reticle").objectReferenceValue = reticleObject;
        serialized.FindProperty("interactionRange").floatValue = 3.2f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateCameraShots()
    {
        GameObject oldShots = FindSceneObject("Camera Shots");
        if (oldShots != null)
            Undo.DestroyObjectImmediate(oldShots);

        GameObject shots = new GameObject("Camera Shots");
        AddShot(shots.transform, "Front Approach", new Vector3(0f, 2.3f, -10.5f), new Vector3(0f, 2.0f, 0f));
        AddShot(shots.transform, "Garden Angle", new Vector3(-8f, 3.1f, -9f), new Vector3(0f, 1.8f, 0f));
        AddShot(shots.transform, "Porch Detail", new Vector3(4.8f, 2.6f, -5.4f), new Vector3(0f, 2.0f, -0.5f));
    }

    private static void AddShot(Transform parent, string name, Vector3 position, Vector3 target)
    {
        GameObject shot = new GameObject(name, typeof(Camera));
        shot.transform.SetParent(parent, false);
        shot.transform.position = position;
        shot.transform.rotation = Quaternion.LookRotation(target - position);
        Camera camera = shot.GetComponent<Camera>();
        camera.fieldOfView = 58f;
        camera.enabled = false;
        UniversalAdditionalCameraData data = shot.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.volumeLayerMask = ~0;
    }

    private static Text CreateText(string name, Transform parent, Font font, int size, FontStyle style,
        Color color, TextAnchor alignment, Vector2 position, Vector2 dimensions)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent,
        Vector3 position, Vector3 scale, Material material, bool keepCollider)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = position;
        instance.transform.localScale = scale;
        Renderer renderer = instance.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;
        if (!keepCollider)
        {
            Collider collider = instance.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);
        }
        return instance;
    }

    private static Light FindLight(GameObject root)
    {
        return root != null ? root.GetComponentInChildren<Light>(true) : null;
    }

    private static void TunePlayer()
    {
        GameObject player = FindSceneObject("Player");
        if (player == null)
            return;

        // Fixed gameplay start anchor; do not change during background or lighting edits.
        player.transform.localPosition = new Vector3(0f, 0.9f, -6.2f);
        player.transform.localRotation = Quaternion.identity;

        Camera camera = player.GetComponentInChildren<Camera>(true);
        if (camera != null)
        {
            camera.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            CharacterController duplicateController = camera.GetComponent<CharacterController>();
            if (duplicateController != null)
                Undo.DestroyObjectImmediate(duplicateController);
        }

        FirstPersonController controller = player.GetComponent<FirstPersonController>();
        if (controller == null)
            return;

        SerializedObject serialized = new SerializedObject(controller);
        serialized.FindProperty("moveSpeed").floatValue = 6f;
        serialized.FindProperty("mouseSensitivity").floatValue = 0.12f;
        serialized.FindProperty("interactDistance").floatValue = 3.2f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject FindSceneObject(string objectName)
    {
        Scene scene = SceneManager.GetActiveScene();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == objectName)
                    return child.gameObject;
            }
        }
        return null;
    }

    private static void ConfigureEditorLighting(Light daySun, Light moonLight)
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.57f, 0.69f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.55f, 0.52f, 0.43f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.25f, 0.18f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.60f, 0.69f, 0.72f);
        RenderSettings.fogStartDistance = 80f;
        RenderSettings.fogEndDistance = 430f;

        if (daySun != null)
        {
            daySun.color = new Color(1f, 0.96f, 0.88f);
            daySun.transform.rotation = Quaternion.Euler(48f, 36f, 0f);
            daySun.intensity = 1.25f;
            daySun.shadows = LightShadows.Soft;
            EditorUtility.SetDirty(daySun);
        }
        if (moonLight != null)
        {
            moonLight.color = new Color(1f, 0.66f, 0.43f);
            moonLight.transform.rotation = Quaternion.Euler(10f, 36f, 0f);
            moonLight.intensity = 0.65f;
            moonLight.shadows = LightShadows.Soft;
            EditorUtility.SetDirty(moonLight);
        }
    }

    private static void SetObjectReference(Object target, string propertyName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(propertyName).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloat(Object target, string propertyName, float value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(propertyName).floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetBool(Object target, string propertyName, bool value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(propertyName).boolValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
