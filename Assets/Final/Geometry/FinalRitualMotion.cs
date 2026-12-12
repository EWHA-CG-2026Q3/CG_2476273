using UnityEngine;
public class FinalRitualMotion : MonoBehaviour
{
    public float speed=18, tilt=18, lift=.08f;
    Vector3 center; Quaternion initial;
    void Start(){center=transform.localPosition;initial=transform.localRotation;}
    void Update(){float a=Time.time*speed;Matrix4x4 m=Matrix4x4.Translate(center+Vector3.up*(lift*Mathf.Sin(a*Mathf.Deg2Rad*2)))*Matrix4x4.Rotate(Quaternion.Euler(tilt*Mathf.Sin(a*Mathf.Deg2Rad),a,tilt))*Matrix4x4.Rotate(initial);transform.localPosition=m.MultiplyPoint3x4(Vector3.zero);transform.localRotation=m.rotation;}
}
