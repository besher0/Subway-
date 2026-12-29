using UnityEditor;
using UnityEngine;
namespace HaraRun {
public static class HumanRigValidation {
 [MenuItem("Hara Run/Validate 3D Characters")]
 public static void Validate(){
  for(int i=0;i<12;i++){
   string id=i<3?HaraCast.PlayerId(i):i==3?HaraCast.ChaserId:HaraCast.ResidentId(i-4);
   if(!Resources.Load<TextAsset>("Characters/Cast/"+id))throw new System.Exception("Missing dedicated model "+id);
   var go=new GameObject("Validate character "+i);
   try{
    var rig=HumanRig.TryCreate(go.transform,i,id);
    if(rig==null)throw new System.Exception("Missing character "+i);
    var mesh=go.GetComponentInChildren<SkinnedMeshRenderer>();
    if(!mesh||!mesh.sharedMesh||mesh.bones.Length!=24)throw new System.Exception("Invalid character rig "+i);
    if(i<3&&!Resources.Load<Texture2D>("Art/Characters/Runner"+i))throw new System.Exception("Missing portrait "+i);
    if(mesh.sharedMesh.uv.Length!=mesh.sharedMesh.vertexCount||mesh.sharedMesh.tangents.Length!=mesh.sharedMesh.vertexCount)throw new System.Exception("Missing character surface coordinates "+i);
    var baked=new Mesh();
    try{
     rig.Expression(0,0,0);
     mesh.BakeMesh(baked);
     var rest=baked.vertices;
     foreach(string shape in new[]{"Blink","JawOpen","Smile"}){
      int index=mesh.sharedMesh.GetBlendShapeIndex(shape);
      if(index<0)throw new System.Exception(id+" missing "+shape);
      mesh.SetBlendShapeWeight(index,100);
      mesh.BakeMesh(baked);
      var posed=baked.vertices;
      int count=0;
      for(int k=0;k<rest.Length;k++){
       float delta=Vector3.Distance(rest[k],posed[k]);
       if(!(delta<.03f))throw new System.Exception(id+" excessive "+shape);
       if(delta>.0001f)count++;
      }
      if(count<12)throw new System.Exception(id+" inactive "+shape);
      mesh.SetBlendShapeWeight(index,0);
     }
     if(i<4){
      rig.Pose(0,1,0,0,1);
      mesh.BakeMesh(baked);
      baked.RecalculateBounds();
      if(baked.bounds.max.y>1.365f||Mathf.Abs(baked.bounds.min.y)>.045f)
       throw new System.Exception(id+" slide outside street clearance "+baked.bounds);
     }
     for(int frame=0;frame<32;frame++){
      float turn=frame*Mathf.PI/6;
      float jump=frame>=12&&frame<20?(frame-12)/7f:-1;
      if(i<4)rig.Pose(turn,frame>=23&&frame<29?1:0,jump>=0?4*jump*(1-jump):0,frame==20||frame==29?1:0,.08f,jump);
      else rig.Idle(frame*.08f,frame>=12&&frame<24,.08f);
      mesh.BakeMesh(baked);
      if(baked.vertexCount!=mesh.sharedMesh.vertexCount)throw new System.Exception("Missing vertices");
      foreach(var p in baked.vertices)if(!(p.sqrMagnitude<16f))throw new System.Exception("Invalid deformation at frame "+frame);
     }
    }finally{Object.DestroyImmediate(baked);}
    Debug.Log("Character "+i+": "+mesh.sharedMesh.vertexCount+" vertices / "+mesh.bones.Length+" bones");
   }finally{Object.DestroyImmediate(go);}
  }
  Debug.Log("All twelve dedicated cast character resources loaded.");
 }
}
}
