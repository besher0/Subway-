using UnityEngine;
namespace HaraRun {
/// Authored Wavefront meshes replace the procedural obstacle fallback when present.
public static class MarketModelAssets {
 static readonly string[] Names={"Crate","Barrel","Handcart","Canopy","HangingRug"};
 static readonly float[] Heights={1.10f,1.11f,1.02f,2.22f,2.08f};
 static readonly GameObject[] Prefabs=new GameObject[5];
 public static Transform Create(Transform parent,Vector3 position,CoursePlanner.Kind kind,SoukArt art){
  int i=(int)kind;if(i<0||i>=Names.Length)return null;
  if(!Prefabs[i])Prefabs[i]=Resources.Load<GameObject>("Models/Market/"+Names[i]);
  if(!Prefabs[i])return null;
  var root=new GameObject("Authored "+Names[i]).transform;root.SetParent(parent,false);root.localPosition=position;
  var model=Object.Instantiate(Prefabs[i],root).transform;model.localPosition=Vector3.zero;model.localRotation=Quaternion.identity;
  var renderers=model.GetComponentsInChildren<MeshRenderer>(true);if(renderers.Length==0){Object.Destroy(root.gameObject);return null;}
  var bounds=new Bounds();bool first=true;
  foreach(var renderer in renderers){
   var local=renderer.localBounds;var m=root.worldToLocalMatrix*renderer.transform.localToWorldMatrix;
   for(int j=0;j<8;j++){
    var p=m.MultiplyPoint3x4(local.center+Vector3.Scale(local.extents,new Vector3((j&1)==0?-1:1,(j&2)==0?-1:1,(j&4)==0?-1:1)));
    if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);
   }
   var materials=renderer.sharedMaterials;
   for(int j=0;j<materials.Length;j++){
    var name=materials[j]?materials[j].name.ToLowerInvariant():"";
    if(name.Contains("wood_dark"))materials[j]=art.Mat("crate trim",new Color(.23f,.13f,.06f));
    else if(name.Contains("cedar"))materials[j]=art.Mat("cedar",new Color(.49f,.31f,.18f));
    else if(name.Contains("iron"))materials[j]=art.Mat("iron",new Color(.15f,.15f,.13f));
    else if(name.Contains("clay"))materials[j]=art.Mat("terracotta",new Color(.60f,.34f,.20f));
    else if(name.Contains("linen"))materials[j]=art.Mat("canvas",new Color(.90f,.83f,.66f));
    else if(name.Contains("rug"))materials[j]=art.Mat("rug",new Color(.65f,.20f,.14f));
    else if(name.Contains("brass"))materials[j]=art.Mat("brass",new Color(.72f,.48f,.19f));
    else if(name.Contains("stone"))materials[j]=art.Mat("footing",new Color(.54f,.46f,.34f),true);
   }
   renderer.sharedMaterials=materials;
  }
  if(bounds.size.y<.001f){Object.Destroy(root.gameObject);return null;}
  // Uniformly correct importer scale and ground the base without distorting the authored mesh.
  float scale=Heights[i]/bounds.size.y;
  model.localScale*=scale;model.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)*scale;
  foreach(var collider in model.GetComponentsInChildren<Collider>(true))Object.Destroy(collider);
  return root;
 }
}
}
