using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;
namespace HaraRun {
/// Four shared, authored Blender meshes. No per-coin colliders, textures or material instances.
public sealed class MarketLoot : IDisposable {
 readonly Mesh[] meshes=new Mesh[4];
 readonly Material[][] finishes=new Material[4][];
 static readonly string[] Names={"ليرة القلعة","مغناطيس","مضاعفة النقاط","صرة ليرات"};
 static Vector3 ReadVector(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
 public MarketLoot(){
  var asset=Resources.Load<TextAsset>("Art/MarketLoot");
  if(!asset)throw new FileNotFoundException("Missing Resources/Art/MarketLoot.bytes");
  var shader=Shader.Find("Standard");
  if(!shader)shader=Shader.Find("Universal Render Pipeline/Lit");
  using(var input=new MemoryStream(asset.bytes))
  using(var gzip=new GZipStream(input,CompressionMode.Decompress))
  using(var r=new BinaryReader(gzip)){
   if(r.ReadUInt32()!=0x31505248u)throw new InvalidDataException("Market loot version");
   for(int k=0;k<4;k++){
    int n=r.ReadInt32(),parts=r.ReadInt32();
    if(n<3||n>65535||parts<1||parts>12)throw new InvalidDataException("Pickup mesh size");
    var v=new Vector3[n];var normals=new Vector3[n];
    for(int j=0;j<n;j++){v[j]=ReadVector(r);normals[j]=ReadVector(r);}
    var mesh=meshes[k]=new Mesh{name=Names[k],vertices=v,normals=normals,subMeshCount=parts};
    finishes[k]=new Material[parts];
    for(int p=0;p<parts;p++){
     var rgb=ReadVector(r);var color=new Color(rgb.x,rgb.y,rgb.z);
     float metal=r.ReadSingle(),smooth=r.ReadSingle();
     var mat=finishes[k][p]=new Material(shader){color=color,enableInstancing=true};
     mat.SetFloat("_Metallic",metal*.72f);
     mat.SetFloat(mat.HasProperty("_Glossiness")?"_Glossiness":"_Smoothness",smooth);
     mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color*(k==0?.24f:.17f));
     int count=r.ReadInt32();
     if(count<=0||count>180000||count%3!=0)throw new InvalidDataException("Pickup faces");
     int[] triangles=new int[count];
     for(int j=0;j<count;j++){triangles[j]=r.ReadUInt16();if(triangles[j]>=n)throw new InvalidDataException("Pickup index");}
     mesh.SetTriangles(triangles,p,false);
    }
    mesh.RecalculateBounds();
   }
  }
 }
 public Transform Spawn(Transform parent,int kind,Vector3 position){
  var o=new GameObject(Names[kind]);var t=o.transform;t.SetParent(parent,false);t.localPosition=position;
  o.AddComponent<MeshFilter>().sharedMesh=meshes[kind];
  var mr=o.AddComponent<MeshRenderer>();mr.sharedMaterials=finishes[kind];
  mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  return t;
 }
 public void Dispose(){
  foreach(var mesh in meshes)if(mesh)UnityEngine.Object.Destroy(mesh);
  foreach(var set in finishes)if(set!=null)foreach(var m in set)if(m)UnityEngine.Object.Destroy(m);
 }
}
}
