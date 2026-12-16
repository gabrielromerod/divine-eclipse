using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class EffectResult
        {
            public string god,slot,ability,shape;
            public float meters,footprintM,warning,peakScreenLayers,peakCoveredLayers;
            public int peakParticles,cap,peakOverdraw,peakVisibleLayers,samples;
        }
        static GameObject Grid(Material material)
        {
            var go=new GameObject("One meter marks",typeof(MeshFilter),typeof(MeshRenderer));
            var verts=new List<Vector3>();
            var idx=new List<int>();
            void Quad(float x,float z,float w,float h)
            {
                int n=verts.Count;
                verts.Add(new Vector3(x-w,0,z-h));verts.Add(new Vector3(x-w,0,z+h));
                verts.Add(new Vector3(x+w,0,z+h));verts.Add(new Vector3(x+w,0,z-h));
                idx.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
            }
            for(int i=-9;i<=9;i++)
            {
                var t=i==0?.047f:.022f;
                Quad(i,0,t,9);Quad(0,i,9,t);
            }
            var mesh=new Mesh();
            mesh.SetVertices(verts);mesh.SetTriangles(idx,0);mesh.RecalculateNormals();
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial=material;
            Layer(go);return go;
        }

        // Test the actual generated particle quads. Red adds one per fragment, green adds
        // one for alpha >= 4%. No depth rejection, AA, color mapping or grid in this pass.
        sealed class LayerCounter : IDisposable
        {
            const int Side=256;
            readonly Material mat=new Material(Load<Shader>("Assets/Editor/Art/DE_Layers.shader"));
            readonly RenderTexture target=RenderTexture.GetTemporary(Side,Side,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);
            readonly Texture2D buffer=new Texture2D(Side,Side,TextureFormat.RGBAFloat,false,true);
            readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
            readonly CommandBuffer commands=new CommandBuffer{name="Signal overdraw"};
            public void Count(Camera cam,GameObject[] draws,EffectResult report)
            {
                commands.Clear();commands.SetRenderTarget(target);
                commands.ClearRenderTarget(true,true,Color.clear);
                commands.SetViewProjectionMatrices(cam.worldToCameraMatrix,GL.GetGPUProjectionMatrix(cam.projectionMatrix,true));
                foreach(var item in draws)
                {
                    if(!item.activeSelf)continue;
                    var mesh=item.GetComponent<MeshFilter>().sharedMesh;
                    var material=item.GetComponent<MeshRenderer>().sharedMaterial;
                    block.SetTexture("_BaseMap",material.GetTexture("_BaseMap"));
                    commands.DrawMesh(mesh,item.transform.localToWorldMatrix,mat,0,0,block);
                }
                Graphics.ExecuteCommandBuffer(commands);
                var prior=RenderTexture.active;
                RenderTexture.active=target;buffer.ReadPixels(new Rect(0,0,Side,Side),0,0,false);
                RenderTexture.active=prior;
                var data=buffer.GetRawTextureData<float>();
                float count=0,peak=0,visible=0;int covered=0;
                for(int j=0;j<data.Length;j+=4)
                {
                    if(data[j]<.5f)continue;
                    count+=data[j];covered++;
                    peak=Mathf.Max(peak,data[j]);visible=Mathf.Max(visible,data[j+1]);
                }
                report.peakScreenLayers=Mathf.Max(report.peakScreenLayers,count/(Side*Side));
                if(covered>0)report.peakCoveredLayers=Mathf.Max(report.peakCoveredLayers,count/covered);
                report.peakOverdraw=Math.Max(report.peakOverdraw,Mathf.RoundToInt(peak));
                report.peakVisibleLayers=Math.Max(report.peakVisibleLayers,Mathf.RoundToInt(visible));
                report.samples++;
            }
            public void Dispose()
            {
                RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(buffer);
                Object.DestroyImmediate(mat);commands.Release();
            }
        }
        static EffectResult SampleEffect(Preview x,Review r,LayerCounter meter,GameObject grid)
        {
            var temp=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(x.Asset));
            var result=new EffectResult{god=x.god,slot=x.slot,ability=x.ability,shape=x.shape,meters=x.meters,warning=x.warning};
            var ps=temp.GetComponentsInChildren<ParticleSystem>();
            Require(ps.Length>=4 && temp.GetComponentsInChildren<SkinnedMeshRenderer>().Length==0,x.ID+" standalone");
            var copies=new GameObject[ps.Length];
            var meshes=new Mesh[ps.Length];
            var directory=$"art/renders/VFX/{x.realm}/{x.god}";
            try
            {
                for(int j=0;j<ps.Length;j++)
                {
                    result.cap+=ps[j].main.maxParticles;
                    var copy=copies[j]=new GameObject(ps[j].name,typeof(MeshFilter),typeof(MeshRenderer));
                    meshes[j]=new Mesh();
                    copy.GetComponent<MeshFilter>().sharedMesh=meshes[j];
                    var original=ps[j].GetComponent<ParticleSystemRenderer>();
                    Require(original.sharedMaterial.shader.isSupported,x.ID+" shader");
                    copy.GetComponent<MeshRenderer>().sharedMaterial=original.sharedMaterial;
                    Layer(copy);
                }
                r.Frame(Vector3.forward*(x.Distance/2),Quaternion.Euler(90,0,0),8);
                grid.transform.position=Vector3.forward*Mathf.Round(x.Distance/2);
                r.camera.backgroundColor=new Color(.047f,.064f,.113f);
                void Sample(float time,string phase)
                {
                    int live=0;
                    for(int j=0;j<ps.Length;j++)
                    {
                        var sys=ps[j];
                        sys.Simulate(time,false,true,true);
                        int n=sys.particleCount;
                        live+=n;
                        copies[j].SetActive(n>0);
                        if(n==0)continue;
                        var mesh=meshes[j];mesh.Clear();
                        sys.GetComponent<ParticleSystemRenderer>().BakeMesh(mesh,r.camera,
                            ParticleSystemBakeMeshOptions.BakeRotationAndScale|ParticleSystemBakeMeshOptions.BakePosition);
                        mesh.RecalculateBounds();
                        if((sys.name=="Reach" || sys.name=="Boundary") && phase=="Warning")
                        {
                            var v=mesh.vertices;
                            Require(v.Length==4,x.ID+" projection");
                            result.footprintM=x.Trace?mesh.bounds.size.z:.5f*Vector3.Distance(v[0],v[1]);
                        }
                    }
                    result.peakParticles=Math.Max(result.peakParticles,live);
                    meter.Count(r.camera,copies,result);
                    if(phase!=null)Capture(r.camera,512,512,$"{directory}/{x.slot}_{phase}.png");
                }
                for(int i=0;i<=(int)Mathf.Ceil((x.warning+.51f)*30);i++) Sample(i/30f,null);
                Sample(x.warning*.66f,"Warning");Sample(x.warning+.16f,"Impact");
                Require(result.peakParticles>0 && result.peakParticles<=result.cap && result.peakVisibleLayers>0,x.ID+" particles "+JsonUtility.ToJson(result));
                Require(Mathf.Abs(result.footprintM-x.meters)<.04f,x.ID+" footprint "+result.footprintM);
                File.WriteAllText(Output($"art/evidence/VFX/{x.ID}.json"),JsonUtility.ToJson(result,true)+"\n");
                Record($"{x.god} · {x.slot} · VFX","Grid and layers checked",$"{directory}/{x.slot}_Warning.png");
                return result;
            }
            finally
            {
                foreach(var copy in copies) if(copy) Object.DestroyImmediate(copy);
                foreach(var mesh in meshes) if(mesh) Object.DestroyImmediate(mesh);
                Object.DestroyImmediate(temp);
            }
        }
        public static string TestEffects(string only=null)
        {
            BatchReady();
            using(var review=new Review(false))
            using(var meter=new LayerCounter())
            {
                var line=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                line.SetColor("_BaseColor",new Color(.13f,.18f,.26f));
                var grid=Grid(line);
                try
                {
                    var results=Abilities(only).Select(x=>SampleEffect(x,review,meter,grid)).ToArray();
                    return $"{results.Length} effects · max {results.Max(r=>r.peakParticles)} particles · {results.Max(r=>r.peakOverdraw)} layers";
                }
                finally
                {
                    Object.DestroyImmediate(grid.GetComponent<MeshFilter>().sharedMesh);Object.DestroyImmediate(line);
                }
            }
        }
    }
}
