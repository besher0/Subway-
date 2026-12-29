using UnityEngine;
namespace HaraRun {
/// Generates a small, one-off menu thumbnail of the exact provisional mesh.
public static class CastPortraitRenderer {
 const int Layer=31,Size=384;
 static void SetLayer(Transform root){root.gameObject.layer=Layer;foreach(Transform child in root)SetLayer(child);}
 public static Texture2D Render(string id,int index){
  GameObject stage=null;RenderTexture rt=null;Texture2D image=null;var old=RenderTexture.active;bool fog=RenderSettings.fog;
  try{
   stage=new GameObject("Portrait capture "+id);stage.transform.position=new Vector3(0,1000,0);
   var subject=new GameObject("Subject").transform;subject.SetParent(stage.transform,false);
   var rig=HumanRig.TryCreate(subject,index,id);if(rig==null)return null;
   rig.Idle(0,false,1);var skin=subject.GetComponentInChildren<SkinnedMeshRenderer>();if(!skin)return null;
   skin.updateWhenOffscreen=true;
   SetLayer(subject);
   var cameraGo=new GameObject("Portrait camera");cameraGo.transform.SetParent(stage.transform,false);var camera=cameraGo.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<Layer;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.16f,.12f,.09f);camera.fieldOfView=33;camera.nearClipPlane=.03f;camera.farClipPlane=6;camera.allowHDR=false;camera.allowMSAA=false;camera.useOcclusionCulling=false;
   float height=skin.sharedMesh.bounds.size.y;
   Vector3 target=stage.transform.position+new Vector3(0,height*.81f,.05f);
   camera.transform.position=target+new Vector3(.12f,.03f,height*.94f);camera.transform.LookAt(target);
   AddLight(stage.transform,"Portrait key",new Vector3(28,145,0),1.45f,new Color(1,.91f,.79f));
   AddLight(stage.transform,"Portrait fill",new Vector3(15,-140,0),.7f,new Color(.79f,.87f,1));
   rt=RenderTexture.GetTemporary(Size,Size,24,RenderTextureFormat.ARGB32);camera.targetTexture=rt;
   RenderSettings.fog=false;camera.Render();RenderTexture.active=rt;
   image=new Texture2D(Size,Size,TextureFormat.RGB24,false){name="Runtime portrait "+id};
   image.ReadPixels(new Rect(0,0,Size,Size),0,0);image.Apply(false,true);camera.targetTexture=null;return image;
  }catch(System.Exception ex){if(image)Object.Destroy(image);Debug.LogWarning("Portrait capture "+id+": "+ex.Message);return null;}
  finally{RenderSettings.fog=fog;RenderTexture.active=old;if(rt)RenderTexture.ReleaseTemporary(rt);if(stage){stage.SetActive(false);Object.Destroy(stage);}}
 }
 static void AddLight(Transform parent,string name,Vector3 angle,float intensity,Color color){
  var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.rotation=Quaternion.Euler(angle);
  var light=go.AddComponent<Light>();light.type=LightType.Directional;light.cullingMask=1<<Layer;light.intensity=intensity;light.color=color;light.shadows=LightShadows.None;
 }
}
}
