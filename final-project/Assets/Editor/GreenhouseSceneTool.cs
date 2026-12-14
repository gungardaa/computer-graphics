using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class GreenhouseSceneTool
{
    private const string MainScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string GeneratedFolder = "Assets/Art/Generated/Greenhouse";
    private const string RootName = "Interactive Greenhouse";

    private const float CenterX = 28f;
    private const float CenterZ = -8f;
    private const float Length = 11.8f;
    private const float Width = 8.2f;
    private const float EaveHeight = 3.55f;
    private const float RidgeHeight = 4.75f;

    [MenuItem("Cabin/Build Interactive Greenhouse")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != MainScenePath)
        {
            Debug.LogWarning("Open Cabin_Main before building the interactive greenhouse.");
            return;
        }

        EnsureGeneratedFolder();

        Material frame = CreateMaterial("M_Greenhouse_Frame", new Color(0.22f, 0.31f, 0.25f), 0.24f, 0.48f);
        Material wood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat",
            new Color(0.28f, 0.16f, 0.09f));
        Material honeyWood = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_HoneyWood.mat",
            new Color(0.57f, 0.35f, 0.17f));
        Material pathStone = LoadMaterial("Assets/Art/Generated/Cabin/M_Cabin_PathStone.mat",
            new Color(0.43f, 0.42f, 0.36f));
        Material glass = CreateMaterial("M_Greenhouse_Glass", new Color(0.56f, 0.78f, 0.77f, 0.23f),
            0.08f, 0.84f, true);
        Material trim = CreateMaterial("M_Greenhouse_Trim", new Color(0.69f, 0.73f, 0.59f), 0.12f, 0.38f);
        Material drySoil = CreateMaterial("M_Greenhouse_Soil_Dry", new Color(0.28f, 0.17f, 0.095f), 0f, 0.08f);
        Material wetSoil = CreateMaterial("M_Greenhouse_Soil_Wet", new Color(0.105f, 0.066f, 0.038f), 0.02f, 0.2f);
        Material darkLeaf = CreateMaterial("M_Greenhouse_Leaf_Dark", new Color(0.16f, 0.39f, 0.16f), 0f, 0.22f);
        Material midLeaf = CreateMaterial("M_Greenhouse_Leaf_Mid", new Color(0.27f, 0.55f, 0.20f), 0f, 0.24f);
        Material lightLeaf = CreateMaterial("M_Greenhouse_Leaf_Light", new Color(0.46f, 0.68f, 0.28f), 0f, 0.22f);
        Material tomatoRed = CreateMaterial("M_Greenhouse_Tomato", new Color(0.76f, 0.12f, 0.075f), 0f, 0.28f);
        Material berryRed = CreateMaterial("M_Greenhouse_Strawberry", new Color(0.83f, 0.12f, 0.16f), 0f, 0.34f);
        Material potClay = CreateMaterial("M_Greenhouse_Terracotta", new Color(0.66f, 0.29f, 0.17f), 0f, 0.28f);
        Material ceramic = CreateMaterial("M_Greenhouse_Ceramic", new Color(0.81f, 0.75f, 0.61f), 0.05f, 0.52f);
        Material metal = CreateMaterial("M_Greenhouse_DarkMetal", new Color(0.12f, 0.18f, 0.16f), 0.72f, 0.52f);
        Material lampGlow = CreateMaterial("M_Greenhouse_Lamp_Glow", new Color(1f, 0.69f, 0.38f), 0f, 0.25f);
        ConfigureEmission(lampGlow, new Color(1f, 0.47f, 0.17f) * 1.5f);
        Material fireflyGlow = CreateMaterial("M_Greenhouse_Firefly_Glow", new Color(0.71f, 1f, 0.31f),
            0f, 0.12f, false, "Universal Render Pipeline/Unlit");
        ConfigureEmission(fireflyGlow, new Color(0.48f, 1f, 0.16f) * 2.1f);
        Material water = CreateMaterial("M_Greenhouse_Water", new Color(0.60f, 0.82f, 1f, 0.82f),
            0f, 0.65f, true, "Universal Render Pipeline/Particles/Unlit");

        GameObject old = GameObject.Find(RootName);
        if (old != null)
            Object.DestroyImmediate(old);

        Transform root = new GameObject(RootName).transform;
        SceneManager.MoveGameObjectToScene(root.gameObject, scene);
        root.position = new Vector3(CenterX, 0f, CenterZ);

        MoveOnePineClearOfEntrance();
        BuildFloor(root, drySoil);
        BuildShell(root, frame, glass, metal);
        BuildDoor(root, frame, glass, metal, honeyWood);
        BuildHangingLights(root, metal, lampGlow);
        BuildGreenhouseFireflies(root, fireflyGlow);
        BuildAislesAndRaisedBeds(root, wood, pathStone, drySoil, trim);
        BuildCrops(root, darkLeaf, midLeaf, lightLeaf, tomatoRed, potClay, ceramic, drySoil, wetSoil, wood, metal, trim);
        BuildRainCollectionAndBarrel(root, wood, metal, water, trim);
        BuildWateringCan(root, wood, honeyWood, metal, ceramic, water);
        BuildEntryPath(root, pathStone);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Interactive greenhouse built beside the cabin. The Player, campfire, and telescope anchors were left unchanged.");
    }

    private static void BuildDoor(Transform root, Material frame, Material glass, Material metal,
        Material wood)
    {
        float halfLength = Length * 0.5f;
        const float doorwayWidth = 2.0f;
        const float doorHeight = 2.34f;
        const float hingeZ = -doorwayWidth * 0.5f;

        Transform hinge = new GameObject("Greenhouse hinged glass door").transform;
        hinge.SetParent(root, false);
        hinge.localPosition = new Vector3(halfLength - 0.25f, 0f, hingeZ);
        hinge.gameObject.AddComponent<DoorInteractable>();

        CreateShape("Door glass panel", PrimitiveType.Cube, hinge,
            new Vector3(0f, doorHeight * 0.5f, doorwayWidth * 0.5f),
            new Vector3(0.055f, doorHeight - 0.16f, doorwayWidth - 0.18f), glass, false);
        CreateShape("Door lower timber panel", PrimitiveType.Cube, hinge,
            new Vector3(0f, 0.31f, doorwayWidth * 0.5f), new Vector3(0.14f, 0.46f, doorwayWidth - 0.18f), wood, false);
        CreateShape("Door lower rail", PrimitiveType.Cube, hinge,
            new Vector3(0f, 0.08f, doorwayWidth * 0.5f),
            new Vector3(0.15f, 0.17f, doorwayWidth), frame, false);
        CreateShape("Door upper rail", PrimitiveType.Cube, hinge,
            new Vector3(0f, doorHeight - 0.08f, doorwayWidth * 0.5f),
            new Vector3(0.15f, 0.17f, doorwayWidth), frame, false);
        foreach (float z in new[] { 0.07f, doorwayWidth - 0.07f })
            CreateShape("Door side rail", PrimitiveType.Cube, hinge,
                new Vector3(0f, doorHeight * 0.5f, z), new Vector3(0.15f, doorHeight, 0.14f), frame, false);
        CreateShape("Door center glazing bar", PrimitiveType.Cube, hinge,
            new Vector3(0f, 1.32f, doorwayWidth * 0.5f), new Vector3(0.12f, 0.11f, doorwayWidth - 0.16f), frame, false);

        foreach (float y in new[] { 0.34f, 2.02f })
            CreateShape("Door hinge plate", PrimitiveType.Cube, hinge,
                new Vector3(-0.09f, y, 0.08f), new Vector3(0.035f, 0.2f, 0.13f), metal, false);

        // A slim collider keeps the entrance easy to target and clears the fixed door posts.
        BoxCollider doorCollider = hinge.gameObject.AddComponent<BoxCollider>();
        doorCollider.center = new Vector3(0f, doorHeight * 0.5f, doorwayWidth * 0.5f);
        doorCollider.size = new Vector3(0.12f, doorHeight, doorwayWidth - 0.1f);

        CreateShape("Door handle mount", PrimitiveType.Cube, hinge,
            new Vector3(0.09f, 1.08f, doorwayWidth - 0.23f), new Vector3(0.09f, 0.18f, 0.09f), metal, false);
        CreateShape("Door handle", PrimitiveType.Cube, hinge,
            new Vector3(0.15f, 1.08f, doorwayWidth - 0.23f), new Vector3(0.08f, 0.23f, 0.07f), metal, false);
    }

    private static void BuildHangingLights(Transform root, Material metal, Material glow)
    {
        Transform fixtures = new GameObject("Greenhouse Pendant Lights").transform;
        fixtures.SetParent(root, false);

        foreach (float x in new[] { -3.45f, 0f, 3.45f })
        {
            CreateBeam("Pendant light cord", fixtures,
                new Vector3(x, RidgeHeight - 0.12f, 0f), new Vector3(x, 4.17f, 0f),
                0.025f, metal, false);
            CreateShape("Pendant shade", PrimitiveType.Sphere, fixtures,
                new Vector3(x, 4.12f, 0f), new Vector3(0.5f, 0.14f, 0.5f), metal, false);
            CreateShape("Warm glass diffuser", PrimitiveType.Sphere, fixtures,
                new Vector3(x, 4.01f, 0f), new Vector3(0.24f, 0.075f, 0.24f), glow, false);

            GameObject lightObject = new GameObject("Warm pendant light");
            lightObject.transform.SetParent(fixtures, false);
            lightObject.transform.localPosition = new Vector3(x, 3.98f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.72f, 0.48f);
            light.intensity = 6.5f;
            light.range = 8.5f;
            light.shadows = LightShadows.None;
        }
    }

    private static void BuildGreenhouseFireflies(Transform root, Material glowMaterial)
    {
        Transform swarm = new GameObject("Greenhouse Night Fireflies").transform;
        swarm.SetParent(root, false);

        Vector3[] positions =
        {
            new Vector3(-4.15f, 1.7f, -0.45f), new Vector3(-2.5f, 2.2f, 0.4f),
            new Vector3(-0.8f, 1.8f, -0.35f), new Vector3(0.9f, 2.35f, 0.35f),
            new Vector3(2.55f, 1.75f, -0.4f), new Vector3(4.1f, 2.15f, 0.4f)
        };
        Color[] colors =
        {
            new Color(0.72f, 1f, 0.38f), new Color(0.88f, 1f, 0.45f),
            new Color(0.63f, 1f, 0.34f), new Color(0.9f, 1f, 0.52f),
            new Color(0.69f, 1f, 0.38f), new Color(0.82f, 1f, 0.44f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            Transform firefly = new GameObject("Greenhouse firefly " + (i + 1).ToString("00")).transform;
            firefly.SetParent(swarm, false);
            firefly.localPosition = positions[i];

            Light glow = firefly.gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = colors[i];
            glow.intensity = 1.4f;
            glow.range = 2.4f;
            glow.shadows = LightShadows.None;

            GameObject visual = CreateShape("Soft glow", PrimitiveType.Sphere, firefly,
                Vector3.zero, Vector3.one * 0.09f, glowMaterial, false);
            FireflyWander wander = firefly.gameObject.AddComponent<FireflyWander>();
            wander.Configure(visual.transform, visual.GetComponent<Renderer>(), glow, colors[i],
                0.09f, 0.42f, 0.9f, 0.26f, 1.4f, 2.4f, i * 1.73f);
        }

        // CabinLightingController enables the swarm only at night.
        swarm.gameObject.SetActive(false);
    }

    private static void BuildFloor(Transform root, Material earth)
    {
        CreateShape("Greenhouse packed earth floor", PrimitiveType.Cube, root,
            new Vector3(0f, -0.05f, 0f), new Vector3(Length - 0.24f, 0.1f, Width - 0.24f), earth, true);
    }

    private static void BuildShell(Transform root, Material frame, Material glass, Material metal)
    {
        float halfLength = Length * 0.5f;
        float halfWidth = Width * 0.5f;

        // Timber sill and eave rails ground the transparent structure and keep its frame readable.
        CreateShape("Greenhouse sill - north", PrimitiveType.Cube, root,
            new Vector3(0f, 0.12f, halfWidth), new Vector3(Length, 0.24f, 0.18f), frame, true);
        CreateShape("Greenhouse sill - south", PrimitiveType.Cube, root,
            new Vector3(0f, 0.12f, -halfWidth), new Vector3(Length, 0.24f, 0.18f), frame, true);
        CreateShape("Greenhouse sill - west", PrimitiveType.Cube, root,
            new Vector3(-halfLength, 0.12f, 0f), new Vector3(0.18f, 0.24f, Width), frame, true);
        CreateShape("Greenhouse sill - east", PrimitiveType.Cube, root,
            new Vector3(halfLength, 0.12f, (halfWidth + 1f) * 0.5f),
            new Vector3(0.18f, 0.24f, halfWidth - 1f), frame, true);
        CreateShape("Greenhouse sill - east south", PrimitiveType.Cube, root,
            new Vector3(halfLength, 0.12f, -(halfWidth + 1f) * 0.5f),
            new Vector3(0.18f, 0.24f, halfWidth - 1f), frame, true);

        float[] frameXs = { -halfLength, -3f, 0f, 3f, halfLength };
        foreach (float x in frameXs)
        {
            CreateShape("Greenhouse frame post", PrimitiveType.Cube, root,
                new Vector3(x, EaveHeight * 0.5f, halfWidth), new Vector3(0.16f, EaveHeight, 0.16f), frame, true);
            CreateShape("Greenhouse frame post", PrimitiveType.Cube, root,
                new Vector3(x, EaveHeight * 0.5f, -halfWidth), new Vector3(0.16f, EaveHeight, 0.16f), frame, true);
        }

        float[] endWallZs = { -halfWidth, -2.7f, -1.05f, 1.05f, 2.7f, halfWidth };
        foreach (float z in endWallZs)
        {
            CreateShape("Greenhouse end post", PrimitiveType.Cube, root,
                new Vector3(-halfLength, EaveHeight * 0.5f, z), new Vector3(0.16f, EaveHeight, 0.16f), frame, true);

            // Keep the east doorway open for the player. Its side posts frame a 2.1 m entrance.
            if (Mathf.Abs(z) > 1.05f || Mathf.Approximately(z, -1.05f) || Mathf.Approximately(z, 1.05f))
                CreateShape("Greenhouse end post", PrimitiveType.Cube, root,
                    new Vector3(halfLength, EaveHeight * 0.5f, z), new Vector3(0.16f, EaveHeight, 0.16f), frame, true);
        }

        CreateShape("Greenhouse north eave", PrimitiveType.Cube, root,
            new Vector3(0f, EaveHeight, halfWidth), new Vector3(Length, 0.18f, 0.18f), frame, true);
        CreateShape("Greenhouse south eave", PrimitiveType.Cube, root,
            new Vector3(0f, EaveHeight, -halfWidth), new Vector3(Length, 0.18f, 0.18f), frame, true);
        CreateShape("Greenhouse roof ridge", PrimitiveType.Cube, root,
            new Vector3(0f, RidgeHeight, 0f), new Vector3(Length, 0.2f, 0.2f), frame, true);

        for (float x = -halfLength + 0.12f; x <= halfLength - 0.1f; x += 2.9f)
        {
            CreateBeam("Greenhouse roof rafter", root,
                new Vector3(x, EaveHeight, -halfWidth), new Vector3(x, RidgeHeight, 0f), 0.12f, frame, true);
            CreateBeam("Greenhouse roof rafter", root,
                new Vector3(x, EaveHeight, halfWidth), new Vector3(x, RidgeHeight, 0f), 0.12f, frame, true);
        }

        float slopeLength = Mathf.Sqrt(halfWidth * halfWidth + (RidgeHeight - EaveHeight) * (RidgeHeight - EaveHeight));
        float roofAngle = Mathf.Atan2(RidgeHeight - EaveHeight, halfWidth) * Mathf.Rad2Deg;
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject roofPane = CreateShape("Translucent greenhouse roof pane", PrimitiveType.Cube, root,
                new Vector3(0f, (EaveHeight + RidgeHeight) * 0.5f, side * halfWidth * 0.5f),
                new Vector3(Length - 0.2f, 0.055f, slopeLength), glass, false,
                Quaternion.Euler(side * roofAngle, 0f, 0f));
            SetNoShadows(roofPane.GetComponent<Renderer>());
        }

        // Continuous glazed long walls, divided by the timber uprights above.
        for (int i = 0; i < 4; i++)
        {
            float x = -4.425f + i * 2.95f;
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject pane = CreateShape("Greenhouse glass wall", PrimitiveType.Cube, root,
                    new Vector3(x, (EaveHeight + 0.25f) * 0.5f, side * (halfWidth - 0.03f)),
                    new Vector3(2.78f, EaveHeight - 0.25f, 0.045f), glass, true);
                SetNoShadows(pane.GetComponent<Renderer>());
            }
        }

        // West end glazing.
        for (int i = 0; i < 4; i++)
        {
            float z = -3.075f + i * 2.05f;
            GameObject pane = CreateShape("Greenhouse glass end panel", PrimitiveType.Cube, root,
                new Vector3(-halfLength + 0.03f, (EaveHeight + 0.25f) * 0.5f, z),
                new Vector3(0.045f, EaveHeight - 0.25f, 1.9f), glass, true);
            SetNoShadows(pane.GetComponent<Renderer>());
        }

        // East gable panels flank the open doorway; a short panel sits above its lintel.
        foreach (int side in new[] { -1, 1 })
        {
            GameObject pane = CreateShape("Greenhouse entrance glass panel", PrimitiveType.Cube, root,
                new Vector3(halfLength - 0.03f, (EaveHeight + 0.25f) * 0.5f, side * 2.5f),
                new Vector3(0.045f, EaveHeight - 0.25f, 3.0f), glass, true);
            SetNoShadows(pane.GetComponent<Renderer>());
        }
        GameObject lintelGlass = CreateShape("Greenhouse entrance upper glass", PrimitiveType.Cube, root,
            new Vector3(halfLength - 0.03f, 3.0f, 0f), new Vector3(0.045f, 0.68f, 2.0f), glass, true);
        SetNoShadows(lintelGlass.GetComponent<Renderer>());

        CreateShape("Greenhouse doorway lintel", PrimitiveType.Cube, root,
            new Vector3(halfLength, 2.56f, 0f), new Vector3(0.22f, 0.16f, 2.2f), frame, true);
        CreateGablePane(root, -halfLength + 0.04f, halfWidth, glass);
        CreateGablePane(root, halfLength - 0.04f, halfWidth, glass);

        // Small metallic clips and base trim make the glazing read as a built structure.
        for (float x = -4.4f; x <= 4.5f; x += 2.95f)
        {
            CreateShape("Greenhouse frame cap", PrimitiveType.Cube, root,
                new Vector3(x, EaveHeight + 0.13f, halfWidth), new Vector3(0.23f, 0.08f, 0.22f), metal, false);
            CreateShape("Greenhouse frame cap", PrimitiveType.Cube, root,
                new Vector3(x, EaveHeight + 0.13f, -halfWidth), new Vector3(0.23f, 0.08f, 0.22f), metal, false);
        }
    }

    private static void BuildAislesAndRaisedBeds(Transform root, Material wood, Material pathStone,
        Material drySoil, Material trim)
    {
        CreateShape("Greenhouse gravel center aisle", PrimitiveType.Cube, root,
            new Vector3(-0.25f, -0.045f, 0f), new Vector3(9.75f, 0.11f, 1.42f), pathStone, true);
        for (int i = 0; i < 12; i++)
        {
            float x = 4.25f - i * 0.75f;
            CreateShape("Greenhouse aisle paver " + (i + 1).ToString("00"), PrimitiveType.Cube, root,
                new Vector3(x, -0.015f, (i % 2 == 0 ? -0.035f : 0.035f)),
                new Vector3(0.66f, 0.065f, 1.17f), trim, false,
                Quaternion.Euler(0f, (i % 2 == 0 ? -1.2f : 1.2f), 0f));
        }

        BuildRaisedBed(root, "Tomato bed", -0.4f, 2.1f, 8.15f, 1.45f, wood, drySoil);
        BuildRaisedBed(root, "Lettuce bed", -3.0f, -2.1f, 3.5f, 1.42f, wood, drySoil);
        BuildRaisedBed(root, "Basil bed", 1.4f, -2.1f, 5.15f, 1.42f, wood, drySoil);

        CreatePlantSign(root, "TOMATOES", new Vector3(3.58f, 0.78f, 1.32f), 180f, wood, trim);
        CreatePlantSign(root, "LETTUCE", new Vector3(-1.55f, 0.78f, -1.33f), 0f, wood, trim);
        CreatePlantSign(root, "BASIL", new Vector3(3.72f, 0.78f, -1.33f), 0f, wood, trim);
    }

    private static void BuildRaisedBed(Transform root, string name, float centerX, float centerZ,
        float length, float width, Material wood, Material soil)
    {
        CreateShape(name + " timber body", PrimitiveType.Cube, root,
            new Vector3(centerX, 0.16f, centerZ), new Vector3(length, 0.32f, width), wood, true);
        CreateShape(name + " soil", PrimitiveType.Cube, root,
            new Vector3(centerX, 0.36f, centerZ), new Vector3(length - 0.2f, 0.1f, width - 0.2f), soil, false);

        float edgeZ = width * 0.5f;
        CreateShape(name + " inner rim", PrimitiveType.Cube, root,
            new Vector3(centerX, 0.38f, centerZ - edgeZ), new Vector3(length, 0.12f, 0.12f), wood, true);
        CreateShape(name + " outer rim", PrimitiveType.Cube, root,
            new Vector3(centerX, 0.38f, centerZ + edgeZ), new Vector3(length, 0.12f, 0.12f), wood, true);
        CreateShape(name + " west rim", PrimitiveType.Cube, root,
            new Vector3(centerX - length * 0.5f, 0.38f, centerZ), new Vector3(0.12f, 0.12f, width), wood, true);
        CreateShape(name + " east rim", PrimitiveType.Cube, root,
            new Vector3(centerX + length * 0.5f, 0.38f, centerZ), new Vector3(0.12f, 0.12f, width), wood, true);
    }

    private static void BuildCrops(Transform root, Material darkLeaf, Material midLeaf, Material lightLeaf,
        Material tomatoRed, Material potClay, Material ceramic, Material drySoil, Material wetSoil,
        Material wood, Material metal, Material trim)
    {
        float[] tomatoXs = { -3.7f, -2.05f, -0.4f, 1.25f, 2.9f };
        foreach (float x in tomatoXs)
            BuildTomatoPlant(root, x, 2.1f, wood, darkLeaf, midLeaf, lightLeaf, tomatoRed, drySoil, wetSoil);

        float[] lettuceXs = { -4.0f, -3.0f, -2.0f };
        foreach (float x in lettuceXs)
            BuildLettucePlant(root, x, -2.1f, darkLeaf, midLeaf, lightLeaf, drySoil, wetSoil);

        float[] basilXs = { -0.45f, 0.75f, 1.95f, 3.15f };
        foreach (float x in basilXs)
            BuildBasilPlant(root, x, -2.1f, darkLeaf, midLeaf, lightLeaf, drySoil, wetSoil);

        BuildStrawberryRack(root, wood, metal, potClay, ceramic, darkLeaf, midLeaf, lightLeaf,
            tomatoRed, drySoil, wetSoil, trim);
    }

    private static void BuildTomatoPlant(Transform root, float x, float z, Material stakeMaterial, Material darkLeaf,
        Material midLeaf, Material lightLeaf, Material fruit, Material drySoil, Material wetSoil)
    {
        Transform plant = CreatePlantRoot(root, "Tomato plant", "tomato plant", x, 0.43f, z,
            new Vector3(0.82f, 2.25f, 0.82f), drySoil, wetSoil, out Transform foliageRoot, out Renderer soilPatch,
            out TextMesh feedback);

        float stakeHeight = 2.2f;
        foreach (float stakeX in new[] { -0.36f, 0.36f })
            CreateShape("Tomato support stake", PrimitiveType.Cylinder, plant,
                new Vector3(stakeX, stakeHeight * 0.5f, 0f), new Vector3(0.055f, stakeHeight, 0.055f),
                stakeMaterial, false);

        CreateShape("Tomato main stem", PrimitiveType.Cylinder, foliageRoot,
            new Vector3(0f, 0.83f, 0f), new Vector3(0.085f, 1.62f, 0.085f), darkLeaf, false);

        for (int tier = 0; tier < 4; tier++)
        {
            float y = 0.45f + tier * 0.38f;
            CreateBeam("Tomato support tie", foliageRoot,
                new Vector3(-0.42f, y, 0f), new Vector3(0.42f, y, 0f), 0.035f, darkLeaf, false);
            for (int leaf = 0; leaf < 3; leaf++)
            {
                float angle = tier * 29f + leaf * 120f;
                float radians = angle * Mathf.Deg2Rad;
                Vector3 leafPosition = new Vector3(Mathf.Cos(radians) * 0.33f, y + 0.12f,
                    Mathf.Sin(radians) * 0.31f);
                CreateShape("Tomato foliage", PrimitiveType.Sphere, foliageRoot, leafPosition,
                    new Vector3(0.42f, 0.15f, 0.28f), leaf % 2 == 0 ? midLeaf : lightLeaf, false,
                    Quaternion.Euler(12f, angle, -18f));
            }
        }

        foreach (Vector3 tomato in new[]
        {
            new Vector3(-0.18f, 0.72f, 0.12f), new Vector3(0.19f, 1.12f, -0.12f),
            new Vector3(-0.12f, 1.49f, -0.16f)
        })
            CreateShape("Ripe tomato", PrimitiveType.Sphere, foliageRoot, tomato,
                new Vector3(0.25f, 0.25f, 0.25f), fruit, false);

        FinishPlantSetup(plant, "tomato plant", soilPatch, drySoil, wetSoil, foliageRoot, feedback);
    }

    private static void BuildLettucePlant(Transform root, float x, float z, Material darkLeaf,
        Material midLeaf, Material lightLeaf, Material drySoil, Material wetSoil)
    {
        Transform plant = CreatePlantRoot(root, "Lettuce plant", "lettuce", x, 0.43f, z,
            new Vector3(0.82f, 0.95f, 0.82f), drySoil, wetSoil, out Transform foliageRoot, out Renderer soilPatch,
            out TextMesh feedback);

        for (int i = 0; i < 10; i++)
        {
            float angle = i * 36f;
            float radians = angle * Mathf.Deg2Rad;
            float radius = i < 5 ? 0.22f : 0.34f;
            Vector3 leafPosition = new Vector3(Mathf.Cos(radians) * radius,
                0.20f + (i % 3) * 0.035f, Mathf.Sin(radians) * radius);
            Material leafMaterial = i % 3 == 0 ? lightLeaf : (i % 2 == 0 ? midLeaf : darkLeaf);
            CreateShape("Lettuce leaf", PrimitiveType.Sphere, foliageRoot, leafPosition,
                new Vector3(0.50f, 0.16f, 0.30f), leafMaterial,
                false, Quaternion.Euler(8f + (i % 3) * 5f, -angle, (i % 2 == 0 ? 13f : -13f)));
        }
        CreateShape("Lettuce heart", PrimitiveType.Sphere, foliageRoot,
            new Vector3(0f, 0.31f, 0f), new Vector3(0.34f, 0.26f, 0.34f), lightLeaf, false);

        FinishPlantSetup(plant, "lettuce", soilPatch, drySoil, wetSoil, foliageRoot, feedback);
    }

    private static void BuildBasilPlant(Transform root, float x, float z, Material darkLeaf,
        Material midLeaf, Material lightLeaf, Material drySoil, Material wetSoil)
    {
        Transform plant = CreatePlantRoot(root, "Basil plant", "basil", x, 0.43f, z,
            new Vector3(0.78f, 1.18f, 0.78f), drySoil, wetSoil, out Transform foliageRoot, out Renderer soilPatch,
            out TextMesh feedback);

        foreach (float stemX in new[] { -0.13f, 0.13f })
            CreateShape("Basil stem", PrimitiveType.Cylinder, foliageRoot,
                new Vector3(stemX, 0.34f, 0f), new Vector3(0.055f, 0.65f, 0.055f), darkLeaf, false);

        for (int tier = 0; tier < 4; tier++)
        {
            float y = 0.18f + tier * 0.15f;
            float side = tier % 2 == 0 ? -1f : 1f;
            CreateShape("Basil leaf", PrimitiveType.Sphere, foliageRoot,
                new Vector3(-0.28f, y, side * 0.05f), new Vector3(0.34f, 0.11f, 0.22f),
                tier % 2 == 0 ? midLeaf : lightLeaf, false, Quaternion.Euler(10f, -18f, -24f));
            CreateShape("Basil leaf", PrimitiveType.Sphere, foliageRoot,
                new Vector3(0.28f, y + 0.04f, -side * 0.05f), new Vector3(0.34f, 0.11f, 0.22f),
                tier % 2 == 0 ? lightLeaf : midLeaf, false, Quaternion.Euler(-8f, 18f, 24f));
        }
        CreateShape("Basil top leaves", PrimitiveType.Sphere, foliageRoot,
            new Vector3(0f, 0.75f, 0f), new Vector3(0.32f, 0.18f, 0.32f), lightLeaf, false);

        FinishPlantSetup(plant, "basil", soilPatch, drySoil, wetSoil, foliageRoot, feedback);
    }

    private static Transform CreatePlantRoot(Transform parent, string objectName, string displayName,
        float x, float y, float z, Vector3 colliderSize, Material drySoil, Material wetSoil,
        out Transform foliageRoot, out Renderer soilPatch, out TextMesh feedback)
    {
        Transform plant = new GameObject(objectName).transform;
        plant.SetParent(parent, false);
        plant.localPosition = new Vector3(x, y, z);

        BoxCollider collider = plant.gameObject.AddComponent<BoxCollider>();
        collider.size = colliderSize;
        collider.center = new Vector3(0f, colliderSize.y * 0.5f, 0f);

        GameObject soil = CreateShape("Dry soil patch", PrimitiveType.Cube, plant,
            new Vector3(0f, 0.005f, 0f), new Vector3(0.86f, 0.035f, 0.88f), drySoil, false);
        soilPatch = soil.GetComponent<Renderer>();

        foliageRoot = new GameObject("Foliage").transform;
        foliageRoot.SetParent(plant, false);

        GameObject text = new GameObject("Watering feedback");
        text.transform.SetParent(plant, false);
        text.transform.localPosition = new Vector3(0f, colliderSize.y + 0.18f, 0f);
        feedback = text.AddComponent<TextMesh>();
        feedback.text = "";
        feedback.anchor = TextAnchor.MiddleCenter;
        feedback.alignment = TextAlignment.Center;
        feedback.fontSize = 48;
        feedback.characterSize = 0.055f;
        feedback.fontStyle = FontStyle.Bold;
        feedback.color = new Color(0.78f, 1f, 0.68f, 1f);
        text.SetActive(false);

        return plant;
    }

    private static void FinishPlantSetup(Transform plant, string displayName, Renderer soilPatch,
        Material drySoil, Material wetSoil, Transform foliageRoot, TextMesh feedback)
    {
        GreenhousePlantInteractable interactable = plant.gameObject.AddComponent<GreenhousePlantInteractable>();
        Renderer[] foliageRenderers = foliageRoot.GetComponentsInChildren<Renderer>(true);
        interactable.Configure(displayName, soilPatch, drySoil, wetSoil, foliageRenderers, foliageRoot, feedback);
    }

    private static void BuildStrawberryRack(Transform root, Material wood, Material metal, Material potClay,
        Material ceramic, Material darkLeaf, Material midLeaf, Material lightLeaf, Material fruit,
        Material drySoil, Material wetSoil, Material trim)
    {
        float rackX = 4.78f;
        float rackZ = 2.05f;
        foreach (float z in new[] { 0.95f, 3.15f })
            CreateShape("Strawberry rack upright", PrimitiveType.Cube, root,
                new Vector3(rackX + 0.25f, 0.92f, z), new Vector3(0.12f, 1.84f, 0.12f), wood, true);

        foreach (float y in new[] { 0.72f, 1.48f })
        {
            CreateShape("Strawberry rack shelf", PrimitiveType.Cube, root,
                new Vector3(rackX, y, rackZ), new Vector3(0.62f, 0.12f, 2.34f), wood, true);
            CreateShape("Strawberry rack front rail", PrimitiveType.Cube, root,
                new Vector3(rackX - 0.24f, y + 0.1f, rackZ), new Vector3(0.06f, 0.18f, 2.34f), metal, true);
        }

        for (int tier = 0; tier < 2; tier++)
        {
            float top = tier == 0 ? 0.78f : 1.54f;
            foreach (float z in new[] { 1.35f, 2.68f })
                BuildStrawberryPot(root, new Vector3(rackX - 0.03f, top, z),
                    potClay, ceramic, darkLeaf, midLeaf, lightLeaf, fruit, drySoil, wetSoil);
        }

        CreatePlantSign(root, "STRAWBERRIES", new Vector3(4.38f, 0.55f, 0.73f), -90f, wood, trim);
    }

    private static void BuildStrawberryPot(Transform parent, Vector3 shelfPosition, Material potClay,
        Material ceramic, Material darkLeaf, Material midLeaf, Material lightLeaf, Material fruit,
        Material drySoil, Material wetSoil)
    {
        Transform plant = new GameObject("Potted strawberry plant").transform;
        plant.SetParent(parent, false);
        plant.localPosition = shelfPosition;

        CreateShape("Terracotta strawberry pot", PrimitiveType.Cylinder, plant,
            new Vector3(0f, 0.19f, 0f), new Vector3(0.4f, 0.38f, 0.4f), potClay, false);
        CreateShape("Pot rim", PrimitiveType.Cylinder, plant,
            new Vector3(0f, 0.37f, 0f), new Vector3(0.46f, 0.08f, 0.46f), ceramic, false);
        GameObject soil = CreateShape("Pot soil", PrimitiveType.Cylinder, plant,
            new Vector3(0f, 0.39f, 0f), new Vector3(0.34f, 0.035f, 0.34f), drySoil, false);

        Transform foliage = new GameObject("Strawberry foliage").transform;
        foliage.SetParent(plant, false);
        for (int i = 0; i < 7; i++)
        {
            float angle = i * (360f / 7f);
            float radians = angle * Mathf.Deg2Rad;
            Vector3 leafPosition = new Vector3(Mathf.Cos(radians) * 0.16f, 0.57f + (i % 3) * 0.04f,
                Mathf.Sin(radians) * 0.16f);
            CreateShape("Strawberry leaf", PrimitiveType.Sphere, foliage, leafPosition,
                new Vector3(0.3f, 0.1f, 0.2f), i % 2 == 0 ? midLeaf : lightLeaf,
                false, Quaternion.Euler(14f, angle, (i % 2 == 0 ? -16f : 16f)));
        }
        foreach (Vector3 berry in new[]
        {
            new Vector3(-0.12f, 0.49f, 0.02f), new Vector3(0.14f, 0.46f, -0.08f),
            new Vector3(0.03f, 0.55f, 0.14f)
        })
            CreateShape("Strawberry fruit", PrimitiveType.Sphere, foliage, berry,
                new Vector3(0.17f, 0.2f, 0.17f), fruit, false);

        BoxCollider collider = plant.gameObject.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.39f, 0f);
        collider.size = new Vector3(0.56f, 0.76f, 0.56f);
        GreenhousePlantInteractable interactable = plant.gameObject.AddComponent<GreenhousePlantInteractable>();
        TextMesh feedback = CreateFeedbackText(plant, 0.94f);
        interactable.Configure("strawberry plant", soil.GetComponent<Renderer>(), drySoil, wetSoil,
            foliage.GetComponentsInChildren<Renderer>(true), foliage, feedback);
    }

    private static void BuildRainCollectionAndBarrel(Transform root, Material wood, Material metal,
        Material water, Material trim)
    {
        float halfLength = Length * 0.5f;
        float halfWidth = Width * 0.5f;

        CreateShape("Rain gutter", PrimitiveType.Cube, root,
            new Vector3(0f, EaveHeight - 0.08f, -halfWidth - 0.12f),
            new Vector3(Length - 0.2f, 0.11f, 0.24f), metal, true);
        CreateBeam("Rain downspout", root,
            new Vector3(halfLength - 0.52f, EaveHeight - 0.1f, -halfWidth - 0.12f),
            new Vector3(halfLength - 0.52f, 1.35f, -halfWidth + 0.38f), 0.09f, metal, true);
        CreateBeam("Rain downspout outlet", root,
            new Vector3(halfLength - 0.52f, 1.35f, -halfWidth + 0.38f),
            new Vector3(4.65f, 1.3f, -3.12f), 0.09f, metal, true);

        Transform barrel = new GameObject("Rainwater barrel - refill watering can").transform;
        barrel.SetParent(root, false);
        barrel.localPosition = new Vector3(4.78f, 0f, -3.16f);

        CreateShape("Rain barrel body", PrimitiveType.Cylinder, barrel,
            new Vector3(0f, 0.68f, 0f), new Vector3(0.94f, 1.36f, 0.94f), wood, false);
        CreateShape("Rain barrel lid", PrimitiveType.Cylinder, barrel,
            new Vector3(0f, 1.38f, 0f), new Vector3(1.02f, 0.12f, 1.02f), wood, false);
        CreateShape("Rainwater surface", PrimitiveType.Cylinder, barrel,
            new Vector3(0f, 1.45f, 0f), new Vector3(0.72f, 0.025f, 0.72f), water, false);
        foreach (float y in new[] { 0.27f, 0.65f, 1.03f })
            CreateShape("Rain barrel metal hoop", PrimitiveType.Cylinder, barrel,
                new Vector3(0f, y, 0f), new Vector3(0.99f, 0.055f, 0.99f), metal, false);

        CreateShape("Barrel tap base", PrimitiveType.Cube, barrel,
            new Vector3(0.49f, 0.48f, 0f), new Vector3(0.2f, 0.13f, 0.16f), metal, false);
        CreateShape("Barrel tap spout", PrimitiveType.Cube, barrel,
            new Vector3(0.62f, 0.43f, 0f), new Vector3(0.22f, 0.07f, 0.07f), trim, false);
        CreateShape("Barrel tap handle", PrimitiveType.Cube, barrel,
            new Vector3(0.5f, 0.61f, 0f), new Vector3(0.06f, 0.22f, 0.06f), trim, false);

        BoxCollider barrelCollider = barrel.gameObject.AddComponent<BoxCollider>();
        barrelCollider.center = new Vector3(0f, 0.72f, 0f);
        barrelCollider.size = new Vector3(1.18f, 1.48f, 1.18f);
        barrel.gameObject.AddComponent<GreenhouseRainBarrelInteractable>();

        TextMesh label = CreateWorldText("RAINWATER", barrel,
            new Vector3(0f, 0.97f, 0.485f), Quaternion.identity, 28, 0.025f, Color.white);
        label.alignment = TextAlignment.Center;

        CreatePlantSign(root, "RAINWATER", new Vector3(4.08f, 1.75f, -3.16f), 0f, wood, trim);
    }

    private static void BuildWateringCan(Transform root, Material wood, Material honeyWood,
        Material metal, Material ceramic, Material water)
    {
        const float standX = 3.25f;
        const float standZ = -3.12f;
        CreateShape("Watering can stand top", PrimitiveType.Cube, root,
            new Vector3(standX, 0.43f, standZ), new Vector3(1.35f, 0.14f, 0.98f), wood, true);
        foreach (float x in new[] { standX - 0.53f, standX + 0.53f })
        foreach (float z in new[] { standZ - 0.34f, standZ + 0.34f })
            CreateShape("Watering can stand leg", PrimitiveType.Cube, root,
                new Vector3(x, 0.21f, z), new Vector3(0.12f, 0.42f, 0.12f), honeyWood, true);

        Transform can = new GameObject("Watering can - pick up with E or click").transform;
        can.SetParent(root, false);
        can.localPosition = new Vector3(standX, 0.505f, standZ);

        CreateShape("Watering can body", PrimitiveType.Cylinder, can,
            new Vector3(0f, 0.31f, 0f), new Vector3(0.64f, 0.56f, 0.48f), ceramic, false);
        CreateShape("Watering can lid", PrimitiveType.Cylinder, can,
            new Vector3(0f, 0.605f, 0f), new Vector3(0.43f, 0.08f, 0.38f), metal, false);
        CreateBeam("Watering can handle", can, new Vector3(-0.15f, 0.42f, -0.23f),
            new Vector3(-0.15f, 0.79f, -0.23f), 0.075f, metal, false);
        CreateBeam("Watering can handle", can, new Vector3(0.15f, 0.42f, -0.23f),
            new Vector3(0.15f, 0.79f, -0.23f), 0.075f, metal, false);
        CreateBeam("Watering can handle grip", can, new Vector3(-0.15f, 0.79f, -0.23f),
            new Vector3(0.15f, 0.79f, -0.23f), 0.075f, metal, false);
        CreateBeam("Watering can spout", can, new Vector3(0.24f, 0.4f, 0f),
            new Vector3(0.72f, 0.54f, 0f), 0.12f, ceramic, false);
        CreateShape("Watering can rose nozzle", PrimitiveType.Sphere, can,
            new Vector3(0.75f, 0.55f, 0f), new Vector3(0.19f, 0.12f, 0.19f), metal, false);

        Transform spout = new GameObject("Watering can spout point").transform;
        spout.SetParent(can, false);
        spout.localPosition = new Vector3(0.77f, 0.55f, 0f);

        GameObject particleObject = new GameObject("Water spray particles");
        particleObject.transform.SetParent(can, false);
        particleObject.transform.localPosition = spout.localPosition;
        ParticleSystem particles = particleObject.AddComponent<ParticleSystem>();
        ConfigureWaterParticles(particles, water);

        BoxCollider canCollider = can.gameObject.AddComponent<BoxCollider>();
        canCollider.center = new Vector3(0.12f, 0.4f, 0f);
        canCollider.size = new Vector3(1.12f, 0.92f, 0.82f);

        Camera camera = GetPlayerCamera();
        WateringCanInteractable interactable = can.gameObject.AddComponent<WateringCanInteractable>();
        interactable.Configure(camera != null ? camera.transform : null, spout, particles, canCollider, 4);
    }

    private static void ConfigureWaterParticles(ParticleSystem particles, Material waterMaterial)
    {
        ParticleSystem.MainModule main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1.25f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.42f, 0.72f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.0f, 2.1f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.075f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.62f, 0.83f, 1f, 0.9f),
            new Color(0.88f, 0.96f, 1f, 0.75f));
        main.gravityModifier = 1.15f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 90;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 42) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 11f;
        shape.radius = 0.025f;

        ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.5f, 0.78f, 1f), 1f) },
            new[] { new GradientAlphaKey(0.88f, 0f), new GradientAlphaKey(0.72f, 0.65f), new GradientAlphaKey(0f, 1f) });
        color.color = new ParticleSystem.MinMaxGradient(gradient);

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = waterMaterial;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private static void BuildEntryPath(Transform root, Material stone)
    {
        Vector3 start = new Vector3(CenterX + Length * 0.5f + 4.2f, -0.035f, CenterZ);
        Vector3 end = new Vector3(CenterX + Length * 0.5f + 0.15f, -0.035f, CenterZ);
        const int count = 13;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            float offset = (i % 3 == 0 ? 0.08f : (i % 3 == 1 ? -0.04f : 0f));
            Vector3 world = Vector3.Lerp(start, end, t) + new Vector3(0f, 0f, offset);
            Vector3 local = new Vector3(world.x - CenterX, world.y, world.z - CenterZ);
            GameObject paver = CreateShape("Greenhouse approach stone " + (i + 1).ToString("00"),
                PrimitiveType.Cube, root, local, new Vector3(0.82f, 0.13f, 0.68f), stone, true,
                Quaternion.Euler(0f, -8f, 0f));
            if (i % 2 == 0)
                paver.transform.localScale = new Vector3(0.9f, 0.13f, 0.62f);
        }

        CreateShape("Greenhouse entry threshold", PrimitiveType.Cube, root,
            new Vector3(6.05f, -0.035f, 0f), new Vector3(0.72f, 0.13f, 2.0f), stone, true);
    }

    private static void CreatePlantSign(Transform parent, string title, Vector3 localPosition,
        float yRotation, Material wood, Material trim)
    {
        Transform sign = new GameObject(title + " plant label").transform;
        sign.SetParent(parent, false);
        sign.localPosition = localPosition;
        sign.localRotation = Quaternion.Euler(0f, yRotation, 0f);

        CreateShape("Plant label board", PrimitiveType.Cube, sign,
            Vector3.zero, new Vector3(0.95f, 0.44f, 0.09f), wood, true);
        CreateShape("Plant label inset", PrimitiveType.Cube, sign,
            new Vector3(0f, 0f, 0.052f),
            new Vector3(0.79f, 0.29f, 0.018f), trim, false);
        TextMesh text = CreateWorldText(title, sign,
            new Vector3(0f, 0f, 0.066f),
            Quaternion.identity, 28, 0.022f, new Color(0.12f, 0.18f, 0.13f));
        text.alignment = TextAlignment.Center;
        text.anchor = TextAnchor.MiddleCenter;
    }

    private static TextMesh CreateFeedbackText(Transform parent, float y)
    {
        GameObject textObject = new GameObject("Watering feedback");
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = new Vector3(0f, y, 0f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = "";
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 42;
        text.characterSize = 0.035f;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.78f, 1f, 0.68f, 1f);
        textObject.SetActive(false);
        return text;
    }

    private static TextMesh CreateWorldText(string value, Transform parent, Vector3 localPosition,
        Quaternion localRotation, int fontSize, float characterSize, Color color)
    {
        GameObject textObject = new GameObject(value + " text");
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = localPosition;
        textObject.transform.localRotation = localRotation;
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = value;
        text.fontSize = fontSize;
        text.characterSize = characterSize;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = color;
        text.fontStyle = FontStyle.Bold;
        return text;
    }

    private static void CreateGablePane(Transform parent, float x, float halfWidth, Material material)
    {
        const string meshPath = GeneratedFolder + "/Greenhouse_Gable_Mesh.asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (mesh == null)
        {
            mesh = new Mesh { name = "Greenhouse triangular gable" };
            mesh.vertices = new[]
            {
                new Vector3(-0.025f, EaveHeight, -halfWidth),
                new Vector3(-0.025f, EaveHeight, halfWidth),
                new Vector3(-0.025f, RidgeHeight, 0f),
                new Vector3(0.025f, EaveHeight, -halfWidth),
                new Vector3(0.025f, EaveHeight, halfWidth),
                new Vector3(0.025f, RidgeHeight, 0f)
            };
            mesh.triangles = new[] { 0, 1, 2, 5, 4, 3, 0, 3, 4, 0, 4, 1, 1, 4, 5, 1, 5, 2, 2, 5, 3, 2, 3, 0 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, meshPath);
        }

        GameObject pane = new GameObject("Translucent greenhouse gable");
        pane.transform.SetParent(parent, false);
        pane.transform.localPosition = new Vector3(x, 0f, 0f);
        MeshFilter filter = pane.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = pane.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        SetNoShadows(renderer);
    }

    private static void MoveOnePineClearOfEntrance()
    {
        GameObject groundsObject = GameObject.Find("Cabin Grounds");
        if (groundsObject == null)
            return;

        Transform grounds = groundsObject.transform;
        Transform trunk = null;
        foreach (Transform child in grounds)
        {
            if (child.name == "Pine Trunk" && Mathf.Abs(child.localPosition.x + 8.6f) < 0.2f &&
                Mathf.Abs(child.localPosition.z + 5.3f) < 0.2f)
            {
                trunk = child;
                break;
            }
        }
        if (trunk == null)
            return;

        Vector3 delta = new Vector3(1.3f, 0f, 1.1f);
        trunk.localPosition += delta;
        foreach (Transform child in grounds)
        {
            if (child == trunk)
                continue;
            bool matchingLower = child.name == "Pine Canopy Lower" &&
                                 Mathf.Abs(child.localPosition.x + 8.6f) < 0.2f &&
                                 Mathf.Abs(child.localPosition.z + 5.3f) < 0.2f;
            bool matchingUpper = child.name == "Pine Canopy Upper" &&
                                 Mathf.Abs(child.localPosition.x + 8.38f) < 0.25f &&
                                 Mathf.Abs(child.localPosition.z + 5.2f) < 0.25f;
            if (matchingLower || matchingUpper)
                child.localPosition += delta;
        }
    }

    private static Camera GetPlayerCamera()
    {
        GameObject player = GameObject.Find("Player");
        return player != null ? player.GetComponentInChildren<Camera>(true) : Camera.main;
    }

    private static GameObject CreateShape(string name, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 dimensions, Material material, bool keepCollider,
        Quaternion? localRotation = null)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPosition;
        instance.transform.localRotation = localRotation ?? Quaternion.identity;
        instance.transform.localScale = type == PrimitiveType.Cylinder
            ? new Vector3(dimensions.x, dimensions.y * 0.5f, dimensions.z)
            : dimensions;

        Renderer renderer = instance.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;

        Collider collider = instance.GetComponent<Collider>();
        if (!keepCollider && collider != null)
            Object.DestroyImmediate(collider);
        return instance;
    }

    private static GameObject CreateBeam(string name, Transform parent, Vector3 start,
        Vector3 end, float thickness, Material material, bool collider)
    {
        Vector3 direction = end - start;
        GameObject beam = CreateShape(name, PrimitiveType.Cube, parent, (start + end) * 0.5f,
            new Vector3(thickness, direction.magnitude, thickness), material, collider);
        if (direction.sqrMagnitude > 0.0001f)
            beam.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
        return beam;
    }

    private static Material LoadMaterial(string path, Color fallback)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        return material != null ? material : CreateMaterial(Path.GetFileNameWithoutExtension(path), fallback, 0f, 0.3f);
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness,
        bool transparent = false, string preferredShader = "Universal Render Pipeline/Lit")
    {
        string path = GeneratedFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find(preferredShader);
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        int colorId = material.HasProperty("_BaseColor")
            ? Shader.PropertyToID("_BaseColor")
            : Shader.PropertyToID("_Color");
        if (material.HasProperty(colorId))
            material.SetColor(colorId, color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);

        if (transparent)
            ConfigureTransparentMaterial(material);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void ConfigureEmission(Material material, Color emission)
    {
        if (material == null)
            return;

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(material);
        }
    }

    private static void ConfigureTransparentMaterial(Material material)
    {
        material.SetOverrideTag("RenderType", "Transparent");
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
        if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
        if (material.HasProperty("_Cull")) material.SetFloat("_Cull", (float)CullMode.Off);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.DisableKeyword("_ALPHATEST_ON");
        material.renderQueue = (int)RenderQueue.Transparent;
    }

    private static void SetNoShadows(Renderer renderer)
    {
        if (renderer == null)
            return;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    private static void EnsureGeneratedFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Art/Generated/Greenhouse"))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art/Generated"))
                AssetDatabase.CreateFolder("Assets/Art", "Generated");
            AssetDatabase.CreateFolder("Assets/Art/Generated", "Greenhouse");
        }
    }
}
