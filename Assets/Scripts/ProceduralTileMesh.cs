using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace HaraRun {
/// <summary>Collapse generated, immutable scenery into one mesh per material.
/// Imported user prefabs are deliberately not merged.</summary>
public sealed class ProceduralTileMesh : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 sealed class Group { public readonly List<CombineInstance> parts=new List<CombineInstance>();public int vertices; }
 public static bool TryMerge(Transform root){
  var groups=new Dictionary<Material,Group>();
  var renderers=root.GetComponentsInChildren<MeshRenderer>(true);
  foreach(var renderer in renderers){
   var mf=renderer.GetComponent<MeshFilter>();if(!mf||!mf.sharedMesh||!renderer.sharedMaterial)return false;
   var mesh=mf.sharedMesh;if(!mesh.isReadable||mesh.subMeshCount!=1)return false;
   var mat=renderer.sharedMaterial;if(!groups.TryGetValue(mat,out var group)){group=new Group();groups.Add(mat,group);}
   group.parts.Add(new CombineInstance{mesh=mesh,subMeshIndex=0,transform=root.worldToLocalMatrix*mf.transform.localToWorldMatrix});group.vertices+=mesh.vertexCount;
  }
  if(groups.Count==0)return false;
  var owner=root.gameObject.AddComponent<ProceduralTileMesh>();
  var combinedRoot=new GameObject("Combined procedural meshes");combinedRoot.transform.SetParent(root,false);
  try{
   foreach(var pair in groups){
    var group=pair.Value;var mesh=new Mesh{name="Market "+pair.Key.name,indexFormat=group.vertices>65535?IndexFormat.UInt32:IndexFormat.UInt16};owner.owned.Add(mesh);
    mesh.CombineMeshes(group.parts.ToArray(),true,true,false);mesh.RecalculateBounds();
    var part=new GameObject("Material batch");part.transform.SetParent(combinedRoot.transform,false);
    part.AddComponent<MeshFilter>().sharedMesh=mesh;part.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
   }
   for(int i=root.childCount-1;i>=0;i--){
    var child=root.GetChild(i);if(child==combinedRoot.transform)continue;
    child.gameObject.SetActive(false);Destroy(child.gameObject);
   }
   return true;
  }catch(Exception e){
   Debug.LogWarning("Market batch fallback: "+e.Message);combinedRoot.SetActive(false);Destroy(combinedRoot);Destroy(owner);return false;
  }
 }
 void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);owned.Clear();}
}
}
