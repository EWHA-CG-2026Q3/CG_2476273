using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class FinalGeometryBuilder
{
    const string Root="Assets/Final/";
    const string Folder=Root+"GeometryTextures/";
    static Material MaterialAt(string name, Color color, bool stone=false, bool emissive=false)
    {
        string path=Folder+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
        m.SetColor("_BaseColor",color); m.SetFloat("_Smoothness",stone?.32f:.65f);
        if(stone){m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"CarvedStone_Base.png"));m.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"CarvedStone_Normal.png"));m.SetTexture("_OcclusionMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"CarvedStone_AO.png"));m.SetFloat("_BumpScale",1f);m.SetFloat("_OcclusionStrength",.8f);m.EnableKeyword("_NORMALMAP");m.EnableKeyword("_OCCLUSIONMAP");}
        if(emissive){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*2.0f);m.SetFloat("_Cull",0);}
        EditorUtility.SetDirty(m);return m;
    }
    static void Import(string file,bool normal,bool linear){var p=Folder+file;var ti=AssetImporter.GetAtPath(p) as TextureImporter;if(ti==null)throw new System.Exception("Missing texture: "+p);ti.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;ti.sRGBTexture=!linear;ti.SaveAndReimport();}
    static GameObject New(string name,Transform parent,Vector3 position,Material mat){var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=position;o.AddComponent<MeshFilter>();o.AddComponent<MeshRenderer>().sharedMaterial=mat;return o;}
    static GameObject Block(string name,Transform parent,Vector3 pos,Vector3 size,Material mat){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
    static void Fill(Transform parent,string name,Vector3 p,Color c,float intensity,float range){var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=p;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=c;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;}
    static Face Top(ProBuilderMesh pb){return pb.faces.OrderByDescending(f=>f.distinctIndexes.Average(i=>pb.positions[i].y)).First();}
    static void Taper(ProBuilderMesh pb,float scale,float xShift){var f=Top(pb);var p=pb.positions.ToArray();var ids=f.distinctIndexes.ToArray();float y=ids.Average(i=>p[i].y);for(int i=0;i<p.Length;i++)if(Mathf.Abs(p[i].y-y)<.0001f){var q=p[i];q.x=q.x*scale+xShift;q.z*=scale;p[i]=q;}pb.positions=p;pb.ToMesh();pb.Refresh();}
    static void Lantern(Transform root,Vector3 p,Material metal,Material light)
    {
        var pb=ShapeGenerator.GenerateCube(PivotLocation.Center,new Vector3(.40f,.18f,.40f));pb.gameObject.name="RitualLantern_ProBuilder";pb.transform.SetParent(root,false);pb.transform.localPosition=p;
        pb.Extrude(new[]{Top(pb)},ExtrudeMethod.IndividualFaces,.13f);pb.ToMesh();pb.Refresh();Taper(pb,.70f,0);
        pb.Extrude(new[]{Top(pb)},ExtrudeMethod.IndividualFaces,.43f);pb.ToMesh();pb.Refresh();Taper(pb,1.30f,0);
        pb.Extrude(new[]{Top(pb)},ExtrudeMethod.IndividualFaces,.12f);pb.ToMesh();pb.Refresh();Taper(pb,.65f,.035f);
        pb.Extrude(new[]{Top(pb)},ExtrudeMethod.IndividualFaces,.09f);pb.ToMesh();pb.Refresh();Taper(pb,1.45f,0);
        pb.GetComponent<MeshRenderer>().sharedMaterials=new[]{metal,light};
        foreach(var f in pb.faces){float y=f.distinctIndexes.Average(i=>pb.positions[i].y);f.submeshIndex=y>.23f&&y<.60f?1:0;}
        pb.ToMesh();pb.Refresh();
    }
    [MenuItem("Tools/Crystal Sanctuary/03 - Add Geometry")]
    public static void Build(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=Root+"CrystalSanctuary.unity"){EditorUtility.DisplayDialog("Crystal Sanctuary","Open CrystalSanctuary in Edit mode first.","OK");return;}
        var env=GameObject.Find("Final_EnvironmentUpgrade");var crystal=GameObject.Find("CenterCrystal");var altar=GameObject.Find("Altar");if(!env||!crystal||!altar){EditorUtility.DisplayDialog("Crystal Sanctuary","Stage 02 or original core missing.","OK");return;}
        Import("CarvedStone_Base.png",false,false);Import("CarvedStone_Normal.png",true,true);Import("CarvedStone_AO.png",false,true);
        var stone=MaterialAt("CarvedStone",new Color(.85f,.89f,.93f),true);var bronze=MaterialAt("LanternBronze",new Color(.61f,.39f,.19f));bronze.SetFloat("_Metallic",.62f);var glow=MaterialAt("RitualGlow",new Color(.12f,.70f,.85f),false,true);var amber=MaterialAt("LanternAmber",new Color(.85f,.44f,.13f),false,true);
        var old=GameObject.Find("Final_GeometryUpgrade");if(old)Object.DestroyImmediate(old);var root=new GameObject("Final_GeometryUpgrade").transform;
        // Replace the decorative cube arch with a single editable parameterized code mesh.
        foreach(var tr in env.GetComponentsInChildren<Transform>(true))if(tr.name=="RearArchBlock")tr.gameObject.SetActive(false);
        var arch=New("SanctuaryArch_CodeMesh",root,new Vector3(0,3,2),stone);arch.AddComponent<FinalArchMesh>().Rebuild();
        // Apply actual surface texture maps to previously plain trim and walkway.
        foreach(var r in env.GetComponentsInChildren<Renderer>(true))if(r.name.StartsWith("Walkway")||r.name.Contains("Pier")||r.name.Contains("Pillar")||r.name=="EntranceLanding"||r.name=="WallFooting")r.sharedMaterial=stone;
        foreach(var tr in env.GetComponentsInChildren<Transform>(true))if(tr.name=="CaveEdge")tr.gameObject.SetActive(false);
        Lantern(root,new Vector3(-1.62f,.16f,-2.35f),bronze,amber);
        // A single connected ribbon: two periodic curves linked with triangles.
        var ribbon=New("SacredWave_CurvedSurface",root,altar.transform.position+Vector3.up*.83f,glow);ribbon.AddComponent<FinalMagicRibbon>().Rebuild();ribbon.AddComponent<FinalRitualMotion>();
        // Side ornaments with their own independent hierarchy: root -> pivot -> ornament.
        var stand=new GameObject("RelicGimbal").transform;stand.SetParent(root,false);stand.position=new Vector3(1.64f,.70f,-2.35f);var pivot=new GameObject("RelicPivot").transform;pivot.SetParent(stand,false);pivot.gameObject.AddComponent<FinalRitualMotion>().speed=28;
        Block("RelicBar",pivot,new Vector3(0,0,0),new Vector3(.62f,.08f,.08f),bronze);Block("RelicLeft",pivot,new Vector3(-.29f,.16f,0),new Vector3(.09f,.30f,.09f),glow);Block("RelicRight",pivot,new Vector3(.29f,-.16f,0),new Vector3(.09f,.30f,.09f),glow);Block("RelicPedestal",root,new Vector3(1.64f,.25f,-2.35f),new Vector3(.48f,.50f,.48f),stone);
        // Strengthen the altar and architectural lighting without changing the Mid assets.
        Fill(root,"CoreAquaFill",new Vector3(0,2.1f,-1.1f),new Color(.53f,.86f,1),7.0f,9);Fill(root,"ArchFaceFill",new Vector3(0,3.8f,-.2f),new Color(.71f,.82f,1),5.5f,8);Fill(root,"LanternWarmFill",new Vector3(-1.62f,1.2f,-2.35f),new Color(1,.70f,.38f),2,4);
        var cam=GameObject.Find("ShotCamera");if(cam){cam.transform.position=new Vector3(0,2.65f,-8.1f);cam.transform.LookAt(new Vector3(0,1.65f,.35f));cam.GetComponent<Camera>().fieldOfView=65;}
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.36f,.40f,.45f);
        Selection.activeGameObject=arch;AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);EditorUtility.DisplayDialog("Crystal Sanctuary","Stage 03 saved. Check arch, lantern, ribbon, and relic in Game view and Play mode.","OK");
    }
}
