using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Rebuilds the cabin interior from imported prefab assets, keeping the existing assignment lamp.
public static class CabinInteriorTool
{
    private const string HouseProps = "Assets/CleanCozyHousePack/Prefabs_WithOutline/Props/";
    private const string Quaternius = "Assets/ExternalAssets/Models/QuaterniusFurniture/";
    private const string GeneratedMaterials = "Assets/Art/Generated/Cabin";
    private const string HouseMaterial = "Assets/CleanCozyHousePack/Materials/cleancozyhouse_mat.mat";
    private const string OutlineMaterial = "Assets/CleanCozyHousePack/Materials/outline_mat.mat";
    private const string InteriorLitMaterialPath = GeneratedMaterials + "/M_Cabin_InteriorLit.mat";
    private const string CeilingBulbMaterialPath = GeneratedMaterials + "/M_Cabin_CeilingBulb.mat";
    private const string CeilingFixtureMaterialPath = GeneratedMaterials + "/M_Cabin_CeilingFixture.mat";
    private const string TvScreenMaterialPath = GeneratedMaterials + "/M_Cabin_TVScreen.mat";
    private const string TvLightCookiePath = GeneratedMaterials + "/T_TV_RectangularCookie.png";

    [MenuItem("Cabin/Refresh Interior Furnishings")]
    private static void RefreshCurrentScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            Debug.LogWarning("Open the cabin scene before refreshing its furnishings.");
            return;
        }

        Apply(scene);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    [MenuItem("Cabin/Refresh Ceiling Lighting")]
    private static void RefreshCurrentCeilingLighting()
    {
        Scene scene = SceneManager.GetActiveScene();
        GameObject root = GameObject.Find("Cabin Furnishings");
        if (!scene.IsValid() || !scene.isLoaded || root == null)
        {
            Debug.LogWarning("Open a furnished cabin scene before refreshing its ceiling lighting.");
            return;
        }

        Material interiorLitMaterial = LoadOrCreateInteriorLitMaterial();
        ApplyInteriorLightingMaterials(GameObject.Find("Architecture"), interiorLitMaterial);
        ApplyInteriorLightingMaterials(root, interiorLitMaterial);

        Renderer[] bulbRenderers;
        Light[] ceilingLights = SetupCeilingLights(root.transform, false, out bulbRenderers);
        if (ceilingLights.Length == 0)
        {
            Debug.LogWarning("No Interior Ceiling Fixture objects were found under Cabin Furnishings.");
            return;
        }

        CreateCeilingSwitch(root.transform, ceilingLights, bulbRenderers);
        EditorUtility.SetDirty(root);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Refreshed " + ceilingLights.Length + " ceiling lights and their visible bulbs.");
    }

    [MenuItem("Cabin/Refresh TV Lighting")]
    private static void RefreshCurrentTvLighting()
    {
        Scene scene = SceneManager.GetActiveScene();
        GameObject television = GameObject.Find("Living Room Television");
        if (!scene.IsValid() || !scene.isLoaded || television == null)
        {
            Debug.LogWarning("Open a furnished cabin scene before refreshing TV lighting.");
            return;
        }

        SetupTelevisionInteraction(television);
        EditorUtility.SetDirty(television);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Refreshed the TV display and its local glow.");
    }

    public static void Apply(Scene scene)
    {
        GameObject old = GameObject.Find("Cabin Furnishings");
        if (old != null) Object.DestroyImmediate(old);

        GameObject root = new GameObject("Cabin Furnishings");
        SceneManager.MoveGameObjectToScene(root, scene);
        Transform parent = root.transform;
        Material interiorLitMaterial = LoadOrCreateInteriorLitMaterial();

        // Living area. All visible furniture is sourced from imported prefab models.
        PlaceHousePrefab("carpet_round.prefab", "Living Room Rug", parent,
            new Vector3(-2.9f, 0.015f, 2.75f), 0f, 0f, false);
        PlaceHousePrefab("couch.prefab", "Living Room Sofa", parent,
            new Vector3(-2.9f, 0f, 1.25f), 1.05f, 90f, true);
        PlaceHousePrefab("coffeetable.prefab", "Living Room Coffee Table", parent,
            new Vector3(-2.9f, 0f, 2.75f), 0.48f, 0f, true);
        PlaceHousePrefab("bookpile_small.prefab", "Coffee Table Books", parent,
            new Vector3(-3.15f, 0.48f, 2.45f), 0.13f, 12f, false);
        PlaceHousePrefab("newspapers.prefab", "Coffee Table Newspaper", parent,
            new Vector3(-2.9f, 0.48f, 2.9f), 0.06f, -8f, false);
        PlaceHousePrefab("cup.prefab", "Coffee Table Cup", parent,
            new Vector3(-2.45f, 0.48f, 2.47f), 0.12f, 18f, false);

        // The TV and sofa share an axis, with the coffee table between them.
        PlaceHousePrefab("cabinet.prefab", "Television Console", parent,
            new Vector3(-2.9f, 0f, 4.12f), 0.62f, 90f, true);
        GameObject television = PlaceHousePrefab("television.prefab", "Living Room Television", parent,
            new Vector3(-2.9f, 0.62f, 4.12f), 0.66f, 90f, false);

        // Keep the assignment lamp and its existing interaction. The bulb emission and real
        // Point Light now share the same off/on state; no exterior light is changed here.
        PlaceHousePrefab("bedside_table.prefab", "Lamp Side Table", parent,
            new Vector3(1.95f, 0f, 5.45f), 0.68f, 0f, true);
        GameObject lamp = GameObject.Find("TableLamp");
        if (lamp != null)
        {
            lamp.transform.position = new Vector3(1.95f, 0.72f, 5.45f);
            lamp.SetActive(true);
            Light[] lampLights = lamp.GetComponentsInChildren<Light>(true);
            Light tableLight = lampLights.Length > 0 ? lampLights[0] : null;
            if (tableLight != null)
            {
                tableLight.transform.localPosition = new Vector3(0f, 2.7f, 0f);
                tableLight.intensity = 3.5f;
                tableLight.range = 3.2f;
                tableLight.color = new Color(1f, 0.76f, 0.52f);
                tableLight.shadows = LightShadows.None;
                EditorUtility.SetDirty(tableLight);
            }

            Light[] extraLampLights = new Light[Mathf.Max(0, lampLights.Length - 1)];
            for (int i = 1; i < lampLights.Length; i++)
                extraLampLights[i - 1] = lampLights[i];
            ConfigureInteractable(lamp, tableLight, extraLampLights,
                FindEmissiveRenderers(lamp), false, "Toggle table lamp");
        }

        // Dining corner with imported tabletop details.
        PlaceHousePrefab("table.prefab", "Dining Table", parent,
            new Vector3(-2.65f, 0f, 5.95f), 0.78f, 0f, true);
        PlaceHousePrefab("bottle.prefab", "Dining Table Bottle", parent,
            new Vector3(-2.8f, 0.78f, 5.48f), 0.25f, 8f, false);
        PlaceHousePrefab("plate.prefab", "Dining Table Plate", parent,
            new Vector3(-2.65f, 0.78f, 6.15f), 0.04f, -12f, false);
        PlaceHousePrefab("chair.prefab", "Dining Chair A", parent,
            new Vector3(-3.5f, 0f, 5.95f), 1.02f, 180f, true);
        PlaceHousePrefab("chair.prefab", "Dining Chair B", parent,
            new Vector3(-1.8f, 0f, 5.95f), 1.02f, 0f, true);
        PlaceExternalModel(Quaternius + "Bookcase_Books.fbx", "Quaternius Bookcase with Books", parent,
            new Vector3(4.05f, 0f, 2.25f), 2.0f, -90f);

        // Compact sleeping corner uses the imported house-pack bed and wardrobe.
        GameObject bed = PlaceHousePrefab("bed.prefab", "Cabin Bed", parent,
            new Vector3(2.85f, 0f, 6.05f), 1.1f, 270f, true);
        if (bed != null)
            bed.transform.localScale = Vector3.Scale(bed.transform.localScale,
                new Vector3(1.15f, 1f, 1.08f));
        // Put the wardrobe's back against the right wall; its doors face the aisle, away from the bed.
        PlaceHousePrefab("wardrobe.prefab", "Bedroom Wardrobe", parent,
            new Vector3(4.17f, 0f, 3.75f), 1.9f, 0f, true);

        // Imported wall art, rugs, and plants add detail without blocking the central route.
        PlaceHousePrefab("frontdoor_carpet.prefab", "Entry Rug", parent,
            new Vector3(0f, 0.012f, 1.35f), 0f, 0f, false);
        PlaceHousePrefab("painting_frame_big_horizontal.prefab", "Living Room Wall Art", parent,
            new Vector3(-4.43f, 1.32f, 2.2f), 0.74f, 0f, false);
        PlaceHousePrefab("painting_frame_small.prefab", "Dining Wall Art", parent,
            new Vector3(-4.43f, 1.45f, 5.72f), 0.58f, 0f, false);
        PlaceHousePrefab("plant_big.prefab", "Living Room Floor Plant", parent,
            new Vector3(3.15f, 0f, 0.65f), 1.1f, 16f, false);
        PlaceHousePrefab("plant_small.prefab", "Dining Corner Plant", parent,
            new Vector3(-4.05f, 0f, 6.85f), 0.48f, -10f, false);

        // Compact kitchenette built entirely from imported assets in the existing house pack.
        PlaceHousePrefab("kitchen_sink.prefab", "Kitchen Sink and Counter", parent, new Vector3(0.1f, 0f, 6.9f), 0.98f, 180f, true);
        PlaceHousePrefab("cabinet.prefab", "Kitchen Preparation Counter", parent, new Vector3(0.9f, 0f, 6.9f), 0.9f, 90f, true);
        PlaceHousePrefab("fridge_base_door_r.prefab", "Kitchen Refrigerator", parent, new Vector3(1.72f, 0f, 6.9f), 1.72f, 270f, true);
        PlaceHousePrefab("kettle.prefab", "Kitchen Kettle", parent, new Vector3(0.66f, 0.9f, 6.9f), 0.21f, 18f, false);
        PlaceHousePrefab("toaster.prefab", "Kitchen Toaster", parent, new Vector3(1.18f, 0.9f, 6.9f), 0.2f, -8f, false);
        PlaceHousePrefab("trashcan.prefab", "Kitchen Trash Can", parent, new Vector3(-0.65f, 0f, 6.9f), 0.55f, 0f, false);

        Renderer[] ceilingBulbRenderers;
        Light[] ceilingLights = SetupCeilingLights(parent, true, out ceilingBulbRenderers);
        ApplyInteriorLightingMaterials(GameObject.Find("Architecture"), interiorLitMaterial);
        ApplyInteriorLightingMaterials(root, interiorLitMaterial);
        SetupTelevisionInteraction(television);
        CreateCeilingSwitch(parent, ceilingLights, ceilingBulbRenderers);

        EditorUtility.SetDirty(root);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static GameObject PlaceHousePrefab(string fileName, string objectName, Transform parent,
        Vector3 floorPosition, float targetHeight, float yaw, bool addCollider)
    {
        return PlaceExternalModel(HouseProps + fileName, objectName, parent,
            floorPosition, targetHeight, yaw, addCollider);
    }

    private static GameObject PlaceExternalModel(string assetPath, string objectName, Transform parent,
        Vector3 floorPosition, float targetHeight, float yaw, bool addCollider = true)
    {
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (model == null)
        {
            Debug.LogWarning("Could not load imported interior asset at " + assetPath);
            return null;
        }

        GameObject instance = PrefabUtility.InstantiatePrefab(model, parent.gameObject.scene) as GameObject;
        if (instance == null) return null;
        instance.name = objectName;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        instance.transform.localScale = Vector3.one;

        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            Debug.LogWarning("Imported interior asset has no visible meshes: " + assetPath);
            Object.DestroyImmediate(instance);
            return null;
        }

        Bounds bounds = GetWorldBounds(renderers);
        if (targetHeight > 0f && bounds.size.y > 0.001f)
            instance.transform.localScale = Vector3.one * (targetHeight / bounds.size.y);

        bounds = GetWorldBounds(renderers);
        instance.transform.position += new Vector3(
            floorPosition.x - bounds.center.x,
            floorPosition.y - bounds.min.y,
            floorPosition.z - bounds.center.z);

        if (addCollider && instance.GetComponentInChildren<Collider>(true) == null)
        {
            Bounds localBounds = GetLocalBounds(instance.transform, renderers);
            BoxCollider collider = instance.AddComponent<BoxCollider>();
            collider.center = localBounds.center;
            collider.size = localBounds.size;
        }

        foreach (Renderer renderer in renderers)
        {
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
        }
        return instance;
    }

    private static Light[] SetupCeilingLights(Transform parent, bool createFixtures,
        out Renderer[] bulbRenderers)
    {
        Vector2[] positions =
        {
            new Vector2(-2.1f, 2.7f), new Vector2(2.1f, 2.7f),
            new Vector2(-2.1f, 5.5f), new Vector2(2.1f, 5.5f)
        };
        string[] names =
        {
            "Living Area - Left", "Living Area - Right",
            "Kitchen Area - Left", "Kitchen Area - Right"
        };

        if (createFixtures)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                PlaceHousePrefab("celinglamp.prefab", "Interior Ceiling Fixture", parent,
                    new Vector3(positions[i].x, 2.48f, positions[i].y), 0.6f, 0f, false);
            }
        }

        // Remove only the generated ceiling-light objects, leaving all other furnishings intact.
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            if (child.name.StartsWith("Ceiling Light - "))
                Object.DestroyImmediate(child.gameObject);
        }

        List<Transform> fixtures = new List<Transform>();
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child != parent && child.name == "Interior Ceiling Fixture")
                fixtures.Add(child);
        }
        fixtures.Sort((a, b) =>
        {
            int depthOrder = a.position.z.CompareTo(b.position.z);
            return depthOrder != 0 ? depthOrder : a.position.x.CompareTo(b.position.x);
        });

        for (int i = 0; i < fixtures.Count; i++)
        {
            Transform fixture = fixtures[i];
            fixture.localPosition = new Vector3(positions[i].x, 2.48f, positions[i].y);
            fixture.localScale = Vector3.one * 0.6f;
            EditorUtility.SetDirty(fixture.gameObject);
        }

        if (fixtures.Count == 0)
        {
            bulbRenderers = new Renderer[0];
            return new Light[0];
        }

        Material bulbMaterial = LoadOrCreateCeilingBulbMaterial();
        Material fixtureMaterial = LoadOrCreateCeilingFixtureMaterial();
        Material outlineMaterial = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterial);
        List<Light> lights = new List<Light>();
        List<Renderer> glowRenderers = new List<Renderer>();

        for (int i = 0; i < fixtures.Count; i++)
        {
            Transform fixture = fixtures[i];
            Transform[] descendants = fixture.GetComponentsInChildren<Transform>(true);
            for (int childIndex = descendants.Length - 1; childIndex > 0; childIndex--)
            {
                Transform descendant = descendants[childIndex];
                if (descendant.name == "Ceiling Bulb Glow" ||
                    descendant.name.StartsWith("Ceiling Light - "))
                    Object.DestroyImmediate(descendant.gameObject);
            }

            Renderer[] fixtureRenderers = fixture.GetComponentsInChildren<Renderer>(true);
            if (fixtureRenderers.Length == 0)
                continue;

            foreach (Renderer fixtureRenderer in fixtureRenderers)
            {
                Material[] fixtureMaterials = fixtureRenderer.sharedMaterials;
                if (fixtureMaterials.Length > 0)
                    fixtureMaterials[0] = fixtureMaterial;
                if (fixtureMaterials.Length > 1 && outlineMaterial != null)
                    fixtureMaterials[1] = outlineMaterial;
                fixtureRenderer.sharedMaterials = fixtureMaterials;
                EditorUtility.SetDirty(fixtureRenderer);
            }

            Bounds fixtureBounds = GetWorldBounds(fixtureRenderers);
            float bulbDiameter = Mathf.Min(0.14f, Mathf.Max(0.12f, fixtureBounds.size.x * 0.5f));
            Vector3 bulbPosition = new Vector3(
                fixtureBounds.center.x,
                fixtureBounds.min.y - bulbDiameter * 0.45f,
                fixtureBounds.center.z);

            GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "Ceiling Bulb Glow";
            bulb.transform.SetParent(fixture, false);
            bulb.transform.position = bulbPosition;
            Vector3 parentScale = fixture.lossyScale;
            bulb.transform.localScale = new Vector3(
                bulbDiameter / Mathf.Max(0.001f, parentScale.x),
                bulbDiameter / Mathf.Max(0.001f, parentScale.y),
                bulbDiameter / Mathf.Max(0.001f, parentScale.z));
            Renderer bulbRenderer = bulb.GetComponent<Renderer>();
            bulbRenderer.sharedMaterial = bulbMaterial;
            bulbRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bulbRenderer.receiveShadows = false;
            Object.DestroyImmediate(bulb.GetComponent<Collider>());
            glowRenderers.Add(bulbRenderer);

            string lightName = "Ceiling Light - " + names[Mathf.Min(i, names.Length - 1)];
            GameObject lightObject = new GameObject(lightName);
            lightObject.transform.SetParent(fixture, false);
            lightObject.transform.position = bulbPosition;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.84f, 0.68f);
            light.intensity = 6.5f;
            light.range = 10.5f;
            light.lightmapBakeType = LightmapBakeType.Realtime;
            light.shadows = LightShadows.None;
            light.enabled = true;
            EditorUtility.SetDirty(light);
            lights.Add(light);
        }

        bulbRenderers = glowRenderers.ToArray();
        return lights.ToArray();
    }

    private static void ConfigureInteractable(GameObject target, Light primaryLight,
        Light[] additionalLights, Renderer[] emissiveRenderers, bool startsOn, string prompt,
        float maxEmissionIntensity = 0.7f, Renderer[] renderersVisibleWhenOn = null)
    {
        InteractableObject interactable = target.GetComponent<InteractableObject>();
        if (interactable == null)
            interactable = target.AddComponent<InteractableObject>();
        interactable.Configure(primaryLight, additionalLights, emissiveRenderers, startsOn, prompt,
            maxEmissionIntensity, renderersVisibleWhenOn);
        EditorUtility.SetDirty(interactable);
    }

    private static void SetupTelevisionInteraction(GameObject television)
    {
        if (television == null)
            return;

        Transform screenTransform = television.transform.Find("TV Screen Glow");
        GameObject screenObject;
        if (screenTransform == null)
        {
            screenObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screenObject.name = "TV Screen Glow";
            screenObject.transform.SetParent(television.transform, false);
            Collider screenCollider = screenObject.GetComponent<Collider>();
            if (screenCollider != null)
                Object.DestroyImmediate(screenCollider);
            screenTransform = screenObject.transform;
        }
        else
        {
            screenObject = screenTransform.gameObject;
        }

        // The prefab's display faces local +X. The built-in Quad faces local -Z,
        // so this rotation makes the panel face the sofa after the TV's 90-degree yaw.
        screenTransform.localPosition = new Vector3(0.09f, 0.25f, 0f);
        screenTransform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        screenTransform.localScale = new Vector3(1.06f, 0.59f, 1f);

        Renderer screenRenderer = screenObject.GetComponent<Renderer>();
        screenRenderer.sharedMaterial = LoadOrCreateTvScreenMaterial();
        screenRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        screenRenderer.receiveShadows = false;

        Transform lightTransform = television.transform.Find("TV Glow Light");
        GameObject lightObject;
        if (lightTransform == null)
        {
            lightObject = new GameObject("TV Glow Light");
            lightObject.transform.SetParent(television.transform, false);
            lightTransform = lightObject.transform;
        }
        else
        {
            lightObject = lightTransform.gameObject;
        }

        lightTransform.localPosition = new Vector3(0.12f, 0.28f, 0f);
        // The parent turns the TV's local +X face toward the sofa; this points
        // the spotlight out from the screen into the living room.
        lightTransform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        Light tvLight = lightObject.GetComponent<Light>();
        if (tvLight == null)
            tvLight = lightObject.AddComponent<Light>();
        tvLight.type = LightType.Spot;
        tvLight.color = new Color(0.48f, 0.68f, 1f);
        tvLight.intensity = 30f;
        tvLight.range = 6.5f;
        tvLight.spotAngle = 95f;
        tvLight.innerSpotAngle = 70f;
        tvLight.cookie = LoadOrCreateTvLightCookie();
        tvLight.shadows = LightShadows.None;
        tvLight.lightmapBakeType = LightmapBakeType.Realtime;
        EditorUtility.SetDirty(tvLight);

        ConfigureInteractable(television, tvLight, new Light[0],
            new[] { screenRenderer }, false, "Toggle TV", 2.2f, new[] { screenRenderer });
        EditorUtility.SetDirty(screenRenderer);
        EditorUtility.SetDirty(screenObject);
    }

    private static Material LoadOrCreateTvScreenMaterial()
    {
        Directory.CreateDirectory(GeneratedMaterials);
        Material material = AssetDatabase.LoadAssetAtPath<Material>(TvScreenMaterialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            material = new Material(shader) { name = "M_Cabin_TVScreen" };
            AssetDatabase.CreateAsset(material, TvScreenMaterialPath);
        }

        Shader screenShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (screenShader == null)
            screenShader = Shader.Find("Unlit/Color");
        if (screenShader == null)
            screenShader = Shader.Find("Universal Render Pipeline/Lit");
        if (screenShader == null)
            screenShader = material.shader;
        if (screenShader != null && material.shader != screenShader)
            material.shader = screenShader;

        Color screenBase = new Color(0.34f, 0.68f, 1f, 1f);
        Color screenEmission = new Color(0.16f, 0.4f, 0.95f, 1f) * 2f;
        screenEmission.a = 1f;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", screenBase);
        else if (material.HasProperty("_Color"))
            material.SetColor("_Color", screenBase);

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", screenEmission);
        }
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", 0f);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.1f);

        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D LoadOrCreateTvLightCookie()
    {
        Directory.CreateDirectory(GeneratedMaterials);

        Texture2D cookie = AssetDatabase.LoadAssetAtPath<Texture2D>(TvLightCookiePath);
        if (cookie == null && !File.Exists(TvLightCookiePath))
        {
            const int size = 128;
            const float halfWidth = 0.86f;
            const float halfHeight = 0.48f;
            const float cornerRadius = 0.035f;
            const float edgeSoftness = 0.09f;

            Texture2D source = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float py = ((y + 0.5f) / size) * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float px = ((x + 0.5f) / size) * 2f - 1f;
                    float qx = Mathf.Abs(px) - halfWidth + cornerRadius;
                    float qy = Mathf.Abs(py) - halfHeight + cornerRadius;
                    float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
                    float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
                    float distance = outside + inside - cornerRadius;
                    float fade = Mathf.SmoothStep(0f, 1f,
                        Mathf.InverseLerp(-edgeSoftness, edgeSoftness, distance));
                    byte value = (byte)Mathf.RoundToInt((1f - fade) * 255f);
                    pixels[y * size + x] = new Color32(value, value, value, 255);
                }
            }

            source.SetPixels32(pixels);
            source.Apply(false, false);
            File.WriteAllBytes(TvLightCookiePath, source.EncodeToPNG());
            Object.DestroyImmediate(source);
            AssetDatabase.ImportAsset(TvLightCookiePath, ImportAssetOptions.ForceUpdate);
            cookie = AssetDatabase.LoadAssetAtPath<Texture2D>(TvLightCookiePath);
        }

        TextureImporter importer = AssetImporter.GetAtPath(TvLightCookiePath) as TextureImporter;
        if (importer != null && (importer.textureType != TextureImporterType.Cookie ||
            importer.sRGBTexture || importer.mipmapEnabled || importer.wrapMode != TextureWrapMode.Clamp ||
            importer.filterMode != FilterMode.Bilinear))
        {
            importer.textureType = TextureImporterType.Cookie;
            importer.sRGBTexture = false;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
            cookie = AssetDatabase.LoadAssetAtPath<Texture2D>(TvLightCookiePath);
        }

        return cookie;
    }

    private static Renderer[] FindEmissiveRenderers(GameObject target)
    {
        System.Collections.Generic.List<Renderer> result = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null && material.HasProperty("_EmissionColor") &&
                    material.IsKeywordEnabled("_EMISSION"))
                {
                    result.Add(renderer);
                    break;
                }
            }
        }
        return result.ToArray();
    }

    private static Material LoadOrCreateInteriorLitMaterial()
    {
        Directory.CreateDirectory(GeneratedMaterials);
        Material material = AssetDatabase.LoadAssetAtPath<Material>(InteriorLitMaterialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            material = new Material(shader) { name = "M_Cabin_InteriorLit" };
            AssetDatabase.CreateAsset(material, InteriorLitMaterialPath);
        }

        Material source = AssetDatabase.LoadAssetAtPath<Material>(HouseMaterial);
        if (source != null)
        {
            if (source.HasProperty("_BaseMap") && material.HasProperty("_BaseMap"))
            {
                material.SetTexture("_BaseMap", source.GetTexture("_BaseMap"));
                material.SetTextureScale("_BaseMap", source.GetTextureScale("_BaseMap"));
                material.SetTextureOffset("_BaseMap", source.GetTextureOffset("_BaseMap"));
            }

            if (source.HasProperty("_BaseColor") && material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", source.GetColor("_BaseColor"));
            else if (source.HasProperty("_Color") && material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", source.GetColor("_Color"));
        }

        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", 0f);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.18f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void ApplyInteriorLightingMaterials(GameObject root, Material litMaterial)
    {
        if (root == null || litMaterial == null)
            return;

        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            if (IsCeilingFixtureRenderer(renderer.transform, root.transform))
                continue;
            if (renderer.gameObject.name == "TV Screen Glow")
                continue;

            Material[] materials = renderer.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < materials.Length; i++)
            {
                Material source = materials[i];
                if (source == null || source.shader == null ||
                    source.shader.name != "Shader Graphs/SimpleToonShader")
                    continue;

                materials[i] = litMaterial;
                changed = true;
            }

            if (!changed)
                continue;

            renderer.sharedMaterials = materials;
            EditorUtility.SetDirty(renderer);
        }
    }

    private static void CreateCeilingSwitch(Transform parent, Light[] ceilingLights,
        Renderer[] bulbRenderers)
    {
        Material plateMaterial = LoadOrCreateSwitchMaterial("M_Cabin_SwitchPlate",
            new Color(0.16f, 0.18f, 0.17f), 0.45f, 0.35f);
        Material rockerMaterial = LoadOrCreateSwitchMaterial("M_Cabin_SwitchRocker",
            new Color(0.76f, 0.69f, 0.55f), 0f, 0.22f);

        Transform existingPlate = parent.Find("Ceiling Light Switch");
        GameObject plate;
        if (existingPlate != null)
        {
            plate = existingPlate.gameObject;
        }
        else
        {
            plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plate.name = "Ceiling Light Switch";
            plate.transform.SetParent(parent, false);
            plate.transform.localPosition = new Vector3(-4.48f, 1.3f, -0.25f);
            plate.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            plate.transform.localScale = new Vector3(0.14f, 0.22f, 0.04f);
            plate.GetComponent<Renderer>().sharedMaterial = plateMaterial;

            GameObject rocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rocker.name = "Switch Rocker";
            rocker.transform.SetParent(plate.transform, false);
            rocker.transform.localPosition = new Vector3(0f, 0f, 0.62f);
            rocker.transform.localScale = new Vector3(0.55f, 0.48f, 0.55f);
            rocker.GetComponent<Renderer>().sharedMaterial = rockerMaterial;
            Object.DestroyImmediate(rocker.GetComponent<Collider>());
        }

        ConfigureInteractable(plate, null, ceilingLights, bulbRenderers, true,
            "Toggle ceiling lights", 4.0f);
    }

    private static Material LoadOrCreateCeilingBulbMaterial()
    {
        Directory.CreateDirectory(GeneratedMaterials);
        Material material = AssetDatabase.LoadAssetAtPath<Material>(CeilingBulbMaterialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            material = new Material(shader) { name = "M_Cabin_CeilingBulb" };
            AssetDatabase.CreateAsset(material, CeilingBulbMaterialPath);
        }

        Color warmBulb = new Color(3.2f, 2.2f, 1.2f, 1f);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", new Color(1f, 0.82f, 0.58f, 1f));
        else if (material.HasProperty("_Color"))
            material.SetColor("_Color", new Color(1f, 0.82f, 0.58f, 1f));

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", warmBulb);
        }

        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", 0f);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.35f);

        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material LoadOrCreateCeilingFixtureMaterial()
    {
        Directory.CreateDirectory(GeneratedMaterials);
        Material material = AssetDatabase.LoadAssetAtPath<Material>(CeilingFixtureMaterialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            material = new Material(shader) { name = "M_Cabin_CeilingFixture" };
            AssetDatabase.CreateAsset(material, CeilingFixtureMaterialPath);
        }

        Color bronze = new Color(0.16f, 0.11f, 0.065f, 1f);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", bronze);
        else if (material.HasProperty("_Color"))
            material.SetColor("_Color", bronze);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", 0.3f);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.42f);

        EditorUtility.SetDirty(material);
        return material;
    }

    private static bool IsCeilingFixtureRenderer(Transform item, Transform root)
    {
        while (item != null && item != root)
        {
            if (item.name == "Interior Ceiling Fixture")
                return true;
            item = item.parent;
        }
        return false;
    }

    private static Material LoadOrCreateSwitchMaterial(string materialName, Color color,
        float metallic, float smoothness)
    {
        Directory.CreateDirectory(GeneratedMaterials);
        string path = GeneratedMaterials + "/" + materialName + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            material = new Material(shader) { name = materialName };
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
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Bounds GetWorldBounds(Renderer[] renderers)
    {
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    private static Bounds GetLocalBounds(Transform root, Renderer[] renderers)
    {
        bool initialized = false;
        Bounds result = new Bounds();
        foreach (Renderer renderer in renderers)
        {
            Bounds world = renderer.bounds;
            Vector3 min = world.min;
            Vector3 max = world.max;
            for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
            for (int z = 0; z < 2; z++)
            {
                Vector3 corner = new Vector3(
                    x == 0 ? min.x : max.x,
                    y == 0 ? min.y : max.y,
                    z == 0 ? min.z : max.z);
                Vector3 local = root.InverseTransformPoint(corner);
                if (!initialized)
                {
                    result = new Bounds(local, Vector3.zero);
                    initialized = true;
                }
                else result.Encapsulate(local);
            }
        }
        return result;
    }
}
