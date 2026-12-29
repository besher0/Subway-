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
  public readonly Vector3[] soles=new Vector3[8];
  public string[] names;public int[] parents;public Vector3[] heads;public Mesh mesh;public Material[] materials;public CastCharacterDetail.Profile profile;
 }
 static readonly Dictionary<string,Model> cache=new Dictionary<string,Model>();
 static CharacterSurfaces surfaces;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
 static void ResetCache(){cache.Clear();surfaces=null;}
 readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
 readonly Vector3 pelvisRest;
 readonly Transform rigRoot;
 readonly Transform[] ankles=new Transform[2];
 readonly Vector3[] soles;
 readonly SkinnedMeshRenderer skin;
 float smileWeight,runTime;
 public void Expression(float blink,float jaw,float smile){
  if(skin.sharedMesh.blendShapeCount<3)return;
  skin.SetBlendShapeWeight(0,100*Mathf.Clamp01(blink));
  skin.SetBlendShapeWeight(1,100*Mathf.Clamp01(jaw));
  skin.SetBlendShapeWeight(2,100*Mathf.Clamp01(smile));
 }
 float pelvisOffset;readonly CastCharacterDetail.Profile profile;
 HumanRig(Model model,Transform parent){
  profile=model.profile;
  var bones=new Transform[model.names.Length];
  for(int i=0;i<bones.Length;i++){
   var bone=new GameObject(model.names[i]).transform;int p=model.parents[i];bone.SetParent(p<0?parent:bones[p],false);
   bone.localPosition=p<0?model.heads[i]:model.heads[i]-model.heads[p];bones[i]=bone;joints.Add(model.names[i],bone);
  }
  rigRoot=parent;
  pelvisRest=joints["root"].localPosition;
  soles=model.soles;
  ankles[0]=joints["foot.L"];ankles[1]=joints["foot.R"];
  skin=new GameObject("Skinned human").AddComponent<SkinnedMeshRenderer>();skin.transform.SetParent(parent,false);
  skin.sharedMesh=model.mesh;skin.sharedMaterials=model.materials;skin.bones=bones;skin.rootBone=bones[0];skin.localBounds=new Bounds(new Vector3(0,.35f,0),new Vector3(2.6f,3.2f,2.6f));skin.quality=SkinQuality.Bone4;
  Idle(0,false,1);
 }
 public static HumanRig TryCreate(Transform parent,int variant,string castId=null){
  variant=Mathf.Clamp(variant,0,2);
  string key="Runner"+variant;
  if(!string.IsNullOrEmpty(castId)&&Resources.Load<TextAsset>("Characters/Cast/"+castId))key="Cast/"+castId;
  if(!cache.TryGetValue(key,out var data)||!data.mesh){
   var bytes=Resources.Load<TextAsset>("Characters/"+key);if(!bytes)return null;
   try{data=Read(bytes.bytes,key);cache[key]=data;}catch(Exception ex){Debug.LogError("Unable to load human model "+key+": "+ex.Message);return null;}
  }
  return new HumanRig(data,parent);
 }
 static Vector3 Vec(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
 static int Count(BinaryReader r,int min,int max){int n=r.ReadInt32();if(n<min||n>max)throw new InvalidDataException("Invalid count");return n;}
 static Model Read(byte[] data,string variant){
  using(var memory=new MemoryStream(data))using(var gz=new GZipStream(memory,CompressionMode.Decompress))using(var r=new BinaryReader(gz)){
   if(r.ReadByte()!=72||r.ReadByte()!=82||r.ReadByte()!=71||r.ReadByte()!=49)throw new InvalidDataException("Invalid rig version");
   int count=Count(r,1,128);var m=new Model{names=new string[count],parents=new int[count],heads=new Vector3[count]};var binds=new Matrix4x4[count];
   for(int i=0;i<count;i++){int len=r.ReadByte();m.names[i]=System.Text.Encoding.UTF8.GetString(r.ReadBytes(len));int p=r.ReadInt32();if(p>=i||p< -1)throw new InvalidDataException("Invalid bone parent");m.parents[i]=p;m.heads[i]=Vec(r);binds[i]=Matrix4x4.Translate(-m.heads[i]);}
   int vertices=Count(r,3,65000);var points=new Vector3[vertices];var weights=new BoneWeight[vertices];
   for(int i=0;i<vertices;i++){points[i]=Vec(r);var b=new BoneWeight{boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),boneIndex2=r.ReadByte(),boneIndex3=r.ReadByte(),weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};if(b.boneIndex0>=count||b.boneIndex1>=count||b.boneIndex2>=count||b.boneIndex3>=count)throw new InvalidDataException("Invalid skin index");weights[i]=b;}
   m.profile=CastCharacterDetail.For(variant);
   CastCharacterDetail.Shape(points,weights,m.names,m.heads,m.profile);
   int submeshes=Count(r,1,16);var mesh=new Mesh{name="Aleppo human "+variant};mesh.vertices=points;mesh.bindposes=binds;mesh.boneWeights=weights;mesh.subMeshCount=submeshes;
   m.materials=new Material[submeshes];var shader=Shader.Find("Standard");if(!shader)shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)throw new InvalidOperationException("Character shader unavailable");
   for(int i=0;i<submeshes;i++){var rgb=Vec(r);var material=new Material(shader){name="Human "+variant+" fabric "+i,color=new Color(rgb.x,rgb.y,rgb.z)};if(material.HasProperty("_Glossiness"))material.SetFloat("_Glossiness",i==7||i==8?.4f:i==9?.56f:i>=10||i==5?.28f:.11f);if(i==9&&material.HasProperty("_Metallic"))material.SetFloat("_Metallic",.48f);
    if(surfaces==null)surfaces=new CharacterSurfaces();surfaces.Apply(material,i);m.materials[i]=material;
    int n=Count(r,0,300000);if(n%3!=0)throw new InvalidDataException("Invalid triangles");var indices=new int[n];for(int j=0;j<n;j++){int k=r.ReadUInt16();if(k>=vertices)throw new InvalidDataException("Invalid mesh index");indices[j]=k;}mesh.SetTriangles(indices,i,false);
   }
   // Stable rest-space UVs follow the skinned vertices; use a low-contrast detail map to avoid conspicuous projection seams.
   var uv=new Vector2[vertices];for(int i=0;i<vertices;i++){var p=points[i];uv[i]=new Vector2((p.x*.79f+p.z*.61f)*4f,p.y*4f+(p.x*.18f-p.z*.23f)*4f);}
   mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();FaceMotion.Build(mesh,points,m.heads[Array.IndexOf(m.names,"head")]);
   // Measure both boots in bind space. Retain four support points per foot for pitch and roll.
   for(int side=0;side<2;side++){
    var ankle=m.heads[Array.IndexOf(m.names,side==0?"foot.L":"foot.R")];
    for(int k=0;k<4;k++){
     Vector3 direction=new Vector3((k&1)==0?-.32f:.32f,-1,(k&2)==0?-.6f:.6f);
     float best=float.NegativeInfinity;
     foreach(var p in points){
      if(p.y>.018f||p.x*ankle.x<=0)continue;
      float score=Vector3.Dot(p-ankle,direction);
      if(score>best){best=score;m.soles[side*4+k]=p-ankle;}
     }
     if(float.IsNegativeInfinity(best))m.soles[side*4+k]=new Vector3(0,-ankle.y,(k&2)==0?-.08f:.22f);
    }
   }
   m.mesh=mesh;return m;
  }
 }
 void Rotate(string name,float x,float y,float z,float blend){if(joints.TryGetValue(name,out var b))b.localRotation=Quaternion.Slerp(b.localRotation,Quaternion.Euler(x,y,z),blend);}
 void Height(float offset,float blend){
  pelvisOffset=Mathf.Lerp(pelvisOffset,offset,blend);
  joints["root"].localPosition=pelvisRest+Vector3.up*pelvisOffset;
 }
 // Use the boot's heel and toe, independent of the previous frame's correction.
 void GroundFeet(float air,float lift){
  float lowest=float.PositiveInfinity;
  for(int i=0;i<soles.Length;i++){
   Vector3 p=rigRoot.InverseTransformPoint(ankles[i/4].TransformPoint(soles[i]));
   lowest=Mathf.Min(lowest,p.y);
  }
  float offset=Mathf.Clamp(lift-lowest,-.23f,.23f);
  joints["root"].localPosition+=Vector3.up*offset*(1-Mathf.SmoothStep(0,1,air*5));
 }
 public void Idle(float time,bool greeting,float dt,float jaw=0){
  smileWeight=Mathf.Lerp(smileWeight,greeting?.85f:0,1-Mathf.Exp(-7*dt));
  Expression(FaceMotion.Blink(time,profile.phase),jaw,smileWeight);
  float w=1-Mathf.Exp(-16*Mathf.Max(0,dt));
  Height(Mathf.Sin(time*1.6f)*.006f,w);Rotate("root",0,0,0,w);Rotate("spine03",0,Mathf.Sin(time*.8f)*2,0,w);Rotate("spine01",0,0,0,w);Rotate("head",profile.nod*Mathf.Sin(time*2.1f)*(greeting?1:.2f),Mathf.Sin(time*1.1f+profile.phase)*5,0,w);
  for(int i=0;i<2;i++){int side=i==0?1:-1;string s=i==0?".L":".R";bool wave=greeting&&i==profile.hand;
   Rotate("upperarm01"+s,wave?profile.raise:-5,0,wave?-side*profile.outward:-side*28,w);
   Rotate("lowerarm01"+s,wave?profile.elbow+Mathf.Sin(time*profile.rate)*profile.wave:16,0,side*7,w);
   Rotate("upperleg01"+s,-2,0,-side*7,w);Rotate("lowerleg01"+s,4,0,0,w);Rotate("foot"+s,-2,0,0,w);
  }
  GroundFeet(0,0);
 }
 // Cadence is in steps per second. Limbs blend through takeoff, apex, landing and recovery.
 public void Pose(float phase,float duck,float air,float landing,float dt,float jumpPhase=-1){
  runTime+=dt;
  Expression(FaceMotion.Blink(runTime,profile.phase),.09f+.07f*Mathf.Sin(phase),0);
  float w=1-Mathf.Exp(-Mathf.Lerp(26f,38f,duck)*Mathf.Max(0,dt));
  float tuck=Mathf.SmoothStep(0,1,air);
  float launch=jumpPhase>=0?Mathf.Sin(Mathf.PI*Mathf.Clamp01(jumpPhase/.50f)):0;
  float reach=jumpPhase>=.5f?Mathf.Sin(Mathf.PI*Mathf.Clamp01((jumpPhase-.5f)/.5f)):0;
  // Shape takeoff and descent independently, even at the same height.
  tuck=Mathf.Clamp01(tuck+.18f*launch-.24f*reach);
  // Preserve the tucked silhouette until the landing, even during a fast drop.
  float flight=jumpPhase<0?0:Mathf.SmoothStep(0,1,Mathf.Min(jumpPhase/.17f,(1-jumpPhase)/.19f));
  tuck=Mathf.Max(tuck,.74f*flight);
  float run=(1-duck)*(1-tuck);
  float swing=Mathf.Sin(phase), bounce=Mathf.Abs(swing);
  float compress=landing*run;
  Height((-.052f+.052f*bounce)*run-.052f*tuck-.56f*duck-.075f*compress,w);
  Rotate("root",3*run-9*duck,4*swing*run+12*duck,-6*duck,w);
  Rotate("spine03",7+8*tuck+34*duck+9*compress+8*launch-6*reach,-9*swing*run-18*duck,2*swing*run+4*duck,w);
  Rotate("spine01",10*duck,0,0,w);
  Rotate("head",-6-22*duck-6*tuck,4*swing*run,0,w);
  for(int i=0;i<2;i++){
   int side=i==0?1:-1;string s=i==0?".L":".R";
   float v=side*swing;
   float cycle=side*Mathf.Cos(phase);
   float recovery=Mathf.SmoothStep(0,1,Mathf.Max(0,cycle));
   float stance=Mathf.SmoothStep(0,1,Mathf.Max(0,-cycle));
   float knee=run*(8+72*recovery+12*Mathf.Max(0,-v))+tuck*(i==0?67:82)+duck*(i==0?14:118)+26*compress+10*launch-14*reach;
   float leg=run*(-36*v-10)+tuck*(i==0?-62:-18)+duck*(i==0?-66:-74)-13*compress-6*launch+9*reach;
   Rotate("upperleg01"+s,leg,0,-side*6,w);
   Rotate("lowerleg01"+s,knee,0,0,w);
   Rotate("foot"+s,(18*stance-22*recovery)*run-15*tuck+duck*(i==0?47:-24),0,0,w);
   Rotate("upperarm01"+s,run*(v*35+5)+tuck*(i==0?19:-51) +duck*(i==0?-57:15)-10*launch+10*reach,0,-side*(29-12*duck),w);
   Rotate("lowerarm01"+s,run*(-72+v*16)-42*tuck+duck*(i==0?-38:-14),0,side*3,w);
  }
  GroundFeet(air,.018f*run*bounce*bounce);
 }
}
}
