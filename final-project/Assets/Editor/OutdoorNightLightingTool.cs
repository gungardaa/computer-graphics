using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class OutdoorNightLightingTool
{
    private const string RootName = "Outdoor Night Lighting";
    private const string Version = "Court floodlights and perimeter street lamps v3";
    private const string StreetPrefab = "Assets/Sat Productions/G-01/Street Lights Pack 01/Prefabs/Street_Light_A_01.prefab";
    private const string MaterialFolder = "Assets/Art/Generated/OutdoorLighting";

    [InitializeOnLoadMethod]
    private static void ScheduleBuild()
    {
        EditorApplication.delayCall += BuildIfNeeded;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += BuildIfNeeded;
        };
        EditorSceneManager.sceneOpened += (scene, mode) => EditorApplication.delayCall += BuildIfNeeded;
    }

    private static void BuildIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            SceneManager.GetActiveScene().path != "Assets/Scenes/Cabin_Main.unity") return;
        GameObject existing = GameObject.Find(RootName);
        if (existing == null || existing.transform.Find(Version) == null) Build();
    }

    [MenuItem("Cabin/Build Outdoor Night Lighting")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/Cabin_Main.unity" || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Open Cabin_Main in Edit Mode before building the outdoor lights.");
            return;
        }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(StreetPrefab);
        if (prefab == null)
        {
            Debug.LogError("The imported street-light prefab is missing: " + StreetPrefab);
            return;
        }

        GameObject previous = GameObject.Find(RootName);
        if (previous != null) Object.DestroyImmediate(previous);
        Transform root = new GameObject(RootName).transform;
        new GameObject(Version).transform.SetParent(root, false);

        // Six posts around the basketball fence, plus four along the cabin approach.
        Transform streets = new GameObject("Perimeter street lamps - external prefabs").transform;
        streets.SetParent(root);
        Vector3[] locations =
        {
            new Vector3(-18.5f, 0f, 7f), new Vector3(-18.5f, 0f, 17f),
            new Vector3(-18.5f, 0f, 27f), new Vector3(18.5f, 0f, 7f),
            new Vector3(18.5f, 0f, 17f), new Vector3(18.5f, 0f, 27f),
            new Vector3(-17f, 0f, -13f), new Vector3(-17f, 0f, -3f),
            new Vector3(17f, 0f, -13f), new Vector3(17f, 0f, -3f)
        };
        for (int i = 0; i < locations.Length; i++)
        {
            GameObject post = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            post.name = "Street lamp " + (i + 1).ToString("00");
            post.transform.SetParent(streets);
            post.transform.position = locations[i];
            post.transform.rotation = Quaternion.Euler(0f, i < 3 || i == 6 || i == 7 ? 90f : -90f, 0f);
            TuneStreetLights(post);
        }

        // Four high, broad-beam fixtures cover both baskets and the centre circle.
        EnsureFolder("Assets/Art/Generated");
        EnsureFolder(MaterialFolder);
        Material pole = MaterialAsset("M_FloodPole", new Color(0.20f, 0.24f, 0.27f), false);
        Material lens = MaterialAsset("M_FloodLens", new Color(0.95f, 0.89f, 0.73f), true);
        Transform floods = new GameObject("Basketball floodlights").transform;
        floods.SetParent(root);
        Floodlight(floods, new Vector3(-16.5f, 0f, 6f), new Vector3(-6f, 0f, 14f), pole, lens);
        Floodlight(floods, new Vector3(16.5f, 0f, 6f), new Vector3(6f, 0f, 14f), pole, lens);
        Floodlight(floods, new Vector3(-16.5f, 0f, 27f), new Vector3(-6f, 0f, 19f), pole, lens);
        Floodlight(floods, new Vector3(16.5f, 0f, 27f), new Vector3(6f, 0f, 19f), pole, lens);

        GameObject existingStreets = GameObject.Find("Street Lamps");
        if (existingStreets != null) TuneStreetLights(existingStreets);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Outdoor lighting saved: 10 perimeter street lamps and 4 broad basketball floodlights. Lights switch off during the day.");
    }

    private static void TuneStreetLights(GameObject fixture)
    {
        foreach (Light light in fixture.GetComponentsInChildren<Light>(true))
        {
            light.intensity = 60f;
            light.range = 60f;
            if (light.type == LightType.Spot)
            {
                light.spotAngle = 150f;
                light.innerSpotAngle = 75f;
            }
            light.shadows = LightShadows.None;
            light.enabled = false;
            EditorUtility.SetDirty(light);
            if (PrefabUtility.IsPartOfPrefabInstance(light))
                PrefabUtility.RecordPrefabInstancePropertyModifications(light);
        }
    }

    private static void Floodlight(Transform parent, Vector3 basePosition, Vector3 target,
        Material pole, Material lens)
    {
        Transform fixture = new GameObject("Court floodlight").transform;
        fixture.SetParent(parent);
        fixture.position = basePosition;
        Primitive(fixture, "Steel pole", new Vector3(0f, 3.9f, 0f),
            new Vector3(0.19f, 7.8f, 0.19f), pole);
        Primitive(fixture, "Crossbar", new Vector3(0f, 7.65f, 0f),
            new Vector3(1.65f, 0.16f, 0.2f), pole);
        for (int side = -1; side <= 1; side += 2)
        {
            Transform housing = Primitive(fixture, "Flood housing", new Vector3(side * 0.55f, 7.55f, 0f),
                new Vector3(0.58f, 0.3f, 0.25f), pole);
            housing.rotation = Quaternion.LookRotation(target - housing.position);
            Transform glass = Primitive(fixture, "Visible flood lens", new Vector3(side * 0.55f, 7.55f, 0f),
                new Vector3(0.5f, 0.24f, 0.025f), lens);
            glass.rotation = housing.rotation;
            glass.position = housing.position + housing.forward * 0.14f;
        }
        GameObject beam = new GameObject("Broad court beam");
        beam.transform.SetParent(fixture);
        beam.transform.position = basePosition + Vector3.up * 7.6f;
        beam.transform.rotation = Quaternion.LookRotation(target - beam.transform.position);
        Light light = beam.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = new Color(1f, 0.93f, 0.79f);
        light.intensity = 100f;
        light.range = 75f;
        light.spotAngle = 150f;
        light.innerSpotAngle = 80f;
        light.shadows = LightShadows.None;
        light.enabled = false;
    }

    private static Transform Primitive(Transform parent, string name, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        return go.transform;
    }

    private static Material MaterialAsset(string name, Color color, bool emissive)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", emissive ? 0.55f : 0.32f);
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.3f);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int index = path.LastIndexOf('/');
        AssetDatabase.CreateFolder(path.Substring(0, index), path.Substring(index + 1));
    }
}
