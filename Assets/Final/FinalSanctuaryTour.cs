using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FinalSanctuaryTour : MonoBehaviour
{
    public Transform[] targets;
    public string[] labels;
    public Vector3[] positions;
    public Vector3[] looks;
    public bool showLabels = true;
    public float duration = 120f;
    float start;
    bool running;
    bool cinematic;
    Camera cam;
    void Awake(){cam=GetComponent<Camera>();}
    void Update(){
        #if ENABLE_INPUT_SYSTEM
        if(UnityEngine.InputSystem.Keyboard.current!=null && UnityEngine.InputSystem.Keyboard.current.lKey.wasPressedThisFrame) showLabels=!showLabels;
#else
        if(Input.GetKeyDown(KeyCode.L)) showLabels=!showLabels;
#endif
        if(!running)return;
        float t=Time.unscaledTime-start;
        if(t>=duration){running=false;return;}
        if(t<30f && targets!=null && targets.Length>0){
            int i=Mathf.Min(targets.Length-1,Mathf.FloorToInt(t/30f*targets.Length));
            if(targets[i]){
                Vector3 p=targets[i]==transform?new Vector3(0,1.7f,0):targets[i].position;
                var r=targets[i].GetComponentInChildren<Renderer>(); if(r)p=r.bounds.center;
                Vector3 q=new Vector3(Mathf.Clamp(p.x*.45f,-2.2f,2.2f),Mathf.Clamp(p.y+.65f,1.35f,3.2f),Mathf.Clamp(p.z-2.7f,-8f,1.2f));
                if((p-q).sqrMagnitude>.01f){transform.position=q;transform.rotation=Quaternion.LookRotation(p-q);}
            }
        }else{
            
            if(positions==null||positions.Length<4)return;
            float u=Mathf.Clamp01((t-30f)/Mathf.Max(1,duration-30f))*(positions.Length-1);
            int i=Mathf.Min(positions.Length-2,Mathf.FloorToInt(u));float f=u-i;
            transform.position=Curve(positions,i,f);
            Vector3 p=Curve(looks,i,f);if((p-transform.position).sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(p-transform.position);
        }
        if(t>=30f && !cinematic){cinematic=true;showLabels=false;}
    }
    static Vector3 Curve(Vector3[] a,int i,float t){Vector3 p0=a[Mathf.Max(0,i-1)],p1=a[i],p2=a[i+1],p3=a[Mathf.Min(a.Length-1,i+2)];return .5f*((2*p1)+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+(-p0+3*p1-3*p2+p3)*t*t*t);}
    void OnGUI(){
        if(!running){if(GUI.Button(new Rect(14,14,225,35),"Start 120-second scene tour")){start=Time.unscaledTime;running=true;cinematic=false;showLabels=true;}return;}
        if(!showLabels||cam==null)return;
        float t=Time.unscaledTime-start;if(t>=30||targets==null||targets.Length==0)return;
        int i=Mathf.Min(targets.Length-1,Mathf.FloorToInt(t/30f*targets.Length));
        if(i<labels.Length) {var st=new GUIStyle(GUI.skin.box);st.fontSize=Mathf.Max(16,Screen.height/32);st.alignment=TextAnchor.MiddleCenter;GUI.Box(new Rect(Screen.width*.08f,Screen.height*.82f,Screen.width*.84f,Screen.height*.10f),labels[i],st);}
    }
}
