using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// One-time, explicit layout pass for the saved Pinehaven scene.
public static class BalancedAreaLayoutTool
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string GroundsName = "Pinehaven Connected Grounds";
    private const string LayoutName = "Pinehaven Arrival Plaza";
    private const string AssetFolder = "Assets/Art/Generated/WorldPolish";
    private const float ClockX = 0f;
    private const float ClockZ = -31.15f;
    private const float GateZ = -50.5f;

    [MenuItem("Cabin/World Polish/Apply Balanced Layout and Main Gate")]
    public static void Apply()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != ScenePath)
        {
            Debug.LogError("Open Cabin_Main in Edit Mode before applying the area layout.");
            return;
        }

        GameObject groundsObject = GameObject.Find(GroundsName);
        if (groundsObject == null)
        {
            Debug.LogError("Pinehaven Connected Grounds is missing; the saved layout was left untouched.");
            return;
        }
        if (groundsObject.transform.Find(LayoutName) != null)
        {
            Debug.Log("Balanced Pinehaven layout already exists; no objects were moved.");
            return;
        }

        GameObject garden = GameObject.Find("Interactive Fountain Garden");
        GameObject greenhouse = GameObject.Find("Interactive Greenhouse");
        GameObject archery = GameObject.Find("Interactive Archery Range");
        GameObject court = GameObject.Find("Basketball Court Surface");
        GameObject pond = GameObject.Find("Interactive Fishing Pond");
        GameObject lodge = GameObject.Find("Interactive Pos Ronda");
        GameObject clock = GameObject.Find("Town Clock Tower");
        FirstPersonController player = UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
        if (garden == null || greenhouse == null || archery == null || court == null || pond == null ||
            lodge == null || clock == null || player == null)
        {
            Debug.LogError("A required area or player root is missing; the saved layout was left untouched.");
            return;
        }

        Directory.CreateDirectory(AssetFolder);
        AssetDatabase.Refresh();
        Material gravel = AssetDatabase.LoadAssetAtPath<Material>(AssetFolder + "/M_WarmGravel.mat");
        Material edging = AssetDatabase.LoadAssetAtPath<Material>(AssetFolder + "/M_EdgeStone.mat");
        Material wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat");
        Material lampGlass = AssetDatabase.LoadAssetAtPath<Material>(AssetFolder + "/M_LanternGlass.mat");
        if (gravel == null || edging == null || wood == null || lampGlass == null)
        {
            Debug.LogError("Generated path materials are missing; the saved layout was left untouched.");
            return;
        }

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Balance Pinehaven areas and build main entrance");

        // Bring the three west-side destinations toward the cabin, while retaining clear buffers.
        SetWorldXZ(garden.transform, -25f, -29f);
        SetWorldXZ(greenhouse.transform, -19.5f, -13f);
        SetWorldXZ(lodge.transform, 28f, 14f);
        Vector3 courtShift = new Vector3(3f, 0f, 1.5f);
        SetWorldXZ(court.transform, 3f, 18f);
        ShiftCourtLights(courtShift);

        // Start just outside the new gate, facing the tower and cabin along the north-south axis.
        Undo.RecordObject(player.transform, "Place player outside main gate");
        player.transform.SetPositionAndRotation(new Vector3(0f, 0.98f, -51f), Quaternion.identity);

        Transform grounds = groundsObject.transform;
        ReplacePreviousPathSet(grounds);
        Transform arrival = new GameObject(LayoutName).transform;
        Undo.RegisterCreatedObjectUndo(arrival.gameObject, "Build arrival plaza");
        arrival.SetParent(grounds, false);

        Transform paths = new GameObject("Curved gravel walk network").transform;
        paths.SetParent(arrival, false);
        BuildRoad(paths, "Main entry road", gravel, edging, 3.6f, new[]
        {
            Point(0f, -52f), Point(0f, -45.5f), Point(0f, -39.15f)
        });
        BuildClockPlaza(arrival, gravel, edging);
        BuildRoad(paths, "Clock to cabin avenue", gravel, edging, 3.4f, new[]
        {
            Point(0f, -23.55f), Point(0f, -21.5f), Point(0f, -19.43f), Point(0f, -17f)
        });
        BuildRoad(paths, "West garden walk", gravel, edging, 2.5f, new[]
        {
            Point(0f, -19.43f), Point(-5f, -19.43f), Point(-10f, -19.43f),
            Point(-14f, -20f), Point(-18f, -21f), Point(-22f, -21.8f),
            Point(-25f, -22.3f), Point(-25f, -23.45f)
        });
        BuildRoad(paths, "Greenhouse entrance walk", gravel, edging, 2.0f, new[]
        {
            Point(-10f, -19.43f), Point(-10.8f, -17.8f), Point(-11.2f, -15.5f),
            Point(-11.8f, -13.5f), Point(-12.2f, -13f)
        });
        BuildRoad(paths, "Archery approach", gravel, edging, 2.1f, new[]
        {
            Point(-10f, -19.43f), Point(-15f, -21f), Point(-22f, -21.2f), Point(-30f, -21.2f),
            Point(-38.5f, -20.8f), Point(-39f, -17f), Point(-39f, -10f),
            Point(-35f, -7.5f), Point(-27f, -7.1f)
        });
        BuildRoad(paths, "East leisure loop", gravel, edging, 2.6f, new[]
        {
            Point(0f, -19.43f), Point(3.5f, -17.8f), Point(8.7f, -17.4f), Point(10.5f, -15.8f),
            Point(10.5f, -12f), Point(10.5f, -6f), Point(10.5f, 1.8f), Point(9f, 5.2f),
            Point(6.5f, 7.9f), Point(4.8f, 8.1f), Point(3f, 8.1f)
        });
        BuildRoad(paths, "Pond dock branch", gravel, edging, 2.0f, new[]
        {
            Point(10.5f, -12f), Point(11.3f, -12f)
        });
        BuildRoad(paths, "Pos ronda approach", gravel, edging, 2.1f, new[]
        {
            Point(11f, 7.5f), Point(15f, 8.2f), Point(19.5f, 9.3f), Point(24f, 10.5f), Point(28f, 11f)
        });

        BuildMainGate(arrival, wood, edging, lampGlass);
        RepositionPathLighting(grounds, edging, lampGlass);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Debug.Log("Balanced Pinehaven layout saved: west areas brought inward, court and lodge spaced, new southern gate, circular clock plaza and connected curved paths.");
    }

    [MenuItem("Cabin/World Polish/Apply Enclosing Balanced Layout")]
    public static void ApplyEnclosingBalancedLayout()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != ScenePath)
        {
            Debug.LogError("Open Cabin_Main in Edit Mode before applying the enclosing layout.");
            return;
        }

        GameObject groundsObject = GameObject.Find(GroundsName);
        GameObject garden = GameObject.Find("Interactive Fountain Garden");
        GameObject greenhouse = GameObject.Find("Interactive Greenhouse");
        GameObject archery = GameObject.Find("Interactive Archery Range");
        GameObject court = GameObject.Find("Basketball Court Surface");
        GameObject lodge = GameObject.Find("Interactive Pos Ronda");
        FirstPersonController player = UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
        CabinLightingController lightingController = UnityEngine.Object.FindAnyObjectByType<CabinLightingController>();
        GameObject outdoor = GameObject.Find("Outdoor Night Lighting");
        if (groundsObject == null || garden == null || greenhouse == null || archery == null || court == null ||
            lodge == null || player == null || lightingController == null || outdoor == null)
        {
            Debug.LogError("A required Pinehaven area, player, or lighting root is missing; the scene was left untouched.");
            return;
        }

        Directory.CreateDirectory(AssetFolder);
        AssetDatabase.Refresh();
        Material gravel = AssetDatabase.LoadAssetAtPath<Material>(AssetFolder + "/M_WarmGravel.mat");
        Material edging = AssetDatabase.LoadAssetAtPath<Material>(AssetFolder + "/M_EdgeStone.mat");
        Material wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat");
        Material lampGlass = AssetDatabase.LoadAssetAtPath<Material>(AssetFolder + "/M_LanternGlass.mat");
        Material wallStone = GetOrCreateBoundaryMaterial();
        if (gravel == null || edging == null || wood == null || lampGlass == null || wallStone == null)
        {
            Debug.LogError("A generated path or wall material is missing; the scene was left untouched.");
            return;
        }

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Rebalance and enclose Pinehaven");

        // Move the major destinations into distinct sectors around the cabin.
        // Keep the pond centered over its terrain cutout; moving that cut requires regenerating the ground mesh.
        SetWorldXZ(garden.transform, -29f, -29f);
        SetWorldXZ(greenhouse.transform, 28f, -8f);
        SetWorldXZ(archery.transform, -39f, 7f);
        Vector3 courtDelta = new Vector3(8f - court.transform.position.x, 0f,
            21f - court.transform.position.z);
        SetWorldXZ(court.transform, 8f, 21f);
        SetWorldXZ(lodge.transform, 14f, -39f);
        ShiftCourtLights(courtDelta);

        Undo.RecordObject(player.transform, "Place player outside perimeter gate");
        player.transform.SetPositionAndRotation(new Vector3(0f, 0.98f, -57.5f), Quaternion.identity);

        Transform grounds = groundsObject.transform;
        Transform previousArrival = grounds.Find(LayoutName);
        if (previousArrival != null)
            Undo.DestroyObjectImmediate(previousArrival.gameObject);

        Transform arrival = new GameObject(LayoutName).transform;
        Undo.RegisterCreatedObjectUndo(arrival.gameObject, "Build enclosed Pinehaven arrival grounds");
        arrival.SetParent(grounds, false);
        Transform paths = new GameObject("Curved gravel walk network").transform;
        paths.SetParent(arrival, false);

        BuildRoad(paths, "Main entry road", gravel, edging, 5.0f, new[]
        {
            Point(0f, -59f), Point(0f, GateZ), Point(0f, -39.15f)
        });
        BuildClockPlaza(arrival, gravel, edging);
        BuildRoad(paths, "Clock to cabin avenue", gravel, edging, 3.4f, new[]
        {
            Point(0f, -23.55f), Point(0f, -21.5f), Point(0f, -19.43f), Point(0f, -17f)
        });
        BuildRoad(paths, "West garden walk", gravel, edging, 2.7f, new[]
        {
            Point(0f, -19.43f), Point(-8f, -19.43f), Point(-16f, -19.43f),
            Point(-22f, -19.43f), Point(-29f, -19.43f), Point(-29f, -23.45f)
        });
        BuildRoad(paths, "Archery approach", gravel, edging, 2.3f, new[]
        {
            Point(0f, -19.43f), Point(0f, -26.5f), Point(-8f, -34.5f), Point(-16f, -42f),
            Point(-30f, -42f), Point(-47f, -42f), Point(-47f, -20f), Point(-39f, -0.1f)
        });
        BuildRoad(paths, "East leisure loop", gravel, edging, 2.6f, new[]
        {
            Point(0f, -19.43f), Point(6f, -17.2f), Point(10.5f, -12f), Point(11f, -6f),
            Point(11f, 1f), Point(10f, 6f), Point(8f, 9.4f), Point(8f, 11.1f)
        });
        BuildRoad(paths, "Greenhouse east walk", gravel, edging, 2.3f, new[]
        {
            Point(0f, -19.43f), Point(0f, -26.5f), Point(5f, -30f), Point(8f, -34.5f),
            Point(18f, -36f), Point(24f, -35f), Point(28f, -30f), Point(34f, -23f),
            Point(35f, -13f), Point(35.3f, -8f)
        });
        BuildRoad(paths, "Pond dock branch", gravel, edging, 2.0f, new[]
        {
            Point(10.5f, -12f), Point(11.3f, -12f)
        });
        BuildRoad(paths, "Pos ronda approach", gravel, edging, 2.1f, new[]
        {
            Point(0f, -45.5f), Point(5f, -45f), Point(9f, -42f), Point(11.6f, -39f)
        });

        BuildPerimeterWall(arrival, wallStone, wood);
        BuildMainGate(arrival, wood, edging, lampGlass);
        RepositionPathLighting(grounds, edging, lampGlass);
        BuildPerimeterLighting(outdoor.transform, edging, lampGlass);

        SerializedObject lightingObject = new SerializedObject(lightingController);
        SerializedProperty nightAmbient = lightingObject.FindProperty("nightAmbientIntensity");
        if (nightAmbient != null)
        {
            nightAmbient.floatValue = 1.2f;
            lightingObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(lightingController);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Debug.Log("Pinehaven rebalance saved: archery moved west, greenhouse east, Pos Ronda by the entrance, larger gate, closed stone perimeter, and connected walks.");
    }

    [MenuItem("Cabin/World Polish/Repair Activity Access Routes")]
    public static void RepairAccessRoutes()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != ScenePath)
        {
            Debug.LogError("Open Cabin_Main in Edit Mode before repairing the activity routes.");
            return;
        }

        const string networkPath = "Pinehaven Arrival Plaza/Curved gravel walk network";
        Transform network = GameObject.Find(networkPath)?.transform;
        string[] required = { "West garden walk", "Greenhouse east walk", "Archery approach", "East leisure loop", "Pos ronda approach" };
        if (network == null)
        {
            Debug.LogError("The generated path network is missing; the scene was left untouched.");
            return;
        }
        foreach (string name in required)
        {
            if (network.Find(name)?.GetComponent<MeshFilter>() == null ||
                network.Find(name + " stone edges")?.GetComponent<MeshFilter>() == null)
            {
                Debug.LogError("Required generated route is missing: " + name + "; the scene was left untouched.");
                return;
            }
        }

        UpdateRouteMesh(network, "West garden walk", 2.7f, new[]
        {
            Point(0f, -19.43f), Point(-8f, -19.43f), Point(-16f, -19.43f),
            Point(-22f, -19.43f), Point(-29f, -19.43f), Point(-29f, -23.45f)
        });
        UpdateRouteMesh(network, "Greenhouse east walk", 2.3f, new[]
        {
            Point(0f, -19.43f), Point(0f, -26.5f), Point(5f, -30f), Point(8f, -34.5f),
            Point(18f, -36f), Point(24f, -35f), Point(28f, -30f), Point(34f, -23f),
            Point(35f, -13f), Point(35.3f, -8f)
        });
        UpdateRouteMesh(network, "Archery approach", 2.3f, new[]
        {
            Point(0f, -19.43f), Point(0f, -26.5f), Point(-8f, -34.5f), Point(-16f, -42f),
            Point(-30f, -42f), Point(-47f, -42f), Point(-47f, -20f), Point(-39f, -0.1f)
        });
        UpdateRouteMesh(network, "East leisure loop", 2.6f, new[]
        {
            Point(0f, -19.43f), Point(6f, -17.2f), Point(10.5f, -12f), Point(11f, -6f),
            Point(11f, 1f), Point(10f, 6f), Point(8f, 9.4f), Point(8f, 11.1f)
        });
        UpdateRouteMesh(network, "Pos ronda approach", 2.1f, new[]
        {
            Point(0f, -45.5f), Point(5f, -45f), Point(9f, -42f), Point(11.6f, -39f)
        });
        UpdateRouteMesh(network, "Pond dock branch", 2.0f, new[]
        {
            Point(10.5f, -12f), Point(11.3f, -12f)
        });

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Activity paths now match the balanced garden, greenhouse, archery, court and gate layout.");
    }

    private static void UpdateRouteMesh(Transform network, string name, float width, Vector3[] anchors)
    {
        string fileName = "Layout_" + name.Replace(' ', '_');
        List<Vector3> points = SmoothPath(anchors, 0.45f);
        Mesh roadMesh = SaveMesh(BuildRibbon(points, width, -0.034f, fileName), AssetFolder + "/" + fileName + ".asset");
        string edgeName = fileName + "_Borders";
        Mesh edgeMesh = SaveMesh(BuildBorders(points, width, -0.016f, edgeName), AssetFolder + "/" + edgeName + ".asset");

        Transform road = network.Find(name);
        Transform edges = network.Find(name + " stone edges");
        MeshFilter roadFilter = road.GetComponent<MeshFilter>();
        MeshFilter edgeFilter = edges.GetComponent<MeshFilter>();
        Undo.RecordObject(roadFilter, "Update " + name);
        Undo.RecordObject(edgeFilter, "Update " + name + " edging");
        roadFilter.sharedMesh = roadMesh;
        edgeFilter.sharedMesh = edgeMesh;
        MeshCollider roadCollider = road.GetComponent<MeshCollider>();
        if (roadCollider != null)
        {
            roadCollider.sharedMesh = null;
            roadCollider.sharedMesh = roadMesh;
        }
        EditorUtility.SetDirty(roadFilter);
        EditorUtility.SetDirty(edgeFilter);
    }

    [MenuItem("Cabin/World Polish/Correct Gate Sign Orientation")]
    public static void CorrectGateSignOrientation()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != ScenePath)
        {
            Debug.LogError("Open Cabin_Main in Edit Mode before correcting the gate sign.");
            return;
        }

        Transform lettering = GameObject.Find("Pinehaven Main Gate/Pinehaven gate lettering")?.transform;
        if (lettering == null)
        {
            Debug.LogError("Pinehaven gate lettering is missing; the scene was left untouched.");
            return;
        }

        Undo.RecordObject(lettering, "Orient gate sign toward entrance");
        lettering.localScale = new Vector3(-1f, 1f, 1f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Pinehaven gate lettering now reads correctly from the south entrance.");
    }

    private static void SetWorldXZ(Transform target, float x, float z)
    {
        Undo.RecordObject(target, "Reposition " + target.name);
        Vector3 p = target.position;
        target.position = new Vector3(x, p.y, z);
    }

    private static void ShiftCourtLights(Vector3 shift)
    {
        GameObject lighting = GameObject.Find("Outdoor Night Lighting");
        if (lighting == null) return;
        Transform lamps = lighting.transform.Find("Perimeter street lamps - external prefabs");
        if (lamps != null)
        {
            foreach (Transform lamp in lamps)
            {
                if (lamp.position.z < 5f) continue;
                Undo.RecordObject(lamp, "Align court perimeter lamp");
                lamp.position += shift;
            }
        }
        Transform floods = lighting.transform.Find("Basketball floodlights");
        if (floods != null)
        {
            Undo.RecordObject(floods, "Align basketball floodlights");
            floods.position += shift;
        }
    }

    private static void ReplacePreviousPathSet(Transform grounds)
    {
        string[] obsoleteRoutes =
        {
            "West garden walk", "Greenhouse entrance", "Archery entrance", "East leisure walk",
            "Court and lodge walk", "Pos ronda approach"
        };
        foreach (Transform child in grounds)
        {
            if (Array.IndexOf(obsoleteRoutes, child.name) >= 0 || child.name == "Low walk edging" ||
                child.name == "Trail sign post" || child.name == "Trail sign board" || child.name == "Trail directions")
            {
                Undo.RecordObject(child.gameObject, "Replace old route detail");
                child.gameObject.SetActive(false);
            }
        }
        Transform lighting = grounds.Find("Connected Path Lighting");
        if (lighting != null)
        {
            for (int i = lighting.childCount - 1; i >= 0; i--)
                Undo.DestroyObjectImmediate(lighting.GetChild(i).gameObject);
        }
    }

    private static void BuildRoad(Transform parent, string name, Material gravel, Material stone, float width, Vector3[] anchors)
    {
        List<Vector3> points = SmoothPath(anchors, 0.45f);
        Mesh roadMesh = BuildRibbon(points, width, -0.034f, name.Replace(' ', '_'));
        CreateMeshObject(parent, name, roadMesh, gravel, true, AssetFolder + "/Layout_" + name.Replace(' ', '_') + ".asset");
        Mesh borderMesh = BuildBorders(points, width, -0.016f, name.Replace(' ', '_') + "_Borders");
        CreateMeshObject(parent, name + " stone edges", borderMesh, stone, false,
            AssetFolder + "/Layout_" + name.Replace(' ', '_') + "_Borders.asset");
    }

    private static List<Vector3> SmoothPath(Vector3[] anchors, float spacing)
    {
        var result = new List<Vector3>();
        for (int i = 0; i < anchors.Length - 1; i++)
        {
            Vector3 p0 = anchors[Mathf.Max(0, i - 1)];
            Vector3 p1 = anchors[i];
            Vector3 p2 = anchors[i + 1];
            Vector3 p3 = anchors[Mathf.Min(anchors.Length - 1, i + 2)];
            int steps = Mathf.Max(2, Mathf.CeilToInt(Vector3.Distance(p1, p2) / spacing));
            for (int step = 0; step < steps; step++)
            {
                float t = step / (float)steps;
                float t2 = t * t;
                float t3 = t2 * t;
                Vector3 point = 0.5f * ((2f * p1) + (-p0 + p2) * t +
                    (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
                point.y = -0.034f;
                result.Add(point);
            }
        }
        Vector3 last = anchors[anchors.Length - 1];
        last.y = -0.034f;
        result.Add(last);
        return result;
    }

    private static Mesh BuildRibbon(List<Vector3> points, float width, float y, string meshName)
    {
        var vertices = new List<Vector3>(points.Count * 2);
        var uv = new List<Vector2>(points.Count * 2);
        var triangles = new List<int>((points.Count - 1) * 6);
        float distance = 0f;
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 tangent = points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)];
            if (tangent.sqrMagnitude < 0.0001f) tangent = Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, tangent.normalized).normalized;
            Vector3 center = points[i]; center.y = y;
            vertices.Add(center - right * width * 0.5f);
            vertices.Add(center + right * width * 0.5f);
            uv.Add(new Vector2(0f, distance * 0.55f));
            uv.Add(new Vector2(1.4f, distance * 0.55f));
            if (i > 0)
            {
                int k = i * 2;
                triangles.AddRange(new[] { k - 2, k, k - 1, k - 1, k, k + 1 });
                distance += Vector3.Distance(points[i - 1], points[i]);
            }
        }
        return FinishMesh(vertices, uv, triangles, meshName);
    }

    private static Mesh BuildBorders(List<Vector3> points, float roadWidth, float y, string meshName)
    {
        var vertices = new List<Vector3>(points.Count * 4);
        var uv = new List<Vector2>(points.Count * 4);
        var triangles = new List<int>((points.Count - 1) * 12);
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 tangent = points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)];
            if (tangent.sqrMagnitude < 0.0001f) tangent = Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, tangent.normalized).normalized;
            Vector3 center = points[i]; center.y = y;
            int k = vertices.Count;
            float half = roadWidth * 0.5f;
            const float strip = 0.075f;
            vertices.Add(center - right * (half + strip));
            vertices.Add(center - right * (half - strip));
            vertices.Add(center + right * (half - strip));
            vertices.Add(center + right * (half + strip));
            for (int j = 0; j < 4; j++) uv.Add(new Vector2(j, i * 0.35f));
            if (i > 0)
            {
                triangles.AddRange(new[] { k - 4, k, k - 3, k - 3, k, k + 1 });
                triangles.AddRange(new[] { k - 2, k + 2, k - 1, k - 1, k + 2, k + 3 });
            }
        }
        return FinishMesh(vertices, uv, triangles, meshName);
    }

    private static void BuildClockPlaza(Transform parent, Material gravel, Material stone)
    {
        CreateAnnulus(parent, "Clock plaza circular walk", ClockX, ClockZ, 5.0f, 7.75f, -0.028f, gravel, true,
            AssetFolder + "/Layout_ClockPlaza.asset");
        CreateAnnulus(parent, "Clock plaza outer cobble course", ClockX, ClockZ, 7.75f, 8.0f, -0.012f, stone, false,
            AssetFolder + "/Layout_ClockPlazaOuter.asset");
        CreateAnnulus(parent, "Clock plaza inner cobble course", ClockX, ClockZ, 4.78f, 5.0f, -0.012f, stone, false,
            AssetFolder + "/Layout_ClockPlazaInner.asset");
    }

    private static void CreateAnnulus(Transform parent, string name, float x, float z, float inner, float outer,
        float y, Material material, bool collider, string assetPath)
    {
        const int segments = 192;
        var vertices = new List<Vector3>((segments + 1) * 2);
        var uv = new List<Vector2>((segments + 1) * 2);
        var triangles = new List<int>(segments * 6);
        for (int i = 0; i <= segments; i++)
        {
            float angle = i / (float)segments * Mathf.PI * 2f;
            float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
            vertices.Add(new Vector3(x + c * inner, y, z + s * inner));
            vertices.Add(new Vector3(x + c * outer, y, z + s * outer));
            uv.Add(new Vector2(i / 24f, 0f));
            uv.Add(new Vector2(i / 24f, (outer - inner) * 0.8f));
            if (i > 0)
            {
                int k = i * 2;
                triangles.AddRange(new[] { k - 2, k, k - 1, k - 1, k, k + 1 });
            }
        }
        Mesh mesh = FinishMesh(vertices, uv, triangles, name.Replace(' ', '_'));
        CreateMeshObject(parent, name, mesh, material, collider, assetPath);
    }

    private static void BuildPerimeterWall(Transform parent, Material stone, Material trim)
    {
        Transform wall = new GameObject("Pinehaven Perimeter Wall").transform;
        Undo.RegisterCreatedObjectUndo(wall.gameObject, "Build Pinehaven perimeter wall");
        wall.SetParent(parent, false);

        const float west = -55f;
        const float east = 43f;
        const float south = -50.5f;
        const float north = 38f;
        const float openingHalfWidth = 8.5f;
        BuildWallRun(wall, new Vector3(west, 0f, south), new Vector3(-openingHalfWidth, 0f, south), stone, trim);
        BuildWallRun(wall, new Vector3(openingHalfWidth, 0f, south), new Vector3(east, 0f, south), stone, trim);
        BuildWallRun(wall, new Vector3(west, 0f, north), new Vector3(east, 0f, north), stone, trim);
        BuildWallRun(wall, new Vector3(west, 0f, south), new Vector3(west, 0f, north), stone, trim);
        BuildWallRun(wall, new Vector3(east, 0f, south), new Vector3(east, 0f, north), stone, trim);
    }

    private static void BuildWallRun(Transform parent, Vector3 start, Vector3 end, Material stone, Material trim)
    {
        Vector3 direction = end - start;
        direction.y = 0f;
        float runLength = direction.magnitude;
        direction.Normalize();
        int sections = Mathf.Max(1, Mathf.CeilToInt(runLength / 7.2f));
        float sectionLength = runLength / sections;
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);

        for (int i = 0; i < sections; i++)
        {
            Vector3 p0 = start + direction * (i * sectionLength);
            Vector3 p1 = start + direction * ((i + 1) * sectionLength);
            Vector3 center = (p0 + p1) * 0.5f;
            Vector3 panelPosition = center; panelPosition.y = 1.52f;
            GameObject panel = Primitive(parent, "Masonry wall panel", PrimitiveType.Cube, panelPosition,
                new Vector3(0.56f, 3.04f, sectionLength + 0.12f), stone, true);
            panel.transform.rotation = rotation;

            Vector3 capPosition = center; capPosition.y = 3.12f;
            GameObject cap = Primitive(parent, "Warm stone wall cap", PrimitiveType.Cube, capPosition,
                new Vector3(0.70f, 0.18f, sectionLength + 0.18f), trim, true);
            cap.transform.rotation = rotation;

            Vector3 pierPosition = p0; pierPosition.y = 1.9f;
            Primitive(parent, "Perimeter stone pier", PrimitiveType.Cube, pierPosition,
                new Vector3(0.94f, 3.8f, 0.94f), stone, true);
            Vector3 pierCapPosition = p0; pierCapPosition.y = 3.86f;
            Primitive(parent, "Perimeter pier cap", PrimitiveType.Cube, pierCapPosition,
                new Vector3(1.1f, 0.16f, 1.1f), trim, true);
        }

        Vector3 lastPier = end; lastPier.y = 1.9f;
        Primitive(parent, "Perimeter stone pier", PrimitiveType.Cube, lastPier,
            new Vector3(0.94f, 3.8f, 0.94f), stone, true);
        Vector3 lastCap = end; lastCap.y = 3.86f;
        Primitive(parent, "Perimeter pier cap", PrimitiveType.Cube, lastCap,
            new Vector3(1.1f, 0.16f, 1.1f), trim, true);
    }

    private static void BuildMainGate(Transform parent, Material wood, Material stone, Material glass)
    {
        Transform gate = new GameObject("Pinehaven Main Gate").transform;
        Undo.RegisterCreatedObjectUndo(gate.gameObject, "Build main entrance gate");
        gate.SetParent(parent, false);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 7.5f;
            Primitive(gate, "Stone entrance pier", PrimitiveType.Cube,
                new Vector3(x, 2.12f, GateZ), new Vector3(1.25f, 4.18f, 1.30f), stone, true);
            Primitive(gate, "Pier foot", PrimitiveType.Cube,
                new Vector3(x, 0.18f, GateZ), new Vector3(1.65f, 0.34f, 1.60f), stone, true);
            Primitive(gate, "Pier cap", PrimitiveType.Cube,
                new Vector3(x, 4.28f, GateZ), new Vector3(1.55f, 0.34f, 1.54f), wood, false);
            CreateBeam(gate, "Open gate upper rail", new Vector3(x, 1.88f, GateZ),
                new Vector3(x + side * 5.0f, 1.88f, GateZ), 0.20f, wood);
            CreateBeam(gate, "Open gate lower rail", new Vector3(x, 0.92f, GateZ),
                new Vector3(x + side * 5.0f, 0.92f, GateZ), 0.20f, wood);
            for (int slat = 1; slat <= 5; slat++)
            {
                float sx = x + side * slat * 0.88f;
                Primitive(gate, "Open gate timber slat", PrimitiveType.Cube,
                    new Vector3(sx, 1.38f, GateZ), new Vector3(0.15f, 1.0f, 0.16f), wood, false);
            }
        }
        Primitive(gate, "Timber gate lintel", PrimitiveType.Cube,
            new Vector3(0f, 4.48f, GateZ), new Vector3(17.2f, 0.54f, 0.88f), wood, false);
        CreateBeam(gate, "Gabled timber crown left", new Vector3(-8.05f, 4.65f, GateZ),
            new Vector3(0f, 6.08f, GateZ), 0.30f, wood);
        CreateBeam(gate, "Gabled timber crown right", new Vector3(0f, 6.08f, GateZ),
            new Vector3(8.05f, 4.65f, GateZ), 0.30f, wood);
        Primitive(gate, "Welcome plaque", PrimitiveType.Cube,
            new Vector3(0f, 4.12f, GateZ - 0.05f), new Vector3(7.3f, 0.98f, 0.22f), wood, false);
        var label = new GameObject("Pinehaven gate lettering");
        Undo.RegisterCreatedObjectUndo(label, "Add gate lettering");
        label.transform.SetParent(gate, false);
        label.transform.SetPositionAndRotation(new Vector3(0f, 4.11f, GateZ - 0.18f), Quaternion.Euler(0f, 180f, 0f));
        label.transform.localScale = new Vector3(-1f, 1f, 1f);
        TextMesh text = label.AddComponent<TextMesh>();
        text.text = "PINEHAVEN";
        text.fontSize = 72;
        text.characterSize = 0.074f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.97f, 0.88f, 0.68f);

        GameObject outdoor = GameObject.Find("Outdoor Night Lighting");
        if (outdoor == null) return;
        Transform oldLighting = outdoor.transform.Find("Gate Lanterns");
        if (oldLighting != null) Undo.DestroyObjectImmediate(oldLighting.gameObject);
        Transform lighting = new GameObject("Gate Lanterns").transform;
        Undo.RegisterCreatedObjectUndo(lighting.gameObject, "Add gate lanterns");
        lighting.SetParent(outdoor.transform, false);
        foreach (int side in new[] { -1, 1 })
        {
            float x = side * 7.5f;
            Primitive(lighting, "Gate lantern bracket", PrimitiveType.Cube,
                new Vector3(x, 3.85f, GateZ - 0.50f), new Vector3(0.62f, 0.11f, 0.14f), wood, false);
            Primitive(lighting, "Light_01", PrimitiveType.Sphere,
                new Vector3(x, 3.52f, GateZ - 0.52f), new Vector3(0.27f, 0.35f, 0.27f), glass, false);
            var lightObject = new GameObject("Gate welcome light", typeof(Light));
            Undo.RegisterCreatedObjectUndo(lightObject, "Add gate lighting");
            lightObject.transform.SetParent(lighting, false);
            lightObject.transform.position = new Vector3(x, 3.4f, GateZ - 0.7f);
            Light light = lightObject.GetComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.72f, 0.42f);
            light.intensity = 2.8f;
            light.range = 13f;
            light.shadows = LightShadows.None;
            light.enabled = false;
        }
    }

    private static void BuildPerimeterLighting(Transform outdoor, Material stone, Material glass)
    {
        Transform old = outdoor.Find("Pinehaven Perimeter Wall Lights");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        Transform root = new GameObject("Pinehaven Perimeter Wall Lights").transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Add perimeter wall lighting");
        root.SetParent(outdoor, false);

        Vector3[] points =
        {
            new Vector3(-53.5f, 0f, -37f), new Vector3(-53.5f, 0f, -19f),
            new Vector3(-53.5f, 0f, -1f), new Vector3(-53.5f, 0f, 17f), new Vector3(-53.5f, 0f, 32f),
            new Vector3(41.5f, 0f, -37f), new Vector3(41.5f, 0f, -19f),
            new Vector3(41.5f, 0f, -1f), new Vector3(41.5f, 0f, 17f), new Vector3(41.5f, 0f, 32f),
            new Vector3(-38f, 0f, 37f), new Vector3(-16f, 0f, 37f), new Vector3(6f, 0f, 37f),
            new Vector3(28f, 0f, 37f), new Vector3(38f, 0f, 37f),
            new Vector3(-43f, 0f, -49.5f), new Vector3(-26f, 0f, -49.5f),
            new Vector3(26f, 0f, -49.5f), new Vector3(39f, 0f, -49.5f)
        };
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 point = points[i];
            Primitive(root, "Wall lantern stone bracket", PrimitiveType.Cube,
                point + Vector3.up * 3.15f, new Vector3(0.44f, 0.12f, 0.18f), stone, false);
            GameObject lens = Primitive(root, "Light_01", PrimitiveType.Sphere,
                point + Vector3.up * 2.85f, new Vector3(0.20f, 0.27f, 0.20f), glass, false);
            Light light = lens.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.77f, 0.52f);
            light.intensity = 2.6f;
            light.range = 15f;
            light.shadows = LightShadows.None;
            light.enabled = false;
        }
    }

    private static Material GetOrCreateBoundaryMaterial()
    {
        const string path = AssetFolder + "/M_PinehavenBoundaryStone.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) return null;
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", new Color(0.39f, 0.38f, 0.33f));
        material.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void RepositionPathLighting(Transform grounds, Material stone, Material glass)
    {
        Transform root = grounds.Find("Connected Path Lighting");
        if (root == null) return;
        var lights = new List<Vector2>
        {
            new Vector2(-4.2f,-46.0f), new Vector2(4.2f,-46.0f),
            new Vector2(-4.2f,-41.0f), new Vector2(4.2f,-41.0f),
            new Vector2(-6.1f,ClockZ-6.1f), new Vector2(6.1f,ClockZ-6.1f),
            new Vector2(-6.1f,ClockZ+6.1f), new Vector2(6.1f,ClockZ+6.1f),
            new Vector2(-2.5f,-21.5f), new Vector2(2.5f,-21.5f),
            new Vector2(-10.0f,-19.5f), new Vector2(-21.0f,-19.5f), new Vector2(-29.0f,-21.5f),
            new Vector2(-47.0f,-35.0f), new Vector2(-47.0f,-24.0f),
            new Vector2(10.5f,-12.0f), new Vector2(10.5f,0.0f), new Vector2(8.0f,8.0f),
            new Vector2(7.0f,-32.0f), new Vector2(22.0f,-35.0f), new Vector2(33.0f,-24.0f),
            new Vector2(35.0f,-14.0f), new Vector2(9.0f,-14.0f),
            new Vector2(6.0f,-44.0f), new Vector2(12.0f,-40.0f)
        };
        for (int i = root.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(root.GetChild(i).gameObject);
        foreach (Vector2 point in lights)
            CreatePathLantern(root, new Vector3(point.x, 0f, point.y), stone, glass);
    }

    private static void CreatePathLantern(Transform parent, Vector3 point, Material stone, Material glass)
    {
        Transform lamp = new GameObject("Warm path lantern").transform;
        Undo.RegisterCreatedObjectUndo(lamp.gameObject, "Add path lantern");
        lamp.SetParent(parent, false);
        Primitive(lamp, "Stone foot", PrimitiveType.Cylinder, point + Vector3.up * 0.07f,
            new Vector3(0.31f, 0.07f, 0.31f), stone, false);
        Primitive(lamp, "Lantern stem", PrimitiveType.Cylinder, point + Vector3.up * 0.40f,
            new Vector3(0.12f, 0.33f, 0.12f), stone, false);
        Primitive(lamp, "Lantern glass", PrimitiveType.Sphere, point + Vector3.up * 0.82f,
            new Vector3(0.20f, 0.26f, 0.20f), glass, false);
        Primitive(lamp, "Lantern hood", PrimitiveType.Cylinder, point + Vector3.up * 0.97f,
            new Vector3(0.32f, 0.045f, 0.32f), stone, false);
        var lightObject = new GameObject("Downward path light", typeof(Light));
        Undo.RegisterCreatedObjectUndo(lightObject, "Add path light");
        lightObject.transform.SetParent(lamp, false);
        lightObject.transform.position = point + Vector3.up * 0.80f;
        lightObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Light light = lightObject.GetComponent<Light>();
        light.type = LightType.Spot;
        light.color = new Color(1f, 0.77f, 0.47f);
        light.intensity = 6.5f;
        light.range = 13.5f;
        light.spotAngle = 145f;
        light.innerSpotAngle = 68f;
        light.shadows = LightShadows.None;
    }

    private static GameObject Primitive(Transform parent, string name, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material, bool collider)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        if (!collider)
        {
            Collider shapeCollider = go.GetComponent<Collider>();
            if (shapeCollider != null) UnityEngine.Object.DestroyImmediate(shapeCollider);
        }
        return go;
    }

    private static void CreateBeam(Transform parent, string name, Vector3 start, Vector3 end, float thickness, Material material)
    {
        Vector3 delta = end - start;
        GameObject beam = Primitive(parent, name, PrimitiveType.Cube, (start + end) * 0.5f,
            new Vector3(delta.magnitude, thickness, thickness), material, false);
        beam.transform.rotation = Quaternion.FromToRotation(Vector3.right, delta.normalized);
    }

    private static void CreateMeshObject(Transform parent, string name, Mesh generated, Material material,
        bool addCollider, string assetPath)
    {
        Mesh mesh = SaveMesh(generated, assetPath);
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(parent, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        go.GetComponent<MeshRenderer>().receiveShadows = true;
        if (addCollider) go.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    private static Mesh SaveMesh(Mesh generated, string path)
    {
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        string assetName = Path.GetFileNameWithoutExtension(path);
        if (existing == null)
        {
            generated.name = assetName;
            AssetDatabase.CreateAsset(generated, path);
            return generated;
        }
        EditorUtility.CopySerialized(generated, existing);
        existing.name = assetName;
        UnityEngine.Object.DestroyImmediate(generated);
        EditorUtility.SetDirty(existing);
        return existing;
    }

    private static Mesh FinishMesh(List<Vector3> vertices, List<Vector2> uv, List<int> triangles, string name)
    {
        var mesh = new Mesh { name = name };
        if (vertices.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Vector3 Point(float x, float z) => new Vector3(x, -0.034f, z);
}
