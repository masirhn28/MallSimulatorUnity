#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

public static class MallSceneBuilder
{
    static Material MakeMat(string name, Color color)
    {
        var m = new Material(Shader.Find("Standard")); m.name = name; m.color = color; return m;
    }
    static GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name; g.transform.position = pos; g.transform.localScale = scale;
        if (mat != null) g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }
    [MenuItem("Tools/Mall Simulator/Build Starter Scene")]
    public static void BuildStarterScene()
    {
        BuildScene();
        Debug.Log("Mall Simulator scene dibuat.");
    }
    public static void BuildScene()
    {
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var floor=MakeMat("Mall Floor",new Color(.68f,.70f,.73f));
        var wall=MakeMat("Warm White",new Color(.88f,.86f,.81f));
        var dark=MakeMat("Store Frame",new Color(.10f,.13f,.17f));
        var blue=MakeMat("Mall Blue",new Color(.08f,.30f,.53f));
        var wood=MakeMat("Counter Wood",new Color(.38f,.22f,.12f));
        var green=MakeMat("Plant Green",new Color(.12f,.40f,.18f));
        var glass=MakeMat("Shop Glass",new Color(.45f,.72f,.82f));
        Cube("Mall Floor",new Vector3(0,-.15f,0),new Vector3(24,.3f,30),floor);
        Cube("Back Wall",new Vector3(0,3,-15),new Vector3(24,6,.4f),wall);
        Cube("Left Wall",new Vector3(-12,3,0),new Vector3(.4f,6,30),wall);
        Cube("Right Wall",new Vector3(12,3,0),new Vector3(.4f,6,30),wall);
        Cube("Front Left",new Vector3(-8,3,15),new Vector3(8,6,.4f),wall);
        Cube("Front Right",new Vector3(8,3,15),new Vector3(8,6,.4f),wall);
        Cube("Ceiling",new Vector3(0,6.2f,0),new Vector3(24,.3f,30),wall);
        for(int i=0;i<3;i++)
        {
            float x=-7.5f+i*7.5f;
            Cube("Shop Back "+i,new Vector3(x,1.7f,-9.5f),new Vector3(6.4f,3.4f,.25f),dark);
            Cube("Shop Sign "+i,new Vector3(x,3.7f,-9.25f),new Vector3(5.8f,.65f,.18f),blue);
            Cube("Shop Glass "+i,new Vector3(x,1.65f,-9.0f),new Vector3(5.6f,2.6f,.08f),glass);
            for(int j=0;j<3;j++) Cube("Display Shelf",new Vector3(x-1.7f+j*1.7f,.9f,-8.2f),new Vector3(1.0f,1.6f,.55f),wood);
        }
        Cube("Cashier Counter",new Vector3(0,.65f,1.5f),new Vector3(3,1.3f,1.2f),wood);
        var cashier=Cube("Cashier Interaction",new Vector3(0,1.4f,1.5f),new Vector3(2.8f,1.1f,1f),blue);
        cashier.AddComponent<CashierPoint>();
        Cube("Cashier Screen",new Vector3(0,2.05f,1.1f),new Vector3(.7f,.45f,.12f),dark);
        for(int i=0;i<4;i++)
        {
            float x=i%2==0?-9.5f:9.5f, z=i<2?9f:-2f;
            Cube("Planter",new Vector3(x,.3f,z),new Vector3(1.4f,.6f,1.4f),wood);
            var p=GameObject.CreatePrimitive(PrimitiveType.Sphere); p.name="Plant";
            p.transform.position=new Vector3(x,1.5f,z); p.transform.localScale=new Vector3(1.3f,2f,1.3f);
            p.GetComponent<Renderer>().sharedMaterial=green;
        }
        var sun=new GameObject("Mall Sun").AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.0f; sun.transform.rotation=Quaternion.Euler(50,-30,0);
        RenderSettings.ambientLight=new Color(.62f,.64f,.68f);

        var player=new GameObject("Player"); player.transform.position=new Vector3(0,.1f,10);
        var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0);
        var pivot=new GameObject("Camera Pivot").transform; pivot.SetParent(player.transform); pivot.localPosition=new Vector3(0,1.62f,0);
        var camGo=new GameObject("Main Camera"); camGo.tag="MainCamera"; camGo.transform.SetParent(pivot);
        camGo.transform.localPosition=Vector3.zero; var cam=camGo.AddComponent<Camera>(); cam.fieldOfView=75;
        camGo.AddComponent<AudioListener>();
        var playerController=player.AddComponent<FirstPersonController>();
        var pcso=new SerializedObject(playerController); pcso.FindProperty("character").objectReferenceValue=cc;
        pcso.FindProperty("cameraPivot").objectReferenceValue=pivot; pcso.ApplyModifiedProperties();
        var inter=player.AddComponent<PlayerInteractor>();
        var iso=new SerializedObject(inter); iso.FindProperty("playerCamera").objectReferenceValue=cam; iso.ApplyModifiedProperties();
        new GameObject("Mall Game Manager").AddComponent<MallGameManager>();

        // Placeholder visitors for first prototype
        for(int i=0;i<3;i++)
        {
            var npc=GameObject.CreatePrimitive(PrimitiveType.Capsule); npc.name="Visitor Placeholder "+(i+1);
            npc.transform.position=new Vector3(-5+i*5,1f,-1.5f);
        }

        // UI canvas and HUD
        var canvasGo=new GameObject("Mall HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGo.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasGo.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);
        var cashGo=new GameObject("Cash Text",typeof(RectTransform),typeof(Text)); cashGo.transform.SetParent(canvasGo.transform,false);
        var cashRT=cashGo.GetComponent<RectTransform>(); cashRT.anchorMin=new Vector2(0,1); cashRT.anchorMax=new Vector2(0,1);
        cashRT.pivot=new Vector2(0,1); cashRT.anchoredPosition=new Vector2(35,-30); cashRT.sizeDelta=new Vector2(650,80);
        var cashTxt=cashGo.GetComponent<Text>(); cashTxt.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        cashTxt.fontSize=36; cashTxt.fontStyle=FontStyle.Bold; cashTxt.color=Color.white; cashTxt.text="UANG MALL Rp500";
        var hud=canvasGo.AddComponent<MallHud>(); var hso=new SerializedObject(hud);
        hso.FindProperty("cashText").objectReferenceValue=cashTxt; hso.ApplyModifiedProperties();

        var hintGo=new GameObject("Hint Text",typeof(RectTransform),typeof(Text)); hintGo.transform.SetParent(canvasGo.transform,false);
        var hintRT=hintGo.GetComponent<RectTransform>(); hintRT.anchorMin=new Vector2(.5f,0); hintRT.anchorMax=new Vector2(.5f,0);
        hintRT.pivot=new Vector2(.5f,0); hintRT.anchoredPosition=new Vector2(0,35); hintRT.sizeDelta=new Vector2(850,70);
        var hint=hintGo.GetComponent<Text>(); hint.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        hint.fontSize=28; hint.alignment=TextAnchor.MiddleCenter; hint.color=Color.white; hint.text="Jelajahi mall";
        var hintSO=new SerializedObject(inter); hintSO.FindProperty("hintText").objectReferenceValue=hint; hintSO.ApplyModifiedProperties();

        // Mobile joystick visual and logic
        var bg=NewUI("Joystick Background",canvasGo.transform, new Vector2(0,0),new Vector2(0,0),new Vector2(150,150),new Vector2(170,170));
        var bgImg=bg.AddComponent<Image>(); bgImg.color=new Color(.05f,.08f,.12f,.45f);
        var knob=NewUI("Joystick Handle",bg.transform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(70,70));
        knob.AddComponent<Image>().color=new Color(.85f,.9f,1f,.75f);
        var joy=bg.AddComponent<MobileJoystick>(); var jso=new SerializedObject(joy);
        jso.FindProperty("background").objectReferenceValue=bg.GetComponent<RectTransform>();
        jso.FindProperty("handle").objectReferenceValue=knob.GetComponent<RectTransform>(); jso.ApplyModifiedProperties();
        var pso2=new SerializedObject(playerController); pso2.FindProperty("joystick").objectReferenceValue=joy; pso2.ApplyModifiedProperties();

        var look=NewUI("Look Area",canvasGo.transform,new Vector2(1,0),new Vector2(1,1),new Vector2(-350,0),new Vector2(700,1080));
        var lookImg=look.AddComponent<Image>(); lookImg.color=new Color(1,1,1,.001f);
        var lookArea=look.AddComponent<MobileLookArea>();
        pso2=new SerializedObject(playerController); pso2.FindProperty("lookArea").objectReferenceValue=lookArea; pso2.ApplyModifiedProperties();

        var buttonGo=NewUI("Interact Button",canvasGo.transform,new Vector2(1,0),new Vector2(1,0),new Vector2(-160,160),new Vector2(210,90));
        var buttonImg=buttonGo.AddComponent<Image>(); buttonImg.color=new Color(.05f,.3f,.55f,.9f);
        var button=buttonGo.AddComponent<Button>(); button.targetGraphic=buttonImg;
        button.onClick.AddListener(inter.Interact);
        var labelGo=NewUI("Interact Label",buttonGo.transform,new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero);
        var label=labelGo.AddComponent<Text>(); label.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.text="INTERAKSI"; label.fontSize=26; label.fontStyle=FontStyle.Bold; label.alignment=TextAnchor.MiddleCenter; label.color=Color.white;

        if(Object.FindObjectOfType<EventSystem>()==null)
            new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/MallMain.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/MallMain.unity",true)};
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
    }
    static GameObject NewUI(string name,Transform parent,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size)
    {
        var g=new GameObject(name,typeof(RectTransform)); g.transform.SetParent(parent,false);
        var r=g.GetComponent<RectTransform>(); r.anchorMin=amin; r.anchorMax=amax; r.anchoredPosition=pos; r.sizeDelta=size; return g;
    }
}
#endif
