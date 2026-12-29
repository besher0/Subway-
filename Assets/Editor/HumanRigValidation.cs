using UnityEditor;
using UnityEngine;
namespace HaraRun {
public static class HumanRigValidation {
 [MenuItem("Hara Run/Validate 3D Characters")]
 public static void Validate(){
  for(int i=0;i<3;i++){
   var go=new GameObject("Validate character "+i);
   try{
    var rig=HumanRig.TryCreate(go.transform,i);
    if(rig==null)throw new System.Exception("Missing character "+i);
    var mesh=go.GetComponentInChildren<SkinnedMeshRenderer>();
    if(!mesh||!mesh.sharedMesh||mesh.bones.Length!=24)throw new System.Exception("Invalid character rig "+i);
    if(!Resources.Load<Texture2D>("Art/Characters/Runner"+i))throw new System.Exception("Missing portrait "+i);
    var baked=new Mesh();
    try{
     for(int frame=0;frame<24;frame++){
      float turn=frame*Mathf.PI/6;
      rig.Pose(turn,frame>=16&&frame<22?1:0,frame>=12&&frame<16?1:0,frame==22?1:0,.08f);
      mesh.BakeMesh(baked);
      if(baked.vertexCount!=mesh.sharedMesh.vertexCount)throw new System.Exception("Missing vertices");
      foreach(var p in baked.vertices)if(!(p.sqrMagnitude<16f))throw new System.Exception("Invalid deformation at frame "+frame);
     }
    }finally{Object.DestroyImmediate(baked);}
    Debug.Log("Character "+i+": "+mesh.sharedMesh.vertexCount+" vertices / "+mesh.bones.Length+" bones");
   }finally{Object.DestroyImmediate(go);}
  }
  Debug.Log("All three skinned character resources loaded.");
 }
}
}
