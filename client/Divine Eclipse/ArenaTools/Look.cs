using DivineEclipse.Art;
using DivineEclipse.Arena;
using UnityEngine;
public static class Look
{
    public static string Frame(float x,float z,float size,float pitch,float yaw,int width,int height,string name)
    {
        var go=new GameObject("Temporary inspection camera",typeof(Camera));
        try
        {
            var cam=go.GetComponent<Camera>();
            cam.CopyFrom(Camera.main);
            cam.enabled=false;
            cam.orthographic=true;
            cam.orthographicSize=size;
            cam.farClipPlane=520;
            var q=Quaternion.Euler(pitch,yaw,0);
            ArenaFooting.At(new GroundPoint(x,z),out var point);
            go.transform.SetPositionAndRotation(point+q*Vector3.back*(size<17 ? 32f:196f),q);
            var image="art/.scratch/"+name+".png";
            ArtPipeline.Capture(cam,width,height,image);
            return image;
        }
        finally{Object.DestroyImmediate(go);}
    }
}
