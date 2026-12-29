using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;
namespace HaraRun {
public sealed class SoukArt : IDisposable {
 readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
 readonly List<Texture2D> textures=new List<Texture2D>();
 public MarketGeometry Geometry{get;}=new MarketGeometry();
 public Material Mat(string key,Color color,bool stone=false){
 if(mats.TryGetValue(key,out var m))return m;
 m=new Material(Shader.Find("Standard")){name=key};m.color=color;m.SetFloat("_Glossiness",.12f);
 if(stone||key=="cedar"||key=="indigo painted wood"||key=="rug"||key.EndsWith("canvas")||key=="terracotta"||key.StartsWith("linen")||key.StartsWith("sirwal")||key.StartsWith("vest")){
 var tex=SurfaceTextures.Create(key,stone,out var normal);m.mainTexture=tex;textures.Add(tex);m.SetTexture("_BumpMap",normal);m.EnableKeyword("_NORMALMAP");m.SetFloat("_BumpScale",stone? .45f:.20f);textures.Add(normal);
 m.mainTextureScale=key=="paving"?new Vector2(4,12):stone?new Vector2(2,2):Vector2.one;
 m.SetTextureScale("_BumpMap",m.mainTextureScale);
 }
 mats.Add(key,m);return m;
 }
 public Transform Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material m){
 var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;
 var c=o.GetComponent<Collider>();if(c)UnityEngine.Object.Destroy(c);o.GetComponent<Renderer>().sharedMaterial=m;return o.transform;
 }
 Transform Box(Transform p,string n,Vector3 v,Vector3 s,Material m)=>Part(p,n,PrimitiveType.Cube,v,s,m);
 public void BuildStreet(Transform root,int index){
 var stone=Mat("limestone",new Color(.83f,.73f,.58f),true);var cut=Mat("cut stone",new Color(.92f,.81f,.65f),true);
 var paving=Mat("paving",new Color(.69f,.64f,.55f),true);var curb=Mat("curb",new Color(.64f,.57f,.44f),true);
 var wood=Mat("cedar",new Color(.49f,.31f,.18f));var brass=Mat("brass",new Color(.72f,.48f,.19f));var dark=Mat("recess",new Color(.105f,.084f,.064f));
 var red=Mat("rug",new Color(.65f,.20f,.14f));var cream=Mat("canvas",new Color(.90f,.83f,.66f));var green=Mat("produce",new Color(.39f,.48f,.18f));
 var rng=new Random(index+341);var terracotta=Mat("terracotta",new Color(.60f,.34f,.20f));var iron=Mat("iron",new Color(.15f,.15f,.13f));var amber=Mat("lantern glass",new Color(.98f,.77f,.35f));
 var plaster=Mat("aged plaster",new Color(.76f,.66f,.52f),true);var blue=Mat("indigo painted wood",new Color(.23f,.35f,.37f));var ochre=Mat("ochre canvas",new Color(.77f,.57f,.28f));
 var olive=Mat("olive",new Color(.36f,.42f,.18f));var roof=Mat("roof tile",new Color(.49f,.31f,.21f),true);
 // Road geometry is flush at Y=0, including tile seams. Sidewalks stay outside all three lanes.
 Box(root,"Worn stone paving",new Vector3(0,-.20f,12),new Vector3(8.15f,.40f,24),paving);
 for(int side=-1;side<=1;side+=2){
  Box(root,"Raised limestone sidewalk",new Vector3(side*3.86f,.08f,12),new Vector3(.68f,.16f,24),curb);
  for(int j=0;j<4;j++){
   float z=3+j*6,h=5.1f+(float)rng.NextDouble()*1.25f;bool open=(j+index+side+2)%3==0;
   // Actual openings: facade is assembled around the shop instead of painting a dark panel over a solid wall.
   Box(root,"Upper limestone masonry",new Vector3(side*5.25f,(h+2.85f)*.5f,z),new Vector3(2.4f,h-2.85f,5.98f),(j+index+2)%4==0?plaster:stone);
   for(int sign=-1;sign<=1;sign+=2)Box(root,"Shop masonry pier",new Vector3(side*5.25f,1.425f,z+sign*2.15f),new Vector3(2.4f,2.85f,1.7f),stone);
   Box(root,"Shop recess back",new Vector3(side*5.04f,1.42f,z),new Vector3(.22f,2.84f,2.60f),dark);
   Geometry.Arch(root,"Carved stone shop arch",new Vector3(side*4.02f,2.00f,z),Quaternion.Euler(0,90,0),1.26f,.64f,.24f,.38f,13,cut);
   // Roof coping follows each facade height instead of floating at a fixed elevation.
   Box(root,"Roof deck",new Vector3(side*5.25f,h-.075f,z),new Vector3(2.4f,.15f,5.98f),roof);
   Box(root,"Roof parapet",new Vector3(side*4.13f,h+.16f,z),new Vector3(.32f,.32f,5.98f),stone);
   Box(root,"Parapet coping",new Vector3(side*4.13f,h+.35f,z),new Vector3(.46f,.10f,5.98f),cut);
   Box(root,"Carved cornice",new Vector3(side*4.02f,h-.27f,z),new Vector3(.43f,.23f,6f),cut);
   Box(root,"Stone plinth",new Vector3(side*4.02f,.22f,z),new Vector3(.22f,.40f,5.98f),curb);
   for(int sign=-1;sign<=1;sign+=2){
    Box(root,"Shop stone jamb",new Vector3(side*4.03f,1.07f,z+sign*1.38f),new Vector3(.35f,2.14f,.25f),cut);
    Box(root,"Jamb impost",new Vector3(side*4f,2.02f,z+sign*1.38f),new Vector3(.45f,.13f,.42f),cut);
   }
   if(!open){
    var shutter=(j+index)%3==1?blue:wood;
    for(int k=0;k<8;k++)Box(root,"Cedar shutter board",new Vector3(side*4.79f,1.02f,z-1.08f+k*.31f),new Vector3(.13f,2.04f,.30f),shutter);
    Box(root,"Shutter handle",new Vector3(side*4.69f,1.02f,z+.10f),new Vector3(.055f,.14f,.07f),brass);
    for(int sign=-1;sign<=1;sign+=2)Box(root,"Shutter iron strap",new Vector3(side*4.70f,1.08f+sign*.57f,z),new Vector3(.08f,.095f,2.48f),iron);
   }else{
    Box(root,"Market counter",new Vector3(side*4.64f,.72f,z),new Vector3(.61f,1.12f,2.24f),wood);
    Box(root,"Counter top",new Vector3(side*4.56f,1.31f,z),new Vector3(.84f,.10f,2.38f),wood);
    for(int k=0;k<5;k++){
     float pz=z-.8f+k*.4f;
     Part(root,"Shallow produce bowl",PrimitiveType.Cylinder,new Vector3(side*4.53f,1.385f,pz),new Vector3(.32f,.055f,.32f),terracotta);
     for(int f=0;f<4;f++)Part(root,"Individual market fruit",PrimitiveType.Sphere,new Vector3(side*4.53f+(f%2-.5f)*.12f,1.48f,pz+(f/2-.5f)*.12f),Vector3.one*.135f,k%2==0?green:ochre);
    }
   }
   // Timber windows, reveals and shutters.
   for(int sign=-1;sign<=1;sign+=2){
    float wz=z+sign*1.12f;
    Box(root,"Recessed upper window",new Vector3(side*4.025f,3.98f,wz),new Vector3(.07f,1.05f,.75f),dark);
    for(int b=-1;b<=1;b++)Box(root,"Window iron grille",new Vector3(side*3.97f,3.96f,wz+b*.21f),new Vector3(.045f,1f,.04f),iron);
    Box(root,"Window transom",new Vector3(side*3.965f,4.0f,wz),new Vector3(.045f,.055f,.76f),iron);
    Box(root,"Projecting window sill",new Vector3(side*3.96f,3.4f,wz),new Vector3(.36f,.15f,.99f),cut);
   }
   if((j+index)%2==0){
    Geometry.Cloth(root,"Sagging canvas awning",new Vector3(side*3.82f,2.80f,z),Quaternion.Euler(0,0,side*14),.82f,3.30f,.06f,(j+index)%3==0?ochre:j%2==0?cream:red);
    for(int sign=-1;sign<=1;sign+=2){Box(root,"Awning bracket",new Vector3(side*3.87f,2.65f,z+sign*1.5f),new Vector3(.72f,.055f,.055f),wood);}
    Box(root,"Awning front rail",new Vector3(side*3.42f,2.71f,z),new Vector3(.045f,.045f,3.30f),wood);
    Box(root,"Canvas valance",new Vector3(side*3.44f,2.65f,z),new Vector3(.055f,.20f,3.30f),(j+index)%3==0?ochre:j%2==0?cream:red);
   }else{
    Box(root,"Woven rug",new Vector3(side*3.96f,1.48f,z+2.15f),new Vector3(.065f,1.78f,1.02f),red);
    Box(root,"Rug wooden bar",new Vector3(side*3.96f,2.4f,z+2.15f),new Vector3(.15f,.075f,1.16f),wood);
   }
   if((j+index)%3==0){
    Geometry.Vessel(root,"Handmade clay jar",new Vector3(side*3.79f,.16f,z-2.0f),"jar",new[]{new Vector3(0,.14f,.14f),new Vector3(.12f,.25f,.25f),new Vector3(.38f,.25f,.25f),new Vector3(.54f,.12f,.12f),new Vector3(.65f,.12f,.12f),new Vector3(.68f,.15f,.15f)},terracotta);
    if(j%2==0){
     var plant=new Vector3(side*3.79f,.70f,z-2.0f);
     Part(root,"Olive trunk",PrimitiveType.Cylinder,plant+Vector3.up*.20f,new Vector3(.055f,.25f,.055f),wood);
     for(int leaf=0;leaf<5;leaf++){float angle=leaf*2.4f;Part(root,"Olive leaf cluster",PrimitiveType.Sphere,plant+new Vector3(Mathf.Cos(angle)*.14f,.40f+leaf*.045f,Mathf.Sin(angle)*.14f),new Vector3(.25f,.25f,.29f),olive);}
    }
   }
   var l=new Vector3(side*3.76f,2.37f,z-1.83f);
   Box(root,"Lantern hanger",l+new Vector3(side*.16f,.34f,0),new Vector3(.38f,.045f,.05f),iron);
   Box(root,"Lantern suspension",l+Vector3.up*.26f,new Vector3(.035f,.17f,.035f),iron);
   Part(root,"Lantern glass",PrimitiveType.Cylinder,l,new Vector3(.22f,.16f,.22f),amber);
   Part(root,"Lantern cap",PrimitiveType.Cylinder,l+Vector3.up*.18f,new Vector3(.30f,.035f,.30f),brass);
   Part(root,"Lantern foot",PrimitiveType.Cylinder,l-Vector3.up*.18f,new Vector3(.26f,.035f,.26f),brass);
   for(int k=0;k<4;k++){float t=k*Mathf.PI/2;Box(root,"Lantern frame",l+new Vector3(Mathf.Cos(t)*.105f,0,Mathf.Sin(t)*.105f),new Vector3(.025f,.35f,.025f),brass);}
  }
 }
 // Shallow stone inlays keep every lane at the same gameplay height.
 var basalt=Mat("basalt",new Color(.31f,.29f,.265f),true);
 for(int edge=-1;edge<=1;edge+=2){
  Box(root,"Basalt gutter",new Vector3(edge*3.41f,-.023f,12),new Vector3(.13f,.056f,24),basalt);
  for(int j=0;j<12;j++){
   var inlay=Box(root,"Lane inlay",new Vector3(edge*1.2f,-.013f,1+j*2),new Vector3(.145f,.036f,.145f),j%2==0?basalt:cut);
   inlay.localRotation=Quaternion.Euler(0,45,0);
  }
  if(index%2==0){
   // Projecting wooden bay, carved brackets and vertical lattice.
   float bayZ=edge>0?9:15;
   Box(root,"Timber bay",new Vector3(edge*3.72f,4.07f,bayZ),new Vector3(.77f,1.37f,2.95f),wood);
   Box(root,"Bay recess",new Vector3(edge*3.31f,4.07f,bayZ),new Vector3(.08f,1.02f,2.73f),dark);
   for(int bar=-8;bar<=8;bar++)Box(root,"Lattice",new Vector3(edge*3.245f,4.07f,bayZ+bar*.16f),new Vector3(.06f,1.06f,.04f),wood);
   for(int rail=-1;rail<=1;rail++)Box(root,"Bay rail",new Vector3(edge*3.22f,4.07f+rail*.46f,bayZ),new Vector3(.08f,.062f,2.84f),wood);
   Box(root,"Bay cornice",new Vector3(edge*3.67f,4.78f,bayZ),new Vector3(1.02f,.14f,3.2f),roof);
  }
 }
 // The world alternates between covered limestone passages and open-air lanes.
 BuildVignette(root,index,wood,cream,terracotta,brass,green,iron,red);
 if(index%4==0||index%4==1){
  for(int j=0;j<3;j++){
   float z=4+j*8;
   for(int side=-1;side<=1;side+=2){
    Box(root,"Vault pier",new Vector3(side*3.98f,2.18f,z),new Vector3(.44f,4.36f,.78f),cut);
    Box(root,"Vault capital",new Vector3(side*3.97f,4.31f,z),new Vector3(.62f,.22f,1.02f),cut);
   }
   Geometry.Arch(root,"Limestone barrel vault rib",new Vector3(0,4.35f,z),Quaternion.identity,3.98f,2.42f,.49f,index%4==0?1.05f:2.20f,21,cut);
  }
  if(index%4==1){
    // Wide overhead fabric strips leave shafts of light between the arch structures.
    for(int j=0;j<2;j++){
     float z=8+j*8;
     Box(root,"Shade timber crossbeam",new Vector3(0,4.48f,z),new Vector3(8.05f,.14f,.16f),wood);
     Geometry.Cloth(root,"Market shade cloth",new Vector3(0,4.60f,z),Quaternion.identity,7.7f,3.5f,.24f,cream);
     for(int sign=-1;sign<=1;sign+=2)Box(root,"Shade edge support",new Vector3(0,4.51f,z+sign*1.70f),new Vector3(8.05f,.12f,.12f),wood);
    }
  }
 }else{
  // Open sky: individual facade parapets already follow the actual roof height.
 }
 }
 // District-specific still-life props placed along the sides, never in the three running lanes.
 void BuildVignette(Transform root,int index,Material wood,Material cream,Material clay,Material brass,Material green,Material iron,Material red){
  int type=index%4;
  for(int side=-1;side<=1;side+=2){
   float x=side*3.86f,z=side<0?5.8f:18.1f;
   if(type==0){
    var spice1=Mat("turmeric",new Color(.74f,.46f,.10f));var spice2=Mat("sumac",new Color(.51f,.20f,.15f));
    for(int k=0;k<3;k++){
     Vector3 p=new Vector3(x,.16f,z+k*.62f);
     Geometry.Profile(root,"Woven spice basket",p,"basket",new[]{new Vector3(0,.15f,.15f),new Vector3(.10f,.20f,.20f),new Vector3(.43f,.23f,.23f),new Vector3(.46f,.25f,.25f)},wood,16);
     Part(root,"Mounded spice",PrimitiveType.Sphere,p+Vector3.up*.43f,new Vector3(.40f,.17f,.40f),k==0?spice1:k==1?spice2:green);
    }
   }else if(type==1){
    brass.SetFloat("_Metallic",.60f);brass.SetFloat("_Glossiness",.42f);
    Box(root,"Coppersmith shelf",new Vector3(x,.78f,z+.45f),new Vector3(.47f,.10f,1.67f),wood);
    for(int leg=-1;leg<=1;leg+=2)Box(root,"Shelf leg",new Vector3(x,.465f,z+.45f+leg*.66f),new Vector3(.12f,.61f,.12f),wood);
    for(int k=0;k<3;k++){
     Vector3 p=new Vector3(x,.83f,z+k*.43f);
     Geometry.Vessel(root,"Hammered copper pot",p,"copper pot",new[]{new Vector3(0,.11f,.11f),new Vector3(.08f,.18f,.18f),new Vector3(.30f,.20f,.20f),new Vector3(.39f,.10f,.10f),new Vector3(.42f,.12f,.12f)},brass,16);
    }
    Part(root,"Large copper tray",PrimitiveType.Cylinder,new Vector3(side*3.98f,1.83f,z+.5f),new Vector3(.65f,.04f,.65f),brass).localRotation=Quaternion.Euler(0,0,90);
   }else if(type==2){
    Box(root,"Fruit display",new Vector3(x,.62f,z+.35f),new Vector3(.49f,.93f,1.44f),wood);
    for(int k=0;k<5;k++)for(int j=0;j<2;j++)Part(root,"Seasonal fruit",PrimitiveType.Sphere,new Vector3(x+(j-.5f)*.18f,1.13f,z-.22f+k*.25f),new Vector3(.19f,.18f,.19f),k<2?green:clay);
   }else{
    for(int k=0;k<3;k++){
     Vector3 p=new Vector3(x,.16f,z+k*.55f);
     Geometry.Vessel(root,"Tall aleppo pottery",p,"pottery",new[]{new Vector3(0,.12f,.12f),new Vector3(.10f,.21f,.21f),new Vector3(.45f,.23f,.23f),new Vector3(.64f,.13f,.13f),new Vector3(.70f,.16f,.16f)},k==1?red:clay,18);
    }
   }
  }
 }
 public Transform BuildCitadel(Transform parent){
  var root=new GameObject("Aleppo inspired citadel skyline").transform;root.SetParent(parent,false);
  var stone=Mat("fortress",new Color(.77f,.66f,.50f),true);var mound=Mat("citadel slope",new Color(.63f,.55f,.42f),true);
  var trim=Mat("fortress trim",new Color(.86f,.76f,.58f),true);var dark=Mat("gate shadow",new Color(.15f,.13f,.10f));
  Geometry.Profile(root,"Terraced citadel mound",new Vector3(0,-6,0),"citadel hill",new[]{new Vector3(0,27,19),new Vector3(3,25,18),new Vector3(8,21,15),new Vector3(13,17,12),new Vector3(15,15,11)},mound,48);
  for(int side=-1;side<=1;side+=2){
   Box(root,"Citadel curtain wall",new Vector3(side*9.5f,12.7f,0),new Vector3(12.8f,7.4f,6.2f),stone);
   Box(root,"Wall coping",new Vector3(side*9.5f,16.3f,0),new Vector3(13.1f,.42f,6.5f),trim);
   for(int i=0;i<5;i++)Box(root,"Wall battlement",new Vector3(side*(4.2f+i*2.35f),17.0f,-2.62f),new Vector3(1.3f,1.15f,1),trim);
   Box(root,"Entrance tower",new Vector3(side*3.8f,14,-3.3f),new Vector3(3.2f,10.3f,4.0f),stone);
   Box(root,"Tower cornice",new Vector3(side*3.8f,19.1f,-3.3f),new Vector3(3.55f,.4f,4.3f),trim);
   for(int j=-1;j<=1;j++)Box(root,"Tower merlon",new Vector3(side*3.8f+j*1.1f,19.78f,-4.95f),new Vector3(.63f,1.1f,.7f),stone);
   Box(root,"Arrow slit",new Vector3(side*3.8f,15.2f,-5.32f),new Vector3(.26f,1.6f,.06f),dark);
   Box(root,"Corner bastion",new Vector3(side*15.3f,12.9f,-1.7f),new Vector3(3.8f,8.2f,5.0f),stone);
  }
  Box(root,"Gate recess",new Vector3(0,12.30f,-3.5f),new Vector3(4.5f,5.7f,.28f),dark);
  Box(root,"Gate upper wall",new Vector3(0,16.25f,-2.8f),new Vector3(4.6f,2.4f,3.8f),stone);
  Geometry.Arch(root,"Fortified entrance arch",new Vector3(0,13.50f,-5.32f),Quaternion.identity,1.85f,1.75f,.5f,.75f,17,trim);
  for(int j=-1;j<=1;j+=2)Box(root,"Gate jamb",new Vector3(j*2.08f,11.8f,-5.32f),new Vector3(.48f,3.4f,.76f),trim);
  var bridge=Box(root,"Raised approach bridge",new Vector3(0,4.4f,-14.5f),new Vector3(3.8f,1.05f,17.5f),stone);bridge.localRotation=Quaternion.Euler(-28,0,0);
  return root;
 }
 public Transform BuildObstacle(Transform parent,Vector3 position,CoursePlanner.Kind kind){
  var imported=MarketModelAssets.Create(parent,position,kind,this);if(imported)return imported;
  var root=new GameObject("Market "+kind).transform;root.SetParent(parent,false);root.localPosition=position;
  var wood=Mat("cedar",new Color(.49f,.31f,.18f));var iron=Mat("iron",new Color(.15f,.15f,.13f));var clay=Mat("terracotta",new Color(.60f,.34f,.20f));
  var cream=Mat("canvas",new Color(.90f,.83f,.66f));var rug=Mat("rug",new Color(.65f,.20f,.14f));var brass=Mat("brass",new Color(.72f,.48f,.19f));
  switch(kind){
   case CoursePlanner.Kind.Barrel:
    Geometry.Profile(root,"Oak barrel",Vector3.zero,"obstacle barrel",new[]{new Vector3(0,.35f,.35f),new Vector3(.10f,.44f,.44f),new Vector3(.55f,.52f,.52f),new Vector3(1,.44f,.44f),new Vector3(1.08f,.35f,.35f)},wood,24);
    for(int k=0;k<3;k++)Part(root,"Forged hoop",PrimitiveType.Cylinder,new Vector3(0,.16f+k*.38f,0),new Vector3(k==1?1.06f:.96f,.035f,k==1?1.06f:.96f),iron);
    Part(root,"Barrel lid",PrimitiveType.Cylinder,new Vector3(0,1.08f,0),new Vector3(.72f,.035f,.72f),wood);
    break;
   case CoursePlanner.Kind.Handcart:
    Box(root,"Cart bed",new Vector3(0,.60f,0),new Vector3(1.26f,.17f,1.16f),wood);
    Box(root,"Cart load",new Vector3(0,.86f,0),new Vector3(1.03f,.42f,.94f),cream);
    for(int side=-1;side<=1;side+=2){
     var wheel=Part(root,"Wooden cart wheel",PrimitiveType.Cylinder,new Vector3(side*.70f,.31f,0),new Vector3(.62f,.075f,.62f),wood);wheel.localRotation=Quaternion.Euler(0,0,90);
     var hub=Part(root,"Cart wheel hub",PrimitiveType.Cylinder,new Vector3(side*.79f,.31f,0),new Vector3(.25f,.055f,.25f),iron);hub.localRotation=Quaternion.Euler(0,0,90);
     Box(root,"Cart rails",new Vector3(side*.61f,.80f,0),new Vector3(.08f,.27f,1.19f),wood);
    }
    for(int k=0;k<3;k++)Part(root,"Clay cargo",PrimitiveType.Sphere,new Vector3((k-1)*.31f,1.04f,.05f),new Vector3(.29f,.30f,.29f),clay);
    break;
   case CoursePlanner.Kind.Canopy:
   case CoursePlanner.Kind.HangingRug:
    // Independent stalls: each upright rests on a plinth at road level.
    bool canopy=kind==CoursePlanner.Kind.Canopy;
    Box(root,"Mortised lintel",new Vector3(0,1.99f,0),new Vector3(2.14f,.18f,.31f),wood);
    for(int side=-1;side<=1;side+=2){
     float x=side*.92f;
     Box(root,"Stone footing",new Vector3(x,.095f,0),new Vector3(.30f,.19f,.64f),Mat("footing",new Color(.54f,.46f,.34f),true));
     Box(root,"Cedar upright",new Vector3(x,1.06f,0),new Vector3(.15f,1.76f,.19f),wood);
     for(int j=0;j<2;j++)Box(root,"Foot and cap ironwork",new Vector3(x,.25f+j*1.57f,0),new Vector3(.174f,.11f,.214f),iron);
     var brace=Box(root,"Knee brace",new Vector3(side*.74f,1.74f,0),new Vector3(.086f,.54f,.11f),wood);
     brace.localRotation=Quaternion.Euler(0,0,-side*45);
     Box(root,"Brass pin",new Vector3(x,1.99f,-.161f),new Vector3(.078f,.078f,.022f),brass);
    }
    if(canopy){
     for(int j=0;j<9;j++){
      var fabric=j%2==0?rug:cream;
      var roof=Box(root,"Striped awning",new Vector3((j-4)*.23f,2.095f,-.13f),new Vector3(.231f,.08f,.88f),fabric);
      roof.localRotation=Quaternion.Euler(-14,0,0);
      Box(root,"Awning drop",new Vector3((j-4)*.23f,1.715f,-.54f),new Vector3(.231f,.56f,.052f),fabric);
     }
    }else{
     Box(root,"Knotted rug",new Vector3(0,1.71f,-.17f),new Vector3(1.63f,.59f,.056f),rug);
     for(int row=0;row<2;row++)Box(root,"Woven braid",new Vector3(0,1.48f+row*.36f,-.204f),new Vector3(1.59f,.034f,.015f),cream);
     for(int j=-3;j<=3;j++){
      var motif=Box(root,"Woven diamond",new Vector3(j*.22f,1.66f,-.208f),new Vector3(.125f,.125f,.017f),j%2==0?cream:brass);
      motif.localRotation=Quaternion.Euler(0,0,45);
     }
    }
    break;
   default:
    var crate=Box(root,"Cedar shipping crate",new Vector3(0,.55f,0),new Vector3(1.55f,1.1f,1.1f),wood);DecorateCrate(crate);break;
  }
  // Procedural props are scenery geometry; runner collisions are swept in code.
  return root;
 }
 public void DecorateCrate(Transform crate){var m=Mat("crate trim",new Color(.23f,.13f,.06f));for(int i=-1;i<=1;i+=2)Box(crate,"Crate brace",new Vector3(i*.38f,0,-.51f),new Vector3(.12f,1,.04f),m);}
 public void DecorateBarrier(Transform barrier){
  var trim=Mat("crate trim",new Color(.23f,.13f,.06f));var iron=Mat("iron",new Color(.15f,.15f,.13f));
  for(int side=-1;side<=1;side+=2){Box(barrier,"Iron band",new Vector3(side*.32f,0,-.52f),new Vector3(.075f,1.04f,.04f),iron);Box(barrier,"Upper bracket",new Vector3(side*.44f,.60f,0),new Vector3(.06f,.22f,.65f),trim);}
 }
 public void SetLanternGlow(float night){
  if(!mats.TryGetValue("lantern glass",out var glass))return;
  glass.EnableKeyword("_EMISSION");
  glass.SetColor("_EmissionColor",new Color(1f,.48f,.12f)*Mathf.Clamp01(night)*1.6f);
 }
 public void Dispose(){foreach(var m in mats.Values)UnityEngine.Object.Destroy(m);foreach(var t in textures)UnityEngine.Object.Destroy(t);Geometry.Dispose();}
}
}
