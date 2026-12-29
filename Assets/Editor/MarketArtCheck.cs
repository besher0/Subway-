using UnityEditor;
using UnityEngine;
namespace HaraRun {
public static class MarketArtCheck {
 const string Menu="Hara Run/Check Obstacles and Pickups";
 [MenuItem(Menu,true)]
 static bool Ready()=>EditorApplication.isPlaying;
 [MenuItem(Menu)]
 public static void Check(){
  var root=new GameObject("Market validation");
  try{
   using(var art=new SoukArt())
   using(var loot=new MarketLoot()){
    foreach(CoursePlanner.Kind kind in System.Enum.GetValues(typeof(CoursePlanner.Kind))){
     var model=art.BuildObstacle(root.transform,Vector3.zero,kind);
     int contacts=0;float low=float.PositiveInfinity;
     foreach(var renderer in model.GetComponentsInChildren<MeshRenderer>()){
      float y=renderer.bounds.min.y;
      low=Mathf.Min(low,y);
      if(Mathf.Abs(y)<.003f)contacts++;
     }
     if(Mathf.Abs(low)>.003f||contacts<(CoursePlanner.IsOverhead(kind)?2:1))
      throw new System.Exception("Check ground contact: "+kind+" "+low);
    }
    for(int k=0;k<4;k++){
     var model=loot.Spawn(root.transform,k,Vector3.zero);
     var mesh=model.GetComponent<MeshFilter>().sharedMesh;
     if(mesh.vertexCount<100||mesh.bounds.size.y<.4f||mesh.bounds.size.y>.9f||mesh.subMeshCount<2)
      throw new System.Exception("Invalid pickup: "+k);
    }
    Debug.Log("Market check passed: 5 grounded obstacles and 4 detailed pickups.");
   }
  }finally{root.SetActive(false);Object.Destroy(root);}
 }
}
}
