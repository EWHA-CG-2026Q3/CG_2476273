using UnityEngine;
[ExecuteAlways, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class FinalMagicRibbon : MonoBehaviour
{
    [Range(24,160)] public int samples=96;
    public float radius=1.36f, width=.07f, wave=.18f;
    Mesh mesh;
    void OnEnable()=>Rebuild();
    void OnValidate(){if(isActiveAndEnabled)Rebuild();}
    public void Rebuild(){
        int n=Mathf.Clamp(samples,24,160);var v=new Vector3[(n+1)*2];var uv=new Vector2[v.Length];var t=new int[n*6];
        for(int i=0;i<=n;i++){float a=2*Mathf.PI*i/n;float y=wave*Mathf.Sin(3*a);float r=radius+.065f*Mathf.Cos(3*a);for(int j=0;j<2;j++){float s=j-.5f;v[i*2+j]=new Vector3((r+width*s)*Mathf.Cos(a),y+width*s*.5f*Mathf.Cos(2*a),(r+width*s)*Mathf.Sin(a));uv[i*2+j]=new Vector2((float)i/n,j);}}
        for(int i=0;i<n;i++){int k=2*i,o=i*6;int[] q={k,k+2,k+1,k+1,k+2,k+3};System.Array.Copy(q,0,t,o,6);}
        if(!mesh)mesh=new Mesh{name="Three wave energy ribbon",hideFlags=HideFlags.DontSave};mesh.Clear();mesh.vertices=v;mesh.uv=uv;mesh.triangles=t;mesh.RecalculateNormals();mesh.RecalculateBounds();GetComponent<MeshFilter>().sharedMesh=mesh;
    }
    void OnDisable(){if(mesh){if(Application.isPlaying)Destroy(mesh);else DestroyImmediate(mesh);}}
}
