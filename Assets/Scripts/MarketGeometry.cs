using System;
using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
/// <summary>Reusable meshes for the original market kit. Coordinates are in metres.</summary>
public sealed class MarketGeometry : IDisposable {
 readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
 public Transform Arch(Transform parent,string name,Vector3 position,Quaternion rotation,float width,float rise,float thickness,float depth,int stones,Material material){
  string key=FormattableString.Invariant($"arch:{width}:{rise}:{thickness}:{depth}:{stones}");
  if(!meshes.TryGetValue(key,out var mesh)){
   var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
   for(int i=0;i<stones;i++){
    float a=Mathf.PI*(i+.022f)/stones,b=Mathf.PI*(i+.978f)/stones;
    Vector3 ia=Point(a,width,rise,-depth*.5f),ib=Point(b,width,rise,-depth*.5f);
    Vector3 oa=Point(a,width+thickness,rise+thickness,-depth*.5f),ob=Point(b,width+thickness,rise+thickness,-depth*.5f);
    var d=Vector3.forward*depth;
    Quad(v,uv,ix,ia,ib,ob,oa);
    Quad(v,uv,ix,ia+d,oa+d,ob+d,ib+d);
    Quad(v,uv,ix,ia,ia+d,ib+d,ib);
    Quad(v,uv,ix,oa,ob,ob+d,oa+d);
    Quad(v,uv,ix,ia,oa,oa+d,ia+d);
    Quad(v,uv,ix,ib,ib+d,ob+d,ob);
   }
   mesh=Build(key,v,uv,ix);meshes.Add(key,mesh);
  }
  return Instance(parent,name,position,rotation,mesh,material);
 }
 static Vector3 Point(float a,float x,float y,float z)=>new Vector3(Mathf.Cos(a)*x,Mathf.Sin(a)*y,z);
 // Rings define (height, half width, half depth), bottom to top.
 public Transform Profile(Transform parent,string name,Vector3 position,string key,Vector3[] rings,Material material,int sides=20){
  key="profile:"+key+":"+sides;
  if(!meshes.TryGetValue(key,out var mesh)){
   var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
   for(int i=0;i<rings.Length;i++){
    for(int j=0;j<=sides;j++){
     float a=2*Mathf.PI*j/sides;var r=rings[i];
     v.Add(new Vector3(Mathf.Cos(a)*r.y,r.x,Mathf.Sin(a)*r.z));uv.Add(new Vector2(j/(float)sides,Mathf.InverseLerp(rings[0].x,rings[rings.Length-1].x,r.x)));
    }
   }
   for(int i=0;i<rings.Length-1;i++)for(int j=0;j<sides;j++){
    int k=i*(sides+1)+j,n=k+sides+1;
    ix.Add(k);ix.Add(n);ix.Add(n+1);ix.Add(k);ix.Add(n+1);ix.Add(k+1);
   }
   // End caps. Degenerate triangles at zero radius are harmless.
   int bottom=v.Count;v.Add(new Vector3(0,rings[0].x,0));uv.Add(new Vector2(.5f,.5f));
   int top=v.Count;v.Add(new Vector3(0,rings[rings.Length-1].x,0));uv.Add(new Vector2(.5f,.5f));
   int last=(rings.Length-1)*(sides+1);
   for(int j=0;j<sides;j++){ix.Add(bottom);ix.Add(j);ix.Add(j+1);ix.Add(top);ix.Add(last+j+1);ix.Add(last+j);}
   mesh=Build(key,v,uv,ix);meshes.Add(key,mesh);
  }
  return Instance(parent,name,position,Quaternion.identity,mesh,material);
 }
 static Mesh Build(string name,List<Vector3> v,List<Vector2> uv,List<int> ix){
  var m=new Mesh{name=name};m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(ix,0);m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
 }
 static void Quad(List<Vector3> v,List<Vector2> uv,List<int> ix,Vector3 a,Vector3 b,Vector3 c,Vector3 d){
  int start=v.Count;v.Add(a);v.Add(b);v.Add(c);v.Add(d);
  float u=Vector3.Distance(a,b),w=Vector3.Distance(a,d);uv.Add(Vector2.zero);uv.Add(new Vector2(u,0));uv.Add(new Vector2(u,w));uv.Add(new Vector2(0,w));
  ix.Add(start);ix.Add(start+1);ix.Add(start+2);ix.Add(start);ix.Add(start+2);ix.Add(start+3);
 }
 static Transform Instance(Transform parent,string name,Vector3 position,Quaternion rotation,Mesh mesh,Material mat){
  var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=position;o.transform.localRotation=rotation;
  o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;return o.transform;
 }
 public void Dispose(){foreach(var mesh in meshes.Values)if(mesh)UnityEngine.Object.Destroy(mesh);meshes.Clear();}
}
}
