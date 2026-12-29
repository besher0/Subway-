using UnityEngine;
namespace HaraRun {
/// <summary>Original repeatable material maps generated once per material, not per street tile.</summary>
public static class SurfaceTextures {
 const int Size=256;
 public static Texture2D Create(string key,bool stone,out Texture2D normal){
  var albedo=new Texture2D(Size,Size,TextureFormat.RGBA32,true,false){name=key+" albedo"};
  normal=new Texture2D(Size,Size,TextureFormat.RGBA32,true,true){name=key+" normal"};
  var pixels=new Color32[Size*Size];var normals=new Color32[Size*Size];var heights=new float[Size*Size];
  int hash=73;unchecked{foreach(char c in key)hash=hash*31+c;}
  var rng=new System.Random(hash);
  for(int y=0;y<Size;y++)for(int x=0;x<Size;x++){
   float u=x/(float)Size,v=y/(float)Size;
   float coarse=Periodic(u,v,8),fine=Periodic(u,v,35),noise=(float)rng.NextDouble();
   float shade,height;
   if(key=="aged plaster"){
    float wear=Periodic(u,v,5),grain=Periodic(u,v,74);
    shade=.72f+.19f*coarse+.08f*fine-.14f*Mathf.Pow(1-wear,3);
    height=.5f+.08f*coarse+.025f*grain;
   }else if(stone){
    bool road=key=="paving";
    int rowSize=road?32:64,colSize=road?64:128;
    int row=y/rowSize,shift=(row%2)*colSize/2,xx=(x+shift)%colSize,yy=y%rowSize;
    float edge=Mathf.Min(Mathf.Min(xx,colSize-1-xx),Mathf.Min(yy,rowSize-1-yy));
    float chippedEdge=edge+(coarse-.5f)*3f+(fine-.5f)*1.5f;
    float grout=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.0f,5.5f,chippedEdge));
    int col=(x+shift)/colSize;col%=(Size/colSize);
    float block=Mathf.PerlinNoise(col*1.17f+2.9f,row*1.23f+4.1f);
    shade=Mathf.Lerp(.29f+.12f*fine, .68f+.24f*block,grout);
    float weather=Periodic(u,v,3),pitting=Periodic(u,v,71);
    shade*=.77f+.16f*coarse+.10f*fine+.04f*noise;
    shade*=Mathf.Lerp(.78f,1.04f,Mathf.SmoothStep(0,1,weather));
    shade-=.055f*grout*Mathf.Pow(1-pitting,4);
    height=.12f+.63f*grout+.08f*coarse+.03f*fine-.035f*grout*Mathf.Pow(1-pitting,3);
   }else if(key=="cedar"||key=="indigo painted wood"){
    float grain=Mathf.Sin(2*Mathf.PI*(u*16f+Periodic(u,v,4)*2f));
    float tiny=Mathf.Sin(2*Mathf.PI*(u*63f+Periodic(u,v,7)*2f));
    shade=.72f+.11f*grain+.07f*tiny+.07f*coarse+.04f*noise;
    height=.5f+.09f*grain+.04f*tiny+.035f*fine;
   }else if(key=="terracotta"){
    float rings=Mathf.Sin(2*Mathf.PI*(v*38+.08f*coarse));
    shade=.78f+.12f*coarse+.06f*fine+.035f*rings+.02f*noise;
    height=.5f+.035f*rings+.04f*fine;
   }else if(key=="rug"){
    int edge=Mathf.Min(Mathf.Min(x,Size-1-x),Mathf.Min(y,Size-1-y));
    float diamond=Mathf.Abs(x%64-32)+Mathf.Abs(y%64-32);
    bool motif=diamond<18||Mathf.Abs(diamond-26)<3;
    bool border=edge<8||Mathf.Abs(edge-18)<4;
    shade=(border?.94f:motif?.86f:.48f)*(.86f+.12f*fine+.05f*noise);
    height=.55f+(motif?.06f:0)+.035f*Mathf.Sin(x*Mathf.PI*.7f)*Mathf.Sin(y*Mathf.PI*.7f);
   }else{
    float weave=Mathf.Sin(x*Mathf.PI*.5f)*Mathf.Sin(y*Mathf.PI*.5f);
    shade=.82f+.07f*coarse+.04f*fine+.025f*weave+.035f*noise;
    height=.5f+.026f*weave+.04f*coarse;
   }
   heights[y*Size+x]=height;pixels[y*Size+x]=(Color32)new Color(shade,shade,shade,1);
  }
  for(int y=0;y<Size;y++)for(int x=0;x<Size;x++){
   float dx=heights[y*Size+(x+1)%Size]-heights[y*Size+(x+Size-1)%Size];
   float dy=heights[((y+1)%Size)*Size+x]-heights[((y+Size-1)%Size)*Size+x];
   Vector3 n=new Vector3(-dx*2.7f,-dy*2.7f,1).normalized;
   normals[y*Size+x]=(Color32)new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);
  }
  Finish(albedo,pixels);Finish(normal,normals);return albedo;
 }
 static float Periodic(float u,float v,float period){
  float x=u*period,y=v*period;float a=3.73f,b=6.21f;
  return Mathf.Lerp(Mathf.Lerp(Mathf.PerlinNoise(x+a,y+b),Mathf.PerlinNoise(x-period+a,y+b),u),Mathf.Lerp(Mathf.PerlinNoise(x+a,y-period+b),Mathf.PerlinNoise(x-period+a,y-period+b),u),v);
 }
 static void Finish(Texture2D t,Color32[] p){t.SetPixels32(p);t.Apply(true,true);t.wrapMode=TextureWrapMode.Repeat;t.filterMode=FilterMode.Trilinear;t.anisoLevel=4;}
}
}
