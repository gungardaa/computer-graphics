using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Explicit menu actions only: opening the project never rebuilds the world.
public static class WorldPolishTool
{
    private const string Folder = "Assets/Art/Generated/WorldPolish";
    private const string RootName = "Pinehaven Connected Grounds";

    [MenuItem("Cabin/World Polish/Apply Connected Grounds")]
    public static void Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != "Assets/Scenes/Cabin_Main.unity") return;
        if (GameObject.Find(RootName) != null)
        {
            Debug.Log("Connected grounds already exist; use Undo to revise the previous application.");
            return;
        }
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Polish Pinehaven world");
        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();
        var root = new GameObject(RootName).transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Connected grounds");
        Material gravel = MakeMaterial("M_WarmGravel", new Color(0.48f, 0.45f, 0.36f), 0.12f);
        Material stone = MakeMaterial("M_EdgeStone", new Color(0.37f, 0.39f, 0.34f), 0.17f);
        Material metal = MakeMaterial("M_BollardMetal", new Color(0.10f, 0.14f, 0.13f), 0.33f);
        Material wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Cabin/M_Cabin_WarmWood.mat");
        Material glow = MakeMaterial("M_LanternGlass", new Color(1f, 0.74f, 0.4f), 0.3f);
        glow.EnableKeyword("_EMISSION");
        glow.SetColor("_EmissionColor", new Color(1f, 0.59f, 0.24f) * 1.4f);
        gravel.SetTexture("_BaseMap", GravelTexture());

        var garden = GameObject.Find("Interactive Fountain Garden").transform;
        Undo.RecordObject(garden, "Clear greenhouse corner");
        garden.position = new Vector3(-32f, 0f, -25f);
        var sign = garden.Find("Twin garden swings/Garden swing sign");
        if (sign != null)
        {
            // Move the whole sign assembly, including its separate trim/text siblings.
            foreach (Transform item in sign.parent)
                if (item.name.StartsWith("Garden swing sign") || item.name == "Garden swing instructions")
                {
                    Undo.RecordObject(item, "Clear swing approach");
                    item.localPosition += new Vector3(3.05f, 0f, 0.25f);
                }
        }

        var player = UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
        Undo.RecordObject(player.transform, "Safe player start");
        player.transform.position = new Vector3(0f, 0.98f, -26.2f);
        player.transform.rotation = Quaternion.identity;
        var lighting = UnityEngine.Object.FindAnyObjectByType<CabinLightingController>();
        var lightingData = new SerializedObject(lighting);
        lightingData.FindProperty("startAtNight").boolValue = false;
        lightingData.ApplyModifiedProperties();

        // Open a full-width pedestrian gap between existing cabin fence posts.
        var grounds = GameObject.Find("Cabin Grounds");
        foreach (var c in grounds.GetComponentsInChildren<Collider>())
            if (c.name == "Fence Rail" && Mathf.Abs(c.bounds.center.x + 11.85f) < 0.3f &&
                Mathf.Abs(c.bounds.center.z + 19.43f) < 0.3f)
            {
                Undo.RecordObject(c.gameObject, "Open west garden route");
                c.gameObject.SetActive(false);
            }

        // Shared routes go around the cabin walls, greenhouse, pond basin and range safety net.
        Route(root, "West garden walk", gravel, stone, new[] {
            V(0,-19.43f), V(-5,-19.43f), V(-10,-19.43f), V(-15.8f,-19.43f),
            V(-16,-16), V(-16,-13), V(-16,-8), V(-20,-7.8f), V(-27,-7.8f), V(-32,-7.8f),
            V(-32,-13), V(-32,-18.8f) });
        Route(root, "Greenhouse entrance", gravel, stone, new[] { V(-16,-13), V(-17.8f,-13) });
        Route(root, "Archery entrance", gravel, stone, new[] { V(-27,-7.8f), V(-27,-6.7f) });
        Route(root, "East leisure walk", gravel, stone, new[] {
            V(0,-19.43f), V(3,-17.7f), V(8.8f,-17.4f), V(10,-16.8f), V(10,-12), V(11.35f,-12) });
        Route(root, "Court and lodge walk", gravel, stone, new[] {
            V(10,-12), V(10,-6), V(10,2.8f), V(6,4.5f), V(0,4.5f), V(0,7.65f) });
        Route(root, "Pos ronda approach", gravel, stone, new[] {
            V(10,2.8f), V(18,2.8f), V(20.3f,5.3f), V(20.3f,9), V(21.3f,12) });

        var lampRoot = new GameObject("Connected Path Lighting").transform;
        lampRoot.SetParent(root, false);
        Vector3[] lamps = { V(-6,-20.8f), V(-14.4f,-20.8f), V(-17.4f,-15.7f),
            V(-14.6f,-8), V(-23,-6.7f), V(-33.4f,-9), V(-33.4f,-16.8f),
            V(6,-20.8f), V(11.4f,-17.5f), V(11.4f,-7), V(11.4f,0),
            V(5,5.9f), V(1.5f,6.5f), V(18.7f,4.5f), V(21.7f,8.4f) };
        foreach (Vector3 point in lamps) Bollard(lampRoot, point, metal, glow, stone);
        foreach (var l in UnityEngine.Object.FindObjectsByType<Light>())
        {
            if (l.type != LightType.Spot || l.transform.IsChildOf(lampRoot)) continue;
            if (l.transform.root.name == "Outdoor Night Lighting" || l.transform.root.name == "Street Lamps")
            {
                Undo.RecordObject(l, "Localize exterior light pools");
                bool flood = l.name == "Broad court beam";
                l.intensity = flood ? 48f : 20f;
                l.range = flood ? 38f : 17f;
                l.spotAngle = flood ? 108f : 105f;
                l.innerSpotAngle = flood ? 68f : 48f;
                l.color = flood ? new Color(1f,0.89f,0.72f) : new Color(1f,0.79f,0.52f);
            }
        }
        var water = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Garden/M_Garden_FountainWater.mat");
        if (water != null)
        {
            Undo.RecordObject(water, "Soften fountain surface");
            water.SetColor("_BaseColor", new Color(0.46f,0.72f,0.73f,0.70f));
            water.SetFloat("_Smoothness", 0.86f);
            water.SetFloat("_BumpScale", 0.13f);
            EditorUtility.SetDirty(water);
        }
        Sign(root, V(-13.5f,-20.9f), "PINEHAVEN\nGREENHOUSE / GARDEN\nARCHERY", wood);
        Sign(root, V(9,-20.9f), "PINEHAVEN\nPOND / BASKETBALL\nREST SHELTER", wood);
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        Inspect();
        Debug.Log("Connected Pinehaven grounds saved: safe start, garden clearance, walkways, warm path lighting and fountain polish.");
    }

    [MenuItem("Cabin/World Polish/Refine Paths and Details")]
    public static void Refine()
    {
        if(Application.isPlaying || SceneManager.GetActiveScene().path!="Assets/Scenes/Cabin_Main.unity") return;
        var rootObject=GameObject.Find(RootName);
        if(rootObject==null)return;
        var root=rootObject.transform;
        var gravel=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/M_WarmGravel.mat");
        var stone=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/M_EdgeStone.mat");
        foreach(Transform child in root.Cast<Transform>().ToArray())
            if(child.name=="Low walk edging") UnityEngine.Object.DestroyImmediate(child.gameObject);
        Route(root,"West garden walk",gravel,stone,new[]{V(0,-19.43f),V(-5,-19.43f),V(-10,-19.43f),V(-15.8f,-19.43f),V(-16,-16),V(-16,-13),V(-16,-8),V(-20,-7.8f),V(-27,-7.8f),V(-32,-7.8f),V(-32,-13),V(-32,-18.8f)});
        Route(root,"Archery entrance",gravel,stone,new[]{V(-27,-7.8f),V(-27,-6.7f)});
        Route(root,"Court and lodge walk",gravel,stone,new[]{V(10,-12),V(10,-6),V(10,2.8f),V(6,4.5f),V(0,4.5f),V(0,7.65f)});
        Route(root,"Pos ronda approach",gravel,stone,new[]{V(10,2.8f),V(18,2.8f),V(20.3f,5.3f),V(20.3f,9),V(21.3f,12)});
        // The first play pass found the east walk crossed the terrace. Route around it.
        Route(root,"East leisure walk",gravel,stone,new[]{V(0,-19.43f),V(3,-17.7f),V(8.8f,-17.4f),V(10,-16.8f),V(10,-12),V(11.35f,-12)});
        Route(root,"Greenhouse entrance",gravel,stone,new[]{V(-16,-13),V(-17.8f,-13)});
        foreach(Transform lantern in GameObject.Find("Connected Path Lighting").transform)
        {
            var stem=lantern.Find("Lantern stem");
            if(stem!=null && Vector3.Distance(stem.position,new Vector3(-17.4f,0.355f,-8))<0.3f)
                lantern.position+=Vector3.right*2.8f;
        }
        var particles=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Garden/M_Garden_WaterParticles.mat");
        GardenSceneTool.ConfigureWaterParticlesMaterial(particles);
        var garden=GameObject.Find("Interactive Fountain Garden");
        foreach(var system in garden.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main=system.main;
            if(system.name=="Fountain soft spray") main.startSize=new ParticleSystem.MinMaxCurve(0.04f,0.065f);
            else main.startSize=new ParticleSystem.MinMaxCurve(0.025f,0.04f);
            var fade=system.colorOverLifetime; fade.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(0.7f,0.12f),new GradientAlphaKey(0,1)});
            fade.color=gradient;
        }
        var grass=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Generated/Cabin/M_Cabin_Grass.mat");
        Undo.RecordObject(grass,"Lift natural grass tone");
        grass.SetColor("_BaseColor",new Color(0.28f,0.39f,0.23f)); EditorUtility.SetDirty(grass);
        // A soft pool near each entrance makes destinations legible without large light ranges.
        var glow=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/M_LanternGlass.mat");
        var metal=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/M_BollardMetal.mat");
        var lights=GameObject.Find("Connected Path Lighting").transform;
        if(lights.Find("Garden entrance marker")==null)
        {
            var marker=new GameObject("Garden entrance marker").transform; marker.SetParent(lights,false);
            Bollard(marker,V(-34.4f,-19.2f),metal,glow,stone);
            Bollard(marker,V(-29.6f,-19.2f),metal,glow,stone);
        }
        AddNaturalDetails(root,stone);
        RefineDestinations(metal,glow);
        AddDockRamp(root);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets(); EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("Refined routes, daylight, fountain droplets and natural edge details saved.");
    }

    private static void RefineDestinations(Material metal,Material glow)
    {
        // The rod's generous pickup collider must sit beside the walking strip.
        var rod=UnityEngine.Object.FindAnyObjectByType<FishingSpotInteractable>().transform;
        Vector3 rodPosition=rod.localPosition;rodPosition.z=0.82f;rod.localPosition=rodPosition;
        var shelter=GameObject.Find("Range Shelter and Welcome Arch").transform;
        shelter.Find("Range welcome board").localPosition=new Vector3(-3.35f,1.25f,-2.15f);
        shelter.Find("Range welcome board").localScale=new Vector3(2.6f,0.9f,0.12f);
        var rules=shelter.Find("Range rules text"); rules.localPosition=new Vector3(-3.35f,1.25f,-2.23f);
        rules.localRotation=Quaternion.identity;
        var ruleText=rules.GetComponent<TMPro.TextMeshPro>();ruleText.fontSize=2.3f;
        ruleText.text="5 SHOTS\n30 POINTS TO WIN";ruleText.rectTransform.sizeDelta=new Vector2(2.35f,0.72f);
        var title=shelter.Find("Range entrance sign text");title.localRotation=Quaternion.identity;
        title.GetComponent<TMPro.TextMeshPro>().fontSize=4.2f;

        var tower=GameObject.Find("Town Clock Tower").transform;
        var clockLights=tower.Find("Town Clock Lighting");
        if(clockLights.Find("Clock dial light 0")==null)
        {
            for(int i=0;i<4;i++)
            {
                Vector3 outward=Quaternion.Euler(0,i*90f,0)*Vector3.forward;
                Vector3 position=tower.position+outward*1.98f+Vector3.up*6.02f;
                Shape(clockLights,"Small clock light hood",PrimitiveType.Cube,position,new Vector3(0.21f,0.11f,0.24f),metal);
                Shape(clockLights,"Clock light lens",PrimitiveType.Sphere,position-Vector3.up*0.055f,new Vector3(0.12f,0.025f,0.12f),glow);
                var fixture=new GameObject("Clock dial light "+i,typeof(Light));fixture.transform.SetParent(clockLights,false);
                fixture.transform.position=position-Vector3.up*0.08f;
                fixture.transform.LookAt(tower.position+outward*1.65f+Vector3.up*5.2f);
                var light=fixture.GetComponent<Light>();light.type=LightType.Spot;light.intensity=4.5f;light.range=3f;
                light.spotAngle=95f;light.innerSpotAngle=62f;light.color=new Color(1f,0.84f,0.61f);light.shadows=LightShadows.None;
            }
        }
        foreach(var light in clockLights.GetComponentsInChildren<Light>())
            if(light.name.StartsWith("Clock dial light"))
            { light.intensity=2.6f;light.color=new Color(1f,0.89f,0.73f); }
        var garden=GameObject.Find("Interactive Fountain Garden");
        foreach(var system in garden.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main=system.main;
            bool spray=system.name=="Fountain soft spray";
            main.startSize=new ParticleSystem.MinMaxCurve(spray?0.035f:0.045f,spray?0.06f:0.075f);
            if(!spray)
            {
                var emission=system.emission;emission.rateOverTime=system.name=="Fountain water jet"?85f:32f;
                var color=system.colorOverLifetime;color.enabled=false;
            }
        }
    }

    private static void AddDockRamp(Transform root)
    {
        if(root.Find("Timber dock access ramp")!=null)return;
        var mesh=new Mesh{name="DockAccessRamp"};
        mesh.vertices=new[]{new Vector3(10.25f,-0.04f,-12.9f),new Vector3(10.25f,-0.04f,-11.1f),
            new Vector3(11.3f,0.20f,-12.9f),new Vector3(11.3f,0.20f,-11.1f)};
        mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.up,Vector2.one};
        mesh.triangles=new[]{0,1,2,1,3,2};mesh.RecalculateNormals();mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,Folder+"/DockAccessRamp.asset");
        var go=new GameObject("Timber dock access ramp",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
        go.transform.SetParent(root,false);go.GetComponent<MeshFilter>().sharedMesh=mesh;
        go.GetComponent<MeshCollider>().sharedMesh=mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial=GameObject.Find("Dock board 01").GetComponent<Renderer>().sharedMaterial;
    }

    private static void AddNaturalDetails(Transform root,Material stone)
    {
        if(root.Find("Natural path margins")!=null)return;
        var details=new GameObject("Natural path margins").transform; details.SetParent(root,false);
        var leaf=MakeMaterial("M_MeadowBlades",new Color(0.26f,0.39f,0.18f),0.05f);
        leaf.SetFloat("_Cull",0f);
        var random=new System.Random(481);
        Vector3[] clusters={V(-14,-22.5f),V(-18,-20),V(-34.2f,-12),V(-34.2f,-16),V(-14,-9),V(-20,-19.2f),
            V(12,-6),V(12,0),V(7,6),V(17,1),V(23,-17),V(26,-10),V(-38,-17),V(-41,-18),V(6,-25)};
        var vertices=new System.Collections.Generic.List<Vector3>();
        var triangles=new System.Collections.Generic.List<int>();
        foreach(var center in clusters)
        {
            for(int i=0;i<14;i++)
            {
                float angle=(float)random.NextDouble()*Mathf.PI*2;
                float radius=(float)random.NextDouble()*1.05f;
                Vector3 p=center+new Vector3(Mathf.Cos(angle)*radius,-0.026f,Mathf.Sin(angle)*radius);
                if(Physics.CheckSphere(p+Vector3.up*0.4f,0.22f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                float height=0.12f+(float)random.NextDouble()*0.22f;
                for(int blade=0;blade<3;blade++)
                {
                    float yaw=angle+blade*1.047f; Vector3 r=new Vector3(Mathf.Cos(yaw),0,Mathf.Sin(yaw))*0.055f;
                    int k=vertices.Count; vertices.Add(p-r);vertices.Add(p+r);vertices.Add(p+Vector3.up*height+r*0.7f);
                    triangles.AddRange(new[]{k,k+2,k+1});
                }
            }
            var rock=Shape(details,"Weathered trail stone",PrimitiveType.Sphere,center+new Vector3(0.9f,0.03f,0.7f),new Vector3(0.45f,0.22f,0.34f),stone);
            rock.transform.rotation=Quaternion.Euler(8,(float)random.NextDouble()*180,10);
        }
        var mesh=new Mesh{name="Meadow margin grass"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh,Folder+"/MeadowMargins.asset");
        var go=new GameObject("Clustered meadow grass",typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(details,false);
        go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=leaf;
        go.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private static Vector3 V(float x, float z) => new Vector3(x, -0.045f, z);

    private static Material MakeMaterial(string name, Color color, float smoothness)
    {
        string path = Folder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D GravelTexture()
    {
        string path = Folder + "/WarmGravel.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;
        var texture = new Texture2D(128, 128, TextureFormat.RGB24, true) { name = "Warm gravel", wrapMode = TextureWrapMode.Repeat };
        var random = new System.Random(2819);
        for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
        {
            float n = (float)random.NextDouble();
            float coarse = Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
            texture.SetPixel(x,y,Color.Lerp(new Color(0.58f,0.55f,0.48f), new Color(0.96f,0.91f,0.79f), n * 0.6f + coarse * 0.4f));
        }
        texture.Apply();
        AssetDatabase.CreateAsset(texture,path);
        return texture;
    }

    private static GameObject Shape(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent,false);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static void Route(Transform root, string name, Material material, Material edge, Vector3[] points)
    {
        var vertices = new System.Collections.Generic.List<Vector3>();
        var uv = new System.Collections.Generic.List<Vector2>();
        var triangles = new System.Collections.Generic.List<int>();
        float distance = 0f;
        for (int segment = 0; segment < points.Length - 1; segment++)
        {
            Vector3 a = points[segment], b = points[segment+1];
            int steps = Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(a,b) / 0.6f));
            for (int step=0; step<=steps; step++)
            {
                float f = step/(float)steps;
                Vector3 tangent = b-a;
                if (step==0 && segment>0) tangent=b-points[segment-1];
                if (step==steps && segment+2<points.Length) tangent=points[segment+2]-a;
                Vector3 right = Vector3.Cross(Vector3.up,tangent.normalized);
                Vector3 center = Vector3.Lerp(a,b,f);
                float width = 0.87f + Mathf.Sin((distance+f*Vector3.Distance(a,b))*1.2f)*0.035f;
                int index=vertices.Count;
                vertices.Add(center-right*width); vertices.Add(center+right*width);
                float v=(distance+f*Vector3.Distance(a,b))*0.7f;
                uv.Add(new Vector2(0,v)); uv.Add(new Vector2(1.4f,v));
                if (step>0) triangles.AddRange(new[]{index-2,index,index-1,index-1,index,index+1});
                if (step%4==1 && segment%2==0)
                {
                    var cobble = Shape(root,"Low walk edging",PrimitiveType.Sphere,center+right*(width+0.13f),new Vector3(0.23f,0.095f,0.3f),edge);
                    cobble.transform.rotation=Quaternion.Euler(0f,v*37f,0f);
                }
            }
            distance+=Vector3.Distance(a,b);
        }
        var mesh=new Mesh {name=name.Replace(" ","_")};
        mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        string path=Folder+"/"+name.Replace(" ","_")+".asset";
        var existingMesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(existingMesh!=null) { EditorUtility.CopySerialized(mesh,existingMesh); UnityEngine.Object.DestroyImmediate(mesh); mesh=existingMesh; EditorUtility.SetDirty(mesh); }
        else AssetDatabase.CreateAsset(mesh,path);
        var existing=root.Find(name);
        var go=existing!=null?existing.gameObject:new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
        go.transform.SetParent(root,false);
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial=material;
        go.GetComponent<MeshCollider>().sharedMesh=mesh;
    }

    private static void Bollard(Transform root, Vector3 point, Material metal, Material glow, Material stone)
    {
        var post=new GameObject("Warm shielded path lantern").transform;
        post.SetParent(root,false);
        Shape(post,"Stone foot",PrimitiveType.Cylinder,point+Vector3.up*0.06f,new Vector3(0.32f,0.06f,0.32f),stone,true);
        Shape(post,"Lantern stem",PrimitiveType.Cylinder,point+Vector3.up*0.4f,new Vector3(0.12f,0.33f,0.12f),metal,true);
        Shape(post,"Warm glass",PrimitiveType.Cylinder,point+Vector3.up*0.79f,new Vector3(0.24f,0.08f,0.24f),glow);
        Shape(post,"Shield cap",PrimitiveType.Cylinder,point+Vector3.up*0.9f,new Vector3(0.37f,0.035f,0.37f),metal);
        var lightGo=new GameObject("Downward path light",typeof(Light));
        lightGo.transform.SetParent(post,false); lightGo.transform.position=point+Vector3.up*0.78f;
        lightGo.transform.rotation=Quaternion.Euler(90f,0f,0f);
        var light=lightGo.GetComponent<Light>(); light.type=LightType.Spot; light.color=new Color(1f,0.77f,0.47f);
        light.intensity=4.2f; light.range=7f; light.spotAngle=130f; light.innerSpotAngle=70f; light.shadows=LightShadows.None;
    }

    private static void Sign(Transform root, Vector3 point, string text, Material wood)
    {
        Shape(root,"Trail sign post",PrimitiveType.Cube,point+Vector3.up*0.65f,new Vector3(0.1f,1.3f,0.1f),wood,true);
        Shape(root,"Trail sign board",PrimitiveType.Cube,point+Vector3.up*1.25f,new Vector3(1.55f,0.67f,0.09f),wood,true);
        var go=new GameObject("Trail directions",typeof(TextMesh)); go.transform.SetParent(root,false);
        go.transform.position=point+new Vector3(0f,1.25f,-0.055f); go.transform.rotation=Quaternion.Euler(0,180,0);
        var mesh=go.GetComponent<TextMesh>(); mesh.text=text; mesh.fontSize=64; mesh.characterSize=0.028f;
        mesh.anchor=TextAnchor.MiddleCenter; mesh.alignment=TextAlignment.Center; mesh.color=new Color(0.95f,0.88f,0.69f);
    }

    [MenuItem("Cabin/World Polish/Inspect Scene")]
    public static void Inspect()
    {
        var scene = SceneManager.GetActiveScene();
        var report = new StringBuilder();
        report.AppendLine("Scene: " + scene.path + " playing=" + Application.isPlaying);
        report.AppendLine("Pipeline: " + UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline);
        foreach (var root in scene.GetRootGameObjects())
            Describe(root.transform, report, 0);
        foreach (var swing in UnityEngine.Object.FindObjectsByType<GardenSwingInteractable>())
        {
            report.AppendLine("SWING " + PathOf(swing.transform));
            foreach (var c in swing.GetComponentsInChildren<Collider>(true))
                report.AppendLine(" COLLIDER " + PathOf(c.transform) + " " + c.GetType().Name + " bounds=" + c.bounds + " trigger=" + c.isTrigger);
        }
        foreach (var light in UnityEngine.Object.FindObjectsByType<Light>())
            report.AppendLine("LIGHT " + PathOf(light.transform) + " pos=" + light.transform.position + " intensity=" + light.intensity + " range=" + light.range + " enabled=" + light.enabled);
        var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true));
        foreach (var t in all)
        {
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
                report.AppendLine("MISSING SCRIPT " + PathOf(t));
            var renderer = t.GetComponent<Renderer>();
            if (renderer != null && renderer.sharedMaterials.Any(m => m == null || m.shader == null || !m.shader.isSupported))
                report.AppendLine("MISSING/UNSUPPORTED MATERIAL " + PathOf(t));
        }
        Directory.CreateDirectory("Temp/WorldPolish");
        File.WriteAllText("Temp/WorldPolish/SceneAudit.txt", report.ToString());
        Debug.Log("World polish scene inspection saved to Temp/WorldPolish/SceneAudit.txt");
    }

    private static void Describe(Transform t, StringBuilder report, int depth)
    {
        if (depth > 2) return;
        var renderers = t.GetComponentsInChildren<Renderer>(true);
        var bounds = new Bounds(t.position, Vector3.zero);
        if (renderers.Length > 0)
        {
            bounds = renderers[0].bounds;
            foreach (var r in renderers) bounds.Encapsulate(r.bounds);
        }
        report.AppendLine(new string(' ', depth * 2) + t.name + " pos=" + t.position.ToString("F2") + " scale=" + t.lossyScale.ToString("F2") + " bounds=" + bounds + " active=" + t.gameObject.activeSelf);
        foreach (Transform child in t) Describe(child, report, depth + 1);
    }

    private static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
}

