using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FinalArchMesh : MonoBehaviour
{
    [Range(6, 32)] public int segments = 13;
    public float radius = 2.55f, rise = 1.35f, thickness = .42f, depth = .52f;
    Mesh generated;
    void OnEnable() => Rebuild();
    void OnValidate() { if (isActiveAndEnabled) Rebuild(); }
    public void Rebuild()
    {
        int n = Mathf.Clamp(segments,6,32);
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        Vector3 P(float a, float r, float z) => new Vector3(Mathf.Cos(a)*(radius+r), Mathf.Sin(a)*(rise+r), z);
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outward)
        {
            int k=v.Count; v.AddRange(new[]{a,b,c,d}); uv.AddRange(new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up});
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),outward)>0) t.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
            else t.AddRange(new[]{k,k+2,k+1,k,k+3,k+2});
        }
        for(int i=0;i<n;i++)
        {
            float a=Mathf.PI*(i+.025f)/n,b=Mathf.PI*(i+.975f)/n, h=depth*.5f;
            Vector3 A=P(a,0,-h), B=P(b,0,-h), C=P(b,thickness,-h), D=P(a,thickness,-h);
            Vector3 E=P(a,0,h), F=P(b,0,h), G=P(b,thickness,h), H=P(a,thickness,h);
            Vector3 center=(A+B+C+D+E+F+G+H)/8;
            void Side(Vector3 p,Vector3 q,Vector3 r,Vector3 s)=>Quad(p,q,r,s,(p+q+r+s)/4-center);
            Side(A,B,C,D); Side(E,H,G,F); Side(A,E,F,B); Side(D,C,G,H); Side(A,D,H,E); Side(B,F,G,C);
        }
        if(!generated){generated=new Mesh{name="Segmented sanctuary arch",hideFlags=HideFlags.DontSave};}
        generated.Clear();generated.SetVertices(v);generated.SetUVs(0,uv);generated.SetTriangles(t,0);generated.RecalculateNormals();generated.RecalculateTangents();generated.RecalculateBounds();GetComponent<MeshFilter>().sharedMesh=generated;
    }
    void OnDisable(){if(generated){if(Application.isPlaying)Destroy(generated);else DestroyImmediate(generated);}}
}
