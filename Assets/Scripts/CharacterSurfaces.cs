using UnityEngine;
namespace HaraRun {
/// Shared, original micro-detail textures for cloth and leather, sampled in the rig's rest UVs.
/// These are procedural material details, not photographs or actor likenesses.
public sealed class CharacterSurfaces {
 readonly Texture2D cloth,clothNormal,leather,leatherNormal;
 const int N=128;
 public CharacterSurfaces(){
  cloth=Create(false,out var cn);clothNormal=cn;
  leather=Create(true,out var ln);leatherNormal=ln;
 }
 public void Apply(Material m,int region){
  bool textile=region>=1&&region<=4,hide=region==5||region==10||region==11;
  if(!textile&&!hide)return;
  m.mainTexture=textile?cloth:leather;
  m.SetTexture("_BumpMap",textile?clothNormal:leatherNormal);
  m.EnableKeyword("_NORMALMAP");m.SetFloat("_BumpScale",textile?.24f:.18f);
  string smooth=m.HasProperty("_Glossiness")?"_Glossiness":"_Smoothness";
  if(m.HasProperty(smooth))m.SetFloat(smooth,textile?.16f:.28f);
 }
 static Texture2D Create(bool hide,out Texture2D normal){
  var tex=new Texture2D(N,N,TextureFormat.RGBA32,true,false){name=hide?"Leather grain":"Woven cloth"};
  normal=new Texture2D(N,N,TextureFormat.RGBA32,true,true){name=tex.name+" normal"};
  var heights=new float[N*N];var colors=new Color32[N*N];var normals=new Color32[N*N];var rng=new System.Random(hide?913:207);
  for(int y=0;y<N;y++)for(int x=0;x<N;x++){
   float u=x/(float)N,v=y/(float)N;
   float n=(float)rng.NextDouble(), grain=Mathf.Sin(2*Mathf.PI*(u*21+v*13))*.5f+.5f;
   float weave=Mathf.Sin(2*Mathf.PI*u*16)*Mathf.Sin(2*Mathf.PI*v*16);
   float shade=hide?.88f+.05f*grain+.05f*n:.90f+.025f*weave+.035f*n;
   heights[y*N+x]=hide?.5f+.035f*grain+.035f*n:.5f+.035f*weave+.018f*n;
   colors[y*N+x]=(Color32)new Color(shade,shade,shade,1);
  }
  for(int y=0;y<N;y++)for(int x=0;x<N;x++){
   float dx=heights[y*N+(x+1)%N]-heights[y*N+(x+N-1)%N],dy=heights[((y+1)%N)*N+x]-heights[((y+N-1)%N)*N+x];
   var n=new Vector3(-dx*2,-dy*2,1).normalized;normals[y*N+x]=(Color32)new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);
  }
  Finish(tex,colors);Finish(normal,normals);return tex;
 }
 static void Finish(Texture2D t,Color32[] pixels){t.SetPixels32(pixels);t.wrapMode=TextureWrapMode.Repeat;t.filterMode=FilterMode.Trilinear;t.anisoLevel=2;t.Apply(true,true);}
}
}
