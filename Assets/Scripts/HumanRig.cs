using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
namespace HaraRun {
/// <summary>Original clothed meshes from CC0 MakeHuman anatomy, with 24 weighted joints.
/// The small compressed assets are loaded once; residents share mesh/material data.</summary>
public sealed class HumanRig {
 sealed class Model {
  public string[] names;public int[] parents;public Vector3[] heads;public Mesh mesh;public Material[] materials;
 }
 static readonly Dictionary<int,Model> cache=new Dictionary<int,Model>();
 readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
 readonly Vector3 pelvisRest;
 HumanRig(Model model,Transform parent){
  var bones=new Transform[model.names.Length];
  for(int i=0;i<bones.Length;i++){
   var bone=new GameObject(model.names[i]).transform;int p=model.parents[i];bone.SetParent(p<0?parent:bones[p],false);
   bone.localPosition=p<0?model.heads[i]:model.heads[i]-model.heads[p];bones[i]=bone;joints.Add(model.names[i],bone);
  }
  pelvisRest=joints["root"].localPosition;
  var skin=new GameObject("Skinned human").AddComponent<SkinnedMeshRenderer>();skin.transform.SetParent(parent,false);
  skin.sharedMesh=model.mesh;skin.sharedMaterials=model.materials;skin.bones=bones;skin.rootBone=bones[0];skin.localBounds=new Bounds(new Vector3(0,.35f,0),new Vector3(2.6f,3.2f,2.6f));skin.quality=SkinQuality.Bone4;
  Idle(0,false,1);
 }
 public static HumanRig TryCreate(Transform parent,int variant){
  variant=Mathf.Clamp(variant,0,2);
  if(!cache.TryGetValue(variant,out var data)||!data.mesh){
   var bytes=Resources.Load<TextAsset>("Characters/Runner"+variant);if(!bytes)return null;
   try{data=Read(bytes.bytes,variant);cache[variant]=data;}catch(Exception ex){Debug.LogError("Unable to load human model "+variant+": "+ex.Message);return null;}
  }
  return new HumanRig(data,parent);
 }
 static Vector3 Vec(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
 static int Count(BinaryReader r,int min,int max){int n=r.ReadInt32();if(n<min||n>max)throw new InvalidDataException("Invalid count");return n;}
 static Model Read(byte[] data,int variant){
  using(var memory=new MemoryStream(data))using(var gz=new GZipStream(memory,CompressionMode.Decompress))using(var r=new BinaryReader(gz)){
   if(r.ReadByte()!=72||r.ReadByte()!=82||r.ReadByte()!=71||r.ReadByte()!=49)throw new InvalidDataException("Invalid rig version");
   int count=Count(r,1,128);var m=new Model{names=new string[count],parents=new int[count],heads=new Vector3[count]};var binds=new Matrix4x4[count];
   for(int i=0;i<count;i++){int len=r.ReadByte();m.names[i]=System.Text.Encoding.UTF8.GetString(r.ReadBytes(len));int p=r.ReadInt32();if(p>=i||p< -1)throw new InvalidDataException("Invalid bone parent");m.parents[i]=p;m.heads[i]=Vec(r);binds[i]=Matrix4x4.Translate(-m.heads[i]);}
   int vertices=Count(r,3,65000);var points=new Vector3[vertices];var weights=new BoneWeight[vertices];
   for(int i=0;i<vertices;i++){points[i]=Vec(r);var b=new BoneWeight{boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),boneIndex2=r.ReadByte(),boneIndex3=r.ReadByte(),weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};if(b.boneIndex0>=count||b.boneIndex1>=count||b.boneIndex2>=count||b.boneIndex3>=count)throw new InvalidDataException("Invalid skin index");weights[i]=b;}
   int submeshes=Count(r,1,16);var mesh=new Mesh{name="Aleppo human "+variant};mesh.vertices=points;mesh.bindposes=binds;mesh.boneWeights=weights;mesh.subMeshCount=submeshes;
   m.materials=new Material[submeshes];var shader=Shader.Find("Standard");if(!shader)shader=Shader.Find("Universal Render Pipeline/Lit");
   for(int i=0;i<submeshes;i++){var rgb=Vec(r);var material=new Material(shader){name="Human "+variant+" fabric "+i,color=new Color(rgb.x,rgb.y,rgb.z)};if(material.HasProperty("_Glossiness"))material.SetFloat("_Glossiness",i==7?.32f:.10f);m.materials[i]=material;
    int n=Count(r,0,300000);if(n%3!=0)throw new InvalidDataException("Invalid triangles");var indices=new int[n];for(int j=0;j<n;j++){int k=r.ReadUInt16();if(k>=vertices)throw new InvalidDataException("Invalid mesh index");indices[j]=k;}mesh.SetTriangles(indices,i,false);
   }
   mesh.RecalculateNormals();mesh.RecalculateBounds();m.mesh=mesh;return m;
  }
 }
 void Rotate(string name,float x,float y,float z,float blend){if(joints.TryGetValue(name,out var b))b.localRotation=Quaternion.Slerp(b.localRotation,Quaternion.Euler(x,y,z),blend);}
 void Height(float offset,float blend){var p=joints["root"];p.localPosition=Vector3.Lerp(p.localPosition,pelvisRest+Vector3.up*offset,blend);}
 public void Idle(float time,bool greeting,float dt){
  float w=1-Mathf.Exp(-16*Mathf.Max(0,dt));
  Height(Mathf.Sin(time*1.6f)*.006f,w);Rotate("root",0,0,0,w);Rotate("spine03",0,Mathf.Sin(time*.8f)*2,0,w);Rotate("spine01",0,0,0,w);Rotate("head",0,Mathf.Sin(time*1.1f)*5,0,w);
  for(int i=0;i<2;i++){int side=i==0?1:-1;string s=i==0?".L":".R";bool wave=greeting&&i==0;
   Rotate("upperarm01"+s,wave?-77:-5,0,wave?-5:-side*28,w);
   Rotate("lowerarm01"+s,wave?-30+Mathf.Sin(time*8)*13:16,0,side*7,w);
   Rotate("upperleg01"+s,-2,0,-side*7,w);Rotate("lowerleg01"+s,4,0,0,w);Rotate("foot"+s,-2,0,0,w);
  }
 }
 public void Pose(float distance,bool slide,bool jump,float dt){
  float w=1-Mathf.Exp(-19*Mathf.Max(0,dt));float phase=distance*3.35f;
  Height(slide?-.43f:jump?-.09f:-.045f+Mathf.Abs(Mathf.Sin(phase))*.035f,w);
  Rotate("root",slide?-8:jump?4:5,0,0,w);
  Rotate("spine03",slide?32:jump?7:7,slide?0:Mathf.Sin(phase)*3,0,w);
  Rotate("spine01",slide?12:0,0,0,w);Rotate("head",slide?-24:-5,0,0,w);
  for(int i=0;i<2;i++){int side=i==0?1:-1;string s=i==0?".L":".R";float p=phase+i*Mathf.PI,v=Mathf.Sin(p);
   float leg=slide?(i==0?-65:-30):jump?(i==0?-39:-24):-v*39-4;
   float knee=slide?(i==0?25:99):jump?60:Mathf.Max(5,Mathf.Sin(p+.95f)*72);
   Rotate("upperleg01"+s,leg,0,-side*6,w);Rotate("lowerleg01"+s,knee,0,0,w);Rotate("foot"+s,slide?-7:jump?-15:-Mathf.Max(0,v)*16,0,0,w);
   Rotate("upperarm01"+s,slide?-33:jump?-37:v*28,0,-side*29,w);
   Rotate("lowerarm01"+s,slide?-10:jump?-38:-26+v*12,0,side*3,w);
  }
 }
}
}
