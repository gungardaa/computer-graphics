using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Editor-only play checks. No test behaviour is attached to the saved scene.
[InitializeOnLoad]
public static class WorldPolishVerification
{
    private const string KeyName = "Pinehaven.WorldPolish.Verify";
    private static readonly StringBuilder Report = new StringBuilder();
    private static int stage, startFrame;
    private static float nextTime;
    private static FirstPersonController player;
    private static CabinLightingController lighting;
    private static GardenSwingInteractable swing;
    private static Transform pivot;
    private static int seatIndex;
    private static Vector3 exitPosition, restSeat;
    private static bool previousBackground;
    private static WateringCanInteractable can;
    private static GreenhousePlantInteractable plant;
    private static Vector3 canOrigin;
    private static DoorInteractable[] doors;
    private static Quaternion[] doorRotations;
    private static FishingSpotInteractable rod;
    private static Vector3 rodOrigin;
    private static readonly string[] ViewNames = { "cabin", "interior", "greenhouse", "garden", "basketball", "archery", "pond", "clock" };
    private static readonly Vector3[] Eyes = {
        new Vector3(4,1.6f,-23), new Vector3(0,1.7f,-11), new Vector3(38,1.6f,-8),
        new Vector3(-29,1.6f,-18), new Vector3(8,1.6f,13), new Vector3(-39,1.6f,1),
        new Vector3(11,1.6f,-12), new Vector3(5,1.6f,-27) };
    private static readonly Vector3[] Looks = {
        new Vector3(0,2,-12), new Vector3(1,1.7f,-4), new Vector3(28,1.5f,-8),
        new Vector3(-29,1.0f,-29), new Vector3(8,1,21), new Vector3(-39,1.5f,17),
        new Vector3(19.5f,0,-12), new Vector3(0,5.8f,-31.15f) };

    static WorldPolishVerification()
    {
        EditorApplication.playModeStateChanged += state => {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(KeyName,false))
            {
                Report.Clear(); stage=0; startFrame=Time.frameCount; nextTime=Time.time+0.6f;
                Application.logMessageReceived += CaptureError;
                EditorApplication.update += Tick;
                Application.runInBackground=true;
            }
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                EditorApplication.update -= Tick;
                Application.logMessageReceived -= CaptureError;
            }
        };
    }

    [MenuItem("Cabin/World Polish/Run Play Checks")]
    public static void Run()
    {
        if (EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Scenes/Cabin_Main.unity") return;
        previousBackground=Application.runInBackground;
        SessionState.SetBool("Pinehaven.WorldPolish.Background",previousBackground);
        SessionState.SetBool(KeyName,true);
        EditorApplication.isPlaying=true;
    }

    private static void CaptureError(string message,string trace,LogType type)
    {
        if (type==LogType.Error || type==LogType.Exception || type==LogType.Assert)
            Report.AppendLine("ERROR " + message);
    }

    private static void Check(bool passed,string message) => Report.AppendLine((passed?"PASS ":"FAIL ")+message);

    private static void Tick()
    {
        EditorApplication.QueuePlayerLoopUpdate();
        if (!Application.isPlaying || Time.time<nextTime) return;
        try
        {
            if(stage==0)
            {
                player=UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
                lighting=UnityEngine.Object.FindAnyObjectByType<CabinLightingController>();
                swing=UnityEngine.Object.FindAnyObjectByType<GardenSwingInteractable>();
                Check(Time.frameCount>startFrame+5,"Player loop advances: frame="+Time.frameCount+" time="+Time.time);
                Check(!lighting.IsNight && lighting.TimeOfDayHours>=7f && lighting.TimeOfDayHours<8f,"Starts in daytime at 07:00");
                Check(player.GetComponent<CharacterController>().isGrounded,"Spawn is grounded and outside clock tower");
                foreach(var name in new[]{"Architecture","Interactive Greenhouse","Basketball Court Surface","Interactive Archery Range","Interactive Fishing Pond","Town Clock Tower","Interactive Fountain Garden"})
                    Check(GameObject.Find(name)!=null,"Feature retained: "+name);
                Check(GameObject.Find("Pinehaven Main Gate")!=null,"Main gate retained");
                var perimeter=GameObject.Find("Pinehaven Perimeter Wall");
                Check(perimeter!=null && perimeter.GetComponentsInChildren<Collider>().Length>=30,
                    "Stone perimeter wall and collision sections retained");
                Check(GameObject.Find("Pinehaven Perimeter Wall Lights")!=null,"Perimeter night lighting retained");
                var hud=GameObject.Find("Cabin HUD")?.GetComponent<Canvas>();
                Check(hud!=null && hud.enabled,"Main HUD canvas remains available in Game view");
                var clockWalk=GameObject.Find("Clock plaza circular walk");
                Check(clockWalk!=null && clockWalk.GetComponent<MeshFilter>()?.sharedMesh!=null,"Circular clock walk retained");
                Check(UnityEngine.Object.FindObjectsByType<GardenButterfly>().Length==8,"Eight ambient butterflies retained");
                seatIndex=1; stage=1;
            }
            else if(stage==1)
            {
                pivot=swing.transform.Find("Swing seat pivot "+(seatIndex+1).ToString("00"));
                var seat=pivot.Find("Swing wooden seat");
                restSeat=seat.position;
                Aim(restSeat+new Vector3(0,0.52f,1.8f),restSeat);
                Physics.SyncTransforms();
                bool hit=player.TryGetInteractionHit(out RaycastHit rayHit);
                Check(hit && rayHit.collider.transform.IsChildOf(pivot),"Aim resolves exact "+(seatIndex==1?"right":"left")+" seat: "+(hit?rayHit.collider.name:"none"));
                stage=2; nextTime=Time.time+0.15f;
            }
            else if(stage==2)
            {
                PressE(true); stage=3; nextTime=Time.time+0.2f;
            }
            else if(stage==3)
            {
                PressE(false);
                Check(player.IsSeatedOnSwing && player.transform.parent==pivot,"E seats player on "+(seatIndex==1?"right":"left")+" aimed swing");
                stage=4; nextTime=Time.time+1.1f;
            }
            else if(stage==4)
            {
                Check((pivot.Find("Swing wooden seat").position-restSeat).sqrMagnitude>0.001f,"Swing animation advances while seated");
                PressE(true); stage=5; nextTime=Time.time+0.2f;
            }
            else if(stage==5)
            {
                PressE(false); exitPosition=player.transform.position;
                Check(!player.IsSeatedOnSwing && player.GetComponent<CharacterController>().enabled,"E dismount restores movement");
                stage=6; nextTime=Time.time+1.3f;
            }
            else if(stage==6)
            {
                var cc=player.GetComponent<CharacterController>();
                Check(cc.isGrounded && Mathf.Abs(player.transform.position.y-exitPosition.y)<0.15f,"Dismount stays on ground after 1.3 s; y="+player.transform.position.y);
                var overlaps=Physics.OverlapCapsule(cc.bounds.center+Vector3.down*0.3f,cc.bounds.center+Vector3.up*0.4f,0.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                Check(Array.TrueForAll(overlaps,c=>c.GetComponentInParent<FirstPersonController>()==player),"Dismount capsule has room to stand");
                if(seatIndex==1) { seatIndex=0; stage=1; nextTime=Time.time+3f; }
                else { stage=7; nextTime=Time.time+0.2f; }
            }
            else if(stage==7)
            {
                var fountain=UnityEngine.Object.FindAnyObjectByType<GardenFountainInteractable>();
                bool wasOn=fountain.IsOn; fountain.Interact(); Check(fountain.IsOn!=wasOn,"Fountain toggles"); fountain.Interact();
                var water=UnityEngine.Object.FindAnyObjectByType<FountainWaterTextureAnimator>();
                Check(water!=null && water.GetComponent<Renderer>().material.GetTexture("_BaseMap")!=null,"Fountain water texture retained");
                ProbeRoutes();
                can=UnityEngine.Object.FindAnyObjectByType<WateringCanInteractable>();
                plant=UnityEngine.Object.FindAnyObjectByType<GreenhousePlantInteractable>();
                canOrigin=can.transform.position;
                Aim(canOrigin+new Vector3(0,0.6f,1),canOrigin);
                can.Interact(); Check(can.IsHeld,"Watering can pickup");
                plant.Interact();
                doors=UnityEngine.Object.FindObjectsByType<DoorInteractable>();
                doorRotations=Array.ConvertAll(doors,d=>d.transform.rotation);
                foreach(var door in doors)door.Interact();
                foreach(var item in UnityEngine.Object.FindObjectsByType<InteractableObject>())
                {
                    var field=typeof(InteractableObject).GetField("targetLight",BindingFlags.NonPublic|BindingFlags.Instance);
                    var light=field.GetValue(item) as Light;
                    if(light==null)continue;
                    bool before=light.enabled; item.Interact(); Check(light.enabled!=before,"Toggle: "+item.name); item.Interact();
                }
                stage=8; nextTime=Time.time+2f;
            }
            else if(stage==8)
            {
                Check(plant.IsWatered && can.WaterRemaining==can.WaterCapacity-1,"Watering animation completes and consumes one charge");
                Aim(canOrigin+new Vector3(0,0.6f,1),canOrigin);can.Interact();Check(!can.IsHeld,"Watering can returns to its stand");
                for(int i=0;i<doors.Length;i++)
                { Check(Quaternion.Angle(doorRotations[i],doors[i].transform.rotation)>30f,"Door opens: "+doors[i].name); doors[i].Interact(); }
                var ball=UnityEngine.Object.FindAnyObjectByType<BasketballBallInteractable>();
                Vector3 ballTarget=ball.transform.position+Vector3.up*0.25f;
                Aim(ballTarget+Vector3.back*2f+Vector3.up*1.2f,ballTarget);
                ball.Interact();Check(ball.IsHeld,"Basketball pickup");ball.Interact();
                Check(!ball.IsHeld && !ball.GetComponent<Rigidbody>().isKinematic,"Basketball throw restores physics");
                stage=10;nextTime=Time.time+0.5f;
            }
            else if(stage>=10 && stage<42)
            {
                int shot=(stage-10)/2, view=shot%8; bool night=shot>=8;
                if((stage-10)%2==0)
                {
                    lighting.ApplyLighting(night); Aim(Eyes[view],Looks[view]);
                    stage++; nextTime=Time.time+0.3f;
                }
                else
                {
                    Directory.CreateDirectory("Temp/WorldPolish");
                    ScreenCapture.CaptureScreenshot("Temp/WorldPolish/"+(night?"night_":"day_")+ViewNames[view]+".png");
                    stage++; nextTime=Time.time+0.25f;
                }
            }
            else if(stage==42)
            {
                var stand=UnityEngine.Object.FindAnyObjectByType<ArcheryBowStand>();
                Aim(stand.transform.position+new Vector3(0,0.7f,-1.2f),stand.transform.position);
                stage=43;nextTime=Time.time+0.4f;
            }
            else if(stage==43)
            {
                var range=UnityEngine.Object.FindAnyObjectByType<ArcheryRangeRuntime>();
                var stand=UnityEngine.Object.FindAnyObjectByType<ArcheryBowStand>();
                stand.Interact();Check(range.HeldBow!=null,"Archery bow equips");
                stand.Interact();Check(range.HeldBow==null,"Archery bow returns to stand");
                rod=UnityEngine.Object.FindAnyObjectByType<FishingSpotInteractable>();rodOrigin=rod.transform.position;
                Aim(new Vector3(12,1.6f,-12),new Vector3(19.5f,0,-12));
                rod.Interact();Check(rod.IsHeld,"Fishing rod pickup");rod.Interact();Check(rod.IsFishing,"Fishing cast starts");
                stage=44;nextTime=Time.time+10f;
            }
            else if(stage==44)
            {
                Check(!rod.IsFishing,"Fishing catch cycle completes");
                Aim(rodOrigin+new Vector3(0,0.7f,1),rodOrigin);rod.Interact();Check(!rod.IsHeld,"Fishing rod returns to its stand");
                Aim(new Vector3(10,1.55f,-12),new Vector3(19.5f,1.55f,-12));
                stage=45;nextTime=Time.time+0.3f;
            }
            else if(stage==45)
            {
                InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.W));
                stage=46;nextTime=Time.time+0.34f;
            }
            else if(stage==46)
            {
                InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
                stage=461;nextTime=Time.time+0.3f;
            }
            else if(stage==461)
            {
                Check(player.transform.position.x>11.5f && player.GetComponent<CharacterController>().isGrounded,
                    "W walks onto pond dock and stays grounded; position="+player.transform.position);
                Aim(new Vector3(-29,1.55f,-21.5f),new Vector3(-29,1.55f,-23.2f));
                stage=47;nextTime=Time.time+0.3f;
            }
            else if(stage==47)
            {
                InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.W));
                stage=48;nextTime=Time.time+0.3f;
            }
            else
            {
                InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
                Check(player.transform.position.z < -22.45f && player.GetComponent<CharacterController>().isGrounded,
                    "W crosses garden entry stones and stays grounded; position="+player.transform.position);
                lighting.ApplyLighting(true);
                var lamps=GameObject.Find("Connected Path Lighting").GetComponentsInChildren<Light>();
                Check(Array.TrueForAll(lamps,l=>l.enabled && l.intensity>0),"All "+lamps.Length+" added path lights illuminate at night");
                var wallLamps=GameObject.Find("Pinehaven Perimeter Wall Lights").GetComponentsInChildren<Light>();
                Check(Array.TrueForAll(wallLamps,l=>l.enabled && l.intensity>0),"All "+wallLamps.Length+" perimeter lights illuminate at night");
                lighting.ApplyLighting(false);
                Check(Array.TrueForAll(lamps,l=>l.intensity<2f),"Path lights dim in daylight");
                File.WriteAllText("Temp/WorldPolish/PlayChecks.txt",Report.ToString());
                SessionState.SetBool(KeyName,false);
                EditorApplication.update-=Tick;
                Application.logMessageReceived-=CaptureError;
                Debug.Log("World polish play checks completed; see Temp/WorldPolish/PlayChecks.txt and day/night captures.");
                EditorApplication.isPlaying=false;
                Application.runInBackground=SessionState.GetBool("Pinehaven.WorldPolish.Background",false);
            }
        }
        catch(Exception ex)
        {
            Report.AppendLine("ERROR verification: "+ex);
            Directory.CreateDirectory("Temp/WorldPolish"); File.WriteAllText("Temp/WorldPolish/PlayChecks.txt",Report.ToString());
            EditorApplication.update-=Tick; SessionState.SetBool(KeyName,false); EditorApplication.isPlaying=false;
        }
    }

    private static void PressE(bool held)
    {
        if(Keyboard.current!=null)
            InputSystem.QueueStateEvent(Keyboard.current,held?new KeyboardState(Key.E):new KeyboardState());
    }

    private static void Aim(Vector3 eye,Vector3 target)
    {
        var cc=player.GetComponent<CharacterController>(); cc.enabled=false;
        var cam=player.GetComponentInChildren<Camera>();
        player.transform.position=eye-Vector3.up*cam.transform.localPosition.y;
        Vector3 direction=target-eye;
        player.transform.rotation=Quaternion.Euler(0,Quaternion.LookRotation(direction).eulerAngles.y,0);
        float pitch=-Mathf.Atan2(direction.y,new Vector2(direction.x,direction.z).magnitude)*Mathf.Rad2Deg;
        typeof(FirstPersonController).GetField("xRotation",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(player,pitch);
        cam.transform.localRotation=Quaternion.Euler(pitch,0,0);
        typeof(FirstPersonController).GetField("verticalVelocity",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(player,0f);
        cc.enabled=true; Cursor.lockState=CursorLockMode.Locked;
    }

    private static void ProbeRoutes()
    {
        foreach(var name in new[]{"Main entry road","Clock to cabin avenue","West garden walk","Archery approach","East leisure loop","Greenhouse east walk","Pond dock branch","Pos ronda approach"})
        {
            var route=GameObject.Find(name);
            var filter=route!=null?route.GetComponent<MeshFilter>():null;
            var mesh=filter!=null?filter.sharedMesh:null;
            if(mesh==null)
            {
                Check(false,"Walkable route "+name+" mesh exists");
                continue;
            }
            int unsupported=0,blocked=0;
            Vector3 previous=Vector3.zero;
            for(int i=0;i<mesh.vertexCount;i+=2)
            {
                Vector3 center=(mesh.vertices[i]+mesh.vertices[i+1])*0.5f;
                if(!Physics.Raycast(center+Vector3.up*0.5f,Vector3.down,1f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) unsupported++;
                var hits=Physics.OverlapCapsule(center+Vector3.up*0.45f,center+Vector3.up*1.45f,0.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                foreach(var hit in hits)
                    if(hit.GetComponentInParent<FirstPersonController>()==null && hit.bounds.max.y>center.y+player.GetComponent<CharacterController>().stepOffset)
                    { blocked++; Report.AppendLine("ROUTE OBSTACLE "+name+" at "+center+": "+hit.name+" world="+hit.transform.position+" bounds="+hit.bounds); }
                Vector3 delta=center-previous;
                if(i>0 && delta.magnitude>0.001f && Physics.CapsuleCast(previous+Vector3.up*0.45f,previous+Vector3.up*1.45f,0.3f,delta.normalized,out RaycastHit sweep,delta.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && sweep.collider.GetComponentInParent<FirstPersonController>()==null && sweep.collider.bounds.max.y>center.y+player.GetComponent<CharacterController>().stepOffset)
                {blocked++;Report.AppendLine("ROUTE SWEEP OBSTACLE "+name+": "+sweep.collider.name+" world="+sweep.collider.transform.position+" bounds="+sweep.collider.bounds);}
                previous=center;
            }
            Check(unsupported==0 && blocked==0,"Walkable route "+name+" unsupported="+unsupported+" obstacles="+blocked);
        }
    }
}
