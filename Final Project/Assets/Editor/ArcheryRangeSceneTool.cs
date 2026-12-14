using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ArcheryRangeSceneTool
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string RootName = "Interactive Archery Range";
    private const string TargetsRootName = "Five Practice Targets";
    private const string TargetLightName = "Target face spotlight";
    private const string HudName = "Archery Range HUD";
    private const string GeneratedFolder = "Assets/Art/Generated/ArcheryRange";
    private const string HangingLampPrefabPath = "Assets/CleanCozyHousePack/Prefabs_WithOutline/Props/celinglamp.prefab";
    private const int AimGuideDashCount = 28;

    private static readonly Vector3 RangeCenter = new Vector3(-39f, 0f, 7f);
    private static readonly float[] LaneCenters = { -4.65f, 0f, 4.65f };

    [InitializeOnLoadMethod]
    private static void ScheduleTargetLightingRepair()
    {
        EditorApplication.delayCall += RepairTargetLightingIfMissing;
        EditorSceneManager.sceneOpened += (scene, _) =>
        {
            if (scene.path == ScenePath)
                EditorApplication.delayCall += RepairTargetLightingIfMissing;
        };
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += RepairTargetLightingIfMissing;
        };
    }

    [MenuItem("Cabin/Repair Archery Target Lighting")]
    public static void RepairTargetLightingIfMissing()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        GameObject rangeRoot = GameObject.Find(RootName);
        Transform targetsRoot = rangeRoot != null ? rangeRoot.transform.Find(TargetsRootName) : null;
        if (targetsRoot == null)
            return;

        bool changed = false;
        ArcheryTarget[] targets = targetsRoot.GetComponentsInChildren<ArcheryTarget>(true);
        foreach (ArcheryTarget target in targets)
        {
            if (target == null || target.transform.parent == null)
                continue;

            Transform frame = target.transform.parent;
            BoxCollider boardCollider = target.GetComponent<BoxCollider>();
            float diameter = boardCollider != null ? boardCollider.size.x : 1.5f;
            float targetCenterY = target.transform.localPosition.y;
            float top = Mathf.Max(3.1f, targetCenterY + diameter * 0.5f + 0.72f);
            changed |= EnsureTargetFixtureVisuals(frame, top);

            Transform lightTransform = frame.Find(TargetLightName);
            if (lightTransform != null && lightTransform.GetComponent<Light>() != null)
                continue;

            EnsureTargetSpotlight(frame, targetCenterY, top, diameter);
            changed = true;
        }

        if (!changed)
            return;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Updated the existing archery targets with night spotlights and visible lamp fixtures. Their positions and arrow controls were left unchanged.");
    }

    [MenuItem("Cabin/Build Interactive Archery Range")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Open Cabin_Main in Edit Mode before building the archery range.");
            return;
        }

        TMP_FontAsset font = EnsureTmpFont();
        if (font == null)
        {
            Debug.LogError("Archery range was not built because a TextMesh Pro font asset could not be loaded.");
            return;
        }

        EnsureFolders();
        Material warmWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat",
            "M_Archery_WarmWood", ArcheryRangePalette.Timber, 0.12f, 0.34f);
        Material honeyWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_HoneyWood.mat",
            "M_Archery_HoneyWood", ArcheryRangePalette.HoneyWood, 0.08f, 0.38f);
        Material pathStone = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_PathStone.mat",
            "M_Archery_PathStone", ArcheryRangePalette.Canvas, 0.02f, 0.25f);
        Material moss = CreateMaterial("M_Archery_Moss", ArcheryRangePalette.Moss, 0f, 0.22f);
        Material net = CreateMaterial("M_Archery_SafetyNet", ArcheryRangePalette.DarkMetal, 0.42f, 0.45f);
        Material canvas = CreateMaterial("M_Archery_BackstopCanvas", ArcheryRangePalette.Canvas, 0f, 0.28f);
        Material darkMetal = CreateMaterial("M_Archery_DarkMetal", ArcheryRangePalette.DarkMetal, 0.72f, 0.52f);
        Material targetCream = CreateMaterial("M_Archery_TargetCream", ArcheryRangePalette.Paper, 0f, 0.25f);
        Material targetBlack = CreateMaterial("M_Archery_TargetBlack", ArcheryRangePalette.Ink, 0f, 0.18f);
        Material targetBlue = CreateMaterial("M_Archery_TargetBlue", ArcheryRangePalette.TargetBlue, 0f, 0.27f);
        Material targetRed = CreateMaterial("M_Archery_TargetRed", ArcheryRangePalette.BrickRed, 0f, 0.27f);
        Material targetGold = CreateMaterial("M_Archery_TargetGold", ArcheryRangePalette.Gold, 0f, 0.28f);
        Material glow = CreateEmissiveMaterial("M_Archery_LanternGlow",
            new Color(1f, 0.71f, 0.4f), new Color(1f, 0.4f, 0.13f) * 1.2f);
        Material arrowShaft = CreateMaterial("M_Archery_ArrowShaft", new Color(0.58f, 0.36f, 0.19f), 0.03f, 0.3f);
        Material arrowFeather = CreateMaterial("M_Archery_ArrowFeather", ArcheryRangePalette.BrickRed, 0f, 0.34f);
        Material aimGuide = LoadOrCreateAimGuideMaterial();
        GameObject hangingLampPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HangingLampPrefabPath);
        Material ceilingFixtureMaterial = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Art/Generated/Cabin/M_Cabin_CeilingFixture.mat");
        Material ceilingBulbMaterial = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Art/Generated/Cabin/M_Cabin_CeilingBulb.mat");
        Material ceilingOutlineMaterial = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/CleanCozyHousePack/Materials/outline_mat.mat");

        GameObject previousRoot = GameObject.Find(RootName);
        if (previousRoot != null)
            Object.DestroyImmediate(previousRoot);
        GameObject previousHud = GameObject.Find(HudName);
        if (previousHud != null)
            Object.DestroyImmediate(previousHud);

        Transform root = new GameObject(RootName).transform;
        SceneManager.MoveGameObjectToScene(root.gameObject, scene);
        root.position = RangeCenter;

        BuildLanes(root, moss, honeyWood, pathStone);
        BuildBoundary(root, warmWood, honeyWood, net, canvas, darkMetal);
        BuildEntranceAndShelter(root, warmWood, honeyWood, darkMetal, glow, font,
            hangingLampPrefab, ceilingFixtureMaterial, ceilingBulbMaterial, ceilingOutlineMaterial);
        ArcheryTarget[] targets = BuildTargets(root, warmWood, honeyWood, darkMetal, glow,
            targetCream, targetBlack, targetBlue, targetRed, targetGold, font);

        ArcheryRangeRuntime runtime = root.gameObject.AddComponent<ArcheryRangeRuntime>();
        BuildEquipment(root, runtime, warmWood, honeyWood, darkMetal,
            arrowShaft, arrowFeather, aimGuide);
        GameObject panel;
        TMP_Text scoreText;
        TMP_Text goalText;
        TMP_Text shotsText;
        TMP_Text messageText;
        Image chargeFill;
        CreateHud(scene, font, out panel, out scoreText, out goalText, out shotsText,
            out messageText, out chargeFill);

        ArcheryBowStand bowStand = root.Find("Equipment Station/Bow Stand")?.GetComponent<ArcheryBowStand>();
        ArcheryBowInteractable bow = root.Find("Equipment Station/Practice Bow")?.GetComponent<ArcheryBowInteractable>();
        ArcheryArrowRack arrowRack = root.Find("Equipment Station/Arrow Quiver")?.GetComponent<ArcheryArrowRack>();
        GameObject arrowPrototype = root.Find("Equipment Station/Arrow Prototype")?.gameObject;
        GameObject[] rackArrows = FindRackArrows(root);
        if (bowStand == null || bow == null || arrowRack == null || arrowPrototype == null)
        {
            Object.DestroyImmediate(root.gameObject);
            Object.DestroyImmediate(panel.transform.root.gameObject);
            Debug.LogError("Archery equipment could not be assembled; the range was not saved.");
            return;
        }

        bowStand.Configure(runtime, bow);
        arrowRack.Configure(runtime, rackArrows);
        runtime.SetRackVisuals(rackArrows);
        runtime.Configure(bowStand, bow, arrowRack, arrowPrototype, panel,
            scoreText, goalText, shotsText, messageText, chargeFill);
        arrowPrototype.SetActive(false);

        BuildApproach(root, pathStone, warmWood);

        foreach (ArcheryTarget target in targets)
            if (target != null)
                EditorUtility.SetDirty(target);
        EditorUtility.SetDirty(runtime);
        EditorUtility.SetDirty(bow);
        EditorUtility.SetDirty(bowStand);
        EditorUtility.SetDirty(arrowRack);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Interactive archery range saved west of the basketball court. Existing scene objects and transforms were left untouched.");
    }

    private static void BuildLanes(Transform root, Material turf, Material timber, Material pathStone)
    {
        Transform laneRoot = ChildRoot("Target Lanes", root);
        foreach (float x in LaneCenters)
        {
            CreateShape("Practice lane turf", PrimitiveType.Cube, laneRoot,
                new Vector3(x, -0.035f, 9f), new Vector3(3.8f, 0.07f, 29.4f), turf);
            CreateShape("Lane left edge", PrimitiveType.Cube, laneRoot,
                new Vector3(x - 1.83f, 0.012f, 9f), new Vector3(0.06f, 0.018f, 28.8f), timber);
            CreateShape("Lane right edge", PrimitiveType.Cube, laneRoot,
                new Vector3(x + 1.83f, 0.012f, 9f), new Vector3(0.06f, 0.018f, 28.8f), timber);
            CreateShape("Shooting line", PrimitiveType.Cube, laneRoot,
                new Vector3(x, 0.018f, -0.18f), new Vector3(2.8f, 0.025f, 0.11f), timber);
        }

        for (int i = 0; i < 5; i++)
        {
            float z = -4.9f + i * 0.92f;
            CreateShape("Entrance path stone " + (i + 1).ToString("00"), PrimitiveType.Cube, laneRoot,
                new Vector3(-0.35f + (i % 2) * 0.4f, -0.005f, z),
                new Vector3(1.25f, 0.08f, 0.66f), pathStone,
                Quaternion.Euler(0f, (i % 2 == 0 ? -5f : 6f), 0f));
        }
    }

    private static void BuildBoundary(Transform root, Material timber, Material honey,
        Material net, Material backstop, Material darkMetal)
    {
        Transform boundary = ChildRoot("Safety Fence and Net", root);
        const float halfWidth = 7.5f;
        const float frontZ = -6.6f;
        const float backZ = 25f;
        const float wallHeight = 5.2f;
        float wallCenterZ = (frontZ + backZ) * 0.5f;
        float wallLength = backZ - frontZ;

        foreach (float x in new[] { -halfWidth, halfWidth })
        {
            AddBarrierCollider("Side boundary collider", boundary,
                new Vector3(x, wallHeight * 0.5f, wallCenterZ), new Vector3(0.22f, wallHeight, wallLength));
            BuildNetPanel(boundary, new Vector3(x, 0f, frontZ), new Vector3(x, 0f, backZ),
                wallHeight, timber, honey, net, darkMetal, true);
        }

        AddBarrierCollider("Rear boundary collider", boundary,
            new Vector3(0f, 4.1f, backZ), new Vector3(15f, 8.2f, 0.28f));
        BuildNetPanel(boundary, new Vector3(-halfWidth, 0f, backZ), new Vector3(halfWidth, 0f, backZ),
            8.2f, timber, honey, net, darkMetal, false);
        CreateShape("Soft backstop panel", PrimitiveType.Cube, boundary,
            new Vector3(0f, 2.15f, backZ + 0.18f), new Vector3(13.7f, 3.9f, 0.16f), backstop);

        BuildFrontFenceSection(boundary, -halfWidth, -1.85f, frontZ, wallHeight, timber, honey, net, darkMetal);
        BuildFrontFenceSection(boundary, 1.85f, halfWidth, frontZ, wallHeight, timber, honey, net, darkMetal);

        CreateShape("Gate threshold", PrimitiveType.Cube, boundary,
            new Vector3(0f, 0.025f, frontZ), new Vector3(3.7f, 0.05f, 0.48f), honey);
        for (float x = -1.9f; x <= 1.91f; x += 3.8f)
        {
            CreateShape("Gate timber post", PrimitiveType.Cube, boundary,
                new Vector3(x, 1.55f, frontZ), new Vector3(0.19f, 3.1f, 0.19f), timber);
            CreateShape("Gate post cap", PrimitiveType.Sphere, boundary,
                new Vector3(x, 3.14f, frontZ), new Vector3(0.27f, 0.21f, 0.27f), honey);
        }
    }

    private static void BuildNetPanel(Transform parent, Vector3 start, Vector3 end, float height,
        Material timber, Material honey, Material net, Material darkMetal, bool alongZ)
    {
        Vector3 horizontal = end - start;
        float length = horizontal.magnitude;
        int segments = Mathf.CeilToInt(length / 3.8f);
        for (int i = 0; i <= segments; i++)
        {
            Vector3 point = start + horizontal * (i / (float)segments);
            CreateShape("Safety fence post", PrimitiveType.Cube, parent,
                point + Vector3.up * (height * 0.5f), new Vector3(0.16f, height, 0.16f), timber);
            CreateShape("Post cap", PrimitiveType.Sphere, parent,
                point + Vector3.up * (height + 0.04f), new Vector3(0.24f, 0.18f, 0.24f), honey);
        }

        CreateBeam("Top rail", parent, start + Vector3.up * (height - 0.1f),
            end + Vector3.up * (height - 0.1f), 0.13f, timber);
        CreateBeam("Lower rail", parent, start + Vector3.up * 0.42f,
            end + Vector3.up * 0.42f, 0.09f, honey);

        if (alongZ)
        {
            int verticalLines = Mathf.CeilToInt(length / 0.72f);
            for (int i = 0; i <= verticalLines; i++)
            {
                Vector3 point = start + horizontal * (i / (float)verticalLines);
                CreateBeam("Fine safety mesh", parent, point + Vector3.up * 0.5f,
                    point + Vector3.up * (height - 0.16f), 0.018f, net);
            }

            for (float y = 0.72f; y < height - 0.1f; y += 0.72f)
                CreateBeam("Horizontal safety mesh", parent, start + Vector3.up * y,
                    end + Vector3.up * y, 0.018f, net);
        }
        else
        {
            int verticalLines = Mathf.CeilToInt(length / 0.72f);
            for (int i = 0; i <= verticalLines; i++)
            {
                Vector3 point = start + horizontal * (i / (float)verticalLines);
                CreateBeam("Fine rear safety mesh", parent, point + Vector3.up * 0.46f,
                    point + Vector3.up * (height - 0.12f), 0.018f, net);
            }

            for (float y = 0.75f; y < height - 0.1f; y += 0.72f)
                CreateBeam("Horizontal rear safety mesh", parent, start + Vector3.up * y,
                    end + Vector3.up * y, 0.018f, net);
        }
    }

    private static void BuildFrontFenceSection(Transform parent, float fromX, float toX,
        float z, float height, Material timber, Material honey, Material net, Material darkMetal)
    {
        AddBarrierCollider("Front fence collider", parent,
            new Vector3((fromX + toX) * 0.5f, height * 0.5f, z),
            new Vector3(Mathf.Abs(toX - fromX), height, 0.2f));
        BuildNetPanel(parent, new Vector3(fromX, 0f, z), new Vector3(toX, 0f, z),
            height, timber, honey, net, darkMetal, false);
    }

    private static ArcheryTarget[] BuildTargets(Transform root, Material timber, Material honey,
        Material metal, Material glow, Material cream, Material black, Material blue,
        Material red, Material gold, TMP_FontAsset font)
    {
        Transform targets = ChildRoot("Five Practice Targets", root);
        List<ArcheryTarget> built = new List<ArcheryTarget>();
        built.Add(BuildTarget(targets, new Vector3(-4.65f, 1.75f, 8.8f),
            1.55f, "Near target 9 m", 1, timber, honey, metal, glow, cream, black, blue, red, gold, font));
        built.Add(BuildTarget(targets, new Vector3(0f, 1.72f, 14.8f),
            1.55f, "Center target 15 m", 1, timber, honey, metal, glow, cream, black, blue, red, gold, font));
        built.Add(BuildTarget(targets, new Vector3(4.65f, 1.7f, 20.8f),
            1.5f, "Long target 21 m", 1, timber, honey, metal, glow, cream, black, blue, red, gold, font));
        built.Add(BuildTarget(targets, new Vector3(1.85f, 2.12f, 9.8f),
            0.92f, "Bonus target 2x", 2, timber, honey, metal, glow, cream, black, blue, red, gold, font));
        built.Add(BuildTarget(targets, new Vector3(-1.9f, 2.05f, 20.1f),
            0.92f, "Bonus target 2x", 2, timber, honey, metal, glow, cream, black, blue, red, gold, font));
        return built.ToArray();
    }

    private static ArcheryTarget BuildTarget(Transform parent, Vector3 center, float diameter,
        string label, int multiplier, Material timber, Material honey, Material metal,
        Material glow, Material cream, Material black, Material blue, Material red,
        Material gold, TMP_FontAsset font)
    {
        string compactName = label.Replace(" · ", " ");
        Transform frame = new GameObject(compactName + " frame").transform;
        frame.SetParent(parent, false);
        frame.localPosition = new Vector3(center.x, 0f, center.z);
        float half = diameter * 0.5f;
        float width = multiplier > 1 ? 1.3f : 2.1f;
        float top = Mathf.Max(3.1f, center.y + half + 0.72f);

        CreateShape("Target upright", PrimitiveType.Cube, frame,
            new Vector3(-width * 0.5f, top * 0.5f, 0f), new Vector3(0.15f, top, 0.16f), timber);
        CreateShape("Target upright", PrimitiveType.Cube, frame,
            new Vector3(width * 0.5f, top * 0.5f, 0f), new Vector3(0.15f, top, 0.16f), timber);
        CreateBeam("Target top crossbar", frame,
            new Vector3(-width * 0.5f, top - 0.11f, 0f),
            new Vector3(width * 0.5f, top - 0.11f, 0f), 0.15f, honey);
        CreateBeam("Target diagonal brace", frame,
            new Vector3(-width * 0.48f, 0.18f, 0.12f),
            new Vector3(0f, center.y * 0.66f, 0.12f), 0.075f, honey);
        CreateBeam("Target diagonal brace", frame,
            new Vector3(width * 0.48f, 0.18f, 0.12f),
            new Vector3(0f, center.y * 0.66f, 0.12f), 0.075f, honey);
        CreateShape("Target ground foot", PrimitiveType.Cube, frame,
            new Vector3(0f, 0.09f, 0.1f), new Vector3(width + 0.7f, 0.18f, 0.62f), timber);
        CreateShape("Target foot stone", PrimitiveType.Cube, frame,
            new Vector3(0f, 0.025f, 0.1f), new Vector3(width + 0.96f, 0.05f, 0.82f), honey);

        GameObject board = new GameObject("Scoring target face");
        board.transform.SetParent(frame, false);
        board.transform.localPosition = new Vector3(0f, center.y, 0f);
        BoxCollider boardCollider = board.AddComponent<BoxCollider>();
        boardCollider.size = new Vector3(diameter, diameter, 0.17f);
        ArcheryTarget target = board.AddComponent<ArcheryTarget>();
        target.Configure(label, multiplier, diameter * 0.5f);

        CreateShape("Cream outer target", PrimitiveType.Cylinder, board.transform,
            new Vector3(0f, 0f, -0.091f), new Vector3(diameter, 0.024f, diameter),
            cream, Quaternion.Euler(-90f, 0f, 0f));
        CreateShape("Dark outer ring", PrimitiveType.Cylinder, board.transform,
            new Vector3(0f, 0f, -0.11f), new Vector3(diameter * 0.82f, 0.024f, diameter * 0.82f),
            black, Quaternion.Euler(-90f, 0f, 0f));
        CreateShape("Blue scoring ring", PrimitiveType.Cylinder, board.transform,
            new Vector3(0f, 0f, -0.129f), new Vector3(diameter * 0.65f, 0.024f, diameter * 0.65f),
            blue, Quaternion.Euler(-90f, 0f, 0f));
        CreateShape("Red scoring ring", PrimitiveType.Cylinder, board.transform,
            new Vector3(0f, 0f, -0.148f), new Vector3(diameter * 0.48f, 0.024f, diameter * 0.48f),
            red, Quaternion.Euler(-90f, 0f, 0f));
        CreateShape("Gold scoring ring", PrimitiveType.Cylinder, board.transform,
            new Vector3(0f, 0f, -0.167f), new Vector3(diameter * 0.31f, 0.024f, diameter * 0.31f),
            gold, Quaternion.Euler(-90f, 0f, 0f));
        CreateShape("Bullseye", PrimitiveType.Cylinder, board.transform,
            new Vector3(0f, 0f, -0.186f), new Vector3(diameter * 0.14f, 0.024f, diameter * 0.14f),
            red, Quaternion.Euler(-90f, 0f, 0f));

        CreateWorldText("Target label", parent, label, font,
            new Vector3(center.x, top + 0.26f, center.z - 0.12f),
            new Vector2(multiplier > 1 ? 3.7f : 4.3f, 0.42f), 0.32f,
            ArcheryRangePalette.Paper, Quaternion.Euler(0f, 180f, 0f));
        BuildTargetLighting(frame, center.y, top, diameter, metal, glow);
        return target;
    }

    private static void BuildTargetLighting(Transform frame, float targetCenterY,
        float top, float diameter, Material metal, Material glow)
    {
        CreateShape("Target lamp hood", PrimitiveType.Cube, frame,
            new Vector3(0f, top - 0.12f, -0.28f), new Vector3(0.42f, 0.1f, 0.34f), metal);
        GameObject glowLens = CreateShape("Archery Target Glow", PrimitiveType.Sphere, frame,
            new Vector3(0f, top - 0.25f, -0.42f), new Vector3(0.16f, 0.1f, 0.14f), glow);
        Collider lensCollider = glowLens.GetComponent<Collider>();
        if (lensCollider != null)
            Object.DestroyImmediate(lensCollider);

        EnsureTargetSpotlight(frame, targetCenterY, top, diameter);
    }

    private static bool EnsureTargetFixtureVisuals(Transform frame, float top)
    {
        Material metal = AssetDatabase.LoadAssetAtPath<Material>(
            GeneratedFolder + "/M_Archery_DarkMetal.mat");
        Material glow = AssetDatabase.LoadAssetAtPath<Material>(
            GeneratedFolder + "/M_Archery_LanternGlow.mat");
        if (metal == null || glow == null)
            return false;

        bool changed = false;
        if (frame.Find("Target lamp hood") == null)
        {
            CreateShape("Target lamp hood", PrimitiveType.Cube, frame,
                new Vector3(0f, top - 0.12f, -0.28f), new Vector3(0.42f, 0.1f, 0.34f), metal);
            changed = true;
        }

        if (frame.Find("Archery Target Glow") == null)
        {
            CreateShape("Archery Target Glow", PrimitiveType.Sphere, frame,
                new Vector3(0f, top - 0.25f, -0.42f), new Vector3(0.16f, 0.1f, 0.14f), glow);
            changed = true;
        }

        return changed;
    }

    private static void EnsureTargetSpotlight(Transform frame, float targetCenterY,
        float top, float diameter)
    {
        Transform existing = frame.Find(TargetLightName);
        GameObject lightObject = existing != null ? existing.gameObject : new GameObject(TargetLightName);
        lightObject.transform.SetParent(frame, false);

        Vector3 lightPosition = new Vector3(0f, top - 0.38f, -0.54f);
        Vector3 aimPoint = new Vector3(0f, targetCenterY, -0.12f);
        lightObject.transform.localPosition = lightPosition;
        lightObject.transform.localRotation = Quaternion.LookRotation(aimPoint - lightPosition);

        Light light = lightObject.GetComponent<Light>();
        if (light == null)
            light = lightObject.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = new Color(1f, 0.82f, 0.62f);
        light.intensity = diameter > 1.1f ? 6.5f : 5f;
        light.range = diameter > 1.1f ? 6.5f : 5f;
        light.spotAngle = diameter > 1.1f ? 68f : 54f;
        light.innerSpotAngle = diameter > 1.1f ? 46f : 34f;
        light.shadows = LightShadows.None;
        light.lightmapBakeType = LightmapBakeType.Realtime;
    }

    private static void BuildEntranceAndShelter(Transform root, Material timber, Material honey,
        Material metal, Material glow, TMP_FontAsset font, GameObject hangingLampPrefab,
        Material fixtureMaterial, Material bulbMaterial, Material outlineMaterial)
    {
        Transform shelter = ChildRoot("Range Shelter and Welcome Arch", root);
        for (float x = -5.3f; x <= 5.31f; x += 10.6f)
        {
            foreach (float z in new[] { -5.7f, -1.7f })
            {
                CreateShape("Shelter cedar post", PrimitiveType.Cube, shelter,
                    new Vector3(x, 1.62f, z), new Vector3(0.2f, 3.24f, 0.2f), timber);
                CreateShape("Shelter stone footing", PrimitiveType.Cube, shelter,
                    new Vector3(x, 0.12f, z), new Vector3(0.43f, 0.24f, 0.42f), honey);
            }
        }

        CreateShape("Shelter roof canopy", PrimitiveType.Cube, shelter,
            new Vector3(0f, 3.35f, -3.7f), new Vector3(11.3f, 0.24f, 4.7f), timber);
        for (float x = -5f; x <= 5.01f; x += 1f)
            CreateShape("Roof edge batten", PrimitiveType.Cube, shelter,
                new Vector3(x, 3.51f, -3.7f), new Vector3(0.07f, 0.06f, 4.62f), honey);
        CreateBeam("Shelter front beam", shelter,
            new Vector3(-5.4f, 3.04f, -5.8f), new Vector3(5.4f, 3.04f, -5.8f), 0.2f, honey);
        CreateBeam("Shelter rear beam", shelter,
            new Vector3(-5.4f, 3.04f, -1.6f), new Vector3(5.4f, 3.04f, -1.6f), 0.2f, honey);
        CreateShape("Entry signboard", PrimitiveType.Cube, shelter,
            new Vector3(0f, 3.15f, -6.88f), new Vector3(4.8f, 1.32f, 0.18f), timber);
        CreateShape("Entry sign trim", PrimitiveType.Cube, shelter,
            new Vector3(0f, 3.83f, -6.9f), new Vector3(4.95f, 0.09f, 0.22f), honey);
        CreateShape("Entry sign trim", PrimitiveType.Cube, shelter,
            new Vector3(0f, 2.48f, -6.9f), new Vector3(4.95f, 0.09f, 0.22f), honey);
        CreateWorldText("Range entrance sign text", shelter, "PINEHAVEN\nARCHERY RANGE",
            font, new Vector3(0f, 3.14f, -7.01f), new Vector2(4.45f, 1.1f),
            0.48f, ArcheryRangePalette.Paper, Quaternion.Euler(0f, 180f, 0f));

        CreateShape("Range welcome board", PrimitiveType.Cube, shelter,
            new Vector3(0f, 1.1f, -2.15f), new Vector3(3.5f, 1.3f, 0.12f), honey);
        CreateWorldText("Range rules text", shelter, "FIVE SHOTS  30 POINTS TO WIN",
            font, new Vector3(0f, 1.12f, -2.23f), new Vector2(3.28f, 0.55f),
            0.27f, ArcheryRangePalette.Ink, Quaternion.Euler(0f, 180f, 0f));

        CreateLantern(shelter, new Vector3(-4.5f, 2.55f, -3.6f), metal, glow);
        CreateLantern(shelter, new Vector3(4.5f, 2.55f, -3.6f), metal, glow);
        BuildHangingLights(shelter, hangingLampPrefab, fixtureMaterial, bulbMaterial,
            outlineMaterial, metal, glow);
    }

    private static void BuildHangingLights(Transform shelter, GameObject prefab,
        Material fixtureMaterial, Material bulbMaterial, Material outlineMaterial,
        Material fallbackMetal, Material fallbackGlow)
    {
        Vector3[] positions =
        {
            new Vector3(-3.25f, 3.03f, -3.72f),
            new Vector3(0f, 3.03f, -3.72f),
            new Vector3(3.25f, 3.03f, -3.72f)
        };

        if (prefab == null)
        {
            Debug.LogWarning("The existing ceiling-lamp prefab could not be found; using the range's generated lanterns instead.");
            foreach (Vector3 position in positions)
            {
                CreateBeam("Pendant cord", shelter,
                    new Vector3(position.x, 3.22f, position.z),
                    new Vector3(position.x, 2.83f, position.z), 0.035f, fallbackMetal);
                CreateLantern(shelter, new Vector3(position.x, 2.68f, position.z),
                    fallbackMetal, fallbackGlow);
            }
            return;
        }

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject fixture = PrefabUtility.InstantiatePrefab(prefab,
                shelter.gameObject.scene) as GameObject;
            if (fixture == null)
                continue;

            fixture.name = "Archery Pendant Light " + (i + 1).ToString("00");
            fixture.transform.SetParent(shelter, false);
            fixture.transform.localPosition = positions[i];
            fixture.transform.localRotation = Quaternion.identity;
            fixture.transform.localScale = Vector3.one * 0.6f;

            Renderer[] renderers = fixture.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = renderer.sharedMaterials;
                if (materials.Length > 0 && fixtureMaterial != null)
                    materials[0] = fixtureMaterial;
                if (materials.Length > 1 && outlineMaterial != null)
                    materials[1] = outlineMaterial;
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                EditorUtility.SetDirty(renderer);
            }

            if (renderers.Length == 0)
                continue;

            Bounds bounds = renderers[0].bounds;
            for (int j = 1; j < renderers.Length; j++)
                bounds.Encapsulate(renderers[j].bounds);

            float bulbDiameter = Mathf.Clamp(bounds.size.x * 0.5f, 0.11f, 0.14f);
            Vector3 bulbPosition = new Vector3(bounds.center.x,
                bounds.min.y - bulbDiameter * 0.45f, bounds.center.z);

            if (bulbMaterial != null)
            {
                GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bulb.name = "Pendant bulb glow";
                bulb.transform.SetParent(fixture.transform, false);
                bulb.transform.position = bulbPosition;
                Vector3 parentScale = fixture.transform.lossyScale;
                bulb.transform.localScale = new Vector3(
                    bulbDiameter / Mathf.Max(0.001f, parentScale.x),
                    bulbDiameter / Mathf.Max(0.001f, parentScale.y),
                    bulbDiameter / Mathf.Max(0.001f, parentScale.z));
                Renderer bulbRenderer = bulb.GetComponent<Renderer>();
                bulbRenderer.sharedMaterial = bulbMaterial;
                bulbRenderer.shadowCastingMode = ShadowCastingMode.Off;
                bulbRenderer.receiveShadows = false;
                Object.DestroyImmediate(bulb.GetComponent<Collider>());
            }

            GameObject lightObject = new GameObject("Pendant warm light");
            lightObject.transform.SetParent(fixture.transform, false);
            lightObject.transform.position = bulbPosition;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.78f, 0.58f);
            light.intensity = 4f;
            light.range = 8f;
            light.lightmapBakeType = LightmapBakeType.Realtime;
            light.shadows = LightShadows.None;
            EditorUtility.SetDirty(light);
        }
    }

    private static void BuildEquipment(Transform root, ArcheryRangeRuntime runtime, Material timber,
        Material honey, Material metal, Material shaft, Material feather, Material aimGuide)
    {
        Transform station = ChildRoot("Equipment Station", root);

        Transform bowStand = new GameObject("Bow Stand").transform;
        bowStand.SetParent(station, false);
        bowStand.localPosition = new Vector3(-5.15f, 0f, -3.45f);
        BoxCollider bowStandCollider = bowStand.gameObject.AddComponent<BoxCollider>();
        bowStandCollider.center = new Vector3(0f, 1.02f, 0f);
        bowStandCollider.size = new Vector3(1.15f, 2.1f, 0.72f);
        bowStand.gameObject.AddComponent<ArcheryBowStand>();
        BuildStandFrame(bowStand, timber, honey);

        Transform bowObject = new GameObject("Practice Bow").transform;
        bowObject.SetParent(station, false);
        bowObject.localPosition = new Vector3(-5.15f, 1.24f, -3.36f);
        BuildBowModel(bowObject, timber, honey, metal, feather);
        BoxCollider bowCollider = bowObject.gameObject.AddComponent<BoxCollider>();
        bowCollider.center = Vector3.zero;
        bowCollider.size = new Vector3(0.62f, 1.85f, 0.2f);
        ArcheryBowInteractable bow = bowObject.gameObject.AddComponent<ArcheryBowInteractable>();
        LineRenderer bowstring = CreateBowstring(bowObject, metal);
        bow.Configure(bowstring);

        Transform rack = new GameObject("Arrow Quiver").transform;
        rack.SetParent(station, false);
        rack.localPosition = new Vector3(5.1f, 0f, -3.45f);
        rack.gameObject.AddComponent<BoxCollider>().size = new Vector3(1.5f, 1.9f, 0.8f);
        ArcheryArrowRack arrowRack = rack.gameObject.AddComponent<ArcheryArrowRack>();
        BuildQuiver(rack, timber, honey, metal, shaft, feather);

        GameObject[] visibleArrows = new GameObject[ArcheryArrowRack.RackCapacity];
        for (int i = 0; i < visibleArrows.Length; i++)
        {
            Transform arrowVisual = new GameObject("Quiver arrow " + (i + 1).ToString("00")).transform;
            arrowVisual.SetParent(rack, false);
            arrowVisual.localPosition = new Vector3(-0.42f + i * 0.21f, 1.42f + (i % 2) * 0.06f, 0.06f);
            BuildArrowVisual(arrowVisual, shaft, feather, metal);
            Collider[] childColliders = arrowVisual.GetComponentsInChildren<Collider>();
            foreach (Collider childCollider in childColliders)
                Object.DestroyImmediate(childCollider);
            visibleArrows[i] = arrowVisual.gameObject;
        }
        arrowRack.Configure(runtime, visibleArrows);

        GameObject prototype = new GameObject("Arrow Prototype");
        prototype.transform.SetParent(station, false);
        prototype.transform.localPosition = new Vector3(0f, -30f, 0f);
        Rigidbody body = prototype.AddComponent<Rigidbody>();
        body.mass = 0.08f;
        body.useGravity = false;
        body.isKinematic = true;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        CapsuleCollider capsule = prototype.AddComponent<CapsuleCollider>();
        capsule.direction = 2;
        capsule.radius = 0.034f;
        capsule.height = 1.42f;
        capsule.center = Vector3.zero;
        ArcheryArrowProjectile projectile = prototype.AddComponent<ArcheryArrowProjectile>();
        projectile.Configure(runtime);
        BuildArrowVisual(prototype.transform, shaft, feather, metal);
        BuildArrowTrajectoryDashes(prototype.transform, aimGuide);
        foreach (Collider childCollider in prototype.GetComponentsInChildren<Collider>())
            if (childCollider != capsule)
                Object.DestroyImmediate(childCollider);
        prototype.SetActive(false);
    }

    private static void BuildStandFrame(Transform stand, Material timber, Material honey)
    {
        CreateShape("Bow stand base", PrimitiveType.Cube, stand,
            new Vector3(0f, 0.12f, 0f), new Vector3(1.45f, 0.22f, 0.68f), timber);
        CreateShape("Bow stand upright", PrimitiveType.Cube, stand,
            new Vector3(0f, 0.92f, 0.05f), new Vector3(0.17f, 1.55f, 0.17f), timber);
        CreateShape("Bow lower cradle", PrimitiveType.Cube, stand,
            new Vector3(0f, 0.33f, -0.02f), new Vector3(0.68f, 0.12f, 0.32f), honey);
        CreateShape("Bow upper hook", PrimitiveType.Cube, stand,
            new Vector3(0f, 1.56f, -0.02f), new Vector3(0.7f, 0.13f, 0.3f), honey);
        CreateShape("Stand metal cap", PrimitiveType.Sphere, stand,
            new Vector3(0f, 1.82f, 0.05f), new Vector3(0.24f, 0.12f, 0.24f), honey);
    }

    private static void BuildBowModel(Transform bow, Material timber, Material honey, Material metal,
        Material gripMaterial)
    {
        Vector3[] points =
        {
            new Vector3(0f, -0.86f, 0f), new Vector3(0.17f, -0.62f, 0f),
            new Vector3(0.26f, -0.32f, 0f), new Vector3(0.28f, 0f, 0f),
            new Vector3(0.24f, 0.34f, 0f), new Vector3(0.15f, 0.64f, 0f),
            new Vector3(0f, 0.88f, 0f)
        };
        for (int i = 0; i < points.Length - 1; i++)
            CreateCylinderBeam("Carved bow limb", bow, points[i], points[i + 1],
                i == 2 || i == 3 ? 0.1f : 0.075f, i % 2 == 0 ? timber : honey);
        CreateShape("Leather bow grip", PrimitiveType.Cylinder, bow,
            new Vector3(0.27f, -0.015f, 0.01f), new Vector3(0.12f, 0.2f, 0.12f),
            gripMaterial, Quaternion.Euler(0f, 0f, 90f));
        CreateShape("Grip wrap accent", PrimitiveType.Cube, bow,
            new Vector3(0.27f, 0f, 0.045f), new Vector3(0.06f, 0.06f, 0.18f), honey);
        CreateShape("Upper nock", PrimitiveType.Sphere, bow,
            new Vector3(0f, 0.87f, 0f), new Vector3(0.11f, 0.09f, 0.11f), metal);
        CreateShape("Lower nock", PrimitiveType.Sphere, bow,
            new Vector3(0f, -0.86f, 0f), new Vector3(0.11f, 0.09f, 0.11f), metal);
    }

    private static LineRenderer CreateBowstring(Transform bow, Material stringMaterial)
    {
        GameObject lineObject = new GameObject("Waxed bowstring");
        lineObject.transform.SetParent(bow, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.positionCount = 3;
        line.widthMultiplier = 0.018f;
        line.numCapVertices = 2;
        line.sharedMaterial = stringMaterial;
        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;
        return line;
    }

    private static void BuildQuiver(Transform rack, Material timber, Material honey,
        Material metal, Material shaft, Material feather)
    {
        CreateShape("Arrow quiver barrel", PrimitiveType.Cylinder, rack,
            new Vector3(0f, 0.76f, 0f), new Vector3(0.67f, 0.78f, 0.67f), timber);
        CreateShape("Quiver leather band", PrimitiveType.Cylinder, rack,
            new Vector3(0f, 1.12f, 0f), new Vector3(0.7f, 0.09f, 0.7f), honey);
        CreateShape("Quiver leather band", PrimitiveType.Cylinder, rack,
            new Vector3(0f, 0.42f, 0f), new Vector3(0.7f, 0.07f, 0.7f), honey);
        CreateShape("Quiver side support", PrimitiveType.Cube, rack,
            new Vector3(0f, 0.7f, 0.43f), new Vector3(1.16f, 0.2f, 0.15f), timber);
        CreateShape("Quiver foot", PrimitiveType.Cube, rack,
            new Vector3(0f, 0.12f, 0f), new Vector3(1.5f, 0.22f, 0.82f), timber);
        CreateShape("Quiver brace", PrimitiveType.Cube, rack,
            new Vector3(-0.55f, 0.54f, 0.12f), new Vector3(0.12f, 0.84f, 0.14f), honey);
        CreateShape("Quiver brace", PrimitiveType.Cube, rack,
            new Vector3(0.55f, 0.54f, 0.12f), new Vector3(0.12f, 0.84f, 0.14f), honey);
    }

    private static void BuildArrowVisual(Transform arrow, Material shaft, Material feather, Material metal)
    {
        CreateShape("Wooden arrow shaft", PrimitiveType.Cylinder, arrow,
            new Vector3(0f, 0f, 0f), new Vector3(0.035f, 0.7f, 0.035f), shaft,
            Quaternion.Euler(90f, 0f, 0f));
        CreateShape("Steel arrow head", PrimitiveType.Cube, arrow,
            new Vector3(0f, 0f, 0.73f), new Vector3(0.055f, 0.055f, 0.19f), metal);
        CreateShape("Arrow nock", PrimitiveType.Cube, arrow,
            new Vector3(0f, 0f, -0.73f), new Vector3(0.08f, 0.075f, 0.075f), metal);
        CreateShape("Arrow fletching", PrimitiveType.Cube, arrow,
            new Vector3(-0.047f, 0f, -0.49f), new Vector3(0.06f, 0.18f, 0.16f), feather,
            Quaternion.Euler(0f, 0f, -24f));
        CreateShape("Arrow fletching", PrimitiveType.Cube, arrow,
            new Vector3(0.047f, 0f, -0.49f), new Vector3(0.06f, 0.18f, 0.16f), feather,
            Quaternion.Euler(0f, 0f, 24f));
        CreateShape("Arrow fletching", PrimitiveType.Cube, arrow,
            new Vector3(0f, 0.053f, -0.49f), new Vector3(0.18f, 0.06f, 0.16f), feather);
    }

    private static void BuildArrowTrajectoryDashes(Transform arrow, Material material)
    {
        Color nearColor = new Color(1f, 0.98f, 0.58f, 1f);
        Color farColor = new Color(1f, 0.66f, 0.2f, 1f);

        for (int i = 0; i < AimGuideDashCount; i++)
        {
            GameObject dashObject = new GameObject("Aim path dash " + (i + 1).ToString("00"));
            dashObject.transform.SetParent(arrow, false);
            LineRenderer line = dashObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.widthMultiplier = 0.05f;
            line.numCapVertices = 4;
            line.alignment = LineAlignment.View;
            line.sharedMaterial = material;
            Color dashColor = Color.Lerp(nearColor, farColor,
                i / (float)(AimGuideDashCount - 1));
            line.startColor = dashColor;
            line.endColor = dashColor;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
        }
    }

    private static void CreateHud(Scene scene, TMP_FontAsset font, out GameObject panel,
        out TMP_Text scoreText, out TMP_Text goalText, out TMP_Text shotsText,
        out TMP_Text messageText, out Image chargeFill)
    {
        GameObject canvasObject = new GameObject(HudName,
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        SceneManager.MoveGameObjectToScene(canvasObject, scene);
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        panel = CreateUIRect("Range HUD Content", canvasObject.transform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        GameObject scoreCard = CreateUIRect("Range Score Panel", panel.transform,
            Vector2.one, Vector2.one, Vector2.one, new Vector2(-28f, -28f),
            new Vector2(406f, 262f));
        Image panelImage = scoreCard.AddComponent<Image>();
        panelImage.color = new Color32(17, 27, 24, 248);
        panelImage.raycastTarget = false;
        Outline outline = scoreCard.AddComponent<Outline>();
        outline.effectColor = new Color32(231, 184, 80, 220);
        outline.effectDistance = new Vector2(2f, -2f);

        GameObject accent = CreateUIRect("Panel gold accent", scoreCard.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -1f), new Vector2(406f, 5f));
        Image accentImage = accent.AddComponent<Image>();
        accentImage.color = ArcheryRangePalette.Gold;
        accentImage.raycastTarget = false;

        CreateText(scoreCard.transform, "Range title", "PINEHAVEN ARCHERY RANGE",
            font, 20f, ArcheryRangePalette.Gold, FontStyles.Bold,
            new Vector2(22f, -17f), new Vector2(360f, 28f), new Vector2(0f, 1f));
        scoreText = CreateText(scoreCard.transform, "Range score", "00",
            font, 50f, ArcheryRangePalette.Paper, FontStyles.Bold,
            new Vector2(22f, -49f), new Vector2(170f, 64f), new Vector2(0f, 1f));
        goalText = CreateText(scoreCard.transform, "Range goal", "GOAL  30 PTS",
            font, 18f, ArcheryRangePalette.Gold, FontStyles.Bold,
            new Vector2(208f, -74f), new Vector2(170f, 28f), new Vector2(0f, 1f));
        shotsText = CreateText(scoreCard.transform, "Range shots", "SHOTS  0 / 5",
            font, 22f, ArcheryRangePalette.Paper, FontStyles.Bold,
            new Vector2(22f, -119f), new Vector2(360f, 32f), new Vector2(0f, 1f));
        messageText = CreateText(scoreCard.transform, "Range instruction", "Pick up the bow and an arrow from the shelter",
            font, 17f, ArcheryRangePalette.Paper, FontStyles.Bold,
            new Vector2(22f, -157f), new Vector2(360f, 42f), new Vector2(0f, 1f));
        messageText.textWrappingMode = TextWrappingModes.Normal;

        CreateText(scoreCard.transform, "Draw label", "DRAW POWER",
            font, 14f, ArcheryRangePalette.Gold, FontStyles.Bold,
            new Vector2(22f, -215f), new Vector2(104f, 20f), new Vector2(0f, 1f));
        GameObject bar = CreateUIRect("Draw bar background", scoreCard.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(132f, -217f), new Vector2(246f, 16f));
        Image barBackground = bar.AddComponent<Image>();
        barBackground.color = new Color32(55, 70, 61, 255);
        barBackground.raycastTarget = false;
        GameObject fill = CreateUIRect("Draw bar fill", bar.transform,
            Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        chargeFill = fill.AddComponent<Image>();
        chargeFill.color = ArcheryRangePalette.Gold;
        chargeFill.type = Image.Type.Filled;
        chargeFill.fillMethod = Image.FillMethod.Horizontal;
        chargeFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        chargeFill.fillAmount = 0f;
        chargeFill.raycastTarget = false;

        CreateControlCard(panel.transform, font);
        panel.SetActive(false);
    }

    private static void CreateControlCard(Transform parent, TMP_FontAsset font)
    {
        GameObject card = CreateUIRect("Range Control Card", parent.transform,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 22f), new Vector2(780f, 184f));
        Image image = card.AddComponent<Image>();
        image.color = new Color32(17, 27, 24, 248);
        image.raycastTarget = false;
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = new Color32(231, 184, 80, 220);
        outline.effectDistance = new Vector2(2f, -2f);

        CreateText(card.transform, "Control card title", "HOW TO PLAY",
            font, 18f, ArcheryRangePalette.Gold, FontStyles.Bold,
            new Vector2(20f, -12f), new Vector2(740f, 24f), new Vector2(0f, 1f));
        CreateControlStep(card.transform, font, 0, "PICK UP THE GEAR", "E / LEFT CLICK",
            "Get the bow at the stand and an arrow from the rack");
        CreateControlStep(card.transform, font, 1, "AIM AND DRAW", "HOLD RIGHT MOUSE",
            "Aim at a target and hold to draw");
        CreateControlStep(card.transform, font, 2, "RELEASE THE ARROW", "RELEASE RIGHT MOUSE",
            "Let go of the button to shoot");
        CreateText(card.transform, "Control card footer",
            "Return arrows with E or left click    Press R to restart",
            font, 14f, ArcheryRangePalette.SoftText, FontStyles.Normal,
            new Vector2(20f, -157f), new Vector2(740f, 20f), new Vector2(0f, 1f));
    }

    private static void CreateControlStep(Transform parent, TMP_FontAsset font, int index,
        string section, string key, string description)
    {
        float x = 20f + index * 250f;
        CreateText(parent, "Instruction section " + (index + 1),
            (index + 1).ToString("00") + "  " + section,
            font, 14f, ArcheryRangePalette.Gold, FontStyles.Bold,
            new Vector2(x, -41f), new Vector2(230f, 20f), new Vector2(0f, 1f));

        GameObject keyCap = CreateUIRect("Control key " + (index + 1), parent,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(x, -63f), new Vector2(230f, 27f));
        Image keyImage = keyCap.AddComponent<Image>();
        keyImage.color = new Color32(46, 60, 52, 255);
        keyImage.raycastTarget = false;
        Outline keyOutline = keyCap.AddComponent<Outline>();
        keyOutline.effectColor = new Color32(231, 184, 80, 150);
        keyOutline.effectDistance = new Vector2(1f, -1f);
        CreateText(keyCap.transform, "Control key label " + (index + 1), key,
            font, 16f, ArcheryRangePalette.Paper, FontStyles.Bold,
            new Vector2(10f, -1f), new Vector2(210f, 24f), new Vector2(0f, 1f));

        TMP_Text descriptionText = CreateText(parent, "Instruction detail " + (index + 1),
            description, font, 14f, ArcheryRangePalette.SoftText, FontStyles.Normal,
            new Vector2(x, -95f), new Vector2(230f, 42f), new Vector2(0f, 1f));
        descriptionText.textWrappingMode = TextWrappingModes.Normal;
    }
    private static GameObject CreateUIRect(string name, Transform parent, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject item = new GameObject(name, typeof(RectTransform));
        item.transform.SetParent(parent, false);
        RectTransform rect = item.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return item;
    }

    private static TMP_Text CreateText(Transform parent, string name, string content,
        TMP_FontAsset font, float size, Color color, FontStyles style,
        Vector2 anchoredPosition, Vector2 rectSize, Vector2 pivot)
    {
        GameObject textObject = CreateUIRect(name, parent, new Vector2(0f, 1f),
            new Vector2(0f, 1f), pivot, anchoredPosition, rectSize);
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        text.margin = Vector4.zero;
        return text;
    }

    private static void CreateWorldText(string name, Transform parent, string content,
        TMP_FontAsset font, Vector3 localPosition, Vector2 size, float fontSize,
        Color color, Quaternion localRotation)
    {
        GameObject labelObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshPro));
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = localPosition;
        labelObject.transform.localRotation = localRotation;
        RectTransform rect = labelObject.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        TextMeshPro label = labelObject.GetComponent<TextMeshPro>();
        label.font = font;
        label.text = content;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.Normal;
    }

    private static void BuildApproach(Transform root, Material stone, Material timber)
    {
        Transform approach = ChildRoot("Stone Approach from Court", root);
        Vector3[] points =
        {
            new Vector3(-17.8f, 0f, -6.1f),
            new Vector3(-20.1f, 0f, -6.85f),
            new Vector3(-23.5f, 0f, -7.15f),
            new Vector3(-27f, 0f, -7.35f)
        };
        int stoneCount = 16;
        for (int i = 0; i < stoneCount; i++)
        {
            float t = i / (float)(stoneCount - 1);
            Vector3 position = SamplePolyline(points, t);
            position.y = -0.015f;
            float angle = (i % 2 == 0 ? -4f : 5f);
            CreateShape("Approach stepping stone " + (i + 1).ToString("00"),
                PrimitiveType.Cube, approach, position,
                new Vector3(0.85f + (i % 3) * 0.12f, 0.08f, 0.56f), stone,
                Quaternion.Euler(0f, angle, 0f));
        }

        CreateShape("Path edge lantern base", PrimitiveType.Cube, approach,
            new Vector3(-27.9f, 0.1f, -7.25f), new Vector3(0.42f, 0.2f, 0.42f), timber);
        CreateShape("Path edge lantern", PrimitiveType.Sphere, approach,
            new Vector3(-27.9f, 0.9f, -7.25f), new Vector3(0.31f, 0.42f, 0.31f), timber);
    }

    private static Vector3 SamplePolyline(Vector3[] points, float t)
    {
        float scaled = Mathf.Clamp01(t) * (points.Length - 1);
        int segment = Mathf.Min(points.Length - 2, Mathf.FloorToInt(scaled));
        return Vector3.Lerp(points[segment], points[segment + 1], scaled - segment);
    }

    private static void CreateLantern(Transform parent, Vector3 position, Material metal, Material glow)
    {
        CreateShape("Lantern housing", PrimitiveType.Cube, parent,
            position, new Vector3(0.34f, 0.44f, 0.34f), metal);
        CreateShape("Lantern glass", PrimitiveType.Sphere, parent,
            position, new Vector3(0.24f, 0.32f, 0.24f), glow);
        CreateShape("Lantern hood", PrimitiveType.Cube, parent,
            position + Vector3.up * 0.27f, new Vector3(0.46f, 0.08f, 0.46f), metal);
        GameObject lightObject = new GameObject("Warm shelter light");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.69f, 0.43f);
        light.intensity = 1.4f;
        light.range = 8.5f;
        light.shadows = LightShadows.None;
    }

    private static void AddBarrierCollider(string name, Transform parent, Vector3 center, Vector3 size)
    {
        GameObject barrier = new GameObject(name, typeof(BoxCollider));
        barrier.transform.SetParent(parent, false);
        barrier.transform.localPosition = center;
        barrier.GetComponent<BoxCollider>().size = size;
    }

    private static void CreateBeam(string name, Transform parent, Vector3 start,
        Vector3 end, float thickness, Material material)
    {
        Vector3 direction = end - start;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beam.name = name;
        beam.transform.SetParent(parent, false);
        beam.transform.localPosition = (start + end) * 0.5f;
        beam.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
        beam.transform.localScale = new Vector3(thickness, direction.magnitude, thickness);
        RemoveCollider(beam);
        Renderer renderer = beam.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
    }

    private static void CreateCylinderBeam(string name, Transform parent, Vector3 start,
        Vector3 end, float diameter, Material material)
    {
        Vector3 direction = end - start;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = name;
        beam.transform.SetParent(parent, false);
        beam.transform.localPosition = (start + end) * 0.5f;
        beam.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
        beam.transform.localScale = new Vector3(diameter, direction.magnitude * 0.5f, diameter);
        RemoveCollider(beam);
        beam.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static GameObject CreateShape(string name, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material,
        Quaternion? localRotation = null)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = localPosition;
        shape.transform.localScale = localScale;
        shape.transform.localRotation = localRotation ?? Quaternion.identity;
        RemoveCollider(shape);
        Renderer renderer = shape.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.On;
        renderer.receiveShadows = true;
        return shape;
    }

    private static void RemoveCollider(GameObject target)
    {
        Collider collider = target.GetComponent<Collider>();
        if (collider != null)
            Object.DestroyImmediate(collider);
    }

    private static Transform ChildRoot(string name, Transform parent)
    {
        Transform child = new GameObject(name).transform;
        child.SetParent(parent, false);
        return child;
    }

    private static GameObject[] FindRackArrows(Transform root)
    {
        Transform rack = root.Find("Equipment Station/Arrow Quiver");
        if (rack == null)
            return new GameObject[0];

        List<GameObject> arrows = new List<GameObject>();
        for (int i = 0; i < rack.childCount; i++)
        {
            Transform child = rack.GetChild(i);
            if (child.name.StartsWith("Quiver arrow"))
                arrows.Add(child.gameObject);
        }
        return arrows.ToArray();
    }

    private static TMP_FontAsset EnsureTmpFont()
    {
        if (TMP_Settings.defaultFontAsset != null)
            return TMP_Settings.defaultFontAsset;

        TMP_PackageResourceImporter.ImportResources(true, false, false);
        AssetDatabase.Refresh();
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null)
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        return font;
    }

    private static Material LoadMaterial(string sourcePath, string fallbackName,
        Color fallbackColor, float metallic, float smoothness)
    {
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(sourcePath);
        return existing != null ? existing : CreateMaterial(fallbackName, fallbackColor, metallic, smoothness);
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = GeneratedFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material LoadOrCreateAimGuideMaterial()
    {
        string path = GeneratedFolder + "/M_Archery_AimGuide.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                return null;

            material = new Material(shader) { name = "M_Archery_AimGuide" };
            AssetDatabase.CreateAsset(material, path);
        }

        Color gold = new Color(1f, 0.92f, 0.32f, 1f);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", gold);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", gold);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateEmissiveMaterial(string name, Color color, Color emission)
    {
        Material material = CreateMaterial(name, color, 0f, 0.25f);
        material.EnableKeyword("_EMISSION");
        if (material.HasProperty("_EmissionColor"))
            material.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Art"))
            AssetDatabase.CreateFolder("Assets", "Art");
        if (!AssetDatabase.IsValidFolder("Assets/Art/Generated"))
            AssetDatabase.CreateFolder("Assets/Art", "Generated");
        if (!AssetDatabase.IsValidFolder(GeneratedFolder))
            AssetDatabase.CreateFolder("Assets/Art/Generated", "ArcheryRange");
    }
}
