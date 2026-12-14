using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PosRondaSceneTool
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string RootName = "Interactive Pos Ronda";
    private const string VersionMarker = "Pos Ronda Build 2";
    private const string HouseProps = "Assets/CleanCozyHousePack/Prefabs_NoOutline/Props/";

    // Near the south entrance, with its west-facing porch connected to the entry walk.
    private static readonly Vector3 Center = new Vector3(14f, 0f, -39f);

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

    [MenuItem("Cabin/Build Interactive Pos Ronda")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Open Cabin_Main in Edit Mode before building the pos ronda.");
            return;
        }

        Material wood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat");
        Material honeyWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_HoneyWood.mat");
        Material roof = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_RoofSlate.mat");
        Material stone = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_PathStone.mat");
        Material metal = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_BlackenedMetal.mat");
        Material glow = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_LanternGlow.mat");

        GameObject old = GameObject.Find(RootName);
        if (old != null)
            UnityEngine.Object.DestroyImmediate(old);

        Transform root = new GameObject(RootName).transform;
        SceneManager.MoveGameObjectToScene(root.gameObject, scene);
        root.position = Center;
        root.rotation = Quaternion.Euler(0f, 90f, 0f);
        new GameObject(VersionMarker).transform.SetParent(root, false);

        BuildFloor(root, stone, wood);
        BuildPostsAndRails(root, wood, honeyWood);
        BuildRoof(root, wood, roof);
        BuildFurniture(root, wood, honeyWood, stone, metal, scene);
        BuildKentongan(root, wood, honeyWood, metal);
        BuildLanternAndSwitch(root, metal, glow);
        BuildSignage(root, wood);
        BuildPlanters(root, scene);
        BuildApproach(root, stone);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Interactive pos ronda saved east of the basketball court. Existing scene object positions were left unchanged.");
    }

    private static void BuildFloor(Transform root, Material stone, Material wood)
    {
        CreatePrimitive("Stone floor", PrimitiveType.Cube, root,
            new Vector3(0f, 0.04f, 0f), new Vector3(4.65f, 0.08f, 4.45f), stone, true);
        CreatePrimitive("Front timber threshold", PrimitiveType.Cube, root,
            new Vector3(0f, 0.04f, -2.39f), new Vector3(1.9f, 0.04f, 0.42f), wood, false);
    }

    private static void BuildPostsAndRails(Transform root, Material wood, Material honeyWood)
    {
        foreach (float x in new[] { -2.08f, 2.08f })
        foreach (float z in new[] { -1.98f, 1.98f })
        {
            CreatePrimitive("Timber support post", PrimitiveType.Cube, root,
                new Vector3(x, 1.47f, z), new Vector3(0.22f, 2.86f, 0.22f), wood, true);
            CreatePrimitive("Post foot", PrimitiveType.Cube, root,
                new Vector3(x, 0.17f, z), new Vector3(0.34f, 0.18f, 0.34f), honeyWood, true);
        }

        // The front stays open for a wide, unobstructed entrance.
        CreatePrimitive("Rear low rail", PrimitiveType.Cube, root,
            new Vector3(0f, 0.76f, 1.93f), new Vector3(3.95f, 0.12f, 0.14f), honeyWood, true);
        foreach (float x in new[] { -1.96f, 1.96f })
        {
            CreatePrimitive("Side low rail", PrimitiveType.Cube, root,
                new Vector3(x, 0.76f, 0.03f), new Vector3(0.12f, 0.12f, 3.7f), honeyWood, true);
            CreatePrimitive("Front rail segment", PrimitiveType.Cube, root,
                new Vector3(x * 0.74f, 0.76f, -1.91f), new Vector3(0.9f, 0.12f, 0.14f), honeyWood, true);
        }
    }

    private static void BuildRoof(Transform root, Material wood, Material roof)
    {
        for (int i = -1; i <= 1; i++)
        {
            float z = i * 1.55f;
            CreatePrimitive("Roof rafter", PrimitiveType.Cube, root,
                new Vector3(-0.68f, 3.14f, z), new Vector3(2.75f, 0.16f, 0.14f), wood, true,
                Quaternion.Euler(0f, 0f, 15f));
            CreatePrimitive("Roof rafter", PrimitiveType.Cube, root,
                new Vector3(0.68f, 3.14f, z), new Vector3(2.75f, 0.16f, 0.14f), wood, true,
                Quaternion.Euler(0f, 0f, -15f));
        }

        CreatePrimitive("Left sloped roof", PrimitiveType.Cube, root,
            new Vector3(-1.34f, 3.18f, 0f), new Vector3(2.78f, 0.16f, 4.85f), roof, true,
            Quaternion.Euler(0f, 0f, 15f));
        CreatePrimitive("Right sloped roof", PrimitiveType.Cube, root,
            new Vector3(1.34f, 3.18f, 0f), new Vector3(2.78f, 0.16f, 4.85f), roof, true,
            Quaternion.Euler(0f, 0f, -15f));
        CreatePrimitive("Roof ridge cap", PrimitiveType.Cube, root,
            new Vector3(0f, 3.55f, 0f), new Vector3(0.22f, 0.2f, 4.95f), wood, true);
        foreach (float z in new[] { -2.36f, 2.36f })
            CreatePrimitive("Roof edge beam", PrimitiveType.Cube, root,
                new Vector3(0f, 2.87f, z), new Vector3(4.95f, 0.18f, 0.18f), wood, true);
    }

    private static void BuildFurniture(Transform root, Material wood, Material honeyWood,
        Material stone, Material metal, Scene scene)
    {
        CreatePrimitive("Community table top", PrimitiveType.Cube, root,
            new Vector3(0f, 0.75f, 1.05f), new Vector3(1.25f, 0.12f, 0.74f), honeyWood, true);
        foreach (float x in new[] { -0.48f, 0.48f })
        foreach (float z in new[] { 0.78f, 1.32f })
            CreatePrimitive("Community table leg", PrimitiveType.Cube, root,
                new Vector3(x, 0.41f, z), new Vector3(0.1f, 0.68f, 0.1f), wood, true);

        PlaceExternalChair(root, scene, new Vector3(-1.1f, 0.08f, 1.1f), 90f);
        PlaceExternalChair(root, scene, new Vector3(1.1f, 0.08f, 1.1f), -90f);

        // A small thermos and two cups dress the table without blocking the entrance.
        CreatePrimitive("Thermos", PrimitiveType.Cylinder, root,
            new Vector3(0f, 0.98f, 1.05f), new Vector3(0.12f, 0.22f, 0.12f), metal, false);
        CreatePrimitive("Cup left", PrimitiveType.Cylinder, root,
            new Vector3(-0.32f, 0.89f, 1.05f), new Vector3(0.1f, 0.08f, 0.1f), stone, false);
        CreatePrimitive("Cup right", PrimitiveType.Cylinder, root,
            new Vector3(0.32f, 0.89f, 1.05f), new Vector3(0.1f, 0.08f, 0.1f), stone, false);
    }

    private static void PlaceExternalChair(Transform root, Scene scene, Vector3 localPosition,
        float localYaw)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HouseProps + "chair.prefab");
        if (prefab == null)
        {
            Debug.LogWarning("The existing Clean & Cozy chair prefab was not found; the pos ronda remains usable without it.");
            return;
        }

        GameObject chair = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
        if (chair == null)
            return;

        chair.name = "Clean & Cozy chair - pos ronda";
        chair.transform.SetParent(root, false);
        chair.transform.localPosition = localPosition;
        chair.transform.localRotation = Quaternion.Euler(0f, localYaw, 0f);
        chair.transform.localScale = Vector3.one;

        Renderer[] renderers = chair.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            if (bounds.size.y > 0.01f)
                chair.transform.localScale = Vector3.one * (0.92f / bounds.size.y);
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            chair.transform.position += Vector3.up * (Center.y + localPosition.y - bounds.min.y);
        }

        if (chair.GetComponentInChildren<Collider>(true) == null)
        {
            BoxCollider chairCollider = chair.AddComponent<BoxCollider>();
            chairCollider.center = new Vector3(0f, 0.43f, 0f);
            chairCollider.size = new Vector3(0.9f, 0.86f, 0.82f);
        }
    }

    private static void BuildKentongan(Transform root, Material wood, Material honeyWood, Material metal)
    {
        Transform target = new GameObject("Kentongan decoration").transform;
        target.SetParent(root, false);
        target.localPosition = new Vector3(-1.62f, 0f, -1.24f);

        CreatePrimitive("Kentongan timber body", PrimitiveType.Cylinder, target,
            new Vector3(0f, 1.12f, 0f), new Vector3(0.22f, 0.68f, 0.22f), honeyWood, true,
            Quaternion.Euler(90f, 0f, 0f));
        CreatePrimitive("Kentongan support left", PrimitiveType.Cube, target,
            new Vector3(-0.28f, 0.63f, 0f), new Vector3(0.12f, 1.15f, 0.12f), wood, true);
        CreatePrimitive("Kentongan support right", PrimitiveType.Cube, target,
            new Vector3(0.28f, 0.63f, 0f), new Vector3(0.12f, 1.15f, 0.12f), wood, true);
        CreatePrimitive("Kentongan crossbar", PrimitiveType.Cube, target,
            new Vector3(0f, 1.25f, 0f), new Vector3(0.78f, 0.1f, 0.14f), metal, true);
        CreatePrimitive("Kentongan striker", PrimitiveType.Cylinder, target,
            new Vector3(0.4f, 0.86f, -0.18f), new Vector3(0.045f, 0.34f, 0.045f), wood, true,
            Quaternion.Euler(0f, 0f, -35f));
    }

    private static void BuildLanternAndSwitch(Transform root, Material metal, Material glow)
    {
        CreatePrimitive("Lantern hanger", PrimitiveType.Cube, root,
            new Vector3(0f, 2.73f, 0.3f), new Vector3(0.1f, 0.45f, 0.1f), metal, false);
        GameObject bulb = CreatePrimitive("Pos ronda lantern bulb", PrimitiveType.Sphere, root,
            new Vector3(0f, 2.42f, 0.3f), new Vector3(0.26f, 0.26f, 0.26f), glow, false);
        CreatePrimitive("Lantern top cap", PrimitiveType.Cube, root,
            new Vector3(0f, 2.65f, 0.3f), new Vector3(0.32f, 0.07f, 0.32f), metal, false);
        CreatePrimitive("Lantern lower cap", PrimitiveType.Cube, root,
            new Vector3(0f, 2.16f, 0.3f), new Vector3(0.32f, 0.07f, 0.32f), metal, false);
        foreach (float x in new[] { -0.18f, 0.18f })
        foreach (float z in new[] { 0.12f, 0.48f })
            CreatePrimitive("Lantern frame rail", PrimitiveType.Cube, root,
                new Vector3(x, 2.4f, z), new Vector3(0.045f, 0.43f, 0.045f), metal, false);

        GameObject lightObject = new GameObject("Pos ronda warm lamp");
        lightObject.transform.SetParent(root, false);
        lightObject.transform.localPosition = new Vector3(0f, 2.38f, 0.3f);
        Light lamp = lightObject.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.color = new Color(1f, 0.68f, 0.4f);
        lamp.intensity = 3.2f;
        lamp.range = 6.2f;
        lamp.shadows = LightShadows.None;
        lamp.enabled = false;

        GameObject switchPlate = CreatePrimitive("Lamp switch - press E or click", PrimitiveType.Cube,
            root, new Vector3(1.84f, 1.28f, -2.12f), new Vector3(0.12f, 0.24f, 0.055f), metal, true);
        InteractableObject interactable = switchPlate.AddComponent<InteractableObject>();
        interactable.Configure(lamp, Array.Empty<Light>(), new[] { bulb.GetComponent<Renderer>() },
            false, "Turn the watch post lamp on or off", 4f);
        EditorUtility.SetDirty(interactable);
    }

    private static void BuildSignage(Transform root, Material wood)
    {
        CreatePrimitive("Watch post signboard", PrimitiveType.Cube, root,
            new Vector3(0f, 2.55f, -2.3f), new Vector3(2.4f, 0.52f, 0.14f), wood, true);

        GameObject signText = new GameObject("Watch post sign text");
        signText.transform.SetParent(root, false);
        signText.transform.localPosition = new Vector3(0f, 2.55f, -2.39f);
        signText.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh text = signText.AddComponent<TextMesh>();
        text.text = "WATCH POST";
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 48;
        text.characterSize = 0.055f;
        text.color = new Color(0.96f, 0.87f, 0.65f);

        CreatePrimitive("Neighborhood notice board", PrimitiveType.Cube, root,
            new Vector3(0f, 1.65f, 1.86f), new Vector3(1.55f, 0.86f, 0.1f), wood, true);
        GameObject noticeText = new GameObject("Neighborhood notice text");
        noticeText.transform.SetParent(root, false);
        noticeText.transform.localPosition = new Vector3(0f, 1.67f, 1.79f);
        noticeText.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh body = noticeText.AddComponent<TextMesh>();
        body.text = "KEEP THE GROUNDS\nSAFE";
        body.anchor = TextAnchor.MiddleCenter;
        body.alignment = TextAlignment.Center;
        body.fontSize = 36;
        body.characterSize = 0.032f;
        body.color = new Color(0.95f, 0.88f, 0.72f);
    }

    private static void BuildPlanters(Transform root, Scene scene)
    {
        PlaceExternalPlanter(root, scene, new Vector3(-1.68f, 0.08f, 1.62f), 18f, 0.62f);
        PlaceExternalPlanter(root, scene, new Vector3(1.68f, 0.08f, 1.62f), -16f, 0.62f);
    }

    private static void PlaceExternalPlanter(Transform root, Scene scene, Vector3 localPosition,
        float yaw, float targetHeight)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HouseProps + "plant_small.prefab");
        if (prefab == null)
            return;

        GameObject plant = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
        if (plant == null)
            return;

        plant.name = "Clean & Cozy potted plant - pos ronda";
        plant.transform.SetParent(root, false);
        plant.transform.localPosition = localPosition;
        plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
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
        plant.transform.position += Vector3.up * (Center.y + localPosition.y - bounds.min.y);
    }

    private static void BuildApproach(Transform root, Material stone)
    {
        float[] offsets = { -2.75f, -3.65f, -4.55f, -5.45f, -6.35f };
        for (int i = 0; i < offsets.Length; i++)
        {
            float x = (i % 2 == 0 ? -0.08f : 0.08f);
            CreatePrimitive("Approach stepping stone " + (i + 1).ToString("00"), PrimitiveType.Cube,
                root, new Vector3(x, 0.04f, offsets[i]), new Vector3(0.92f, 0.08f, 0.72f), stone, true,
                Quaternion.Euler(0f, (i % 2 == 0 ? -4f : 5f), 0f));
        }
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent,
        Vector3 position, Vector3 scale, Material material, bool keepCollider,
        Quaternion? rotation = null)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = position;
        instance.transform.localRotation = rotation ?? Quaternion.identity;
        instance.transform.localScale = scale;

        Renderer renderer = instance.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;
        if (!keepCollider)
        {
            Collider collider = instance.GetComponent<Collider>();
            if (collider != null)
                UnityEngine.Object.DestroyImmediate(collider);
        }
        return instance;
    }

    private static Material LoadMaterial(string path)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
            Debug.LogWarning("Pos ronda material was not found: " + path);
        return material;
    }
}
