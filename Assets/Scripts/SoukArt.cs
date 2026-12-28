using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;
namespace HaraRun {
public sealed class SoukArt : IDisposable {
 readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
 readonly List<Texture2D> textures=new List<Texture2D>();
 public Material Mat(string key,Color color,bool stone=false){
 if(mats.TryGetValue(key,out var m))return m;
 m=new Material(Shader.Find("Standard"));m.color=color;m.SetFloat("_Glossiness",.12f);
 if(stone||key=="cedar"||key=="rug"){var tex=SurfaceTextures.Create(key,stone);m.mainTexture=tex;textures.Add(tex);m.mainTextureScale=key=="paving"?new Vector2(4,12):stone?new Vector2(2,2):Vector2.one;}
 mats.Add(key,m);return m;
 }
 public Transform Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material m){
 var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;
 var c=o.GetComponent<Collider>();if(c)UnityEngine.Object.Destroy(c);o.GetComponent<Renderer>().sharedMaterial=m;return o.transform;
 }
 Transform Box(Transform p,string n,Vector3 v,Vector3 s,Material m)=>Part(p,n,PrimitiveType.Cube,v,s,m);
 public void BuildStreet(Transform root,int index){
 var stone=Mat("limestone",new Color(.77f,.67f,.52f),true);var paving=Mat("paving",new Color(.57f,.55f,.49f),true);
 var wood=Mat("cedar",new Color(.31f,.17f,.08f));var brass=Mat("brass",new Color(.65f,.43f,.14f));var dark=Mat("recess",new Color(.12f,.09f,.06f));
 var red=Mat("rug",new Color(.53f,.12f,.09f));var cream=Mat("canvas",new Color(.83f,.72f,.52f));var green=Mat("produce",new Color(.34f,.49f,.12f));
 var rng=new Random(index+341);var terracotta=Mat("terracotta",new Color(.56f,.29f,.15f));var iron=Mat("iron",new Color(.12f,.13f,.12f));
 Box(root,"Paved street",new Vector3(0,-.22f,12),new Vector3(8,.44f,24),paving);
 for(int side=-1;side<=1;side+=2)for(int j=0;j<4;j++){
 float z=3+j*6;float h=5+(float)rng.NextDouble()*1.3f;
 Box(root,"Limestone facade",new Vector3(side*5.3f,h/2,z),new Vector3(2.4f,h,5.9f),stone);
 Box(root,"Cornice",new Vector3(side*4.03f,h-.3f,z),new Vector3(.32f,.22f,5.9f),stone);
 Box(root,"Recessed shop",new Vector3(side*4.06f,1.25f,z),new Vector3(.15f,2.5f,2.6f),dark);
 for(int k=0;k<7;k++)Box(root,"Door plank",new Vector3(side*3.96f,1.15f,z-1.05f+k*.32f),new Vector3(.12f,2.3f,.29f),wood);
 Box(root,"Door crossbar",new Vector3(side*3.88f,1.1f,z),new Vector3(.08f,.13f,2.3f),iron);Box(root,"Lintel",new Vector3(side*3.94f,2.55f,z),new Vector3(.4f,.35f,3),stone);
 Box(root,"Awning",new Vector3(side*3.75f,2.85f,z),new Vector3(.65f,.12f,3.6f),j%2==0?red:cream);
 Box(root,"Upper window",new Vector3(side*4.05f,4,z),new Vector3(.13f,1.1f,.8f),dark);for(int b=-1;b<=1;b++)Box(root,"Window grille",new Vector3(side*3.96f,4,z+b*.23f),new Vector3(.08f,1.05f,.045f),iron);Box(root,"Window sill",new Vector3(side*3.93f,3.4f,z),new Vector3(.32f,.15f,1.05f),stone);if((j+index)%3==0){Part(root,"Clay pot",PrimitiveType.Sphere,new Vector3(side*3.65f,.32f,z-1.5f),new Vector3(.48f,.64f,.48f),terracotta);Part(root,"Leaves",PrimitiveType.Sphere,new Vector3(side*3.65f,.85f,z-1.5f),new Vector3(.55f,.65f,.55f),green);}
 if(j%2==0){Box(root,"Merchant stand",new Vector3(side*3.75f,.55f,z+1.7f),new Vector3(.65f,1.1f,1.4f),wood);
 for(int k=0;k<5;k++)Part(root,"Fruit",PrimitiveType.Sphere,new Vector3(side*3.75f,1.16f,z+1.2f+k*.23f),Vector3.one*.22f,k%2==0?green:red);}
 var lamp=Part(root,"Brass lantern",PrimitiveType.Cylinder,new Vector3(side*3.7f,2.55f,z-1.8f),new Vector3(.22f,.24f,.22f),brass);
 Box(root,"Hanging rug",new Vector3(side*3.92f,1.55f,z-2.1f),new Vector3(.08f,1.7f,.8f),red);
 }
 if(index%3==1){for(int side=-1;side<=1;side+=2){var cart=new GameObject("Merchant cart").transform;cart.SetParent(root,false);cart.localPosition=new Vector3(side*3.5f,0,9);Box(cart,"Cart bed",new Vector3(0,.7f,0),new Vector3(.75f,.25f,1.7f),wood);for(int j=-1;j<=1;j+=2){var wheel=Part(cart,"Wood wheel",PrimitiveType.Cylinder,new Vector3(j*.42f,.38f,0),new Vector3(.7f,.09f,.7f),wood);wheel.localRotation=Quaternion.Euler(0,0,90);}for(int j=0;j<3;j++)Part(cart,"Flour sack",PrimitiveType.Sphere,new Vector3(0,.95f,-.5f+j*.5f),new Vector3(.55f,.6f,.45f),cream);}}
 if(index%4==3){for(int side=-1;side<=1;side+=2){for(int k=0;k<3;k++){var jar=Part(root,"Olive oil jar",PrimitiveType.Sphere,new Vector3(side*3.7f,.45f,4+k*1.2f),new Vector3(.55f,.9f,.55f),red);Part(root,"Jar neck",PrimitiveType.Cylinder,new Vector3(side*3.7f,.92f,4+k*1.2f),new Vector3(.28f,.12f,.28f),red);}}}
 if(index%2==0){for(int side=-1;side<=1;side+=2)Box(root,"Arch pier",new Vector3(side*3.95f,2.3f,12),new Vector3(.65f,4.6f,.8f),stone);
 for(int k=0;k<13;k++){float a=Mathf.PI*k/12;var b=Box(root,"Arch voussoir",new Vector3(Mathf.Cos(a)*3.95f,4.6f+Mathf.Sin(a)*2.2f,12),new Vector3(.8f,.65f,.8f),stone);b.localRotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg-90);}}
 }
 public Transform BuildCitadel(Transform parent){
 var root=new GameObject("Aleppo inspired citadel skyline").transform;root.SetParent(parent,false);
 var stone=Mat("fortress",new Color(.65f,.55f,.42f),true);
 Part(root,"Citadel mound",PrimitiveType.Sphere,new Vector3(0,-7,0),new Vector3(48,28,38),stone);
 Box(root,"Fortified wall",new Vector3(0,10,0),new Vector3(30,8,7),stone);
 for(int i=-4;i<=4;i++){Box(root,"Battlement",new Vector3(i*3.2f,15,0),new Vector3(1.7f,2,7),stone);}
 for(int i=-1;i<=1;i+=2){Box(root,"Gate tower",new Vector3(i*5,12,-4),new Vector3(5,13,6),stone);for(int j=-1;j<=1;j++)Box(root,"Tower merlon",new Vector3(i*5+j*1.5f,19,-4),new Vector3(.8f,1.5f,6),stone);}
 return root;
 }
 public void DecorateCrate(Transform crate){var m=Mat("crate trim",new Color(.23f,.13f,.06f));for(int i=-1;i<=1;i+=2)Box(crate,"Crate brace",new Vector3(i*.38f,0,-.51f),new Vector3(.12f,1,.04f),m);}
 public void Dispose(){foreach(var m in mats.Values)UnityEngine.Object.Destroy(m);foreach(var t in textures)UnityEngine.Object.Destroy(t);}
}
public sealed class RunnerFigure {
 public Transform Root{get;} readonly Transform[] arms=new Transform[2],legs=new Transform[2];
 public RunnerFigure(SoukArt a,Transform parent,int variant=0){
 Root=new GameObject("Traditional Syrian runner").transform;Root.SetParent(parent,false);
 var skin=a.Mat("skin",new Color(.68f,.43f,.28f));var vest=a.Mat("vest"+variant,variant==1?new Color(.32f,.13f,.07f):variant==2?new Color(.15f,.24f,.20f):new Color(.11f,.10f,.09f));var shirt=a.Mat("shirt",new Color(.78f,.73f,.62f));var pants=a.Mat("pants",new Color(.16f,.15f,.14f));var sash=a.Mat("sash",new Color(.55f,.23f,.10f));
 a.Part(Root,"Vest",PrimitiveType.Capsule,new Vector3(0,1.28f,0),new Vector3(.55f,.38f,.32f),vest);
 a.Part(Root,"Waist sash",PrimitiveType.Cylinder,new Vector3(0,.99f,0),new Vector3(.51f,.08f,.34f),sash);
 a.Part(Root,"Head",PrimitiveType.Sphere,new Vector3(0,1.77f,0),new Vector3(.28f,.34f,.28f),skin);
 a.Part(Root,"Head wrap",PrimitiveType.Sphere,new Vector3(0,1.88f,-.025f),new Vector3(.31f,.19f,.32f),vest);
 for(int i=0;i<2;i++){int sign=i==0?-1:1;arms[i]=new GameObject("Shoulder").transform;arms[i].SetParent(Root,false);arms[i].localPosition=new Vector3(sign*.31f,1.48f,0);
 a.Part(arms[i],"Sleeve",PrimitiveType.Capsule,new Vector3(0,-.17f,0),new Vector3(.16f,.19f,.16f),shirt);
 a.Part(arms[i],"Forearm",PrimitiveType.Capsule,new Vector3(0,-.37f,.05f),new Vector3(.12f,.14f,.12f),skin);
 legs[i]=new GameObject("Hip").transform;legs[i].SetParent(Root,false);legs[i].localPosition=new Vector3(sign*.15f,.94f,0);
 a.Part(legs[i],"Sirwal",PrimitiveType.Capsule,new Vector3(0,-.34f,0),new Vector3(.27f,.38f,.26f),pants);
 a.Part(legs[i],"Boot",PrimitiveType.Cube,new Vector3(0,-.81f,.07f),new Vector3(.18f,.23f,.31f),vest);}
 }
 public void Pose(float distance,bool slide,bool jump){Root.localScale=slide?new Vector3(1,.42f,1):Vector3.one;Root.localRotation=Quaternion.Euler(slide?35:8,0,0);float swing=jump?20:Mathf.Sin(distance*2.8f)*42;for(int i=0;i<2;i++){float a=i==0?swing:-swing;arms[i].localRotation=Quaternion.Euler(a,0,0);legs[i].localRotation=Quaternion.Euler(-a,0,0);}}
}
}
