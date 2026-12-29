using UnityEngine;

namespace HaraRun {
 // HRG1 skin, facial hair, sclera and iris share a rest space. Build once per cached model.
 public static class FaceMotion {
  static float Ramp(float a,float b,float x) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
  public static void Build(Mesh mesh,Vector3[] points,Vector3 head){
   if(mesh.subMeshCount<9)return;
   var part=new byte[points.Length];
   foreach(int slot in new[]{0,6,7,8})
    foreach(int index in mesh.GetTriangles(slot))part[index]=(byte)(slot+1);

   var blink=new Vector3[points.Length];
   var speak=new Vector3[points.Length];
   var smile=new Vector3[points.Length];
   float scale=Mathf.Clamp(head.y/1.63f,.8f,1.2f);
   var iris=mesh.GetTriangles(8);
   if(iris.Length==0)return;
   Vector3 eye=Vector3.zero;
   foreach(int i in iris){
    Vector3 p=(points[i]-head)/scale;
    eye+=new Vector3(Mathf.Abs(p.x),p.y,p.z);
   }
   eye/=iris.Length;
   for(int i=0;i<points.Length;i++){
    if(part[i]==0)continue;
    Vector3 p=(points[i]-head)/scale;
    float x=Mathf.Abs(p.x), y=p.y;
    if(y<-.11f||y>.09f||x>.095f||p.z<.02f)continue;
    float front=Ramp(.03f,.085f,p.z);
    float dy=y-eye.y;
    bool eyeball=part[i]>=8 || (part[i]==7&&Mathf.Abs(dy)<.006f&&p.z>eye.z-.003f);
    if(eyeball)blink[i]=scale*new Vector3(0,-.96f*dy-.002f,-.009f);
    else if(part[i]==1){
     float lid=front*Ramp(.024f,.010f,Mathf.Abs(x-eye.x))*Ramp(.016f,.007f,Mathf.Abs(dy));
     blink[i]=new Vector3(0,-dy-.002f,.002f)*lid*scale;
    }
    if(eyeball)continue;
    float jaw=front*Ramp(.072f,.016f,x)*Ramp(-.031f,-.040f,y)*Ramp(-.105f,-.076f,y);
    speak[i]=new Vector3(0,-.010f,-.002f)*jaw*scale;
    float corner=front*Ramp(.036f,.009f,Mathf.Abs(x-.029f))*Ramp(.031f,.005f,Mathf.Abs(y+.033f));
    float cheek=front*Ramp(.032f,.009f,Mathf.Abs(x-.045f))*Ramp(.032f,.005f,Mathf.Abs(y-.003f));
    smile[i]=new Vector3(.002f*Mathf.Sign(p.x)*corner,.004f*corner+.002f*cheek,.001f*cheek)*scale;
   }
   mesh.AddBlendShapeFrame("Blink",100,blink,null,null);
   mesh.AddBlendShapeFrame("JawOpen",100,speak,null,null);
   mesh.AddBlendShapeFrame("Smile",100,smile,null,null);
  }

  public static float Blink(float time,float phase){
   float t=Mathf.Repeat(time+.53f*phase,3.8f+.17f*Mathf.Sin(phase));
   return Ramp(2.8f,2.865f,t)*Ramp(2.99f,2.885f,t);
  }
  public static float PreviewSpeech(float time){
   float pulse=Mathf.Sin(time*12.7f)+.53f*Mathf.Sin(time*21.2f);
   return Mathf.Clamp01(.4f+.41f*pulse)*Ramp(0,.15f,Mathf.Repeat(time,1.55f))*Ramp(1.48f,1.14f,Mathf.Repeat(time,1.55f));
  }
 }
}
