using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class FinalRenderingBuilder
{
    const string Root="Assets/Final/";
    const string Folder=Root+"Rendering/";
    static Material Mat(string name, Shader shader){var path=Folder+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}m.shader=shader;return m;}
    static T Effect<T>(VolumeProfile p) where T:VolumeComponent { if(!p.TryGet<T>(out var e)){e=p.Add<T>(false);AssetDatabase.AddObjectToAsset(e,p);}e.active=true;EditorUtility.SetDirty(e);return e; }
    static GameObject FindChild(string n,Transform parent){var g=new GameObject(n);g.transform.SetParent(parent,false);return g;}
    static void Assign(string name,Material m){var g=GameObject.Find(name);if(g)foreach(var r in g.GetComponentsInChildren<Renderer>())r.sharedMaterial=m;}
    static void Fill(Transform root,string name,Vector3 pos,Color color,float power,float range){var g=FindChild(name,root);g.transform.position=pos;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=color;l.intensity=power;l.range=range;l.shadows=LightShadows.None;}
    [MenuItem("Tools/Crystal Sanctuary/04 - Add Rendering Effects")]
    public static void Build(){
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||scene.path!=Root+"CrystalSanctuary.unity"||!GameObject.Find("Final_GeometryUpgrade")){EditorUtility.DisplayDialog("Crystal Sanctuary","Open the stage 03 final scene in Edit mode.","OK");return;}
        var cs=Shader.Find("CrystalSanctuary/CrystalRim");var ss=Shader.Find("CrystalSanctuary/StoneHalfLambert");if(!cs||!ss||!cs.isSupported||!ss.isSupported){EditorUtility.DisplayDialog("Crystal Sanctuary","Custom shader missing or unsupported. Check Console.","OK");return;}
        var previous=GameObject.Find("Final_RenderingUpgrade");if(previous)Object.DestroyImmediate(previous);var root=new GameObject("Final_RenderingUpgrade").transform;
        var crystal=Mat("CrystalRim",cs);crystal.SetColor("_BaseColor",new Color(.13f,.73f,.86f));crystal.SetColor("_Glow",new Color(.045f,.65f,.94f)*1.8f);Assign("CenterCrystal",crystal);EditorUtility.SetDirty(crystal);
        var stone=Mat("StoneHalfLambert",ss);var old=AssetDatabase.LoadAssetAtPath<Material>(Root+"Mat_Final_Wall.mat");if(old){stone.SetTexture("_BaseMap",old.GetTexture("_BaseMap"));stone.SetTextureScale("_BaseMap",old.GetTextureScale("_BaseMap"));stone.SetTextureOffset("_BaseMap",old.GetTextureOffset("_BaseMap"));}stone.SetColor("_BaseColor",new Color(.68f,.78f,.83f));Assign("BackWall",stone);EditorUtility.SetDirty(stone);
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Root+"Final_Profile.asset");if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,Root+"Final_Profile.asset");}
        var volumeObj=GameObject.Find("Global Volume");if(!volumeObj)volumeObj=FindChild("Global Volume",root);var volume=volumeObj.GetComponent<Volume>();if(!volume)volume=volumeObj.AddComponent<Volume>();volume.enabled=true;volume.isGlobal=true;volume.weight=1;volume.sharedProfile=profile;
        var bloom=Effect<Bloom>(profile);bloom.threshold.Override(1f);bloom.intensity.Override(.65f);bloom.scatter.Override(.68f);
        var tone=Effect<Tonemapping>(profile);tone.mode.Override(TonemappingMode.ACES);
        var grade=Effect<ColorAdjustments>(profile);grade.postExposure.Override(.35f);grade.contrast.Override(8);grade.saturation.Override(-7);grade.colorFilter.Override(new Color(0.91f,.97f,1));
        var vig=Effect<Vignette>(profile);vig.intensity.Override(.21f);vig.smoothness.Override(.55f);
        EditorUtility.SetDirty(profile);
        var camera=GameObject.Find("ShotCamera").GetComponent<Camera>();camera.allowHDR=true;camera.GetUniversalAdditionalCameraData().renderPostProcessing=true;
        var probeObj=FindChild("SanctuaryReflectionProbe",root);probeObj.transform.position=new Vector3(0,1.6f,-1.5f);var probe=probeObj.AddComponent<ReflectionProbe>();probe.mode=ReflectionProbeMode.Realtime;probe.refreshMode=ReflectionProbeRefreshMode.OnAwake;probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.AllFacesAtOnce;probe.size=new Vector3(9,5,14);probe.resolution=128;probe.boxProjection=true;probe.intensity=1.2f;
        var metal=Mat("ReflectiveRelic",Shader.Find("Universal Render Pipeline/Lit"));metal.SetColor("_BaseColor",new Color(.55f,.45f,.25f));metal.SetFloat("_Metallic",.9f);metal.SetFloat("_Smoothness",.91f);Assign("RelicBar",metal);EditorUtility.SetDirty(metal);
        var water=AssetDatabase.LoadAssetAtPath<Material>(Root+"Mat_Final_Ground.mat");if(water){water.SetColor("_BaseColor",new Color(.18f,.32f,.39f));water.SetFloat("_Smoothness",.92f);water.SetFloat("_Metallic",.45f);EditorUtility.SetDirty(water);}
        Fill(root,"VaultSoftFill",new Vector3(0,3.7f,-3.4f),new Color(.50f,.72f,1),3.5f,9);Fill(root,"AltarAccent",new Vector3(0,1.9f,1.1f),new Color(.25f,.85f,1),4f,5);
        var dshader=Shader.Find("Shader Graphs/Decal");if(!dshader)dshader=Shader.Find("Universal Render Pipeline/Decal");
        bool decalReady=false;
        if(dshader){var decal=Mat("SanctuaryRuneDecal",dshader);var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"SanctuaryRune.png");foreach(var key in new[]{"_BaseMap","_BaseColorMap","_BaseTexture"})if(decal.HasProperty(key))decal.SetTexture(key,tex);if(decal.HasProperty("_BaseColor"))decal.SetColor("_BaseColor",Color.white);EditorUtility.SetDirty(decal);
            var g=FindChild("SanctuaryRune_Decal",root);g.transform.position=new Vector3(0,.19f,-4.5f);g.transform.rotation=Quaternion.Euler(90,0,0);var dp=g.AddComponent<DecalProjector>();dp.material=decal;dp.size=new Vector3(1.9f,1.9f,.35f);dp.pivot=new Vector3(0,0,.12f);decalReady=true;}
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Crystal Sanctuary",decalReady?"Stage 04 saved. Verify rune projection (URP Renderer must have Decal feature), reflection in Play mode, and shader colors.":"Stage 04 saved except decal. Default URP decal shader not found. Follow README to create the decal material/projector.","OK");
    }
}
