using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>Adds the town clock tower and cabin wall clock without rebuilding existing scene objects.</summary>
public static class CabinClockSystemTool
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string WallClockAssetPath = "Assets/ExternalAssets/Models/WallClock_AnalogClock_PolyByGoogle/1345 Analog Clock.obj";
    private const string MaterialFolder = "Assets/Art/Generated/Clocks";

    [MenuItem("Cabin/Add Town Clock and Wall Clock")]
    private static void AddClocks()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            EditorUtility.DisplayDialog("Add Clocks", "Open Cabin_Main before adding the clocks.", "OK");
            return;
        }

        if (GameObject.Find("Clock Installations") != null)
        {
            EditorUtility.DisplayDialog("Add Clocks", "The town clock and wall clock are already in this scene.", "OK");
            return;
        }

        GameObject wallClockAsset = AssetDatabase.LoadAssetAtPath<GameObject>(WallClockAssetPath);
        if (wallClockAsset == null)
        {
            EditorUtility.DisplayDialog("Add Clocks",
                "The imported wall clock model is missing. Check ASSET_SOURCES.md and the ExternalAssets folder.", "OK");
            return;
        }

        EnsureFolder("Assets/Art", "Generated");
        EnsureFolder("Assets/Art/Generated", "Clocks");

        CabinLightingController lighting = FindLightingController();
        if (lighting == null)
        {
            EditorUtility.DisplayDialog("Add Clocks", "CabinLightingController was not found in Cabin_Main.", "OK");
            return;
        }

        SerializedObject lightingSettings = new SerializedObject(lighting);
        SerializedProperty fullDay = lightingSettings.FindProperty("fullDaySeconds");
        if (fullDay != null)
            fullDay.floatValue = 86400f;
        SerializedProperty transitionDuration = lightingSettings.FindProperty("transitionDurationSeconds");
        if (transitionDuration != null)
            transitionDuration.floatValue = 3f;
        lightingSettings.ApplyModifiedProperties();
        EditorUtility.SetDirty(lighting);

        Material bezel = CreateMaterial("M_Clock_BurnishedBronze", new Color(0.38f, 0.24f, 0.10f), 0.72f, 0.68f);
        Material brass = CreateMaterial("M_Clock_HandBrass", new Color(0.68f, 0.47f, 0.20f), 0.62f, 0.76f);
        Material dial = CreateMaterial("M_Clock_WarmIvory", new Color(0.86f, 0.78f, 0.61f), 0.08f, 0.34f);
        Material markings = CreateMaterial("M_Clock_DarkMarkings", new Color(0.13f, 0.09f, 0.055f), 0.16f, 0.46f);
        Material secondHand = CreateMaterial("M_Clock_RedSecondHand", new Color(0.44f, 0.13f, 0.075f), 0.28f, 0.58f);
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Add town clock and wall clock");
        GameObject installations = new GameObject("Clock Installations");
        Undo.RegisterCreatedObjectUndo(installations, "Add town clock and wall clock");
        SceneManager.MoveGameObjectToScene(installations, scene);

        GameObject tower = BuildTower(installations.transform, lighting, bezel, brass, dial, markings, secondHand);
        BuildWallClock(installations.transform, wallClockAsset, lighting, bezel, brass, dial, markings, secondHand);
        BuildClockLantern(tower.transform);

        EditorUtility.SetDirty(installations);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = installations;
        Debug.Log("Clock installation complete: finished town clock tower at the end of the main walkway, plus the animated cabin wall clock. Existing scene objects were left in place.");
    }

    [MenuItem("Cabin/Rebuild Town and Wall Clocks")]
    private static void RebuildClocks()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            EditorUtility.DisplayDialog("Rebuild Clocks", "Open Cabin_Main before rebuilding the clocks.", "OK");
            return;
        }

        GameObject existing = GameObject.Find("Clock Installations");
        if (existing != null)
            Undo.DestroyObjectImmediate(existing);
        AddClocks();
    }

    private static GameObject BuildTower(Transform parent, CabinLightingController lighting,
        Material bezel, Material brass, Material dial, Material markings, Material secondHand)
    {
        GameObject tower = new GameObject("Town Clock Tower");
        tower.transform.SetParent(parent, false);
        // The imported bell-tower mesh is skeletal, so the final town tower is built as a
        // finished low-poly stone-and-brick landmark. It sits directly beyond the last
        // main walkway slab, centered on the path rather than beside the cabin door.
        tower.transform.localPosition = new Vector3(0f, 0f, -31.15f);

        Material brick = CreateMaterial("M_Clock_TowerBrick", new Color(0.49f, 0.26f, 0.19f), 0f, 0.22f);
        Material sandstone = CreateMaterial("M_Clock_TowerSandstone", new Color(0.78f, 0.66f, 0.49f), 0f, 0.24f);
        Material roof = CreateMaterial("M_Clock_TowerPatinaRoof", new Color(0.18f, 0.34f, 0.30f), 0.08f, 0.34f);
        Material recess = CreateMaterial("M_Clock_TowerWindowRecess", new Color(0.12f, 0.17f, 0.18f), 0f, 0.2f);
        Material wood = CreateMaterial("M_Clock_TowerDoor", new Color(0.25f, 0.12f, 0.065f), 0f, 0.25f);

        CreatePrimitive("Clock Tower Stone Plinth", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 0.23f, 0f), new Vector3(3.8f, 0.46f, 3.8f), sandstone, true);
        CreatePrimitive("Tower Base Moulding", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 0.55f, 0f), new Vector3(3.35f, 0.18f, 3.35f), sandstone, false);

        CreatePrimitive("Brick Tower Shaft", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 2.42f, 0f), new Vector3(2.98f, 3.72f, 2.98f), brick, false);

        // Stone quoins finish the four shaft corners and make the structure read as masonry.
        for (int xSide = -1; xSide <= 1; xSide += 2)
        for (int zSide = -1; zSide <= 1; zSide += 2)
            CreatePrimitive("Stone Corner Quoin", PrimitiveType.Cube, tower.transform,
                new Vector3(xSide * 1.41f, 2.42f, zSide * 1.41f),
                new Vector3(0.24f, 3.72f, 0.24f), sandstone, false);

        AddTowerWindows(tower.transform, recess, sandstone);

        // The entrance faces the cabin, which is along +Z from the tower.
        CreatePrimitive("Tower Door Stone Surround", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 1.16f, 1.51f), new Vector3(0.86f, 1.82f, 0.12f), sandstone, false);
        CreatePrimitive("Tower Entry Door", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 1.12f, 1.58f), new Vector3(0.59f, 1.45f, 0.07f), wood, false);
        CreatePrimitive("Tower Door Panel", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 1.13f, 1.625f), new Vector3(0.38f, 1.16f, 0.02f), recess, false);

        CreatePrimitive("Clock Chamber Lower Cornice", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 4.38f, 0f), new Vector3(3.42f, 0.24f, 3.42f), sandstone, false);
        CreatePrimitive("Clock Chamber Brickwork", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 5.25f, 0f), new Vector3(3.16f, 1.58f, 3.16f), brick, false);
        for (int xSide = -1; xSide <= 1; xSide += 2)
        for (int zSide = -1; zSide <= 1; zSide += 2)
            CreatePrimitive("Clock Chamber Stone Pier", PrimitiveType.Cube, tower.transform,
                new Vector3(xSide * 1.50f, 5.25f, zSide * 1.50f),
                new Vector3(0.20f, 1.58f, 0.20f), sandstone, false);
        CreatePrimitive("Clock Chamber Upper Cornice", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 6.13f, 0f), new Vector3(3.58f, 0.24f, 3.58f), sandstone, false);

        float faceY = 5.25f;
        float faceOffset = 3.16f * 0.5f + 0.045f;
        float radius = 0.70f;
        CreateClockFace(tower.transform, "Clock Face - Front", new Vector3(0f, faceY, faceOffset),
            Quaternion.identity, radius, lighting, bezel, brass, dial, markings, secondHand);
        CreateClockFace(tower.transform, "Clock Face - Back", new Vector3(0f, faceY, -faceOffset),
            Quaternion.Euler(0f, 180f, 0f), radius, lighting, bezel, brass, dial, markings, secondHand);
        CreateClockFace(tower.transform, "Clock Face - East", new Vector3(faceOffset, faceY, 0f),
            Quaternion.Euler(0f, 90f, 0f), radius, lighting, bezel, brass, dial, markings, secondHand);
        CreateClockFace(tower.transform, "Clock Face - West", new Vector3(-faceOffset, faceY, 0f),
            Quaternion.Euler(0f, -90f, 0f), radius, lighting, bezel, brass, dial, markings, secondHand);

        // A compact, intentional belfry sits above the clock chamber.
        for (int xSide = -1; xSide <= 1; xSide += 2)
        for (int zSide = -1; zSide <= 1; zSide += 2)
            CreatePrimitive("Belfry Stone Column", PrimitiveType.Cube, tower.transform,
                new Vector3(xSide * 1.25f, 6.75f, zSide * 1.25f),
                new Vector3(0.20f, 0.88f, 0.20f), sandstone, false);
        CreatePrimitive("Belfry Front Lintel", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 7.16f, 1.26f), new Vector3(2.7f, 0.18f, 0.20f), sandstone, false);
        CreatePrimitive("Belfry Back Lintel", PrimitiveType.Cube, tower.transform,
            new Vector3(0f, 7.16f, -1.26f), new Vector3(2.7f, 0.18f, 0.20f), sandstone, false);
        CreatePrimitive("Belfry East Lintel", PrimitiveType.Cube, tower.transform,
            new Vector3(1.26f, 7.16f, 0f), new Vector3(0.20f, 0.18f, 2.7f), sandstone, false);
        CreatePrimitive("Belfry West Lintel", PrimitiveType.Cube, tower.transform,
            new Vector3(-1.26f, 7.16f, 0f), new Vector3(0.20f, 0.18f, 2.7f), sandstone, false);
        CreatePrimitive("Belfry Bell Hanger", PrimitiveType.Cylinder, tower.transform,
            new Vector3(0f, 6.97f, 0f), new Vector3(0.08f, 0.23f, 0.08f), brass, false);
        CreatePrimitive("Town Bell", PrimitiveType.Cylinder, tower.transform,
            new Vector3(0f, 6.70f, 0f), new Vector3(0.34f, 0.23f, 0.34f), brass, false);
        CreatePrimitive("Bell Lip", PrimitiveType.Cylinder, tower.transform,
            new Vector3(0f, 6.48f, 0f), new Vector3(0.48f, 0.06f, 0.48f), brass, false);

        CreatePyramid("Patinated Hipped Roof", tower.transform, new Vector3(0f, 7.24f, 0f), 3.55f, 1.05f, roof);
        CreatePrimitive("Roof Finial Stem", PrimitiveType.Cylinder, tower.transform,
            new Vector3(0f, 8.40f, 0f), new Vector3(0.10f, 0.28f, 0.10f), brass, false);
        CreatePrimitive("Roof Finial", PrimitiveType.Sphere, tower.transform,
            new Vector3(0f, 8.56f, 0f), new Vector3(0.22f, 0.22f, 0.22f), brass, false);

        BoxCollider bodyCollider = tower.AddComponent<BoxCollider>();
        bodyCollider.center = new Vector3(0f, 4.15f, 0f);
        bodyCollider.size = new Vector3(3.0f, 8.2f, 3.0f);
        return tower;
    }

    private static void AddTowerWindows(Transform tower, Material recess, Material sandstone)
    {
        for (int yIndex = 0; yIndex < 2; yIndex++)
        {
            float y = yIndex == 0 ? 1.72f : 3.05f;
            for (int side = 0; side < 4; side++)
            {
                Quaternion rotation = Quaternion.Euler(0f, side * 90f, 0f);
                float faceZ = side % 2 == 0 ? 1.505f : -1.505f;
                if (side == 1) rotation = Quaternion.Euler(0f, 90f, 0f);
                if (side == 2) rotation = Quaternion.Euler(0f, 180f, 0f);
                if (side == 3) rotation = Quaternion.Euler(0f, -90f, 0f);
                float x = side % 2 == 0 ? 0.72f : 0.72f;
                Vector3 position = side % 2 == 0
                    ? new Vector3((side == 2 ? -x : x), y, faceZ)
                    : new Vector3((side == 1 ? 1.505f : -1.505f), y, (side == 1 ? -x : x));
                CreateTowerWindow(tower, "Tower Window", position, rotation, recess, sandstone);
            }
        }
    }

    private static void CreateTowerWindow(Transform parent, string name, Vector3 position,
        Quaternion rotation, Material recess, Material sandstone)
    {
        GameObject window = new GameObject(name);
        window.transform.SetParent(parent, false);
        window.transform.localPosition = position;
        window.transform.localRotation = rotation;
        CreatePrimitive("Stone Window Surround", PrimitiveType.Cube, window.transform,
            Vector3.zero, new Vector3(0.48f, 0.82f, 0.08f), sandstone, false);
        CreatePrimitive("Recessed Window", PrimitiveType.Cube, window.transform,
            new Vector3(0f, 0f, 0.048f), new Vector3(0.30f, 0.62f, 0.035f), recess, false);
    }

    private static void CreatePyramid(string name, Transform parent, Vector3 position,
        float width, float height, Material material)
    {
        GameObject roof = new GameObject(name);
        roof.transform.SetParent(parent, false);
        roof.transform.localPosition = position;
        float half = width * 0.5f;
        Vector3[] vertices =
        {
            new Vector3(-half, 0f, -half), new Vector3(half, 0f, -half),
            new Vector3(half, 0f, half), new Vector3(-half, 0f, half),
            new Vector3(0f, height, 0f)
        };
        string meshPath = MaterialFolder + "/M_Clock_TowerRoof_Mesh.asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (mesh == null)
        {
            mesh = new Mesh { name = name + " Mesh" };
            AssetDatabase.CreateAsset(mesh, meshPath);
        }
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = new[] { 0, 4, 1, 1, 4, 2, 2, 4, 3, 3, 4, 0 };
        mesh.RecalculateNormals();
        EditorUtility.SetDirty(mesh);
        MeshFilter filter = roof.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = roof.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.On;
        renderer.receiveShadows = true;
    }

    private static void BuildWallClock(Transform parent, GameObject wallClockAsset,
        CabinLightingController lighting, Material bezel, Material brass, Material dial,
        Material markings, Material secondHand)
    {
        GameObject clock = new GameObject("Cabin Wall Clock - Analog Clock by Poly by Google");
        clock.transform.SetParent(parent, false);
        // Mount the clock flush to the inside west wall, just beside the front entrance.
        // The model is 0.12 m thick after scaling, so its back sits against the wall face.
        clock.transform.localPosition = new Vector3(-7.35f, 2.12f, -13f);

        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(wallClockAsset, SceneManager.GetActiveScene());
        Undo.RegisterCreatedObjectUndo(model, "Add external analog wall clock model");
        model.name = "Analog Clock Model - Poly by Google";
        model.transform.SetParent(clock.transform, false);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            throw new System.InvalidOperationException("The analog clock model has no renderers.");
        Bounds bounds = GetBounds(renderers);
        float scale = 0.82f / Mathf.Max(0.01f, bounds.size.y);
        Vector3 sourceCenter = bounds.center - clock.transform.position;
        model.transform.localScale = Vector3.one * scale;
        model.transform.localPosition = -sourceCenter * scale;

        float depth = bounds.size.x * scale;
        float radius = Mathf.Min(bounds.size.y, bounds.size.z) * scale * 0.42f;
        CreateClockFace(clock.transform, "Animated Wall Clock Face",
            new Vector3(depth * 0.5f + 0.012f, 0f, 0f), Quaternion.Euler(0f, 90f, 0f),
            radius, lighting, bezel, brass, dial, markings, secondHand);
    }

    private static void CreateClockFace(Transform parent, string name, Vector3 position,
        Quaternion rotation, float radius, CabinLightingController lighting,
        Material bezel, Material brass, Material dial, Material markings, Material secondHand)
    {
        GameObject face = new GameObject(name);
        face.transform.SetParent(parent, false);
        face.transform.localPosition = position;
        face.transform.localRotation = rotation;

        CreateDisk("Bronze Bezel", face.transform, radius, 0.07f, 0f, bezel);
        CreateDisk("Ivory Dial", face.transform, radius * 0.88f, 0.025f, 0.047f, dial);

        for (int i = 0; i < 60; i++)
        {
            float angle = i * 6f * Mathf.Deg2Rad;
            bool hourMark = i % 5 == 0;
            float length = hourMark ? radius * 0.15f : radius * 0.065f;
            float width = hourMark ? radius * 0.055f : radius * 0.022f;
            float distance = radius * (hourMark ? 0.76f : 0.80f);
            Vector3 markerPosition = new Vector3(Mathf.Sin(angle) * distance,
                Mathf.Cos(angle) * distance, 0.067f);
            GameObject marker = CreatePrimitive(hourMark ? "Hour Marker" : "Minute Marker",
                PrimitiveType.Cube, face.transform, markerPosition,
                new Vector3(width, length, 0.012f), hourMark ? markings : brass, false);
            marker.transform.localRotation = Quaternion.Euler(0f, 0f, -i * 6f);
        }

        Transform hourPivot = CreateHandPivot("Hour Hand Pivot", face.transform, 0.078f);
        CreateHand("Hour Hand", hourPivot, radius * 0.43f, radius * 0.072f, 0.018f, markings);
        Transform minutePivot = CreateHandPivot("Minute Hand Pivot", face.transform, 0.091f);
        CreateHand("Minute Hand", minutePivot, radius * 0.67f, radius * 0.043f, 0.014f, markings);
        Transform secondPivot = CreateHandPivot("Second Hand Pivot", face.transform, 0.105f);
        CreateHand("Second Hand", secondPivot, radius * 0.73f, radius * 0.016f, 0.009f, secondHand);

        GameObject hub = CreatePrimitive("Clock Center Hub", PrimitiveType.Sphere, face.transform,
            new Vector3(0f, 0f, 0.112f), Vector3.one * radius * 0.095f, brass, false);
        hub.transform.localScale = new Vector3(radius * 0.12f, radius * 0.12f, radius * 0.065f);

        ClockHandsAnimator animator = face.gameObject.AddComponent<ClockHandsAnimator>();
        animator.Configure(lighting, hourPivot, minutePivot, secondPivot);
    }

    private static Transform CreateHandPivot(string name, Transform parent, float depth)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = new Vector3(0f, 0f, depth);
        return pivot.transform;
    }

    private static void CreateHand(string name, Transform pivot, float length,
        float width, float depth, Material material)
    {
        CreatePrimitive(name, PrimitiveType.Cube, pivot,
            new Vector3(0f, length * 0.5f, 0f), new Vector3(width, length, depth), material, false);
    }

    private static void CreateDisk(string name, Transform parent, float radius,
        float thickness, float depth, Material material)
    {
        GameObject disk = CreatePrimitive(name, PrimitiveType.Cylinder, parent,
            new Vector3(0f, 0f, depth), new Vector3(radius * 2f, thickness * 0.5f, radius * 2f), material, false);
        disk.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private static void BuildClockLantern(Transform tower)
    {
        GameObject group = new GameObject("Town Clock Lighting");
        group.transform.SetParent(tower, false);
        group.transform.localPosition = new Vector3(0f, 5.1f, -0.2f);
        Light light = group.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.73f, 0.43f);
        light.intensity = 0.65f;
        light.range = 5f;
        light.shadows = LightShadows.None;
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
        renderer.shadowCastingMode = ShadowCastingMode.On;
        renderer.receiveShadows = true;
        if (!keepCollider)
        {
            Collider collider = instance.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);
        }
        return instance;
    }

    private static Bounds GetBounds(Renderer[] renderers)
    {
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    private static CabinLightingController FindLightingController()
    {
        GameObject lightingRoot = GameObject.Find("Lighting");
        return lightingRoot != null ? lightingRoot.GetComponent<CabinLightingController>() : null;
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (name == "M_Clock_WarmIvory" && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(0.12f, 0.075f, 0.035f));
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, child);
    }
}
