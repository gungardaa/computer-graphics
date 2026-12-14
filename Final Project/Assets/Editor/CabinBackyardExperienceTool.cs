using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class CabinBackyardExperienceTool
{
    private const string MainScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string RootName = "Cabin Backyard Experience";
    private const string VersionMarker = "terrace firepit telescope v3";
    private const string GeneratedFolder = "Assets/Art/Generated/Cabin";
    private const string HouseProps = "Assets/CleanCozyHousePack/Prefabs_NoOutline/Props/";
    // Fixed gameplay anchors: preserve these placements during visual/background edits.
    private static readonly Vector3 DeckCenter = new Vector3(8.4f, 0f, -16.9f);
    private static readonly Vector3 FireCenter = new Vector3(5.4f, -0.1f, -20.5f);

    [InitializeOnLoadMethod]
    private static void RegisterAutoBuild()
    {
        EditorApplication.delayCall += BuildIfMissing;
        EditorSceneManager.sceneOpened += (scene, mode) =>
        {
            if (scene.path == MainScenePath)
                EditorApplication.delayCall += BuildIfMissing;
        };
    }

    private static void BuildIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != MainScenePath)
            return;

        GameObject existing = GameObject.Find(RootName);
        if (existing == null || existing.transform.Find(VersionMarker) == null)
            Build();
    }

    [MenuItem("Cabin/Build Backyard Experience")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != MainScenePath)
        {
            Debug.LogWarning("Open Cabin_Main before building the backyard experience.");
            return;
        }

        GameObject old = GameObject.Find(RootName);
        if (old != null)
            Object.DestroyImmediate(old);

        Transform root = new GameObject(RootName).transform;
        SceneManager.MoveGameObjectToScene(root.gameObject, scene);
        new GameObject(VersionMarker).transform.SetParent(root, false);

        Material warmWood = LoadMaterial("M_Cabin_WarmWood.mat", new Color(0.28f, 0.16f, 0.09f));
        Material honeyWood = LoadMaterial("M_Cabin_HoneyWood.mat", new Color(0.57f, 0.35f, 0.17f));
        Material pathStone = LoadMaterial("M_Cabin_PathStone.mat", new Color(0.43f, 0.42f, 0.36f));
        Material darkMetal = LoadMaterial("M_Cabin_BlackenedMetal.mat", new Color(0.16f, 0.18f, 0.17f), 0.78f, 0.48f);
        Material brass = LoadMaterial("M_Brushed_Brass.mat", new Color(0.57f, 0.37f, 0.14f), 0.75f, 0.7f);
        Material lanternGlow = LoadMaterial("M_Cabin_LanternGlow.mat", new Color(1f, 0.65f, 0.28f));
        Material glass = CreateMaterial("M_Cabin_TelescopeGlass", new Color(0.035f, 0.09f, 0.14f), 0.75f, 0.85f);
        Material ash = CreateMaterial("M_Cabin_CampfireAsh", new Color(0.075f, 0.065f, 0.055f), 0f, 0.14f);
        Material embers = CreateEmberMaterial();
        Material fireParticles = CreateParticleMaterial("M_Cabin_FireParticles", "T_Cabin_Flame.png", true);
        Material smokeParticles = CreateParticleMaterial("M_Cabin_SmokeParticles", "T_Cabin_Smoke.png", false);

        BuildTerrace(root, warmWood, honeyWood, pathStone, darkMetal);
        BuildCampfire(root, pathStone, warmWood, ash, embers, fireParticles, smokeParticles);
        BuildTelescope(root, darkMetal, brass, glass);
        BuildPatioLanterns(root, darkMetal, honeyWood, lanternGlow);
        BuildExternalProps(root);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Cabin backyard experience saved: a small terrace, working campfire, outdoor seating, and a zoom telescope with separate day and night views.");
    }

    private static void BuildTerrace(Transform root, Material warmWood, Material honeyWood,
        Material pathStone, Material darkMetal)
    {
        Transform deck = new GameObject("Small timber terrace").transform;
        deck.SetParent(root, false);
        deck.position = DeckCenter;

        const float width = 4.7f;
        const float depth = 3.55f;
        const float boardY = 0.035f;
        const float boardThickness = 0.11f;
        const float boardDepth = 0.235f;
        const int boardCount = 14;
        for (int i = 0; i < boardCount; i++)
        {
            float z = -depth * 0.5f + boardDepth * 0.5f + i * (depth / boardCount);
            CreatePrimitive("Deck plank " + (i + 1).ToString("00"), PrimitiveType.Cube, deck,
                new Vector3(0f, boardY, z), new Vector3(width, boardThickness, boardDepth),
                i % 4 == 0 ? honeyWood : warmWood, true);
        }

        foreach (float x in new[] { -width * 0.44f, 0f, width * 0.44f })
            CreatePrimitive("Deck joist", PrimitiveType.Cube, deck,
                new Vector3(x, -0.065f, 0f), new Vector3(0.13f, 0.13f, depth), warmWood, true);

        foreach (float x in new[] { -width * 0.42f, width * 0.42f })
        foreach (float z in new[] { -depth * 0.42f, depth * 0.42f })
            CreatePrimitive("Deck support", PrimitiveType.Cube, deck,
                new Vector3(x, -0.09f, z), new Vector3(0.16f, 0.22f, 0.16f), darkMetal, true);

        // Low side and back rails frame the deck without blocking the telescope view.
        foreach (float x in new[] { -width * 0.46f, width * 0.46f })
        {
            CreatePrimitive("Terrace rail post", PrimitiveType.Cube, deck,
                new Vector3(x, 0.47f, 0.49f), new Vector3(0.13f, 0.86f, 0.13f), warmWood, true);
            CreatePrimitive("Terrace side rail", PrimitiveType.Cube, deck,
                new Vector3(x, 0.72f, 0.98f), new Vector3(0.12f, 0.1f, 1.2f), honeyWood, true);
        }

        for (int i = 0; i < 4; i++)
        {
            float x = -1.7f + i * 1.13f;
            CreatePrimitive("Back rail post", PrimitiveType.Cube, deck,
                new Vector3(x, 0.42f, depth * 0.46f), new Vector3(0.12f, 0.78f, 0.12f), warmWood, true);
        }
        CreatePrimitive("Back rail", PrimitiveType.Cube, deck,
            new Vector3(0f, 0.66f, depth * 0.46f), new Vector3(width * 0.9f, 0.1f, 0.12f), honeyWood, true);

        // Two shallow steps face the existing garden path.
        CreatePrimitive("Terrace lower step", PrimitiveType.Cube, root,
            DeckCenter + new Vector3(0f, -0.035f, -depth * 0.5f - 0.2f),
            new Vector3(1.9f, 0.11f, 0.34f), warmWood, true);
        CreatePrimitive("Terrace upper step", PrimitiveType.Cube, root,
            DeckCenter + new Vector3(0f, 0.02f, -depth * 0.5f - 0.06f),
            new Vector3(1.7f, 0.12f, 0.3f), honeyWood, true);

        CreateBench(root, warmWood, honeyWood);
        CreatePathToTerrace(root, pathStone);
    }

    private static void CreateBench(Transform parent, Material wood, Material accent)
    {
        Vector3 benchPosition = DeckCenter + new Vector3(-0.72f, 0f, 0.12f);
        Vector3 facing = (FireCenter - benchPosition);
        facing.y = 0f;
        Transform bench = new GameObject("Hand-built two-seat timber bench").transform;
        bench.SetParent(parent, false);
        bench.position = benchPosition;
        bench.rotation = Quaternion.LookRotation(facing.normalized, Vector3.up);

        CreatePrimitive("Bench seat", PrimitiveType.Cube, bench,
            new Vector3(0f, 0.47f, 0f), new Vector3(1.72f, 0.1f, 0.46f), accent, true);
        foreach (float x in new[] { -0.68f, 0.68f })
        {
            CreatePrimitive("Bench leg", PrimitiveType.Cube, bench,
                new Vector3(x, 0.23f, -0.13f), new Vector3(0.12f, 0.46f, 0.14f), wood, true);
            CreatePrimitive("Bench leg", PrimitiveType.Cube, bench,
                new Vector3(x, 0.23f, 0.15f), new Vector3(0.12f, 0.46f, 0.14f), wood, true);
            CreatePrimitive("Bench back support", PrimitiveType.Cube, bench,
                new Vector3(x, 0.86f, -0.19f), new Vector3(0.1f, 0.84f, 0.1f), wood, true);
        }

        foreach (float y in new[] { 0.68f, 0.91f, 1.14f })
            CreatePrimitive("Bench back slat", PrimitiveType.Cube, bench,
                new Vector3(0f, y, -0.2f), new Vector3(1.68f, 0.13f, 0.08f),
                y > 1f ? accent : wood, true);
        CreatePrimitive("Bench cross brace", PrimitiveType.Cube, bench,
            new Vector3(0f, 0.25f, 0f), new Vector3(1.34f, 0.09f, 0.1f), wood, true);
    }

    private static void CreatePathToTerrace(Transform root, Material stone)
    {
        Vector3 start = new Vector3(1.55f, -0.035f, -17.4f);
        Vector3 end = new Vector3(7.48f, -0.035f, -18.72f);
        const int count = 7;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            Vector3 position = Vector3.Lerp(start, end, t);
            position.z += Mathf.Sin(t * Mathf.PI) * 0.2f;
            GameObject stoneStep = CreatePrimitive("Terrace stepping stone " + (i + 1),
                PrimitiveType.Cube, root, position,
                new Vector3(0.76f - (i % 3) * 0.06f, 0.11f, 0.52f), stone, true);
            stoneStep.transform.rotation = Quaternion.Euler(0f, (i % 2 == 0 ? -5f : 4f), 0f);
        }
    }

    private static void BuildCampfire(Transform root, Material stone, Material wood,
        Material ash, Material emberMaterial, Material fireMaterial, Material smokeMaterial)
    {
        Transform campfire = new GameObject("Interactive campfire").transform;
        campfire.SetParent(root, false);
        campfire.position = FireCenter;
        campfire.gameObject.AddComponent<CampfireInteractable>();

        CreatePrimitive("Stone fire pad", PrimitiveType.Cylinder, campfire,
            new Vector3(0f, 0.015f, 0f), new Vector3(1.72f, 0.055f, 1.72f), ash, true);

        const int rockCount = 11;
        for (int i = 0; i < rockCount; i++)
        {
            float angle = i * Mathf.PI * 2f / rockCount + 0.12f;
            float radius = 0.73f + (i % 3) * 0.035f;
            GameObject rock = CreatePrimitive("Fire ring stone", PrimitiveType.Sphere, campfire,
                new Vector3(Mathf.Cos(angle) * radius, 0.09f, Mathf.Sin(angle) * radius),
                new Vector3(0.34f + (i % 2) * 0.05f, 0.2f, 0.29f + (i % 3) * 0.025f), stone, true);
            rock.transform.rotation = Quaternion.Euler(i * 7f, i * 29f, i * 3f);
        }

        CreateCylinderBetween("Firewood log", campfire,
            new Vector3(-0.44f, 0.19f, -0.12f), new Vector3(0.43f, 0.19f, 0.16f), 0.09f, wood, true);
        CreateCylinderBetween("Firewood log", campfire,
            new Vector3(-0.28f, 0.28f, 0.3f), new Vector3(0.28f, 0.28f, -0.32f), 0.075f, wood, true);

        GameObject emberCore = CreatePrimitive("Glowing ember core", PrimitiveType.Sphere, campfire,
            new Vector3(0f, 0.24f, 0f), new Vector3(0.35f, 0.2f, 0.32f), emberMaterial, false);

        ParticleSystem flames = CreateFireParticles("Living flames", campfire,
            new Vector3(0f, 0.34f, 0f), fireMaterial, ParticleKind.Flame, 26f, 0.78f, 0.52f);
        ParticleSystem sparks = CreateFireParticles("Rising sparks", campfire,
            new Vector3(0f, 0.36f, 0f), fireMaterial, ParticleKind.Sparks, 4.5f, 0.82f, 0.9f);
        ParticleSystem smoke = CreateFireParticles("Soft campfire smoke", campfire,
            new Vector3(0f, 0.47f, 0f), smokeMaterial, ParticleKind.Smoke, 2.4f, 2.7f, 0.18f);

        GameObject lightObject = new GameObject("Campfire warm flicker");
        lightObject.transform.SetParent(campfire, false);
        lightObject.transform.localPosition = new Vector3(0f, 0.72f, 0f);
        Light fireLight = lightObject.AddComponent<Light>();
        fireLight.type = LightType.Point;
        fireLight.color = new Color(1f, 0.43f, 0.16f);
        fireLight.intensity = 8.5f;
        fireLight.range = 14f;
        fireLight.shadows = LightShadows.None;
        fireLight.enabled = false;

        campfire.GetComponent<CampfireInteractable>().Configure(
            fireLight, flames, sparks, smoke, emberCore.GetComponent<Renderer>(), false);
    }

    private enum ParticleKind
    {
        Flame,
        Sparks,
        Smoke
    }

    private static ParticleSystem CreateFireParticles(string name, Transform parent, Vector3 localPosition,
        Material material, ParticleKind kind, float rate, float lifetime, float speed)
    {
        GameObject particleObject = new GameObject(name);
        particleObject.transform.SetParent(parent, false);
        particleObject.transform.localPosition = localPosition;
        ParticleSystem particles = particleObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 1f;
        main.loop = true;
        main.playOnAwake = false;
        main.maxParticles = kind == ParticleKind.Sparks ? 42 : 100;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime = kind == ParticleKind.Flame
            ? new ParticleSystem.MinMaxCurve(0.45f, lifetime)
            : new ParticleSystem.MinMaxCurve(lifetime * 0.7f, lifetime);
        main.startSpeed = kind == ParticleKind.Sparks
            ? new ParticleSystem.MinMaxCurve(speed * 0.55f, speed)
            : new ParticleSystem.MinMaxCurve(speed * 0.75f, speed);
        main.startSize = kind == ParticleKind.Sparks
            ? new ParticleSystem.MinMaxCurve(0.018f, 0.04f)
            : kind == ParticleKind.Flame
                ? new ParticleSystem.MinMaxCurve(0.16f, 0.34f)
                : new ParticleSystem.MinMaxCurve(0.17f, 0.35f);
        main.startColor = kind == ParticleKind.Smoke
            ? new ParticleSystem.MinMaxGradient(new Color(0.32f, 0.34f, 0.35f, 0.16f))
            : new ParticleSystem.MinMaxGradient(new Color(1f, 0.34f, 0.045f, 0.95f),
                new Color(1f, 0.82f, 0.22f, 0.9f));

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = rate;
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = kind == ParticleKind.Smoke ? 13f : 8f;
        shape.radius = kind == ParticleKind.Smoke ? 0.12f : 0.11f;

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(CreateFadeGradient(kind));

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(new Keyframe(0f, kind == ParticleKind.Smoke ? 0.55f : 0.35f),
                new Keyframe(0.32f, 1f), new Keyframe(1f, kind == ParticleKind.Sparks ? 0.12f : 0.02f)));

        ParticleSystemRenderer renderer = particleObject.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.sharedMaterial = material;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return particles;
    }

    private static Gradient CreateFadeGradient(ParticleKind kind)
    {
        Gradient gradient = new Gradient();
        Color baseColor = kind == ParticleKind.Smoke ? Color.white : new Color(1f, 0.76f, 0.3f);
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(baseColor, 0f),
                new GradientColorKey(kind == ParticleKind.Smoke ? Color.white : new Color(1f, 0.35f, 0.06f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(kind == ParticleKind.Smoke ? 0.2f : 0.95f, 0.12f),
                new GradientAlphaKey(kind == ParticleKind.Smoke ? 0.1f : 0.65f, 0.72f),
                new GradientAlphaKey(0f, 1f)
            });
        return gradient;
    }

    private static void BuildTelescope(Transform parent, Material metal, Material brass, Material lens)
    {
        Transform telescope = new GameObject("Fixed-view brass telescope").transform;
        telescope.SetParent(parent, false);

        // Fixed telescope anchor; preserve this placement during visual/background edits.
        Vector3 basePoint = new Vector3(9.65f, -0.1f, -16.25f);
        Vector3 direction = new Vector3(1f, 0.34f, 0f).normalized;
        Vector3 mountPoint = basePoint + Vector3.up * 1.32f;
        Vector3 tubeCenter = basePoint + Vector3.up * 1.72f;
        Vector3 tubeStart = tubeCenter - direction * 0.51f;
        Vector3 tubeEnd = tubeCenter + direction * 0.51f;

        foreach (Vector3 foot in new[]
        {
            basePoint + new Vector3(-0.36f, 0.03f, -0.27f),
            basePoint + new Vector3(0.34f, 0.03f, -0.28f),
            basePoint + new Vector3(0f, 0.03f, 0.36f)
        })
            CreateCylinderBetween("Telescope tripod leg", telescope, foot, mountPoint, 0.035f, metal, true);

        CreatePrimitive("Telescope mount joint", PrimitiveType.Sphere, telescope,
            mountPoint, new Vector3(0.23f, 0.2f, 0.23f), brass, true);
        CreateCylinderBetween("Optical tube", telescope, tubeStart, tubeEnd, 0.09f, metal, true);
        CreateCylinderBetween("Eyepiece brass collar", telescope,
            tubeStart - direction * 0.09f, tubeStart + direction * 0.05f, 0.115f, brass, true);
        CreateCylinderBetween("Objective brass rim", telescope,
            tubeEnd - direction * 0.07f, tubeEnd + direction * 0.07f, 0.15f, brass, true);
        CreateCylinderBetween("Blue objective glass", telescope,
            tubeEnd + direction * 0.072f, tubeEnd + direction * 0.085f, 0.115f, lens, false);
        CreateCylinderBetween("Focus wheel", telescope,
            tubeCenter - direction * 0.11f, tubeCenter + direction * 0.11f, 0.13f, brass, false);
        CreateCylinderBetween("Tripod hub", telescope,
            basePoint + Vector3.up * 0.84f, mountPoint, 0.12f, metal, false);

        GameObject eyeObject = new GameObject("Scope eye position");
        eyeObject.transform.SetParent(telescope, false);
        eyeObject.transform.position = tubeStart - direction * 0.24f;
        eyeObject.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        GameObject targetObject = new GameObject("Scope aim direction");
        targetObject.transform.SetParent(telescope, false);
        targetObject.transform.position = eyeObject.transform.position + direction * 45f;

        GameObject player = GameObject.Find("Player");
        Camera camera = player != null ? player.GetComponentInChildren<Camera>(true) : Camera.main;
        FirstPersonController controller = player != null ? player.GetComponent<FirstPersonController>() : null;
        CabinLightingController lighting = Object.FindAnyObjectByType<CabinLightingController>();
        CabinInteractionHUD hud = Object.FindAnyObjectByType<CabinInteractionHUD>();
        TelescopeInteractable interactable = telescope.gameObject.AddComponent<TelescopeInteractable>();
        interactable.Configure(camera, controller, lighting, hud, eyeObject.transform, targetObject.transform);
    }

    private static void BuildPatioLanterns(Transform parent, Material metal, Material wood, Material glow)
    {
        Transform lanternRoot = new GameObject("Patio Lanterns").transform;
        lanternRoot.SetParent(parent, false);

        foreach (float x in new[] { -1.95f, 1.95f })
        {
            Vector3 postBase = DeckCenter + new Vector3(x, 0.03f, 1.36f);
            CreatePrimitive("Patio lantern post", PrimitiveType.Cube, lanternRoot,
                postBase + Vector3.up * 0.82f, new Vector3(0.1f, 1.64f, 0.1f),
                x < 0f ? metal : wood, true);
            CreatePrimitive("Patio lantern bracket", PrimitiveType.Cube, lanternRoot,
                postBase + new Vector3(0f, 1.65f, 0.11f), new Vector3(0.34f, 0.07f, 0.28f), metal, false);
            GameObject bulb = CreatePrimitive("Light_01", PrimitiveType.Sphere, lanternRoot,
                postBase + new Vector3(0f, 1.42f, 0.12f), new Vector3(0.15f, 0.19f, 0.15f), glow, false);
            CreatePrimitive("Patio lantern cap", PrimitiveType.Cube, lanternRoot,
                postBase + new Vector3(0f, 1.57f, 0.12f), new Vector3(0.23f, 0.07f, 0.23f), metal, false);

            GameObject lightObject = new GameObject("Patio lantern warm light");
            lightObject.transform.SetParent(lanternRoot, false);
            lightObject.transform.position = bulb.transform.position;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.64f, 0.36f);
            light.intensity = 1.1f;
            light.range = 4.5f;
            light.shadows = LightShadows.None;
            light.enabled = false;
        }
    }

    private static void BuildExternalProps(Transform parent)
    {
        Vector3 chairPosition = new Vector3(6.25f, -0.1f, -20.15f);
        PlaceExternalPrefab(HouseProps + "chair.prefab", "Clean & Cozy outdoor chair", parent,
            chairPosition, Quaternion.LookRotation(FireCenter - chairPosition), 0.92f);

        PlaceExternalPrefab(HouseProps + "plant_small.prefab", "Terrace fern planter left", parent,
            DeckCenter + new Vector3(-1.86f, 0.07f, 1.14f), Quaternion.Euler(0f, 18f, 0f), 0.72f);
        PlaceExternalPrefab(HouseProps + "plant_small.prefab", "Terrace fern planter right", parent,
            DeckCenter + new Vector3(1.88f, 0.07f, 1.08f), Quaternion.Euler(0f, -12f, 0f), 0.68f);
    }

    private static GameObject PlaceExternalPrefab(string assetPath, string objectName,
        Transform parent, Vector3 floorPosition, Quaternion rotation, float targetHeight)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogWarning("Could not load existing external prop: " + assetPath);
            return null;
        }

        GameObject instance = PrefabUtility.InstantiatePrefab(prefab,
            SceneManager.GetActiveScene()) as GameObject;
        if (instance == null)
            return null;

        instance.name = objectName;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = floorPosition;
        instance.transform.localRotation = rotation;
        instance.transform.localScale = Vector3.one;

        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return instance;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        if (bounds.size.y > 0.01f)
            instance.transform.localScale = Vector3.one * (targetHeight / bounds.size.y);

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        instance.transform.position += Vector3.up * (floorPosition.y - bounds.min.y);
        return instance;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material, bool keepCollider)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPosition;
        instance.transform.localScale = localScale;

        Renderer renderer = instance.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;
        if (!keepCollider)
        {
            Collider collider = instance.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);
        }
        return instance;
    }

    private static GameObject CreateCylinderBetween(string name, Transform parent,
        Vector3 start, Vector3 end, float radius, Material material, bool keepCollider)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name = name;
        cylinder.transform.SetParent(parent, false);
        Vector3 delta = end - start;
        cylinder.transform.position = (start + end) * 0.5f;
        cylinder.transform.up = delta.normalized;
        cylinder.transform.localScale = new Vector3(radius * 2f, delta.magnitude * 0.5f, radius * 2f);
        Renderer renderer = cylinder.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;
        if (!keepCollider)
        {
            Collider collider = cylinder.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);
        }
        return cylinder;
    }

    private static Material LoadMaterial(string fileName, Color fallback,
        float metallic = 0f, float smoothness = 0.3f)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(GeneratedFolder + "/" + fileName);
        return material != null ? material : CreateMaterial(Path.GetFileNameWithoutExtension(fileName), fallback, metallic, smoothness);
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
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

        SetMaterialColor(material, color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateEmberMaterial()
    {
        Material material = CreateMaterial("M_Cabin_CampfireEmbers", new Color(0.12f, 0.035f, 0.01f), 0f, 0.24f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", Color.black);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateParticleMaterial(string materialName, string textureName, bool flame)
    {
        string materialPath = GeneratedFolder + "/" + materialName + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        Texture2D texture = CreateParticleTexture(textureName, flame);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            material = new Material(shader) { name = materialName };
            AssetDatabase.CreateAsset(material, materialPath);
        }

        if (texture != null)
        {
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        }
        SetMaterialColor(material, Color.white);
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D CreateParticleTexture(string fileName, bool flame)
    {
        string path = GeneratedFolder + "/" + fileName;
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null)
            return existing;

        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = x / (float)(size - 1);
            float v = y / (float)(size - 1);
            float alpha;
            if (flame)
            {
                float center = 0.5f + 0.08f * Mathf.Sin(v * 7f);
                float width = 0.42f * Mathf.Pow(1f - v, 0.72f) * (0.5f + 0.5f * Mathf.Sin((v + 0.08f) * Mathf.PI));
                alpha = Mathf.Clamp01((width - Mathf.Abs(u - center)) * 22f) * Mathf.Clamp01((1f - v) * 7f);
            }
            else
            {
                float dx = (u - 0.5f) * 2f;
                float dy = (v - 0.5f) * 2f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                alpha = Mathf.Clamp01((1f - distance) * 2.2f);
                alpha *= alpha * 0.55f;
            }
            pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
        }

        texture.SetPixels(pixels);
        texture.Apply(false, false);
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void SetMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }
}
