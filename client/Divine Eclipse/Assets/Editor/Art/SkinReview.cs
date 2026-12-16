using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        // Temporary numeric input to the Blender BVH test. The evidence is the compact JSON report.
        sealed class SkinReview : IDisposable
        {
            readonly SkinnedMeshRenderer skin;
            readonly Mesh mesh;
            readonly BinaryWriter writer;
            readonly List<Vector3> vertices;
            readonly float[] sample;
            readonly byte[] bytes;
            public SkinReview(string god,SkinnedMeshRenderer renderer)
            {
                skin=renderer;
                var source=skin.sharedMesh;
                var bones=skin.bones;
                var weights=source.boneWeights;
                var indices=source.triangles;
                writer=new BinaryWriter(File.Create(Output($"art/.scratch/{god}-skin.bin")));
                writer.Write(source.vertexCount);
                writer.Write(indices.Length);
                foreach(int i in indices)writer.Write(i);
                foreach(var w in weights)
                {
                    var bone=bones[w.boneIndex0].name;
                    if(bone=="Hips" || bone=="Spine" || bone=="Chest" || bone=="UpperChest" || bone=="Neck") bone="Body";
                    writer.Write(bone);
                }
                mesh=new Mesh();
                vertices=new List<Vector3>(source.vertexCount);
                sample=new float[source.vertexCount*3];
                bytes=new byte[sample.Length*4];
            }
            public void WritePose()
            {
                skin.BakeMesh(mesh);
                mesh.GetVertices(vertices);
                Matrix4x4 m=skin.transform.localToWorldMatrix;
                for(int i=0;i<vertices.Count;i++)
                {
                    var v=m.MultiplyPoint3x4(vertices[i]);
                    sample[i*3]=v.x;
                    sample[i*3+1]=v.y;
                    sample[i*3+2]=v.z;
                }
                Buffer.BlockCopy(sample,0,bytes,0,bytes.Length);
                writer.Write(bytes);
            }
            public void Dispose()
            {
                writer.Dispose();Object.DestroyImmediate(mesh);
            }
        }
    }
}
