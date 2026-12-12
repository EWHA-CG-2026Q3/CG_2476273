using UnityEngine;
using System.Reflection;

public class FinalSanctuaryTour : MonoBehaviour
{
    public Transform[] targets;
    public string[] labels;
    public Vector3[] positions, looks;
    public MonoBehaviour[] professorLabels;
    public bool showLabels = true;
    public float duration = 120f;
    float start;
    bool running, finished, cinematic;
    int previous = -1;
    Vector3 initialPosition;
    Quaternion initialRotation;
    void Awake(){initialPosition=transform.position;initialRotation=transform.rotation;EnableOnly(-1);}
    void SetProfessorVisibility(bool visible){
        if(professorLabels==null)return;
        foreach(var label in professorLabels)if(label){var field=label.GetType().GetField("show",BindingFlags.Static|BindingFlags.NonPublic);if(field!=null)field.SetValue(null,visible);break;}
    }
    void EnableOnly(int index){if(professorLabels==null)return;for(int i=0;i<professorLabels.Length;i++)if(professorLabels[i])professorLabels[i].enabled=index==-2||index==i;}
    void Begin(){start=Time.unscaledTime;running=true;finished=false;cinematic=false;previous=-1;SetProfessorVisibility(true);}
    void Update(){
        if(!running)return;
        float t=Time.unscaledTime-start;
        if(t>=duration){running=false;finished=true;return;}
        if(t<30f && targets!=null && targets.Length>0){
            int i=Mathf.Min(targets.Length-1,Mathf.FloorToInt(t/30f*targets.Length));
            if(i!=previous){EnableOnly(i);previous=i;}
            if(!targets[i])return;
            Vector3 p=targets[i].position;
            var r=targets[i].GetComponentInChildren<Renderer>();if(r)p=r.bounds.center;
            Vector3 q=new Vector3(Mathf.Clamp(p.x*.45f,-2.1f,2.1f),Mathf.Clamp(p.y+.55f,1.25f,3.0f),Mathf.Clamp(p.z-3.2f,-8f,.2f));
            if(i==3){q=new Vector3(0,2.65f,-4.9f);p=new Vector3(0,2.65f,2f);}
            if(i==6){q=new Vector3(0,2.65f,-3.8f);p=r?r.bounds.center:targets[i].position;}
            if(i==7){float f=Mathf.Clamp01((t-17.5f)/2.5f);q=Vector3.Lerp(new Vector3(0,2.5f,-7.8f),new Vector3(-.65f,2.2f,-6.1f),f);p=new Vector3(0,1.6f,0);}
            if(i==9){q=new Vector3(0,2.65f,-6.8f);p=targets[i].position;}
            if(i==10){q=new Vector3(0,2.45f,-7.9f);p=new Vector3(0,1.7f,0);}
            if((p-q).sqrMagnitude>.01f){transform.position=q;transform.rotation=Quaternion.LookRotation(p-q);}
            if(i==6 && professorLabels!=null && professorLabels.Length>6 && professorLabels[6]){
                var wallLabel=professorLabels[6];
                var cam=GetComponent<Camera>();
                var offset=wallLabel.GetType().GetField("offset",BindingFlags.Instance|BindingFlags.NonPublic);
                if(cam && offset!=null){
                    float depth=Mathf.Max(cam.nearClipPlane+.1f,cam.WorldToViewportPoint(p).z);
                    Vector3 anchor=cam.ViewportToWorldPoint(new Vector3(.5f,.68f,depth));
                    offset.SetValue(wallLabel,anchor-wallLabel.transform.position);
                }
            }
        }else{
            if(!cinematic){cinematic=true;SetProfessorVisibility(false);EnableOnly(-2);}
            if(positions==null||looks==null||positions.Length<4||looks.Length!=positions.Length)return;
            float u=Mathf.Clamp01((t-30f)/Mathf.Max(1,duration-30f))*(positions.Length-1);
            int i=Mathf.Min(positions.Length-2,Mathf.FloorToInt(u));float f=u-i;
            transform.position=Curve(positions,i,f);Vector3 p=Curve(looks,i,f);
            if((p-transform.position).sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(p-transform.position);
        }
    }
    static Vector3 Curve(Vector3[] a,int i,float t){Vector3 p0=a[Mathf.Max(0,i-1)],p1=a[i],p2=a[i+1],p3=a[Mathf.Min(a.Length-1,i+2)];return .5f*((2*p1)+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+(-p0+3*p1-3*p2+p3)*t*t*t);}
    void OnGUI(){if(!running&&!finished&&GUI.Button(new Rect(14,14,225,35),"Start 120-second scene tour"))Begin();}
}
