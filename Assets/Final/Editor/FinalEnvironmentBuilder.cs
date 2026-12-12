using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class FinalEnvironmentBuilder
{
    const string ScenePath = "Assets/Final/CrystalSanctuary.unity";
    const string Folder = "Assets/Final/EnvironmentAssets";
    static Transform root;
    static Material rock, stone, trim, gold, glow;

    [MenuItem("Tools/Crystal Sanctuary/02 - Improve Environment")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Crystal Sanctuary", "Exit Play Mode first.", "OK"); return; }
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != ScenePath) { EditorUtility.DisplayDialog("Crystal Sanctuary", "Open Assets/Final/CrystalSanctuary.unity first.", "OK"); return; }
        var altar = GameObject.Find("Altar");
        var cameraObject = GameObject.Find("ShotCamera");
        var environment = GameObject.Find("Environment");
        if (!altar || !cameraObject || !environment || !Shader.Find("Universal Render Pipeline/Lit")) { EditorUtility.DisplayDialog("Crystal Sanctuary", "Required scene objects or URP Lit shader not found. No changes made.", "OK"); return; }
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Final", "EnvironmentAssets");
        var old = GameObject.Find("Final_EnvironmentUpgrade");
        if (old) Object.DestroyImmediate(old);
        root = new GameObject("Final_EnvironmentUpgrade").transform;
        stone = Mat("WalkwayStone", new Color(.57f,.65f,.70f), .18f, "Mat_Final_Stone");
        rock = Mat("CaveRock", new Color(.26f,.34f,.40f), .12f, "Mat_Final_Wall");
        trim = Mat("DarkStoneTrim", new Color(.30f,.40f,.47f), .27f, "Mat_Final_Stone");
        gold = Mat("BronzeTrim", new Color(.64f,.43f,.22f), .52f, null); gold.SetFloat("_Metallic", .65f);
        glow = Mat("AquaInset", new Color(.18f,.75f,.85f), .45f, null); glow.EnableKeyword("_EMISSION"); glow.SetColor("_EmissionColor", new Color(.12f,.65f,.85f)*1.4f);
        // Keep the old three walls and main columns. Add a faceted cavern overhead.
        Roof();
        for (int side=-1; side<=1; side+=2)
        {
            for (int i=0;i<7;i++)
            {
                float z=-6.3f+i*1.75f;
                Rock("CaveEdge", new Vector3(side*4.56f, 3.75f, z), new Vector3(.75f,1.20f,.95f), i+side*13);
            }
            for (int i=0;i<5;i++)
            {
                float z=-4.9f+i*2.1f;
                Cube("WallFooting", new Vector3(side*4.24f,.18f,z),new Vector3(.34f,.36f,2.05f),trim);
            }
            // Existing pillar positions from Mid scene.
            float x=side*2.8f;
            Cube("PillarPlinth",new Vector3(x,.10f,2),new Vector3(.86f,.20f,.86f),trim);
            Cube("PillarCapital",new Vector3(x,3.02f,2),new Vector3(.88f,.20f,.88f),stone);
            Cube("CapitalBronze",new Vector3(x,2.86f,2),new Vector3(.69f,.055f,.69f),gold);
            Cube("PillarBand",new Vector3(x,.47f,2),new Vector3(.64f,.055f,.64f),gold);
            // Entrance columns frame the existing central vista, leaving the weapons visible.
            Cube("EntrancePier",new Vector3(side*3.74f,1.9f,-5.0f),new Vector3(.42f,3.8f,.52f),stone);
            Cube("EntrancePierBase",new Vector3(side*3.74f,.14f,-5.0f),new Vector3(.75f,.28f,.8f),trim);
            Cube("EntrancePierCapital",new Vector3(side*3.74f,3.72f,-5.0f),new Vector3(.70f,.23f,.75f),trim);
        }
        // Stone approach from entrance toward the original staircase.
        for(int i=0;i<8;i++)
        {
            float z=-7.9f+i*.71f;
            for(int side=-1;side<=1;side+=2)
                Cube("WalkwayTile",new Vector3(side*.58f,.065f,z),new Vector3(1.12f,.13f,.68f),stone);
            Cube("WalkwayEdge_L",new Vector3(-1.23f,.10f,z),new Vector3(.15f,.2f,.69f),trim);
            Cube("WalkwayEdge_R",new Vector3(1.23f,.10f,z),new Vector3(.15f,.2f,.69f),trim);
        }
        // Extend the entrance floor beneath the camera, without covering side pools.
        Cube("EntranceLanding",new Vector3(0,-.07f,-8.3f),new Vector3(8.65f,.13f,5.3f),trim);
        Cylinder("AltarFoundation",new Vector3(0,.065f,0),new Vector3(1.65f,.065f,1.65f),trim);
        Cylinder("AltarBronzeRim",new Vector3(0,.13f,0),new Vector3(1.48f,.018f,1.48f),gold);
        for(int i=0;i<16;i++)
        {
            float a=i*Mathf.PI*2/16;
            var inset=Cube("AltarInlay",new Vector3(Mathf.Cos(a)*1.39f,.155f,Mathf.Sin(a)*1.39f),new Vector3(.13f,.03f,.25f),glow);
            inset.transform.rotation=Quaternion.Euler(0,-a*Mathf.Rad2Deg,0);
        }
        // Decorative lintel behind the crystal, rather than obscuring the central altar.
        for(int i=0;i<13;i++)
        {
            float a=(i+.5f)*Mathf.PI/13;
            var block=Cube("RearArchBlock",new Vector3(2.8f*Mathf.Cos(a),3.0f+1.48f*Mathf.Sin(a),2),new Vector3(.67f,.40f,.67f),stone);
            block.transform.rotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg-90);
        }
        // Tone down the original water pattern without replacing the texture or external references.
        var water=AssetDatabase.LoadAssetAtPath<Material>("Assets/Final/Mat_Final_Ground.mat");
        if(water){water.SetColor("_BaseColor",new Color(.21f,.39f,.46f)); water.SetFloat("_Smoothness",.72f); EditorUtility.SetDirty(water);}
        var directional=GameObject.Find("Directional Light");
        if(directional && directional.TryGetComponent<Light>(out var dl)){dl.intensity=.42f;dl.color=new Color(.65f,.78f,1);dl.shadows=LightShadows.None;}
        var fill=GameObject.Find("FillLight"); if(fill && fill.TryGetComponent<Light>(out var fl)) fl.intensity=.45f;
        var central=GameObject.Find("Mid_PointLight");if(central && central.TryGetComponent<Light>(out var cl)){cl.intensity=3.2f;cl.range=7;cl.color=new Color(.25f,.78f,1);cl.shadows=LightShadows.None;}
        Lamp("EntranceFill",new Vector3(0,3.3f,-5.5f),new Color(.68f,.82f,1),4.8f,11);
        Lamp("AltarFill",new Vector3(0,3.2f,-1.7f),new Color(.60f,.86f,1),5.0f,9);
        Lamp("ArmoryWarm",new Vector3(-3.2f,2.8f,-2.6f),new Color(1,.70f,.38f),3.2f,6);
        Lamp("StatueWarm",new Vector3(3.2f,2.8f,-2.6f),new Color(1,.73f,.46f),3.4f,6);
        Lamp("BackWallWash",new Vector3(0,3.4f,3.0f),new Color(.32f,.65f,1),2.5f,6);
        RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=new Color(.23f,.29f,.36f);
        var cam=cameraObject.GetComponent<Camera>();
        cameraObject.transform.position=new Vector3(0,2.85f,-8.4f);
        cameraObject.transform.LookAt(new Vector3(0,1.55f,.15f));
        cam.fieldOfView=61; cam.allowHDR=true; cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(.045f,.07f,.10f);
        cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
        Selection.activeObject=root.gameObject;
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(root.gameObject.scene); EditorSceneManager.SaveScene(root.gameObject.scene);
        EditorUtility.DisplayDialog("Crystal Sanctuary", "Stage 02 saved. Check Game view in 16:9 before committing. Original Mid and ThirdParty were not edited.","OK");
    }
    static Material Mat(string n,Color c,float smooth,string source)
    {
        string path=Folder+"/"+n+".mat"; var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        var src=source==null?null:AssetDatabase.LoadAssetAtPath<Material>("Assets/Final/"+source+".mat");
        if(!m){m=src?new Material(src):new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
        m.name=n;m.SetColor("_BaseColor",c);m.SetFloat("_Smoothness",smooth);EditorUtility.SetDirty(m);return m;
    }
    static GameObject Primitive(string n,PrimitiveType type,Vector3 p,Vector3 s,Material m){var g=GameObject.CreatePrimitive(type);g.name=n;g.transform.SetParent(root,false);g.transform.localPosition=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
    static GameObject Cube(string n,Vector3 p,Vector3 s,Material m)=>Primitive(n,PrimitiveType.Cube,p,s,m);
    static GameObject Cylinder(string n,Vector3 p,Vector3 s,Material m)=>Primitive(n,PrimitiveType.Cylinder,p,s,m);
    static void Lamp(string n,Vector3 p,Color c,float power,float range){var g=new GameObject(n);g.transform.SetParent(root,false);g.transform.localPosition=p;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=c;l.intensity=power;l.range=range;l.shadows=LightShadows.None;}
    static void Rock(string n,Vector3 p,Vector3 s,int seed)
    {
        var g=Primitive(n,PrimitiveType.Sphere,p,s,rock);g.transform.rotation=Quaternion.Euler(seed*17,seed*37,seed*11);
    }
    static void Roof()
    {
        const int columns=16, rows=12; var rng=new System.Random(2476273);var points=new Vector3[rows+1,columns+1];
        for(int j=0;j<=rows;j++)for(int i=0;i<=columns;i++)
        {float a=i*Mathf.PI/columns;float jitter=(float)(rng.NextDouble()-.5)*.38f;points[j,i]=new Vector3(Mathf.Cos(a)*(4.8f+jitter),3.55f+Mathf.Sin(a)*(2.35f+jitter),-13.5f+j*19f/rows);}
        var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
        for(int j=0;j<rows;j++)for(int i=0;i<columns;i++)
        {int k=v.Count;v.Add(points[j,i]);v.Add(points[j,i+1]);v.Add(points[j+1,i+1]);v.Add(points[j+1,i]);uv.Add(new Vector2(0,0));uv.Add(new Vector2(1,0));uv.Add(new Vector2(1,1));uv.Add(new Vector2(0,1));t.AddRange(new[]{k,k+2,k+1,k,k+3,k+2});}
        string path=Folder+"/CaveVault.asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}mesh.Clear();mesh.name="CaveVault";mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
        var g=new GameObject("CaveVault");g.transform.SetParent(root,false);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=rock;
    }
}
