using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class GardenSceneTool
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string RootName = "Interactive Fountain Garden";
    private const string VersionMarker = "Fountain Garden Build 1";
    private const string GeneratedFolder = "Assets/Art/Generated/Garden";
    private const string BuildRequestPath = "Assets/Editor/GardenBuildOnce.trigger";
    private const string SmallPlantPrefabPath = "Assets/CleanCozyHousePack/Prefabs_NoOutline/Props/plant_small.prefab";
    private const string LargePlantPrefabPath = "Assets/CleanCozyHousePack/Prefabs_NoOutline/Props/plant_big.prefab";
    private const string ParkBenchModelPath = "Assets/ExternalAssets/Models/QuaterniusGardenBench/Bench.fbx";
    private static readonly Vector3 GardenCenter = new Vector3(-29f, 0f, -29f);

    [InitializeOnLoadMethod]
    private static void RegisterOneShotBuildRequest()
    {
        EditorApplication.delayCall += TryBuildRequestedGarden;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += TryBuildRequestedGarden;
        };
    }

    private static void TryBuildRequestedGarden()
    {
        if (!System.IO.File.Exists(BuildRequestPath) || EditorApplication.isPlayingOrWillChangePlaymode ||
            EditorApplication.isCompiling)
            return;

        if (SceneManager.GetActiveScene().path != ScenePath)
        {
            Debug.LogWarning("The one-shot garden request is waiting for Cabin_Main to be active.");
            return;
        }

        AssetDatabase.DeleteAsset(BuildRequestPath);
        Build();
    }

    [MenuItem("Cabin/Build Interactive Fountain Garden")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Open Cabin_Main in Edit Mode before building the fountain garden.");
            return;
        }

        EnsureFolder("Assets/Art");
        EnsureFolder("Assets/Art/Generated");
        EnsureFolder(GeneratedFolder);

        Material pathStone = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_PathStone.mat",
            new Color(0.43f, 0.42f, 0.36f));
        Material warmWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat",
            new Color(0.28f, 0.16f, 0.09f));
        Material honeyWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_HoneyWood.mat",
            new Color(0.57f, 0.35f, 0.17f));
        Material grass = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_Grass.mat",
            new Color(0.28f, 0.38f, 0.23f));
        Material metal = CreateMaterial("M_Garden_DarkMetal", new Color(0.16f, 0.2f, 0.17f), 0.7f, 0.56f);
        Material soil = CreateMaterial("M_Garden_RichSoil", new Color(0.19f, 0.12f, 0.07f), 0f, 0.12f);
        Material leafDark = CreateMaterial("M_Garden_LeafDark", new Color(0.16f, 0.34f, 0.17f), 0f, 0.2f);
        Material leafLight = CreateMaterial("M_Garden_LeafLight", new Color(0.34f, 0.55f, 0.23f), 0f, 0.2f);
        Material petalRose = CreateMaterial("M_Garden_PetalRose", new Color(0.9f, 0.34f, 0.43f), 0f, 0.28f);
        Material petalLilac = CreateMaterial("M_Garden_PetalLilac", new Color(0.64f, 0.47f, 0.83f), 0f, 0.28f);
        Material petalCream = CreateMaterial("M_Garden_PetalCream", new Color(0.94f, 0.82f, 0.6f), 0f, 0.3f);
        Material petalGold = CreateMaterial("M_Garden_PetalGold", new Color(0.97f, 0.69f, 0.2f), 0f, 0.3f);
        Material flowerCenter = CreateMaterial("M_Garden_FlowerCenter", new Color(0.95f, 0.69f, 0.24f), 0f, 0.22f);
        Material water = CreateMaterial("M_Garden_FountainWater", new Color(0.77f, 0.9f, 0.92f, 0.72f),
            0.04f, 0.94f, true);
        ConfigureFountainWaterMaterial(water);
        Material waterParticles = CreateParticleMaterial("M_Garden_WaterParticles", new Color(0.7f, 0.91f, 0.94f, 0.82f));
        Material lanternGlow = CreateMaterial("M_Garden_LanternGlow", new Color(1f, 0.61f, 0.27f), 0f, 0.2f);
        ConfigureEmission(lanternGlow, new Color(1f, 0.34f, 0.08f) * 0.8f);
        Material butterflyPink = CreateMaterial("M_Garden_ButterflyPink", new Color(0.94f, 0.39f, 0.6f), 0f, 0.24f);
        Material butterflyBlue = CreateMaterial("M_Garden_ButterflyBlue", new Color(0.32f, 0.69f, 0.86f), 0f, 0.24f);
        Material butterflyGold = CreateMaterial("M_Garden_ButterflyGold", new Color(0.96f, 0.71f, 0.25f), 0f, 0.24f);
        Material butterflyViolet = CreateMaterial("M_Garden_ButterflyViolet", new Color(0.68f, 0.48f, 0.91f), 0f, 0.24f);
        Material butterflyMint = CreateMaterial("M_Garden_ButterflyMint", new Color(0.4f, 0.78f, 0.63f), 0f, 0.24f);
        Material butterflyBody = CreateMaterial("M_Garden_ButterflyBody", new Color(0.18f, 0.2f, 0.17f), 0.08f, 0.3f);
        Material fireflyGlow = CreateMaterial("M_Garden_FireflyGlow", new Color(0.72f, 0.94f, 0.31f), 0f, 0.2f);
        ConfigureEmission(fireflyGlow, new Color(0.55f, 1f, 0.12f) * 2.1f);
        Material[] petalMaterials = { petalRose, petalLilac, petalCream, petalGold };
        Material[] butterflyMaterials = { butterflyPink, butterflyBlue, butterflyGold, butterflyViolet, butterflyMint };

        GameObject previousRoot = GameObject.Find(RootName);
        if (previousRoot != null)
            Object.DestroyImmediate(previousRoot);

        Transform root = new GameObject(RootName).transform;
        SceneManager.MoveGameObjectToScene(root.gameObject, scene);
        root.position = GardenCenter;
        new GameObject(VersionMarker).transform.SetParent(root, false);

        BuildGardenGround(root, grass, pathStone, honeyWood);
        BuildFenceAndEntry(root, warmWood, honeyWood, metal);
        BuildFlowerBeds(root, warmWood, honeyWood, soil, leafDark, leafLight,
            petalMaterials, flowerCenter, scene);
        BuildOuterFlowerBeds(root, warmWood, honeyWood, soil, leafDark, leafLight,
            petalMaterials, flowerCenter);
        BuildSecondaryPaths(root, pathStone);
        BuildExternalPlants(root, scene);
        BuildBenches(root, warmWood, honeyWood, metal, scene);
        BuildPicnicNook(root, warmWood, honeyWood, metal, leafDark, leafLight,
            petalMaterials, flowerCenter);
        BuildSwingSet(root, warmWood, honeyWood, metal);
        GardenFountainInteractable fountain = BuildFountain(root, pathStone, honeyWood,
            metal, water, waterParticles);
        BuildGardenEntranceSign(root, warmWood, honeyWood);
        BuildGardenButterflies(root, butterflyMaterials, butterflyBody);
        GameObject nightFireflies = BuildGardenFireflies(root, fireflyGlow);
        BuildLanterns(root, metal, honeyWood, lanternGlow, nightFireflies);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Expanded interactive fountain garden saved. Other scene object positions were left unchanged.");
    }

    private static void BuildGardenGround(Transform root, Material grass, Material stone, Material honeyWood)
    {
        GameObject lawn = CreateShape("Rounded garden lawn", PrimitiveType.Cylinder, root,
            new Vector3(-2.25f, -0.045f, -2.5f), new Vector3(18.4f, 0.045f, 16.1f), grass, false);
        AddStaticMeshCollider(lawn);

        GameObject plaza = CreateShape("Fountain stone plaza", PrimitiveType.Cylinder, root,
            new Vector3(0f, 0.035f, -0.05f), new Vector3(6.9f, 0.035f, 6.9f), stone, false);
        AddStaticMeshCollider(plaza);

        float[] pathZ = { 6.1f, 5.25f, 4.4f, 3.55f };
        for (int i = 0; i < pathZ.Length; i++)
        {
            float offsetX = (i % 2 == 0 ? -0.12f : 0.12f);
            CreateShape("Garden entry stepping stone " + (i + 1).ToString("00"), PrimitiveType.Cube,
                root, new Vector3(offsetX, 0.075f, pathZ[i]), new Vector3(1.55f, 0.12f, 0.62f), stone, true,
                Quaternion.Euler(0f, (i % 2 == 0 ? -2f : 2f), 0f));
        }

        for (int i = 0; i < 12; i++)
        {
            float angle = i * Mathf.PI * 2f / 12f;
            Vector3 position = new Vector3(Mathf.Cos(angle) * 3.55f, 0.07f, Mathf.Sin(angle) * 3.55f);
            CreateShape("Plaza edge cobble " + (i + 1).ToString("00"), PrimitiveType.Sphere,
                root, position, new Vector3(0.3f, 0.1f, 0.24f), honeyWood, false,
                Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f));
        }
    }

    private static void BuildFenceAndEntry(Transform root, Material wood, Material honey, Material metal)
    {
        const float westX = -11.4f;
        const float eastX = 6.9f;
        const float southZ = -10.55f;
        const float northZ = 5.55f;
        const float postHeight = 0.76f;
        const float gateHalfWidth = 1.85f;

        BuildFenceSide(root, wood, honey, westX, southZ, westX, northZ, true);
        BuildFenceSide(root, wood, honey, eastX, southZ, eastX, northZ, true);
        BuildFenceSide(root, wood, honey, westX, southZ, eastX, southZ, false);
        BuildFenceSide(root, wood, honey, westX, northZ, -gateHalfWidth, northZ, false);
        BuildFenceSide(root, wood, honey, gateHalfWidth, northZ, eastX, northZ, false);

        foreach (float x in new[] { -gateHalfWidth, gateHalfWidth })
        {
            CreateShape("Entry arch post", PrimitiveType.Cube, root,
                new Vector3(x, postHeight * 1.45f, northZ), new Vector3(0.22f, 2.2f, 0.22f), wood, true);
            CreateShape("Entry arch foot", PrimitiveType.Cube, root,
                new Vector3(x, 0.16f, northZ), new Vector3(0.38f, 0.2f, 0.38f), honey, true);
        }
        CreateShape("Trellis arch crossbeam", PrimitiveType.Cube, root,
            new Vector3(0f, 2.65f, northZ), new Vector3(4.05f, 0.2f, 0.24f), honey, true);
        for (int i = -2; i <= 2; i++)
        {
            CreateShape("Trellis top slat", PrimitiveType.Cube, root,
                new Vector3(i * 0.61f, 2.77f, northZ), new Vector3(0.12f, 0.1f, 1.15f), wood, false,
                Quaternion.Euler(0f, 0f, i % 2 == 0 ? 4f : -4f));
        }

        // A small brass plate adds a detail the player can aim at to control the garden lamps.
        GameObject switchPlate = CreateShape("Garden lantern switch", PrimitiveType.Cube, root,
            new Vector3(2.22f, 1.02f, northZ - 0.22f), new Vector3(0.3f, 0.42f, 0.12f), metal, true);
        CreateShape("Lantern switch rocker", PrimitiveType.Cube, switchPlate.transform,
            new Vector3(0f, 0f, 0.56f), new Vector3(0.12f, 0.19f, 0.06f), honey, false);
    }

    private static void BuildFenceSide(Transform root, Material wood, Material honey,
        float startX, float startZ, float endX, float endZ, bool vertical)
    {
        float length = Vector2.Distance(new Vector2(startX, startZ), new Vector2(endX, endZ));
        int count = Mathf.Max(2, Mathf.RoundToInt(length / 1.45f));
        Vector3 midpoint = new Vector3((startX + endX) * 0.5f, 0f, (startZ + endZ) * 0.5f);
        Vector3 railScale = vertical
            ? new Vector3(0.14f, 0.12f, length)
            : new Vector3(length, 0.12f, 0.14f);

        CreateShape("Garden fence top rail", PrimitiveType.Cube, root,
            midpoint + Vector3.up * 0.67f, railScale, honey, true);
        CreateShape("Garden fence lower rail", PrimitiveType.Cube, root,
            midpoint + Vector3.up * 0.28f, railScale, wood, true);

        for (int i = 0; i <= count; i++)
        {
            float t = i / (float)count;
            Vector3 position = Vector3.Lerp(new Vector3(startX, 0f, startZ),
                new Vector3(endX, 0f, endZ), t);
            CreateShape("Garden fence picket", PrimitiveType.Cube, root,
                position + Vector3.up * 0.47f, new Vector3(0.16f, 0.66f, 0.16f), wood, true);
        }
    }

    private static void BuildFlowerBeds(Transform root, Material wood, Material honey, Material soil,
        Material leafDark, Material leafLight, Material[] petals, Material center, Scene scene)
    {
        Vector3[] beds =
        {
            new Vector3(-4.45f, 0f, 2.55f), new Vector3(4.45f, 0f, 2.55f),
            new Vector3(-4.45f, 0f, -2.55f), new Vector3(4.45f, 0f, -2.55f)
        };

        for (int bedIndex = 0; bedIndex < beds.Length; bedIndex++)
        {
            Vector3 bed = beds[bedIndex];
            CreateShape("Raised flower bed timber frame", PrimitiveType.Cube, root,
                bed + new Vector3(0f, 0.19f, 0f), new Vector3(3.05f, 0.38f, 1.5f), wood, true);
            CreateShape("Raised flower bed honey trim", PrimitiveType.Cube, root,
                bed + new Vector3(0f, 0.39f, 0f), new Vector3(3.13f, 0.1f, 1.58f), honey, false);
            CreateShape("Flower bed rich soil", PrimitiveType.Cube, root,
                bed + new Vector3(0f, 0.43f, 0f), new Vector3(2.76f, 0.08f, 1.22f), soil, false);

            for (int i = 0; i < 5; i++)
            {
                float x = -1.02f + i * 0.51f;
                Vector3 flowerPosition = bed + new Vector3(x, 0.48f, (i % 2 == 0 ? -0.18f : 0.18f));
                BuildFlowerCluster(root, flowerPosition, 0.42f + (i % 3) * 0.06f,
                    leafDark, leafLight, petals[(i + bedIndex) % petals.Length], center, i * 0.61f + bedIndex);
            }
        }
    }

    private static void BuildOuterFlowerBeds(Transform root, Material wood, Material honey, Material soil,
        Material leafDark, Material leafLight, Material[] petals, Material center)
    {
        BuildOuterFlowerBed(root, new Vector3(-3.2f, 0f, -8.82f),
            new Vector3(4.35f, 0.4f, 1.28f), true, 6, wood, honey, soil,
            leafDark, leafLight, petals, center);
        BuildOuterFlowerBed(root, new Vector3(-10.05f, 0f, 0.55f),
            new Vector3(1.2f, 0.4f, 4.25f), false, 6, wood, honey, soil,
            leafDark, leafLight, petals, center);
    }

    private static void BuildOuterFlowerBed(Transform root, Vector3 centerPosition, Vector3 size,
        bool alongX, int flowerCount, Material wood, Material honey, Material soil,
        Material leafDark, Material leafLight, Material[] petals, Material flowerCenter)
    {
        CreateShape("Outer flower border timber frame", PrimitiveType.Cube, root,
            centerPosition + Vector3.up * 0.18f, size, wood, true);
        CreateShape("Outer flower border honey trim", PrimitiveType.Cube, root,
            centerPosition + Vector3.up * 0.4f,
            new Vector3(size.x + 0.1f, 0.08f, size.z + 0.1f), honey, false);
        CreateShape("Outer flower border rich soil", PrimitiveType.Cube, root,
            centerPosition + Vector3.up * 0.45f,
            new Vector3(Mathf.Max(0.25f, size.x - 0.32f), 0.06f,
                Mathf.Max(0.25f, size.z - 0.32f)), soil, false);

        float bedLength = alongX ? size.x : size.z;
        for (int i = 0; i < flowerCount; i++)
        {
            float along = Mathf.Lerp(-bedLength * 0.36f, bedLength * 0.36f,
                flowerCount > 1 ? i / (float)(flowerCount - 1) : 0.5f);
            Vector3 offset = alongX ? new Vector3(along, 0f, 0f) : new Vector3(0f, 0f, along);
            BuildFlowerCluster(root, centerPosition + offset + Vector3.up * 0.48f,
                0.46f + (i % 3) * 0.05f, leafDark, leafLight,
                petals[i % petals.Length], flowerCenter, i * 0.73f + bedLength);
        }
    }

    private static void BuildSecondaryPaths(Transform root, Material stone)
    {
        Vector3[] swingTrail =
        {
            new Vector3(-2.55f, 0f, -3.55f), new Vector3(-3.25f, 0f, -4.15f),
            new Vector3(-4.15f, 0f, -4.7f), new Vector3(-5.05f, 0f, -5.12f),
            new Vector3(-6f, 0f, -5.42f), new Vector3(-6.95f, 0f, -5.58f),
            new Vector3(-7.75f, 0f, -5.62f)
        };
        BuildSteppingPath(root, stone, swingTrail, "Swing garden trail");

        Vector3[] picnicTrail =
        {
            new Vector3(0.45f, 0f, -3.55f), new Vector3(0.78f, 0f, -4.35f),
            new Vector3(1.32f, 0f, -5.12f), new Vector3(1.95f, 0f, -5.85f),
            new Vector3(2.55f, 0f, -6.55f)
        };
        BuildSteppingPath(root, stone, picnicTrail, "Picnic garden trail");
    }

    private static void BuildSteppingPath(Transform root, Material stone, Vector3[] points, string pathName)
    {
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 direction = i < points.Length - 1 ? points[i + 1] - points[i] : points[i] - points[i - 1];
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            CreateShape(pathName + " stone " + (i + 1).ToString("00"), PrimitiveType.Cube, root,
                new Vector3(points[i].x, 0.075f, points[i].z), new Vector3(0.82f, 0.12f, 0.52f),
                stone, false, Quaternion.Euler(0f, yaw, 0f));
        }
    }

    private static void BuildFlowerCluster(Transform parent, Vector3 origin, float height,
        Material leafDark, Material leafLight, Material petal, Material center, float phase)
    {
        int stems = 3;
        for (int stemIndex = 0; stemIndex < stems; stemIndex++)
        {
            float spread = (stemIndex - 1) * 0.16f;
            Vector3 basePoint = origin + new Vector3(spread, 0f, Mathf.Sin(phase + stemIndex) * 0.11f);
            CreateShape("Flower stem", PrimitiveType.Cylinder, parent,
                basePoint + Vector3.up * (height * 0.47f), new Vector3(0.035f, height * 0.48f, 0.035f),
                leafDark, false);

            CreateShape("Flower leaf", PrimitiveType.Sphere, parent,
                basePoint + new Vector3(-0.12f, height * 0.34f, 0.02f), new Vector3(0.22f, 0.055f, 0.12f),
                stemIndex % 2 == 0 ? leafLight : leafDark, false,
                Quaternion.Euler(0f, 18f, -18f));
            CreateShape("Flower leaf", PrimitiveType.Sphere, parent,
                basePoint + new Vector3(0.11f, height * 0.24f, -0.03f), new Vector3(0.19f, 0.05f, 0.11f),
                leafDark, false, Quaternion.Euler(0f, -22f, 17f));

            Vector3 bloomCenter = basePoint + Vector3.up * height;
            for (int petalIndex = 0; petalIndex < 5; petalIndex++)
            {
                float angle = petalIndex * Mathf.PI * 2f / 5f;
                Vector3 petalPosition = bloomCenter + new Vector3(Mathf.Cos(angle) * 0.105f,
                    0f, Mathf.Sin(angle) * 0.105f);
                CreateShape("Flower petal", PrimitiveType.Sphere, parent, petalPosition,
                    new Vector3(0.16f, 0.075f, 0.12f), petal, false,
                    Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f));
            }
            CreateShape("Flower heart", PrimitiveType.Sphere, parent, bloomCenter + Vector3.up * 0.025f,
                new Vector3(0.1f, 0.08f, 0.1f), center, false);
        }
    }

    private static void BuildExternalPlants(Transform root, Scene scene)
    {
        GameObject smallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SmallPlantPrefabPath);
        GameObject largePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LargePlantPrefabPath);

        Vector3[] smallPositions =
        {
            new Vector3(-4.8f, 0.48f, 2.65f), new Vector3(-3.85f, 0.48f, 2.45f),
            new Vector3(3.85f, 0.48f, 2.45f), new Vector3(4.8f, 0.48f, 2.65f),
            new Vector3(-4.8f, 0.48f, -2.65f), new Vector3(-3.85f, 0.48f, -2.45f),
            new Vector3(3.85f, 0.48f, -2.45f), new Vector3(4.8f, 0.48f, -2.65f)
        };
        for (int i = 0; i < smallPositions.Length; i++)
            PlaceExternalPlant(smallPrefab, root, scene, smallPositions[i], i * 29f, 0.72f,
                "Clean & Cozy flower-bed plant " + (i + 1).ToString("00"));

        Vector3[] largePositions =
        {
            new Vector3(-5.95f, 0f, 4.35f), new Vector3(5.95f, 0f, 4.35f),
            new Vector3(-5.95f, 0f, -4.35f), new Vector3(5.95f, 0f, -4.35f)
        };
        for (int i = 0; i < largePositions.Length; i++)
            PlaceExternalPlant(largePrefab, root, scene, largePositions[i], 45f + i * 63f, 1.28f,
                "Clean & Cozy garden accent plant " + (i + 1).ToString("00"));
    }

    private static void PlaceExternalPlant(GameObject prefab, Transform parent, Scene scene,
        Vector3 localPosition, float localYaw, float targetHeight, string objectName)
    {
        if (prefab == null)
            return;

        GameObject plant = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
        if (plant == null)
            return;

        plant.name = objectName;
        plant.transform.SetParent(parent, false);
        plant.transform.localPosition = localPosition;
        plant.transform.localRotation = Quaternion.Euler(0f, localYaw, 0f);
        plant.transform.localScale = Vector3.one;

        Renderer[] renderers = plant.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        if (bounds.size.y > 0.01f)
            plant.transform.localScale = Vector3.one * (targetHeight / bounds.size.y);

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        plant.transform.position += Vector3.up * (GardenCenter.y + localPosition.y - bounds.min.y);

        if (plant.GetComponentInChildren<Collider>(true) == null)
        {
            CapsuleCollider collider = plant.AddComponent<CapsuleCollider>();
            collider.height = targetHeight;
            collider.radius = Mathf.Min(0.32f, targetHeight * 0.24f);
            collider.center = new Vector3(0f, targetHeight * 0.5f, 0f);
        }
    }

    private static void BuildBenches(Transform root, Material wood, Material honey, Material metal, Scene scene)
    {
        GameObject externalBench = AssetDatabase.LoadAssetAtPath<GameObject>(ParkBenchModelPath);
        if (externalBench != null)
        {
            GameObject left = PlaceExternalBench(externalBench, root, scene,
                new Vector3(-5.55f, 0f, -0.1f), 90f, "Quaternius garden bench left");
            GameObject right = PlaceExternalBench(externalBench, root, scene,
                new Vector3(5.55f, 0f, -0.1f), 270f, "Quaternius garden bench right");
            if (left == null)
                BuildDetailedParkBench(root, -5.55f, -0.1f, 0f, wood, honey, metal);
            if (right == null)
                BuildDetailedParkBench(root, 5.55f, -0.1f, 180f, wood, honey, metal);
            return;
        }

        BuildDetailedParkBench(root, -5.55f, -0.1f, 0f, wood, honey, metal);
        BuildDetailedParkBench(root, 5.55f, -0.1f, 180f, wood, honey, metal);
    }

    private static GameObject PlaceExternalBench(GameObject model, Transform parent, Scene scene,
        Vector3 localPosition, float yaw, string objectName)
    {
        GameObject bench = PrefabUtility.InstantiatePrefab(model, scene) as GameObject;
        if (bench == null)
            return null;

        bench.name = objectName;
        bench.transform.SetParent(parent, false);
        bench.transform.localPosition = localPosition;
        bench.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        bench.transform.localScale = Vector3.one;

        Renderer[] renderers = bench.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            Object.DestroyImmediate(bench);
            return null;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        float horizontalLength = Mathf.Max(bounds.size.x, bounds.size.z);
        if (horizontalLength < 0.01f)
        {
            Object.DestroyImmediate(bench);
            return null;
        }

        bench.transform.localScale = Vector3.one * (1.9f / horizontalLength);
        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        bench.transform.position += Vector3.up * (0.02f - bounds.min.y);

        if (bench.GetComponentInChildren<Collider>(true) == null)
        {
            BoxCollider seatCollider = bench.AddComponent<BoxCollider>();
            seatCollider.center = new Vector3(0f, 0.52f, 0f);
            seatCollider.size = new Vector3(0.82f, 1.05f, 1.9f);
        }
        return bench;
    }

    private static void BuildDetailedParkBench(Transform parent, float x, float z, float yaw,
        Material wood, Material honey, Material metal)
    {
        Transform bench = new GameObject("Slatted garden park bench").transform;
        bench.SetParent(parent, false);
        bench.localPosition = new Vector3(x, 0f, z);
        bench.localRotation = Quaternion.Euler(0f, yaw, 0f);

        for (int i = 0; i < 5; i++)
        {
            float slatX = -0.2f + i * 0.1f;
            CreateShape("Weathered bench seat slat", PrimitiveType.Cube, bench,
                new Vector3(slatX, 0.49f, 0f), new Vector3(0.092f, 0.11f, 1.82f),
                i % 2 == 0 ? honey : wood, true);
        }

        for (int i = 0; i < 4; i++)
        {
            float y = 0.69f + i * 0.18f;
            CreateShape("Garden bench back slat", PrimitiveType.Cube, bench,
                new Vector3(-0.31f, y, 0f), new Vector3(0.1f, 0.115f, 1.82f),
                i % 2 == 0 ? wood : honey, true);
            foreach (float side in new[] { -0.8f, 0.8f })
            {
                CreateShape("Bench backrest brass bolt", PrimitiveType.Sphere, bench,
                    new Vector3(-0.245f, y, side), new Vector3(0.055f, 0.055f, 0.055f), metal, false);
            }
        }

        foreach (float side in new[] { -0.74f, 0.74f })
        {
            CreateShape("Cast iron bench rear support", PrimitiveType.Cube, bench,
                new Vector3(-0.27f, 0.55f, side), new Vector3(0.12f, 1.1f, 0.12f), metal, true);
            CreateShape("Cast iron bench front leg", PrimitiveType.Cube, bench,
                new Vector3(0.18f, 0.25f, side), new Vector3(0.13f, 0.5f, 0.13f), metal, true);
            CreateShape("Cast iron bench side rail", PrimitiveType.Cube, bench,
                new Vector3(-0.02f, 0.31f, side), new Vector3(0.6f, 0.1f, 0.12f), metal, true);
            CreateShape("Honey wood bench arm rest", PrimitiveType.Cube, bench,
                new Vector3(0.08f, 0.83f, side), new Vector3(0.52f, 0.11f, 0.15f), honey, true);
            CreateShape("Bench arm support", PrimitiveType.Cube, bench,
                new Vector3(0.1f, 0.65f, side), new Vector3(0.12f, 0.36f, 0.12f), metal, true);
            CreateShape("Bench foot", PrimitiveType.Cube, bench,
                new Vector3(-0.02f, 0.07f, side), new Vector3(0.58f, 0.12f, 0.2f), metal, true);
        }
    }

    private static void BuildPicnicNook(Transform root, Material wood, Material honey, Material metal,
        Material leafDark, Material leafLight, Material[] petals, Material flowerCenter)
    {
        Transform nook = new GameObject("Garden picnic nook").transform;
        nook.SetParent(root, false);
        nook.localPosition = new Vector3(2.7f, 0f, -7.55f);

        for (int i = 0; i < 5; i++)
        {
            float x = -0.48f + i * 0.24f;
            CreateShape("Picnic table top slat", PrimitiveType.Cube, nook,
                new Vector3(x, 0.94f, 0f), new Vector3(0.22f, 0.12f, 1.9f),
                i % 2 == 0 ? honey : wood, true);
        }

        for (int zSide = -1; zSide <= 1; zSide += 2)
        {
            float z = zSide * 0.68f;
            CreateShape("Picnic table cross brace", PrimitiveType.Cube, nook,
                new Vector3(0f, 0.82f, z), new Vector3(1.18f, 0.12f, 0.15f), metal, true);
            for (int xSide = -1; xSide <= 1; xSide += 2)
            {
                CreateShape("Picnic table leg", PrimitiveType.Cube, nook,
                    new Vector3(xSide * 0.43f, 0.43f, z), new Vector3(0.15f, 0.82f, 0.15f), wood, true,
                    Quaternion.Euler(0f, 0f, xSide * -3f));
            }
        }

        CreateShape("Picnic tabletop flower pot", PrimitiveType.Cylinder, nook,
            new Vector3(0f, 1.1f, 0f), new Vector3(0.35f, 0.18f, 0.35f), honey, true);
        CreateFlowerCluster(nook, leafDark, leafLight, petals[2], flowerCenter);

        BuildPicnicBench(nook, -1.04f, wood, honey, metal);
        BuildPicnicBench(nook, 1.04f, wood, honey, metal);
    }

    private static void CreateFlowerCluster(Transform nook, Material leafDark, Material leafLight,
        Material petal, Material center)
    {
        GameObject flowerRoot = new GameObject("Picnic pot flowers");
        flowerRoot.transform.SetParent(nook, false);
        flowerRoot.transform.localPosition = new Vector3(0f, 1.25f, 0f);
        BuildFlowerCluster(flowerRoot.transform, Vector3.zero, 0.28f,
            leafDark, leafLight, petal, center, 1.37f);
    }

    private static void BuildPicnicBench(Transform nook, float x, Material wood, Material honey, Material metal)
    {
        Transform seat = new GameObject("Picnic bench").transform;
        seat.SetParent(nook, false);
        seat.localPosition = new Vector3(x, 0f, 0f);

        for (int i = 0; i < 3; i++)
        {
            float offset = -0.14f + i * 0.14f;
            CreateShape("Picnic bench seat slat", PrimitiveType.Cube, seat,
                new Vector3(offset, 0.48f, 0f), new Vector3(0.13f, 0.1f, 1.55f),
                i % 2 == 0 ? honey : wood, true);
        }

        foreach (float side in new[] { -0.55f, 0.55f })
        {
            CreateShape("Picnic bench leg", PrimitiveType.Cube, seat,
                new Vector3(0f, 0.24f, side), new Vector3(0.14f, 0.48f, 0.14f), metal, true);
            CreateShape("Picnic bench foot", PrimitiveType.Cube, seat,
                new Vector3(0f, 0.06f, side), new Vector3(0.52f, 0.12f, 0.2f), metal, true);
        }
    }

    private static void BuildSwingSet(Transform root, Material wood, Material honey, Material metal)
    {
        Transform swingFrame = new GameObject("Twin garden swings").transform;
        swingFrame.SetParent(root, false);
        swingFrame.localPosition = new Vector3(-8.35f, 0f, -5.65f);

        const float frameTop = 2.72f;
        const float frameHalfWidth = 2.15f;
        const float frameHalfDepth = 1.5f;
        foreach (float x in new[] { -frameHalfWidth, frameHalfWidth })
        {
            foreach (float z in new[] { -frameHalfDepth, frameHalfDepth })
            {
                Vector3 foot = new Vector3(x, 0.12f, z);
                Vector3 top = new Vector3(x * 0.97f, frameTop, 0f);
                Vector3 beam = top - foot;
                CreateShape("A-frame swing support", PrimitiveType.Cube, swingFrame,
                    (foot + top) * 0.5f, new Vector3(0.17f, beam.magnitude, 0.17f), wood, true,
                    Quaternion.FromToRotation(Vector3.up, beam.normalized));
                CreateShape("Swing support stone shoe", PrimitiveType.Cylinder, swingFrame,
                    new Vector3(x, 0.08f, z), new Vector3(0.4f, 0.08f, 0.4f), honey, true);
            }

            CreateShape("A-frame swing cross brace", PrimitiveType.Cube, swingFrame,
                new Vector3(x, 0.78f, 0f), new Vector3(0.13f, 0.13f, 2.65f), metal, true);
            CreateShape("Swing beam decorative collar", PrimitiveType.Cylinder, swingFrame,
                new Vector3(x, frameTop - 0.04f, 0f), new Vector3(0.27f, 0.15f, 0.27f), honey, false);
        }

        CreateShape("Twin swing top beam", PrimitiveType.Cube, swingFrame,
            new Vector3(0f, frameTop, 0f), new Vector3(4.75f, 0.2f, 0.2f), honey, true);

        Transform[] pivots = new Transform[2];
        for (int i = 0; i < pivots.Length; i++)
        {
            float x = i == 0 ? -1.05f : 1.05f;
            Transform pivot = new GameObject("Swing seat pivot " + (i + 1).ToString("00")).transform;
            pivot.SetParent(swingFrame, false);
            pivot.localPosition = new Vector3(x, frameTop - 0.16f, 0f);
            pivots[i] = pivot;

            foreach (float chainZ in new[] { -0.22f, 0.22f })
            {
                CreateShape("Dark metal swing chain", PrimitiveType.Cylinder, pivot,
                    new Vector3(0f, -0.72f, chainZ), new Vector3(0.045f, 0.72f, 0.045f), metal, false);
            }

            CreateShape("Swing wooden seat", PrimitiveType.Cube, pivot,
                new Vector3(0f, -1.48f, 0f), new Vector3(0.82f, 0.16f, 0.58f), honey, true);
            for (int slat = 0; slat < 3; slat++)
            {
                float z = -0.18f + slat * 0.18f;
                CreateShape("Swing seat top slat", PrimitiveType.Cube, pivot,
                    new Vector3(0f, -1.385f, z), new Vector3(0.78f, 0.035f, 0.14f),
                    slat % 2 == 0 ? wood : honey, false);
            }
        }

        CreateShape("Garden swing sign", PrimitiveType.Cube, swingFrame,
            new Vector3(0f, 1.36f, 2.18f), new Vector3(1.84f, 0.86f, 0.15f), wood, true);
        CreateShape("Garden swing sign top trim", PrimitiveType.Cube, swingFrame,
            new Vector3(0f, 1.82f, 2.27f), new Vector3(1.96f, 0.1f, 0.12f), honey, false);
        CreateWorldText("Garden swing instructions", swingFrame,
            new Vector3(0f, 1.34f, 2.27f), "GARDEN SWINGS\nPress E or click to sit", 42, 0.032f,
            new Color(0.96f, 0.89f, 0.72f));

        Transform dismountAnchor = new GameObject("Swing dismount point").transform;
        dismountAnchor.SetParent(swingFrame, false);
        dismountAnchor.localPosition = new Vector3(0f, 0.02f, 1.65f);

        GardenSwingInteractable swing = swingFrame.gameObject.AddComponent<GardenSwingInteractable>();
        swing.Configure(pivots, dismountAnchor);
        EditorUtility.SetDirty(swing);
    }

    private static GardenFountainInteractable BuildFountain(Transform root, Material stone,
        Material honey, Material metal, Material water, Material particleMaterial)
    {
        Transform fountainRoot = new GameObject("Round stone fountain").transform;
        fountainRoot.SetParent(root, false);
        fountainRoot.localPosition = new Vector3(0f, 0f, -0.05f);

        CreateShape("Fountain lower plinth", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 0.18f, 0f), new Vector3(4.9f, 0.18f, 4.9f), stone, true);
        CreateShape("Fountain stepped lip", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 0.39f, 0f), new Vector3(4.5f, 0.12f, 4.5f), honey, true);
        GameObject basinWater = CreateShape("Fountain deep blue basin", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 0.51f, 0f), new Vector3(3.9f, 0.018f, 3.9f), water, false);
        basinWater.AddComponent<FountainWaterTextureAnimator>().Configure(
            new Vector2(0.014f, 0.021f), new Vector2(-0.034f, 0.027f));

        for (int i = 0; i < 20; i++)
        {
            float angle = i * Mathf.PI * 2f / 20f;
            Vector3 position = new Vector3(Mathf.Cos(angle) * 2.15f, 0.47f, Mathf.Sin(angle) * 2.15f);
            CreateShape("Carved fountain rim block", PrimitiveType.Cube, fountainRoot,
                position, new Vector3(0.7f, 0.34f, 0.56f), i % 4 == 0 ? honey : stone, true,
                Quaternion.Euler(0f, -angle * Mathf.Rad2Deg + 90f, 0f));
        }

        CreateShape("Fountain center pedestal", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 0.85f, 0f), new Vector3(0.86f, 0.47f, 0.86f), stone, true);
        CreateShape("Pedestal brass collar", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 1.16f, 0f), new Vector3(1.08f, 0.12f, 1.08f), honey, false);
        CreateShape("Upper fountain bowl", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 1.34f, 0f), new Vector3(1.95f, 0.2f, 1.95f), stone, true);
        GameObject upperBowlWater = CreateShape("Upper bowl water", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 1.53f, 0f), new Vector3(1.64f, 0.018f, 1.64f), water, false);
        upperBowlWater.AddComponent<FountainWaterTextureAnimator>().Configure(
            new Vector2(-0.011f, 0.018f), new Vector2(0.029f, -0.023f));
        CreateShape("Fountain finial", PrimitiveType.Sphere, fountainRoot,
            new Vector3(0f, 1.77f, 0f), new Vector3(0.42f, 0.33f, 0.42f), honey, false);
        CreateShape("Fountain nozzle", PrimitiveType.Cylinder, fountainRoot,
            new Vector3(0f, 1.94f, 0f), new Vector3(0.14f, 0.18f, 0.14f), metal, false);

        GameObject jetObject = new GameObject("Fountain water jet");
        jetObject.transform.SetParent(fountainRoot, false);
        jetObject.transform.localPosition = new Vector3(0f, 1.96f, 0f);
        ParticleSystem jet = ConfigureFountainParticles(jetObject, particleMaterial,
            new Color(0.72f, 0.93f, 0.96f, 0.92f), 2.15f, 1.05f, 0.06f, 42f, 0.72f, 4f, 0.025f);

        GameObject mistObject = new GameObject("Fountain soft spray");
        mistObject.transform.SetParent(fountainRoot, false);
        mistObject.transform.localPosition = new Vector3(0f, 1.86f, 0f);
        ParticleSystem mist = ConfigureFountainParticles(mistObject, particleMaterial,
            new Color(0.84f, 0.96f, 0.96f, 0.46f), 0.46f, 1.2f, 0.12f, 18f, 0.08f, 28f, 0.12f);

        ParticleSystem[] bowlSpillJets = new ParticleSystem[4];
        for (int i = 0; i < bowlSpillJets.Length; i++)
        {
            float angle = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
            Vector3 radial = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            GameObject spillObject = new GameObject("Fountain bowl spill " + (i + 1).ToString("00"));
            spillObject.transform.SetParent(fountainRoot, false);
            spillObject.transform.localPosition = radial * 0.78f + Vector3.up * 1.5f;
            Vector3 streamDirection = radial * 0.84f - Vector3.up * 0.54f;
            spillObject.transform.localRotation = Quaternion.FromToRotation(Vector3.up, streamDirection.normalized);
            bowlSpillJets[i] = ConfigureFountainParticles(spillObject, particleMaterial,
                new Color(0.72f, 0.92f, 0.96f, 0.88f), 1.45f, 0.84f, 0.052f, 18f, 1f, 5f, 0.05f);
        }

        GameObject glowObject = new GameObject("Fountain warm accent light");
        glowObject.transform.SetParent(fountainRoot, false);
        glowObject.transform.localPosition = new Vector3(0f, 1.9f, 0f);
        Light glow = glowObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(0.62f, 0.86f, 0.98f);
        glow.intensity = 1.7f;
        glow.range = 4.8f;
        glow.shadows = LightShadows.None;
        glow.enabled = false;

        SphereCollider interaction = fountainRoot.gameObject.AddComponent<SphereCollider>();
        interaction.center = new Vector3(0f, 1.36f, 0f);
        interaction.radius = 0.54f;

        GardenFountainInteractable interactable = fountainRoot.gameObject.AddComponent<GardenFountainInteractable>();
        interactable.Configure(jet, mist, glow, true, bowlSpillJets);
        return interactable;
    }

    private static ParticleSystem ConfigureFountainParticles(GameObject owner, Material material,
        Color color, float speed, float lifetime, float size, float emissionRate, float gravity,
        float coneAngle, float sourceRadius)
    {
        ParticleSystem system = owner.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = system.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.72f, lifetime);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.78f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.72f, size);
        main.startColor = new ParticleSystem.MinMaxGradient(color);
        main.gravityModifier = gravity;
        main.maxParticles = 160;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = system.emission;
        emission.rateOverTime = emissionRate;

        ParticleSystem.ShapeModule shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = coneAngle;
        shape.radius = sourceRadius;

        ParticleSystemRenderer renderer = owner.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.sortingFudge = 1f;
        return system;
    }

    private static void ConfigureFountainWaterMaterial(Material material)
    {
        if (material == null)
            return;

        Texture2D pondSurface = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Art/Generated/FishingPond/FishingPond_WaterSurface.asset");
        Texture2D pondNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Art/Generated/FishingPond/FishingPond_WaterNormal.asset");

        if (pondSurface != null && material.HasProperty("_BaseMap"))
        {
            material.SetTexture("_BaseMap", pondSurface);
            material.SetTextureScale("_BaseMap", new Vector2(1.8f, 1.8f));
        }

        if (pondNormal != null && material.HasProperty("_BumpMap"))
        {
            material.SetTexture("_BumpMap", pondNormal);
            material.SetTextureScale("_BumpMap", new Vector2(2.2f, 2.2f));
            material.SetFloat("_BumpScale", 0.22f);
            material.EnableKeyword("_NORMALMAP");
        }

        EditorUtility.SetDirty(material);
    }

    private static GardenLanternsInteractable BuildLanterns(Transform root, Material metal,
        Material honey, Material glowMaterial, GameObject nightFireflies)
    {
        List<Light> lights = new List<Light>();
        List<GameObject> glowVisuals = new List<GameObject>();
        Vector3[] positions =
        {
            new Vector3(-10.45f, 0f, 3.8f), new Vector3(5.95f, 0f, 3.8f),
            new Vector3(-10.45f, 0f, -3.8f), new Vector3(5.95f, 0f, -3.8f),
            new Vector3(-6.8f, 0f, -9.65f), new Vector3(2.9f, 0f, -9.65f),
            new Vector3(-6.8f, 0f, 4.95f), new Vector3(2.9f, 0f, 4.95f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 position = positions[i];
            CreateShape("Garden path-light stone base", PrimitiveType.Cylinder, root,
                position + new Vector3(0f, 0.12f, 0f), new Vector3(0.42f, 0.12f, 0.42f), honey, true);
            CreateShape("Garden path-light post", PrimitiveType.Cylinder, root,
                position + new Vector3(0f, 0.62f, 0f), new Vector3(0.16f, 0.42f, 0.16f), metal, true);
            CreateShape("Garden path-light cap", PrimitiveType.Cube, root,
                position + new Vector3(0f, 1.08f, 0f), new Vector3(0.48f, 0.13f, 0.48f), metal, false);

            GameObject lens = CreateShape("Garden path-light glowing lens", PrimitiveType.Sphere, root,
                position + new Vector3(0f, 0.96f, 0f), new Vector3(0.29f, 0.22f, 0.29f), glowMaterial, false);
            glowVisuals.Add(lens);
            Light light = new GameObject("Garden warm path light").AddComponent<Light>();
            light.transform.SetParent(root, false);
            light.transform.localPosition = position + new Vector3(0f, 0.95f, 0f);
            light.type = LightType.Point;
            light.color = new Color(1f, 0.69f, 0.42f);
            light.intensity = 3.2f;
            light.range = 8f;
            light.shadows = LightShadows.None;
            light.enabled = false;
            lights.Add(light);
        }

        GameObject switchObject = GameObject.Find(RootName + "/Garden lantern switch");
        if (switchObject == null)
        {
            // The primitive is created under the garden root; find it through the root hierarchy.
            Transform switchTransform = root.Find("Garden lantern switch");
            if (switchTransform != null)
                switchObject = switchTransform.gameObject;
        }

        if (switchObject == null)
            return null;

        GardenLanternsInteractable lanternSwitch = switchObject.AddComponent<GardenLanternsInteractable>();
        lanternSwitch.Configure(lights.ToArray(), glowVisuals.ToArray(), false, nightFireflies);
        return lanternSwitch;
    }

    private static void BuildGardenEntranceSign(Transform root, Material wood, Material honey)
    {
        CreateShape("Garden entrance sign", PrimitiveType.Cube, root,
            new Vector3(-2.72f, 1.48f, 5.28f), new Vector3(1.72f, 1.45f, 0.16f), wood, true);
        CreateShape("Garden entrance sign trim", PrimitiveType.Cube, root,
            new Vector3(-2.72f, 2.23f, 5.38f), new Vector3(1.9f, 0.11f, 0.12f), honey, false);
        CreateWorldText("Garden title", root, new Vector3(-2.72f, 1.99f, 5.39f),
            "FOUNTAIN\nGARDEN", 50, 0.045f, new Color(0.96f, 0.86f, 0.64f));
        CreateWorldText("Garden welcome text", root, new Vector3(-2.72f, 1.25f, 5.39f),
            "A QUIET PLACE TO UNWIND", 26, 0.031f, new Color(0.89f, 0.94f, 0.82f));
    }

    private static void BuildGardenButterflies(Transform root, Material[] butterflyMaterials,
        Material butterflyBody)
    {
        Transform butterflyRoot = new GameObject("Garden butterflies").transform;
        butterflyRoot.SetParent(root, false);
        Vector3[] positions =
        {
            new Vector3(-8.35f, 1.52f, -2.15f), new Vector3(-9f, 1.35f, 1.45f),
            new Vector3(-4.92f, 1.12f, 2.9f), new Vector3(4.93f, 1.2f, 2.5f),
            new Vector3(-4.88f, 1.05f, -2.7f), new Vector3(4.95f, 1.18f, -2.85f),
            new Vector3(-3.2f, 1.45f, -7.95f), new Vector3(3f, 1.55f, -6.15f)
        };
        for (int i = 0; i < positions.Length; i++)
            BuildButterfly(butterflyRoot, positions[i], i,
                butterflyMaterials[i % butterflyMaterials.Length], butterflyBody);
    }

    private static GameObject BuildGardenFireflies(Transform root, Material glowMaterial)
    {
        GameObject fireflyRoot = new GameObject("Night garden fireflies");
        fireflyRoot.transform.SetParent(root, false);
        Vector3[] positions =
        {
            new Vector3(-8.3f, 0.85f, -2.4f), new Vector3(-6.2f, 1.4f, 1.6f),
            new Vector3(-4f, 0.9f, 4f), new Vector3(0.3f, 1.1f, 3.5f),
            new Vector3(4.2f, 0.8f, 1.9f), new Vector3(4.1f, 1.25f, -2.6f),
            new Vector3(0.2f, 0.95f, -4.5f), new Vector3(-5.5f, 1.3f, -5.9f),
            new Vector3(-3.2f, 0.8f, -8.2f), new Vector3(2f, 1.4f, -7f)
        };
        Color glowColor = new Color(0.72f, 0.96f, 0.32f);

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject firefly = new GameObject("Garden firefly " + (i + 1).ToString("00"));
            firefly.transform.SetParent(fireflyRoot.transform, false);
            firefly.transform.localPosition = positions[i];

            GameObject glow = CreateShape("Firefly soft glow", PrimitiveType.Sphere, firefly.transform,
                Vector3.zero, Vector3.one, glowMaterial, false);
            Light light = firefly.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = glowColor;
            light.intensity = 0.42f;
            light.range = 2.8f;
            light.shadows = LightShadows.None;

            FireflyWander wander = firefly.AddComponent<FireflyWander>();
            wander.Configure(glow.transform, glow.GetComponent<Renderer>(), light, glowColor,
                0.16f, 0.55f, 1.2f, 0.7f, 0.42f, 2.8f, i * 1.73f);
        }

        fireflyRoot.SetActive(false);
        return fireflyRoot;
    }

    private static GardenButterfly BuildButterfly(Transform parent, Vector3 localPosition, int index,
        Material wingMaterial, Material bodyMaterial)
    {
        GameObject butterfly = new GameObject("Butterfly " + (index + 1).ToString("00"));
        butterfly.transform.SetParent(parent, false);
        butterfly.transform.localPosition = localPosition;

        GameObject visual = new GameObject("Butterfly visuals");
        visual.transform.SetParent(butterfly.transform, false);
        Transform leftWing = CreateShape("Left butterfly wing", PrimitiveType.Sphere, visual.transform,
            new Vector3(-0.15f, 0f, 0f), new Vector3(0.34f, 0.11f, 0.27f), wingMaterial, false).transform;
        Transform rightWing = CreateShape("Right butterfly wing", PrimitiveType.Sphere, visual.transform,
            new Vector3(0.15f, 0f, 0f), new Vector3(0.34f, 0.11f, 0.27f), wingMaterial, false).transform;
        CreateShape("Butterfly body", PrimitiveType.Capsule, visual.transform,
            new Vector3(0f, 0f, -0.03f), new Vector3(0.08f, 0.21f, 0.08f), bodyMaterial, false);
        CreateShape("Butterfly head", PrimitiveType.Sphere, visual.transform,
            new Vector3(0f, 0.1f, 0.06f), new Vector3(0.12f, 0.12f, 0.12f), bodyMaterial, false);
        for (int antenna = -1; antenna <= 1; antenna += 2)
        {
            CreateShape("Butterfly antenna", PrimitiveType.Cylinder, visual.transform,
                new Vector3(antenna * 0.055f, 0.22f, 0.11f), new Vector3(0.012f, 0.1f, 0.012f),
                bodyMaterial, false, Quaternion.Euler(0f, 0f, antenna * -25f));
        }

        GardenButterfly animation = butterfly.AddComponent<GardenButterfly>();
        animation.Configure(leftWing, rightWing, index * 2.31f);
        return animation;
    }

    private static TextMesh CreateWorldText(string objectName, Transform parent, Vector3 localPosition,
        string text, int fontSize, float characterSize, Color color)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = localPosition;
        TextMesh mesh = textObject.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = fontSize;
        mesh.characterSize = characterSize;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.fontStyle = FontStyle.Bold;
        mesh.color = color;
        mesh.richText = false;
        mesh.lineSpacing = 0.9f;
        return mesh;
    }

    private static GameObject CreateShape(string objectName, PrimitiveType primitive, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material, bool addCollider,
        Quaternion? localRotation = null)
    {
        GameObject shape = GameObject.CreatePrimitive(primitive);
        shape.name = objectName;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = localPosition;
        shape.transform.localScale = localScale;
        shape.transform.localRotation = localRotation ?? Quaternion.identity;

        Renderer renderer = shape.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;

        if (!addCollider)
        {
            Collider collider = shape.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);
        }
        return shape;
    }

    private static void AddStaticMeshCollider(GameObject shape)
    {
        if (shape == null)
            return;

        MeshFilter meshFilter = shape.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null)
            return;

        MeshCollider collider = shape.AddComponent<MeshCollider>();
        collider.sharedMesh = meshFilter.sharedMesh;
    }

    private static Material LoadMaterial(string path, Color fallbackColor)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        return material != null ? material : CreateMaterial(System.IO.Path.GetFileNameWithoutExtension(path), fallbackColor, 0f, 0.24f);
    }

    private static Material CreateMaterial(string materialName, Color color, float metallic, float smoothness,
        bool transparent = false)
    {
        string path = GeneratedFolder + "/" + materialName + ".mat";
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = materialName };
            AssetDatabase.CreateAsset(material, path);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);

        if (transparent)
        {
            if (material.HasProperty("_Surface"))
                material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_ZWrite"))
                material.SetFloat("_ZWrite", 0f);
            if (material.HasProperty("_SrcBlend"))
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (material.HasProperty("_DstBlend"))
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateParticleMaterial(string materialName, Color color)
    {
        string path = GeneratedFolder + "/" + materialName + ".mat";
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = materialName };
            AssetDatabase.CreateAsset(material, path);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        ConfigureWaterParticlesMaterial(material);
        EditorUtility.SetDirty(material);
        return material;
    }

    public static void ConfigureWaterParticlesMaterial(Material material)
    {
        string path = GeneratedFolder + "/Fountain_SoftDrop.asset";
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
        {
            texture = new Texture2D(64, 64, TextureFormat.RGBA32, true) { name = "Soft fountain droplet", wrapMode = TextureWrapMode.Clamp };
            for (int y=0;y<64;y++) for(int x=0;x<64;x++)
            {
                float distance = Vector2.Distance(new Vector2((x+0.5f)/64f,(y+0.5f)/64f),new Vector2(0.5f,0.5f))*2f;
                float alpha = Mathf.Pow(Mathf.Clamp01(1f-distance),1.6f);
                texture.SetPixel(x,y,new Color(1f,1f,1f,alpha));
            }
            texture.Apply(); AssetDatabase.CreateAsset(texture,path);
        }
        material.SetTexture("_BaseMap",texture);
        material.SetFloat("_Surface",1f);
        material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite",0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType","Transparent");
        material.renderQueue=(int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
    }

    private static void ConfigureEmission(Material material, Color emission)
    {
        if (material == null || !material.HasProperty("_EmissionColor"))
            return;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(material);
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
