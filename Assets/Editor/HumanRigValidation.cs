using UnityEditor;
using UnityEngine;
namespace HaraRun {
public static class HumanRigValidation {
 [MenuItem("Hara Run/Validate 3D Characters")]
 public static void Validate(){
  for(int i=0;i<3;i++){
   var go=new GameObject("Validate character "+i);
   try{
    if(HumanRig.TryCreate(go.transform,i)==null)throw new System.Exception("Missing character "+i);
    var mesh=go.GetComponentInChildren<SkinnedMeshRenderer>();
    if(!mesh||!mesh.sharedMesh||mesh.bones.Length!=24)throw new System.Exception("Invalid character rig "+i);
    Debug.Log("Character "+i+": "+mesh.sharedMesh.vertexCount+" vertices / "+mesh.bones.Length+" bones");
   }finally{Object.DestroyImmediate(go);}
  }
  Debug.Log("All three skinned character resources loaded.");
 }
}
}
