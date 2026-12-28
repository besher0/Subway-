using UnityEngine;
namespace HaraRun {
public static class SurfaceTextures {
 public static Texture2D Create(string key,bool stone){
 const int size=256;var tex=new Texture2D(size,size,TextureFormat.RGBA32,true);var pixels=new Color[size*size];var rng=new System.Random(73);
 for(int y=0;y<size;y++)for(int x=0;x<size;x++){float u=x/(float)size,v=y/(float)size;float noise=(float)rng.NextDouble();float coarse=Mathf.PerlinNoise(u*13,v*13);float n;
 if(stone){int row=y/64;int xx=(x+(row%2)*64)%128;float edge=Mathf.Min(Mathf.Min(xx,128-xx),Mathf.Min(y%64,64-y%64));float block=Mathf.PerlinNoise((x+(row%2)*64)/128f+3,row+9);n=edge<3?.32f+.12f*noise:Mathf.Lerp(.54f,.96f,block)*(.82f+.18f*coarse)+.06f*noise;if(edge>=3&&edge<6)n*=.85f;}
 else if(key=="cedar"){float grain=Mathf.Sin(x*.37f+Mathf.PerlinNoise(u*5,v*2)*8);n=.68f+.12f*grain+.13f*coarse+.05f*noise;}
 else{bool border=x<16||x>239||y<16||y>239;float diamond=Mathf.Abs((x%64)-32)+Mathf.Abs((y%64)-32);n=(border?.92f:diamond<18?.85f:.48f)*(.85f+.15f*noise);}
 pixels[y*size+x]=new Color(n,n,n,1);}
 tex.SetPixels(pixels);tex.Apply(true,true);tex.wrapMode=TextureWrapMode.Repeat;tex.filterMode=FilterMode.Trilinear;tex.anisoLevel=2;return tex;
 }
}}
