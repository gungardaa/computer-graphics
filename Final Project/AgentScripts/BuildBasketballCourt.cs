using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildBasketballCourt
{
    private const float CourtLength = 26f;
    private const float CourtWidth = 14f;
    private const float FenceLength = 28f;
    private const float FenceWidth = 17f;
    private const float FenceHeight = 2.85f;
    private const float FenceDepth = 0.09f;
    private const float CourtCenterZ = 16.5f;
    private const string AssetRoot = "Assets/Art/Generated/BasketballCourt";

    private static Material foundationMat;
    private static Material courtMat;
    private static Material keyMat;
    private static Material lineMat;
    private static Material fenceMat;
    private static Material steelMat;
    private static Material rimMat;
    private static Material boardMat;
    private static Material glassMat;
    private static Material netMat;
    private static Material woodMat;
    private static Material scoreBoardMat;
    private static PhysicsMaterial basketballBounceMat;

    public static string Build()
    {
        EnsureFolder("Assets/Art");
        EnsureFolder("Assets/Art/Generated");
        EnsureFolder(AssetRoot);
        LoadMaterials();

        Transform environment = GameObject.Find("Environment")?.transform;
        GameObject root = GameObject.Find("Environment/Basketball Court Surface");
        if (root == null)
        {
            root = new GameObject("Basketball Court Surface");
            if (environment != null)
                root.transform.SetParent(environment, false);
        }

        for (int i = root.transform.childCount - 1; i >= 0; i--)
            UnityEngine.Object.DestroyImmediate(root.transform.GetChild(i).gameObject);

        root.transform.position = new Vector3(0f, 0f, CourtCenterZ);
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;
        root.name = "Basketball Court Surface";

        ExpandGroundPlane();
        BuildCourtFloor(root.transform);
        BuildCourtMarkings(root.transform);
        BuildFence(root.transform);

        BasketballCourtGame game = root.GetComponent<BasketballCourtGame>();
        if (game == null)
            game = root.AddComponent<BasketballCourtGame>();
            BoxCollider courtBoundary = root.GetComponent<BoxCollider>();
            if (courtBoundary == null)
                courtBoundary = root.AddComponent<BoxCollider>();
            courtBoundary.isTrigger = true;
            courtBoundary.center = new Vector3(0f, 1.4f, 0f);
            courtBoundary.size = new Vector3(CourtLength, 3f, CourtWidth);

        BuildHoop(root.transform, game, -1, "A");
        BuildHoop(root.transform, game, 1, "B");
        BuildScoreboard(root.transform, game);
        BuildBasketball(root.transform);
        BuildGateThreshold(root.transform);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        UnityEditor.Selection.activeGameObject = root;
        AssetDatabase.SaveAssets();
        return "Basketball court built at (0, 0, " + CourtCenterZ + "): court lines, chain-link fence, swing gate, two hoops, interactive ball and resettable scoreboard.";
    }

    private static void BuildCourtFloor(Transform parent)
    {
        CreateCube(parent, "Raised concrete apron", new Vector3(0f, -0.17f, 0f),
            new Vector3(30f, 0.22f, 18.8f), foundationMat);
        CreateCube(parent, "Outdoor rubber court", new Vector3(0f, -0.005f, 0f),
            new Vector3(CourtLength, 0.07f, CourtWidth), courtMat);

        for (int side = -1; side <= 1; side += 2)
        {
            CreateCube(parent, side < 0 ? "Painted key - A" : "Painted key - B",
                new Vector3(side * 10.15f, 0.036f, 0f), new Vector3(5.7f, 0.012f, 5.1f), keyMat, false);
        }

        // Soft rubber safety strip outside the playing surface.
        CreateCube(parent, "Gate approach pad", new Vector3(0f, -0.045f, -8.65f),
            new Vector3(4.8f, 0.08f, 1.1f), foundationMat);
    }

    private static void BuildCourtMarkings(Transform parent)
    {
        float x = CourtLength * 0.5f;
        float z = CourtWidth * 0.5f;
        float lineY = 0.055f;
        float lineWidth = 0.085f;

        CreateLine(parent, "Sideline north", new Vector2(-x, z), new Vector2(x, z), lineWidth, lineY);
        CreateLine(parent, "Sideline south", new Vector2(-x, -z), new Vector2(x, -z), lineWidth, lineY);
        CreateLine(parent, "Baseline A", new Vector2(-x, -z), new Vector2(-x, z), lineWidth, lineY);
        CreateLine(parent, "Baseline B", new Vector2(x, -z), new Vector2(x, z), lineWidth, lineY);
        CreateLine(parent, "Center line", new Vector2(0f, -z), new Vector2(0f, z), lineWidth, lineY);
        CreateArc(parent, "Center circle", Vector2.zero, 1.8f, -180f, 180f, lineWidth, lineY, 36);

        for (int side = -1; side <= 1; side += 2)
        {
            float baselineX = side * x;
            float keyInnerX = side * 7.35f;
            CreateLine(parent, "Key inner edge " + side, new Vector2(keyInnerX, -2.55f), new Vector2(keyInnerX, 2.55f), lineWidth, lineY);
            CreateLine(parent, "Key lower edge " + side, new Vector2(baselineX, -2.55f), new Vector2(keyInnerX, -2.55f), lineWidth, lineY);
            CreateLine(parent, "Key upper edge " + side, new Vector2(baselineX, 2.55f), new Vector2(keyInnerX, 2.55f), lineWidth, lineY);
            CreateLine(parent, "Free throw line " + side, new Vector2(keyInnerX, -2.55f), new Vector2(keyInnerX, 2.55f), lineWidth, lineY);
            CreateArc(parent, "Free throw circle " + side, new Vector2(keyInnerX, 0f), 1.8f,
                side < 0 ? -90f : 90f, side < 0 ? 90f : 270f, lineWidth, lineY, 24);

            float hoopX = side * 11.55f;
            CreateArc(parent, "Three point arc " + side, new Vector2(hoopX, 0f), 6.35f,
                side < 0 ? -90f : 90f, side < 0 ? 90f : 270f, lineWidth, lineY, 40);
        }
    }

    private static void BuildFence(Transform parent)
    {
        float left = -FenceLength * 0.5f;
        float right = FenceLength * 0.5f;
        float near = -FenceWidth * 0.5f;
        float far = FenceWidth * 0.5f;
        const float gateWidth = 2.6f;
        float gateHalf = gateWidth * 0.5f;

        CreateFenceRunX(parent, "Fence - cabin side west", left, -gateHalf, near);
        CreateFenceRunX(parent, "Fence - cabin side east", gateHalf, right, near);
        CreateFenceRunX(parent, "Fence - far sideline", left, right, far);
        CreateFenceRunZ(parent, "Fence - end A", left, near, far);
        CreateFenceRunZ(parent, "Fence - end B", right, near, far);

        AddPostsAlongX(parent, left, -gateHalf, near);
        AddPostsAlongX(parent, gateHalf, right, near);
        AddPostsAlongX(parent, left, right, far);
        AddPostsAlongZ(parent, left, near, far);
        AddPostsAlongZ(parent, right, near, far);
        CreatePost(parent, "Gate hinge post", new Vector3(-gateHalf, 1.475f, near));
        CreatePost(parent, "Gate latch post", new Vector3(gateHalf, 1.475f, near));

        CreateSwingGate(parent, gateHalf * 2f, near);
    }

    private static void CreateFenceRunX(Transform parent, string name, float x0, float x1, float z)
    {
        float length = x1 - x0;
        float center = (x0 + x1) * 0.5f;
        CreateFenceMesh(parent, name + " - chain link", x0, x1, z, true, fenceMat);
        CreateCube(parent, name + " - top rail", new Vector3(center, 2.83f, z), new Vector3(length, 0.12f, 0.12f), steelMat, false);
        CreateCube(parent, name + " - middle rail", new Vector3(center, 1.47f, z), new Vector3(length, 0.085f, 0.085f), steelMat, false);
        CreateCube(parent, name + " - bottom rail", new Vector3(center, 0.075f, z), new Vector3(length, 0.09f, 0.09f), steelMat, false);
        CreateFenceBlocker(parent, name + " - boundary collider", new Vector3(center, 1.455f, z), new Vector3(length, 2.79f, FenceDepth));
    }

    private static void CreateFenceRunZ(Transform parent, string name, float x, float z0, float z1)
    {
        float length = z1 - z0;
        float center = (z0 + z1) * 0.5f;
        CreateFenceMesh(parent, name + " - chain link", z0, z1, x, false, fenceMat);
        CreateCube(parent, name + " - top rail", new Vector3(x, 2.83f, center), new Vector3(0.12f, 0.12f, length), steelMat, false);
        CreateCube(parent, name + " - middle rail", new Vector3(x, 1.47f, center), new Vector3(0.085f, 0.085f, length), steelMat, false);
        CreateCube(parent, name + " - bottom rail", new Vector3(x, 0.075f, center), new Vector3(0.09f, 0.09f, length), steelMat, false);
        CreateFenceBlocker(parent, name + " - boundary collider", new Vector3(x, 1.455f, center), new Vector3(FenceDepth, 2.79f, length));
    }

    private static void CreateFenceMesh(Transform parent, string name, float start, float end, float fixedAxis, bool horizontal, Material material)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        Mesh mesh = new Mesh { name = name + " Mesh" };
        float bottom = 0.06f;
        float top = FenceHeight;
        Vector3[] quad;
        Vector2[] quadUv;
        Vector3 frontNormal;

        if (horizontal)
        {
            quad = new[]
            {
                new Vector3(start, bottom, fixedAxis), new Vector3(end, bottom, fixedAxis),
                new Vector3(end, top, fixedAxis), new Vector3(start, top, fixedAxis)
            };
            quadUv = new[] { new Vector2(0f, bottom), new Vector2(end - start, bottom), new Vector2(end - start, top), new Vector2(0f, top) };
            frontNormal = Vector3.forward;
        }
        else
        {
            quad = new[]
            {
                new Vector3(fixedAxis, bottom, start), new Vector3(fixedAxis, bottom, end),
                new Vector3(fixedAxis, top, end), new Vector3(fixedAxis, top, start)
            };
            quadUv = new[] { new Vector2(0f, bottom), new Vector2(end - start, bottom), new Vector2(end - start, top), new Vector2(0f, top) };
            frontNormal = Vector3.left;
        }

        Vector3[] vertices = new Vector3[8];
        Vector2[] uv = new Vector2[8];
        Vector3[] normals = new Vector3[8];
        for (int i = 0; i < 4; i++)
        {
            vertices[i] = quad[i];
            vertices[i + 4] = quad[i];
            uv[i] = quadUv[i];
            uv[i + 4] = quadUv[i];
            normals[i] = frontNormal;
            normals[i + 4] = -frontNormal;
        }
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.normals = normals;
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6 };
        mesh.RecalculateBounds();
        panel.AddComponent<MeshFilter>().sharedMesh = mesh;
        panel.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void CreateFenceBlocker(Transform parent, string name, Vector3 center, Vector3 size)
    {
        GameObject blocker = new GameObject(name);
        blocker.transform.SetParent(parent, false);
        blocker.transform.localPosition = center;
        blocker.AddComponent<BoxCollider>().size = size;
    }

    private static void CreateSwingGate(Transform parent, float width, float z)
    {
        GameObject hinge = new GameObject("Swing Gate - press E or click");
        hinge.transform.SetParent(parent, false);
        hinge.transform.localPosition = new Vector3(-width * 0.5f, 0f, z);

        float bottom = 0.06f;
        float top = FenceHeight;
        GameObject meshObject = new GameObject("Gate chain-link leaf");
        meshObject.transform.SetParent(hinge.transform, false);
        Mesh mesh = new Mesh { name = "Swing gate diamond mesh" };
        Vector3[] quad = new[]
        {
            new Vector3(0f, bottom, 0f), new Vector3(width, bottom, 0f),
            new Vector3(width, top, 0f), new Vector3(0f, top, 0f)
        };
        mesh.vertices = new[] { quad[0], quad[1], quad[2], quad[3], quad[0], quad[1], quad[2], quad[3] };
        Vector2[] uv = new[] { new Vector2(0f, bottom), new Vector2(width, bottom), new Vector2(width, top), new Vector2(0f, top) };
        mesh.uv = new[] { uv[0], uv[1], uv[2], uv[3], uv[0], uv[1], uv[2], uv[3] };
        mesh.normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward,
            Vector3.back, Vector3.back, Vector3.back, Vector3.back };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6 };
        mesh.RecalculateBounds();
        meshObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        meshObject.AddComponent<MeshRenderer>().sharedMaterial = fenceMat;

        CreateCube(hinge.transform, "Gate top rail", new Vector3(width * 0.5f, 2.83f, 0f), new Vector3(width, 0.12f, 0.12f), steelMat, false);
        CreateCube(hinge.transform, "Gate middle rail", new Vector3(width * 0.5f, 1.47f, 0f), new Vector3(width, 0.085f, 0.085f), steelMat, false);
        CreateCube(hinge.transform, "Gate bottom rail", new Vector3(width * 0.5f, 0.075f, 0f), new Vector3(width, 0.09f, 0.09f), steelMat, false);

        BoxCollider gateCollider = hinge.AddComponent<BoxCollider>();
        gateCollider.center = new Vector3(width * 0.5f, 1.455f, 0f);
        gateCollider.size = new Vector3(width, 2.79f, FenceDepth);

        DoorInteractable door = hinge.AddComponent<DoorInteractable>();
        SerializedObject serializedDoor = new SerializedObject(door);
        serializedDoor.FindProperty("openAngle").floatValue = 100f;
        serializedDoor.FindProperty("smoothSpeed").floatValue = 3.5f;
        serializedDoor.ApplyModifiedPropertiesWithoutUndo();
        CreateCube(hinge.transform, "Gate handle", new Vector3(width - 0.14f, 1.0f, -0.11f), new Vector3(0.08f, 0.48f, 0.08f), rimMat, false);
    }

    private static void AddPostsAlongX(Transform parent, float x0, float x1, float z)
    {
        int count = Mathf.Max(1, Mathf.CeilToInt((x1 - x0) / 2.8f));
        for (int i = 0; i <= count; i++)
        {
            float x = Mathf.Lerp(x0, x1, i / (float)count);
            CreatePost(parent, "Galvanized fence post", new Vector3(x, 1.475f, z));
        }
    }

    private static void AddPostsAlongZ(Transform parent, float x, float z0, float z1)
    {
        int count = Mathf.Max(1, Mathf.CeilToInt((z1 - z0) / 2.8f));
        for (int i = 0; i <= count; i++)
        {
            float z = Mathf.Lerp(z0, z1, i / (float)count);
            CreatePost(parent, "Galvanized fence post", new Vector3(x, 1.475f, z));
        }
    }

    private static void CreatePost(Transform parent, string name, Vector3 position)
    {
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = name;
        post.transform.SetParent(parent, false);
        post.transform.localPosition = position;
        post.transform.localScale = new Vector3(0.085f, 1.475f, 0.085f);
        post.GetComponent<Renderer>().sharedMaterial = steelMat;
        Collider collider = post.GetComponent<Collider>();
        if (collider != null)
            UnityEngine.Object.DestroyImmediate(collider);
    }

    private static void BuildHoop(Transform parent, BasketballCourtGame game, int side, string basketName)
    {
        string label = "Basket " + basketName;
        float boardX = side * 12.2f;
        float rimX = side * 11.55f;
        float poleX = side * 13.15f;
        const float rimY = 3.05f;

        CreateCube(parent, label + " - padded base", new Vector3(poleX, 0.16f, 0f),
            new Vector3(0.62f, 0.28f, 0.72f), rimMat);
        CreateCube(parent, label + " - support post", new Vector3(poleX, 1.83f, 0f),
            new Vector3(0.17f, 3.45f, 0.17f), steelMat);
        CreateBarBetween(parent, label + " - top support arm", new Vector3(poleX, 3.83f, 0f),
            new Vector3(boardX, 3.83f, 0f), 0.12f, steelMat, false);
        CreateBarBetween(parent, label + " - diagonal brace", new Vector3(poleX, 2.35f, 0f),
            new Vector3(boardX, 3.62f, 0f), 0.095f, steelMat, false);

        CreateCube(parent, label + " - backboard", new Vector3(boardX, 3.66f, 0f),
            new Vector3(0.14f, 1.08f, 1.86f), boardMat);
        float faceX = boardX - side * 0.078f;
        CreateCube(parent, label + " - glass insert", new Vector3(faceX, 3.66f, 0f),
            new Vector3(0.018f, 0.85f, 1.62f), glassMat, false);
        float targetX = boardX - side * 0.092f;
        CreateCube(parent, label + " - target top", new Vector3(targetX, 3.73f, 0f),
            new Vector3(0.024f, 0.035f, 0.56f), lineMat, false);
        CreateCube(parent, label + " - target bottom", new Vector3(targetX, 3.36f, 0f),
            new Vector3(0.024f, 0.035f, 0.56f), lineMat, false);
        CreateCube(parent, label + " - target left", new Vector3(targetX, 3.545f, -0.28f),
            new Vector3(0.024f, 0.39f, 0.035f), lineMat, false);
        CreateCube(parent, label + " - target right", new Vector3(targetX, 3.545f, 0.28f),
            new Vector3(0.024f, 0.39f, 0.035f), lineMat, false);

        CreateBarBetween(parent, label + " - rim brace", new Vector3(boardX - side * 0.1f, 3.12f, 0f),
            new Vector3(rimX, rimY, 0f), 0.075f, steelMat, false);
        GameObject rim = CreateTorus(parent, label + " - orange rim", new Vector3(rimX, rimY, 0f), 0.235f, 0.026f, rimMat);
        for (int i = 0; i < 16; i++)
        {
            float angle = i * Mathf.PI * 2f / 16f;
            SphereCollider segment = rim.AddComponent<SphereCollider>();
            segment.center = new Vector3(Mathf.Cos(angle) * 0.235f, 0f, Mathf.Sin(angle) * 0.235f);
            segment.radius = 0.032f;
        }

        for (int i = 0; i < 10; i++)
        {
            float angle = i * Mathf.PI * 2f / 10f;
            Vector3 top = new Vector3(rimX + Mathf.Cos(angle) * 0.22f, rimY - 0.04f, Mathf.Sin(angle) * 0.22f);
            Vector3 bottom = new Vector3(rimX + Mathf.Cos(angle) * 0.13f, 2.56f, Mathf.Sin(angle) * 0.13f);
            CreateBarBetween(parent, label + " - net cord", top, bottom, 0.018f, netMat, false);
        }

        GameObject zone = new GameObject(label + " - scoring trigger");
        zone.transform.SetParent(parent, false);
        zone.transform.localPosition = new Vector3(rimX, 2.78f, 0f);
        BoxCollider trigger = zone.AddComponent<BoxCollider>();
        trigger.size = new Vector3(0.46f, 0.52f, 0.46f);
        trigger.isTrigger = true;
        zone.AddComponent<BasketballScoreZone>().Configure(game, basketName);
        CreateWorldText(parent, label + " - side marker", basketName,
            new Vector3(poleX, 3.98f, -0.18f), Quaternion.Euler(0f, 180f, 0f), 0.08f, 64, lineMat.color);
    }

    private static void BuildScoreboard(Transform parent, BasketballCourtGame game)
    {
        const float boardX = 3.55f;
        const float boardZ = -8.76f;
        CreateCube(parent, "Scoreboard - footing", new Vector3(boardX, 0.13f, boardZ),
            new Vector3(0.55f, 0.22f, 0.6f), foundationMat);
        CreateCube(parent, "Scoreboard - post", new Vector3(boardX, 1.31f, boardZ),
            new Vector3(0.16f, 2.35f, 0.16f), steelMat);
        CreateCube(parent, "Scoreboard - timber casing", new Vector3(boardX, 2.55f, boardZ),
            new Vector3(2.55f, 1.5f, 0.2f), woodMat);
        CreateCube(parent, "Scoreboard - face", new Vector3(boardX, 2.55f, boardZ - 0.11f),
            new Vector3(2.3f, 1.24f, 0.025f), scoreBoardMat, false);

        TextMesh scoreText = CreateWorldText(parent, "Live score A versus B", "A   0   :   0   B",
            new Vector3(boardX, 2.72f, boardZ - 0.13f), Quaternion.Euler(0f, 180f, 0f), 0.075f, 62,
            new Color(0.92f, 0.96f, 0.9f));
        CreateWorldText(parent, "Scoreboard instructions", "SCORE FOR A: BALL IN B   |   SCORE FOR B: BALL IN A\nLEAVE THE COURT TO RESET",
            new Vector3(boardX, 2.22f, boardZ - 0.13f), Quaternion.Euler(0f, 180f, 0f), 0.024f, 42,
            new Color(0.73f, 0.83f, 0.76f));
        game.Configure(scoreText);
    }

    private static void BuildBasketball(Transform parent)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MarpaStudio/Built-In/Prefabs/BasketBall.prefab");
        GameObject ball;
        if (prefab != null)
            ball = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        else
            ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        if (ball == null)
            throw new InvalidOperationException("Imported MarpaStudio basketball prefab could not be loaded.");

        ball.name = "Basketball - pick up and throw";
        ball.transform.SetParent(parent, false);
        Bounds bounds = GetPrefabBounds(ball);
        float largest = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
        const float ballDiameter = 0.27f;
        float modelScale = largest > 0.001f ? ballDiameter / largest : ballDiameter;
        ball.transform.localScale = Vector3.one * modelScale;
        ball.transform.localPosition = new Vector3(0f, 0.18f, -6.05f);
        ball.transform.localRotation = Quaternion.Euler(20f, 16f, 11f);

        foreach (Collider oldCollider in ball.GetComponentsInChildren<Collider>(true))
            UnityEngine.Object.DestroyImmediate(oldCollider);
        Rigidbody body = ball.GetComponent<Rigidbody>();
        if (body == null)
            body = ball.AddComponent<Rigidbody>();
        body.mass = 0.62f;
        body.linearDamping = 0.04f;
        body.angularDamping = 0.08f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.useGravity = true;

        SphereCollider sphere = ball.AddComponent<SphereCollider>();
        sphere.center = bounds.center;
        sphere.radius = (ballDiameter * 0.5f) / modelScale;
        sphere.sharedMaterial = basketballBounceMat;
        ball.AddComponent<BasketballBallInteractable>();
    }

    private static Bounds GetPrefabBounds(GameObject ball)
    {
        MeshFilter[] filters = ball.GetComponentsInChildren<MeshFilter>(true);
        bool found = false;
        Bounds combined = new Bounds(Vector3.zero, Vector3.zero);
        foreach (MeshFilter filter in filters)
        {
            if (filter.sharedMesh == null)
                continue;

            Matrix4x4 matrix = ball.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            Bounds b = filter.sharedMesh.bounds;
            Vector3 min = b.min;
            Vector3 max = b.max;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 point = new Vector3(
                    (corner & 1) == 0 ? min.x : max.x,
                    (corner & 2) == 0 ? min.y : max.y,
                    (corner & 4) == 0 ? min.z : max.z);
                Vector3 localPoint = matrix.MultiplyPoint3x4(point);
                if (!found)
                {
                    combined = new Bounds(localPoint, Vector3.zero);
                    found = true;
                }
                else combined.Encapsulate(localPoint);
            }
        }
        return found ? combined : new Bounds(Vector3.zero, Vector3.one);
    }

    private static void BuildGateThreshold(Transform parent)
    {
        // A visible center tile marks the opening without obstructing the swing path.
        CreateCube(parent, "Gate threshold - timber", new Vector3(0f, 0.025f, -8.52f),
            new Vector3(2.55f, 0.07f, 0.23f), woodMat, false);
        for (int i = 0; i < 5; i++)
        {
            float x = -1.02f + i * 0.51f;
            CreateCube(parent, "Threshold grip strip", new Vector3(x, 0.063f, -8.52f),
                new Vector3(0.035f, 0.012f, 0.18f), lineMat, false);
        }
    }

    private static void CreateLine(Transform parent, string name, Vector2 a, Vector2 b, float width, float y)
    {
        Vector2 delta = b - a;
        float length = delta.magnitude;
        float angle = -Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        CreateCube(parent, name, new Vector3((a.x + b.x) * 0.5f, y, (a.y + b.y) * 0.5f),
            new Vector3(length, 0.018f, width), lineMat, false, Quaternion.Euler(0f, angle, 0f));
    }

    private static void CreateArc(Transform parent, string name, Vector2 center, float radius,
        float startDegrees, float endDegrees, float width, float y, int segments)
    {
        Vector2 previous = center + new Vector2(Mathf.Cos(startDegrees * Mathf.Deg2Rad), Mathf.Sin(startDegrees * Mathf.Deg2Rad)) * radius;
        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(startDegrees, endDegrees, i / (float)segments) * Mathf.Deg2Rad;
            Vector2 next = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            CreateLine(parent, name + " segment " + i, previous, next, width, y);
            previous = next;
        }
    }

    private static void CreateBarBetween(Transform parent, string name, Vector3 start, Vector3 end,
        float diameter, Material material, bool withCollider)
    {
        Vector3 delta = end - start;
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bar.name = name;
        bar.transform.SetParent(parent, false);
        bar.transform.localPosition = (start + end) * 0.5f;
        bar.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
        bar.transform.localScale = new Vector3(diameter, delta.magnitude * 0.5f, diameter);
        bar.GetComponent<Renderer>().sharedMaterial = material;
        if (!withCollider)
        {
            Collider collider = bar.GetComponent<Collider>();
            if (collider != null)
                UnityEngine.Object.DestroyImmediate(collider);
        }
    }

    private static GameObject CreateTorus(Transform parent, string name, Vector3 position, float majorRadius,
        float tubeRadius, Material material)
    {
        const int radialSegments = 48;
        const int tubeSegments = 8;
        Mesh mesh = new Mesh { name = name + " Mesh" };
        Vector3[] vertices = new Vector3[(radialSegments + 1) * (tubeSegments + 1)];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[radialSegments * tubeSegments * 6];
        int vertex = 0;
        for (int i = 0; i <= radialSegments; i++)
        {
            float u = i / (float)radialSegments;
            float theta = u * Mathf.PI * 2f;
            for (int j = 0; j <= tubeSegments; j++)
            {
                float v = j / (float)tubeSegments;
                float phi = v * Mathf.PI * 2f;
                float ring = majorRadius + tubeRadius * Mathf.Cos(phi);
                vertices[vertex] = new Vector3(ring * Mathf.Cos(theta), tubeRadius * Mathf.Sin(phi), ring * Mathf.Sin(theta));
                uv[vertex] = new Vector2(u, v);
                vertex++;
            }
        }

        int ti = 0;
        for (int i = 0; i < radialSegments; i++)
        {
            for (int j = 0; j < tubeSegments; j++)
            {
                int a = i * (tubeSegments + 1) + j;
                int b = a + tubeSegments + 1;
                triangles[ti++] = a; triangles[ti++] = b; triangles[ti++] = a + 1;
                triangles[ti++] = a + 1; triangles[ti++] = b; triangles[ti++] = b + 1;
            }
        }
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject torus = new GameObject(name);
        torus.transform.SetParent(parent, false);
        torus.transform.localPosition = position;
        torus.AddComponent<MeshFilter>().sharedMesh = mesh;
        torus.AddComponent<MeshRenderer>().sharedMaterial = material;
        return torus;
    }

    private static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 size,
        Material material, bool withCollider = true, Quaternion? rotation = null)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = position;
        cube.transform.localRotation = rotation ?? Quaternion.identity;
        cube.transform.localScale = size;
        cube.GetComponent<Renderer>().sharedMaterial = material;
        if (!withCollider)
        {
            Collider collider = cube.GetComponent<Collider>();
            if (collider != null)
                UnityEngine.Object.DestroyImmediate(collider);
        }
        return cube;
    }

    private static TextMesh CreateWorldText(Transform parent, string name, string text, Vector3 position,
        Quaternion rotation, float characterSize, int fontSize, Color color)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = position;
        textObject.transform.localRotation = rotation;
        TextMesh mesh = textObject.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.characterSize = characterSize;
        mesh.fontSize = fontSize;
        mesh.color = color;
        mesh.richText = false;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font != null)
            mesh.font = font;
        return mesh;
    }

    private static void ExpandGroundPlane()
    {
        GameObject plane = GameObject.Find("Plane");
        if (plane == null)
            return;

        Vector3 scale = plane.transform.localScale;
        plane.transform.localScale = new Vector3(Mathf.Max(scale.x, 5.8f), scale.y, Mathf.Max(scale.z, 5.8f));
    }

    private static void LoadMaterials()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        foundationMat = MakeMaterial("CourtFoundation", new Color(0.22f, 0.25f, 0.24f), 0.25f, 0.35f, shader);
        courtMat = MakeMaterial("CourtRubber", new Color(0.17f, 0.43f, 0.42f), 0.08f, 0.24f, shader);
        keyMat = MakeMaterial("KeyPaint", new Color(0.20f, 0.34f, 0.43f), 0.05f, 0.2f, shader);
        lineMat = MakeMaterial("CourtLines", new Color(0.91f, 0.84f, 0.66f), 0f, 0.22f, shader);
        steelMat = MakeMaterial("FenceSteel", new Color(0.40f, 0.49f, 0.48f), 0.72f, 0.56f, shader);
        rimMat = MakeMaterial("RimOrange", new Color(0.92f, 0.27f, 0.075f), 0.1f, 0.38f, shader);
        boardMat = MakeMaterial("BackboardFrame", new Color(0.88f, 0.89f, 0.82f), 0.08f, 0.35f, shader);
        glassMat = MakeMaterial("BackboardGlass", new Color(0.48f, 0.75f, 0.79f), 0.2f, 0.68f, shader);
        netMat = MakeMaterial("HoopNet", new Color(0.88f, 0.88f, 0.77f), 0f, 0.3f, shader);
        woodMat = MakeMaterial("ScoreboardWood", new Color(0.28f, 0.16f, 0.09f), 0.03f, 0.2f, shader);
        scoreBoardMat = MakeMaterial("ScoreboardFace", new Color(0.025f, 0.08f, 0.07f), 0.15f, 0.4f, shader);
        fenceMat = MakeFenceMaterial(shader);

        const string basketballPhysicsPath = AssetRoot + "/BasketballBounce.physicMaterial";
        basketballBounceMat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(basketballPhysicsPath);
        if (basketballBounceMat == null)
        {
            basketballBounceMat = new PhysicsMaterial { name = "BasketballBounce" };
            AssetDatabase.CreateAsset(basketballBounceMat, basketballPhysicsPath);
        }

        basketballBounceMat.bounciness = 0.72f;
        basketballBounceMat.dynamicFriction = 0.45f;
        basketballBounceMat.staticFriction = 0.55f;
        basketballBounceMat.bounceCombine = PhysicsMaterialCombine.Maximum;
        basketballBounceMat.frictionCombine = PhysicsMaterialCombine.Average;
        EditorUtility.SetDirty(basketballBounceMat);
    }

    private static Material MakeMaterial(string name, Color color, float metallic, float smoothness, Shader shader)
    {
        string path = AssetRoot + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        material.shader = shader;
        SetMaterialColor(material, color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material MakeFenceMaterial(Shader shader)
    {
        const string texturePath = AssetRoot + "/ChainLinkPattern.asset";
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture == null)
        {
            texture = new Texture2D(128, 128, TextureFormat.RGBA32, false, true) { name = "ChainLinkPattern" };
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float u = x / 128f * 8f;
                    float v = y / 128f * 8f;
                    float d1 = Mathf.Abs(Mathf.Repeat(u + v, 1f) - 0.5f);
                    float d2 = Mathf.Abs(Mathf.Repeat(u - v, 1f) - 0.5f);
                    bool wire = d1 < 0.045f || d2 < 0.045f;
                    pixels[y * 128 + x] = wire
                        ? new Color(0.68f, 0.76f, 0.72f, 1f)
                        : new Color(1f, 1f, 1f, 0f);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            AssetDatabase.CreateAsset(texture, texturePath);
        }

        Material material = MakeMaterial("ChainLink", Color.white, 0.38f, 0.42f, shader);
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        if (material.HasProperty("_AlphaClip")) material.SetFloat("_AlphaClip", 1f);
        if (material.HasProperty("_Cutoff")) material.SetFloat("_Cutoff", 0.35f);
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 0f);
        material.EnableKeyword("_ALPHATEST_ON");
        material.renderQueue = 2450;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void SetMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
