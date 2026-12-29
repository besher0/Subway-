using UnityEngine;
namespace HaraRun {
/// Independent, original sculpt parameters and greeting styles. Not measurements of actors.
public static class CastCharacterDetail {
 public struct Profile {
  public float jaw,cheek,chin,nose,brow,phase,nod,raise,outward,elbow,rate,wave;
  public int hand;
 }
 static Profile P(float jaw,float cheek,float chin,float nose,float brow,int hand,float raise,float outward,float elbow,float wave,float rate,float nod,float phase){
  return new Profile{jaw=jaw,cheek=cheek,chin=chin,nose=nose,brow=brow,hand=hand,raise=raise,outward=outward,elbow=elbow,wave=wave,rate=rate,nod=nod,phase=phase};
 }
 public static Profile For(string key){
  string id=key.StartsWith("Cast/")?key.Substring(5):key;
  switch(id){
   case "Motaz":return P(.009f,.003f,.003f,.004f,.001f,0,-74,14,-35,8,7,3,.2f);
   case "AbuShihab":return P(.014f,.006f,.004f,.002f,.003f,1,-67,18,-45,5,5,4,.6f);
   case "Issam":return P(-.009f,-.004f,-.003f,.001f,-.002f,0,-70,9,-32,11,7,3,1.0f);
   case "AbuJoudat":return P(.008f,.009f,-.002f,.006f,-.003f,0,-45,13,-50,4,6,5,1.4f);
   case "AbuBashir":return P(.003f,.009f,-.004f,.004f,0,1,-45,8,-49,6,5,5,1.8f);
   case "AbuHatem":return P(.007f,.008f,-.002f,.003f,-.001f,0,-53,13,-38,8,4,3,2.2f);
   case "AbuIssam":return P(-.003f,.002f,.002f,.006f,.002f,0,-52,7,-54,4,4,5,2.6f);
   case "AbuKhater":return P(-.010f,-.005f,.004f,.005f,.001f,1,-58,18,-43,6,5,3,3.0f);
   case "AbuAlNar":return P(.014f,.006f,.003f,.005f,-.002f,0,-72,20,-33,12,7,4,3.4f);
   case "AbuZafer":return P(.004f,.007f,-.003f,.002f,.002f,1,-49,12,-48,7,5,4,3.8f);
   case "UmmIssam":return P(-.006f,.003f,-.004f,-.002f,.001f,0,-41,8,-58,5,4,5,4.2f);
   case "Fawziya":return P(-.004f,.007f,-.003f,-.001f,.001f,1,-55,10,-47,7,5,5,4.6f);
   default:return P(0,0,0,0,0,0,-77,5,-30,13,8,0,0);
  }
 }
 static float Mask(float v,float center,float radius){float t=Mathf.Clamp01(1-Mathf.Abs(v-center)/radius);return t*t*(3-2*t);}
 static float HeadWeight(BoneWeight w,int h){
  return (w.boneIndex0==h?w.weight0:0)+(w.boneIndex1==h?w.weight1:0)+(w.boneIndex2==h?w.weight2:0)+(w.boneIndex3==h?w.weight3:0);
 }
 public static void Shape(Vector3[] points,BoneWeight[] weights,string[] names,Vector3[] heads,Profile p){
  int h=System.Array.IndexOf(names,"head");if(h<0)return;
  // Scale masks by the rest head elevation, then apply smooth local offsets in metres.
  Vector3 o=heads[h];float scale=Mathf.Clamp(o.y/1.63f,.8f,1.2f);
  for(int i=0;i<points.Length;i++){
   float weight=HeadWeight(weights[i],h);if(weight<.15f)continue;
   Vector3 v=points[i],q=(v-o)/scale;
   float x=Mathf.Abs(q.x),front=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.015f,.10f,q.z));
   float side=Mask(x,.073f,.052f)*front;
   float jaw=side*Mask(q.y,-.047f,.055f),cheek=side*Mask(q.y,.014f,.047f);
   float chin=Mask(x,0,.043f)*Mask(q.y,-.078f,.033f)*front;
   float nose=Mask(x,0,.027f)*Mask(q.y,.005f,.041f)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.13f,q.z));
   float brow=Mask(x,.035f,.034f)*Mask(q.y,.057f,.023f)*front;
   v.x+=Mathf.Sign(q.x)*(p.jaw*jaw+p.cheek*cheek)*weight*scale;
   v.y+=(p.chin*chin+p.brow*brow)*weight*scale;
   v.z+=(p.nose*nose+p.cheek*.25f*cheek)*weight*scale;
   points[i]=v;
  }
 }
}
}
