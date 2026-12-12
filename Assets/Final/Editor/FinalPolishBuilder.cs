using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

public static class FinalPolishBuilder
{
 const string P="Assets/Final/";
 static GameObject Find(string n)=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name==n)?.gameObject;
 static void Tint(string path, Color color, float metallic, float smooth, Color emission){var m=AssetDatabase.LoadAssetAtPath<Material>(P+path);if(!m)return;m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",smooth);if(emission.maxColorComponent>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",emission);}EditorUtility.SetDirty(m);}
 static void LightAt(Transform root,string name,Vector3 p,Color c,float intensity,float range){var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=p;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=c;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;}
 static GameObject Anchor(Transform root,string name,Vector3 p){var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=p;return g;}
 [MenuItem("Tools/Crystal Sanctuary/06 - Final Polish and Professor Labels")]
 public static void Build(){
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  if(EditorApplication.isPlayingOrWillChangePlaymode||scene.path!=P+"CrystalSanctuary.unity"){EditorUtility.DisplayDialog("Final","Open CrystalSanctuary in Edit mode.","OK");return;}
  var camera=Find("ShotCamera");var tour=camera?camera.GetComponent<FinalSanctuaryTour>():null;
  var types=TypeCache.GetTypesDerivedFrom<MonoBehaviour>().Where(t=>t.Name=="FinalLabel").ToArray();
  if(types.Length!=1||!tour||!Find("Final_DetailUpgrade")){EditorUtility.DisplayDialog("Final","Stage 05 and exactly one professor FinalLabel.cs are required.","OK");return;}
  var type=types[0];
  string[] names={"Altar","SacredWave_CurvedSurface","RelicGimbal","SanctuaryArch_CodeMesh","RitualLantern_ProBuilder","CenterCrystal","BackWall",null,"SacredWave_CurvedSurface","SanctuaryRune_Decal",null,"RelicBar"};
  var objects=names.Select(n=>n==null?null:Find(n)).ToArray();
  var missing=names.Where((n,i)=>n!=null&&!objects[i]).ToArray();if(missing.Length>0){EditorUtility.DisplayDialog("Final","Missing: "+string.Join(", ",missing),"OK");return;}
  if(tour.professorLabels!=null)foreach(var l in tour.professorLabels)if(l)Object.DestroyImmediate(l);
  var old=Find("Final_PolishUpgrade");if(old)Object.DestroyImmediate(old);
  var root=new GameObject("Final_PolishUpgrade").transform;
  objects[7]=Anchor(root,"CameraPath_LabelAnchor",new Vector3(0,1.35f,-4.5f));objects[10]=Anchor(root,"FinalProfile_LabelAnchor",new Vector3(0,1.9f,-.7f));
  string[] labels={"[중간] ① 반복문 메시: 원형 제단","[중간] ④ 변환: 마법 링","[중간] 추가 요소: 유물 회전 구조","[기말] 코드 메시: 신전 아치","[기말] ProBuilder 메시: 의식 등불","[기말] ⑤ 조명 1: 수정","[기말] ⑤ 조명 2: 뒷벽","[기말] ⑥ 카메라 경로: 신전 순회","[기말] ⑥ 곡면 메시: 마법 링","[기말] 심화: 데칼: 바닥 문양","[기말] 심화: 포스트프로세싱: 신전 색 보정","[기말] 심화: 반사 또는 VFX: 금속 유물"};
  var components=new List<MonoBehaviour>();
  for(int i=0;i<objects.Length;i++){
   var g=objects[i];var c=(MonoBehaviour)g.AddComponent(type);var so=new SerializedObject(c);var text=so.FindProperty("label");var offset=so.FindProperty("offset");
   if(text==null||offset==null)throw new Exception("Unexpected professor label schema");text.stringValue=labels[i];
   var r=g.GetComponentInChildren<Renderer>();Vector3 o=new Vector3(0,.35f,0);if(r){var b=r.bounds;o=b.center-g.transform.position+Vector3.up*Mathf.Min(b.extents.y+.25f,.85f);}if(i==3||i==6)o=new Vector3(0,.15f,-.35f);if(i==9)o=new Vector3(0,.35f,0);offset.vector3Value=o;so.ApplyModifiedPropertiesWithoutUndo();components.Add(c);
  }
  tour.targets=objects.Select(g=>g.transform).ToArray();tour.labels=labels;tour.professorLabels=components.ToArray();tour.duration=120;
  // Keep camera inside the central corridor, looking toward each side rather than crossing walls.
  tour.positions=new[]{new Vector3(0,2.55f,-7.9f),new Vector3(-.65f,2.2f,-6.1f),new Vector3(-.85f,2.1f,-4.8f),new Vector3(0,2.5f,-3.3f),new Vector3(.85f,2.2f,-3.8f),new Vector3(.65f,2.35f,-5.8f),new Vector3(0,2.7f,-7.9f)};
  tour.looks=new[]{new Vector3(0,1.7f,0),new Vector3(-2.9f,1.45f,-2.2f),new Vector3(0,1.6f,.2f),new Vector3(0,2.1f,.6f),new Vector3(3.1f,1.2f,-1.8f),new Vector3(0,1.5f,-.1f),new Vector3(0,1.8f,0)};
  camera.tag="MainCamera";var cam=camera.GetComponent<Camera>();cam.allowHDR=true;cam.fieldOfView=66;camera.transform.position=tour.positions[0];camera.transform.LookAt(tour.looks[0]);cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
  var sun=Find("Directional Light");if(sun&&sun.TryGetComponent<Light>(out var dl)){dl.enabled=true;dl.intensity=1.25f;dl.color=new Color(.76f,.86f,1);dl.shadows=LightShadows.None;sun.transform.rotation=Quaternion.Euler(32,180,0);}
  RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.62f,.65f,.71f);
  LightAt(root,"AltarFrontWash",new Vector3(0,2.8f,-2.0f),new Color(.65f,.86f,1),9,7);
  LightAt(root,"ArchUpperWash",new Vector3(0,3.8f,.1f),new Color(.75f,.85f,1),7,6);
  foreach(var lantern in Find("Final_DetailUpgrade").GetComponentsInChildren<Transform>().Where(t=>t.name=="PathLantern")){LightAt(root,"LanternWarmGlow",lantern.position+new Vector3(0,.57f,0),new Color(1,.68f,.32f),2.5f,2.5f);}
  Tint("Mat_Final_Ground.mat",new Color(.42f,.62f,.70f),.22f,.88f,new Color(.012f,.035f,.055f));
  Tint("Detail/CaveCrystal.mat",new Color(.17f,.64f,.78f),.12f,.7f,new Color(.035f,.24f,.35f));
  Tint("Detail/LanternLight.mat",new Color(1,.62f,.23f),0,.4f,new Color(2.5f,1.2f,.28f));
  Tint("Rendering/ReflectiveRelic.mat",new Color(.75f,.65f,.40f),.85f,.95f,Color.clear);
  var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(P+"Final_Profile.asset");if(profile){if(profile.TryGet<ColorAdjustments>(out var ca)){ca.postExposure.Override(.7f);ca.contrast.Override(2);EditorUtility.SetDirty(ca);}if(profile.TryGet<Vignette>(out var v)){v.intensity.Override(.12f);EditorUtility.SetDirty(v);}if(profile.TryGet<Bloom>(out var b)){b.intensity.Override(.8f);EditorUtility.SetDirty(b);}EditorUtility.SetDirty(profile);}
  var probe=Find("SanctuaryReflectionProbe");if(probe&&probe.TryGetComponent<ReflectionProbe>(out var rp)){rp.mode=ReflectionProbeMode.Realtime;rp.refreshMode=ReflectionProbeRefreshMode.OnAwake;rp.intensity=1.2f;rp.resolution=128;}
  EditorUtility.SetDirty(tour);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("Stage 06: professor labels attached: "+components.Count+" / 12. Verify 16:9, all 12 shots, L, and reflection in Play mode.");EditorUtility.DisplayDialog("Final","Stage 06 saved. Test the tour and professor labels in Play mode before recording.","OK");
 }
}
