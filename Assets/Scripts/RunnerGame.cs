using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
public sealed class RunnerGame : MonoBehaviour {
 const float LaneWidth=2.4f, TileLength=24f;
 readonly Queue<GameObject> tiles=new Queue<GameObject>();
 readonly List<Pickup> pickups=new List<Pickup>();
 readonly List<Obstacle> obstacles=new List<Obstacle>();
 readonly Dictionary<Color,Material> materials=new Dictionary<Color,Material>();
 [SerializeField] GameObject characterPrefab; [SerializeField] ArtCatalog artCatalog; Transform world,player,body,citadel; RunnerAudio audioFx; float saveTimer,stepTimer; Animator characterAnimator; Camera cam; Light sun; SoukArt art; RunnerFigure figure;
 int lane,coins,best,wallet,selected; bool menu=true; float shield,grace,chaseGap,magnet,multiplier; int bonusScore; DailyProgress daily; RunnerFigure pursuer; readonly string[] names={"Souk Runner","Merchant","Night Guard"}; float distance,speed,vertical,jumpY,slide,nextZ; bool ended,paused;
 Vector2 touchStart; bool tracking;
 struct Pickup { public Transform t; public int kind; }
 struct Obstacle { public Transform t; public int lane; public bool overhead; }
 void Start(){audioFx=gameObject.AddComponent<RunnerAudio>();daily=new DailyProgress();quality=Mathf.Clamp(PlayerPrefs.GetInt("HaraQuality",1),0,2);ApplyQuality();AudioListener.volume=PlayerPrefs.GetFloat("HaraVolume",1); best=PlayerPrefs.GetInt("HaraRunBest",0);wallet=PlayerPrefs.GetInt("HaraRunWallet",0);selected=Mathf.Clamp(PlayerPrefs.GetInt("HaraRunCharacter",0),0,2); Setup();}
 void Setup(){
 if(world){world.gameObject.SetActive(false);Destroy(world.gameObject);} PlayerPrefs.Save();
 tiles.Clear(); pickups.Clear(); obstacles.Clear();
 world=new GameObject("Generated world").transform;
 lane=1;coins=0;distance=0;speed=8;vertical=0;jumpY=0;slide=0;nextZ=0;ended=false;paused=false;tracking=false;shield=0;magnet=0;multiplier=0;bonusScore=0;grace=0;chaseGap=4;stepTimer=0;saveTimer=0;
 player=new GameObject("Runner").transform;player.SetParent(world);
 if(art==null) art=new SoukArt(); figure=null; characterAnimator=null; var chosen=artCatalog?artCatalog.Character(selected):null;if(!chosen)chosen=characterPrefab;if(chosen){body=Instantiate(chosen,player).transform;body.localPosition=Vector3.zero;body.localRotation=Quaternion.identity;characterAnimator=body.GetComponentInChildren<Animator>();if(characterAnimator)characterAnimator.applyRootMotion=false;}else{figure=new RunnerFigure(art,player,selected);body=figure.Root;} citadel=artCatalog&&artCatalog.citadel?Instantiate(artCatalog.citadel,world).transform:art.BuildCitadel(world);pursuer=new RunnerFigure(art,world,2);pursuer.Root.name="Market guard";
 if(!cam){var c=new GameObject("Runner camera");cam=c.AddComponent<Camera>();cam.fieldOfView=65;c.AddComponent<AudioListener>();cam.farClipPlane=140;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.65f,.78f,.87f);
 var l=new GameObject("Sun").AddComponent<Light>();sun=l;l.type=LightType.Directional;l.intensity=1.25f;l.color=new Color(1,.87f,.70f);l.shadows=LightShadows.Soft;RenderSettings.ambientLight=new Color(.58f,.58f,.58f);RenderSettings.fog=true;RenderSettings.fogColor=cam.backgroundColor;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=35;RenderSettings.fogEndDistance=115;l.transform.rotation=Quaternion.Euler(45,-35,0);}
 for(int i=0;i<6;i++) SpawnTile();
 Follow(true);
 }
 GameObject Shape(PrimitiveType type,string name,Transform parent,Vector3 pos,Vector3 scale,Color color){
 var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;
 if(!materials.TryGetValue(color,out var m)){m=new Material(Shader.Find("Standard"));m.color=color;materials.Add(color,m);}
 o.GetComponent<Renderer>().sharedMaterial=m;var collider=o.GetComponent<Collider>();if(collider) collider.enabled=false;return o;
 }
 void SpawnTile(){
 float z=nextZ;nextZ+=TileLength;
 var root=new GameObject("Souk segment");root.transform.SetParent(world);root.transform.position=new Vector3(0,0,z);tiles.Enqueue(root);
 var wood=new Color(.38f,.23f,.12f); var scenery=new GameObject("Static scenery");scenery.transform.SetParent(root.transform,false);int segmentIndex=Mathf.RoundToInt(z/TileLength);var prefab=artCatalog?artCatalog.Street(segmentIndex):null;if(prefab){var instance=Instantiate(prefab,scenery.transform);instance.transform.localPosition=Vector3.zero;instance.transform.localRotation=Quaternion.identity;}else art.BuildStreet(scenery.transform,segmentIndex);StaticBatchingUtility.Combine(scenery);
 for(int j=0;j<3;j++){
 float p=5+j*7;if(z==0&&j==0)continue;
 int blocked=Random.Range(0,3);bool overhead=Random.value<.35f;
 var o=Shape(PrimitiveType.Cube,overhead?"Overhead barrier":"Market crate",root.transform,new Vector3((blocked-1)*LaneWidth,overhead?1.65f:.55f,p),new Vector3(1.65f,overhead?.55f:1.1f,1.1f),wood);
 if(!overhead) art.DecorateCrate(o.transform); obstacles.Add(new Obstacle{t=o.transform,lane=blocked,overhead=overhead});
 int safe=(blocked+Random.Range(1,3))%3;
 if(j==1&&z>=24&&Mathf.RoundToInt(z/TileLength)%3==0){int kind=Random.Range(1,4);Color color=kind==1?Color.cyan:kind==2?new Color(.9f,.2f,.8f):Color.green;var power=Shape(PrimitiveType.Sphere,"Power pickup",root.transform,new Vector3((safe-1)*LaneWidth,1.05f,p),Vector3.one*.65f,color);pickups.Add(new Pickup{t=power.transform,kind=kind});continue;}
 for(int k=0;k<3;k++){var coin=Shape(PrimitiveType.Cylinder,"Gold lira",root.transform,new Vector3((safe-1)*LaneWidth,.85f,p-2+k*1.2f),new Vector3(.42f,.08f,.42f),new Color(1,.68f,.08f));coin.transform.localRotation=Quaternion.Euler(90,0,0);pickups.Add(new Pickup{t=coin.transform});}
 }
 }
 void Update(){
 if(Input.GetKeyDown(KeyCode.R)){menu=false;Setup();return;}
 if(Input.GetKeyDown(KeyCode.Escape))paused=!paused;
 if(ended||paused||menu||settings){tracking=false;return;}
 if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A)) Move(-1);
 if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)) Move(1);
 if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.Space)) Jump();
 if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S)) Slide();
 if(Input.touchCount>0){var t=Input.GetTouch(0);if(t.phase==TouchPhase.Began){touchStart=t.position;tracking=true;}if(tracking&&(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)){tracking=false;var d=t.position-touchStart;if(t.phase==TouchPhase.Ended&&d.magnitude>Mathf.Max(25,Screen.width*.05f)){if(Mathf.Abs(d.x)>Mathf.Abs(d.y))Move(d.x>0?1:-1);else if(d.y>0)Jump();else Slide();}}}
 float dt=Mathf.Min(Time.deltaTime,.05f);float oldDistance=distance;float oldX=player.position.x;speed=Mathf.Min(20,speed+dt*.12f);distance+=speed*dt;daily.AddDistance(speed*dt);magnet=Mathf.Max(0,magnet-dt);multiplier=Mathf.Max(0,multiplier-dt);shield=Mathf.Max(0,shield-dt);grace=Mathf.Max(0,grace-dt);chaseGap=Mathf.MoveTowards(chaseGap,4,dt*.35f);
 if(jumpY>0||vertical>0){vertical-=24*dt;jumpY=Mathf.Max(0,jumpY+vertical*dt);if(jumpY==0)vertical=0;}
 slide=Mathf.Max(0,slide-dt);saveTimer+=dt;if(saveTimer>=10){PlayerPrefs.Save();saveTimer=0;}stepTimer-=dt;if(stepTimer<=0&&jumpY<=0&&slide<=0){audioFx.Step();stepTimer=2.6f/speed;}
 player.position=new Vector3(Mathf.MoveTowards(player.position.x,(lane-1)*LaneWidth,12*dt),jumpY,distance);
 if(figure!=null)figure.Pose(distance,slide>0,jumpY>0);else if(characterAnimator){foreach(var p in characterAnimator.parameters){if(p.name=="Speed"&&p.type==AnimatorControllerParameterType.Float)characterAnimator.SetFloat(p.name,speed);if(p.name=="Slide"&&p.type==AnimatorControllerParameterType.Bool)characterAnimator.SetBool(p.name,slide>0);if(p.name=="Jump"&&p.type==AnimatorControllerParameterType.Bool)characterAnimator.SetBool(p.name,jumpY>0);}}
 for(int i=pickups.Count-1;i>=0;i--){var t=pickups[i].t;if(!t||t.position.z<distance-3){pickups.RemoveAt(i);continue;}if(pickups[i].kind>0)t.Rotate(0,90*dt,0);else t.Rotate(0,120*dt,0,Space.World);if(t.position.z>=oldDistance-.7f&&t.position.z<=distance+.7f&&((magnet>0&&pickups[i].kind==0)||(Mathf.Abs(t.position.x-player.position.x)<.65f&&jumpY<1.2f))){int kind=pickups[i].kind;if(kind==1)magnet=15;else if(kind==2)multiplier=20;else if(kind==3)shield=12;else{coins++;wallet++;daily.AddCoin();if(multiplier>0)bonusScore+=10;PlayerPrefs.SetInt("HaraRunWallet",wallet);}audioFx.Coin();Destroy(t.gameObject);pickups.RemoveAt(i);}}
 for(int i=obstacles.Count-1;i>=0;i--){var o=obstacles[i];if(!o.t||o.t.position.z<distance-3){obstacles.RemoveAt(i);continue;}if(o.t.position.z>=oldDistance-.75f&&o.t.position.z<=distance+.75f&&Mathf.Abs(o.t.position.x-Mathf.Lerp(oldX,player.position.x,Mathf.InverseLerp(oldDistance,distance,o.t.position.z)))<1f&&(o.overhead?slide<=0:jumpY<1.15f)){obstacles.RemoveAt(i);if(grace>0)continue;audioFx.Hit();if(shield>0){shield=0;grace=1;continue;}if(chaseGap>2){chaseGap=1.2f;grace=1.5f;speed=Mathf.Max(8,speed-3);continue;}ended=true;best=Mathf.Max(best,Score);PlayerPrefs.SetInt("HaraRunBest",best);PlayerPrefs.Save();break;}}
 while(nextZ-distance<120)SpawnTile();
 while(tiles.Count>0&&tiles.Peek().transform.position.z+TileLength<distance-12)Destroy(tiles.Dequeue());
 Follow(false);
 }
 int Score=>Mathf.FloorToInt(distance)+coins*10+bonusScore;
 bool Buy(int price){if(wallet<price)return false;wallet-=price;PlayerPrefs.SetInt("HaraRunWallet",wallet);PlayerPrefs.Save();return true;}
 bool Unlocked(int i)=>i==0||PlayerPrefs.GetInt("HaraRunUnlock"+i,0)==1;
 void Move(int d){lane=Mathf.Clamp(lane+d,0,2);}
 void Jump(){if(jumpY<=0&&slide<=0){vertical=10;audioFx.Jump();}}
 void Slide(){if(jumpY<=0)slide=.85f;}
 void Follow(bool snap){float dusk=(1-Mathf.Cos(distance/550f))*0.5f;cam.backgroundColor=Color.Lerp(new Color(.65f,.78f,.87f),new Color(.35f,.29f,.37f),dusk);RenderSettings.fogColor=cam.backgroundColor;if(sun){sun.color=Color.Lerp(new Color(1,.87f,.70f),new Color(1,.56f,.32f),dusk);sun.intensity=Mathf.Lerp(1.25f,.65f,dusk);}if(pursuer!=null){pursuer.Root.position=new Vector3(player.position.x*.7f,0,distance-chaseGap);pursuer.Pose(distance,false,false);}if(citadel)citadel.position=new Vector3(0,0,distance+94);var target=new Vector3(player.position.x*.45f,4.5f,distance-7);cam.transform.position=snap?target:Vector3.Lerp(cam.transform.position,target,1-Mathf.Exp(-12*Time.deltaTime));cam.transform.LookAt(new Vector3(player.position.x*.25f,1.4f,distance+8));}
 void OnApplicationPause(bool value){if(value){PlayerPrefs.Save();if(!menu&&!ended)paused=true;}}
 void OnApplicationQuit(){PlayerPrefs.Save();}
 RunnerSkin ui; bool settings; int quality=1;
 void ApplyQuality(){Application.targetFrameRate=quality==0?30:60;QualitySettings.shadowDistance=quality==0?0:quality==1?25:45;PlayerPrefs.SetInt("HaraQuality",quality);}
 void OnGUI(){float s=Mathf.Min(Screen.width/480f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(s,s,1));float w=Screen.width/s,h=Screen.height/s;if(ui==null)ui=new RunnerSkin();var previous=GUI.skin;GUI.skin=ui.Skin;try{if(settings){GUI.Box(new Rect(w*.1f,h*.2f,w*.8f,h*.6f),"SETTINGS");GUI.Label(new Rect(w*.2f,h*.3f,w*.6f,40),"Sound");float volume=GUI.HorizontalSlider(new Rect(w*.2f,h*.36f,w*.6f,30),AudioListener.volume,0,1);if(volume!=AudioListener.volume){AudioListener.volume=volume;PlayerPrefs.SetFloat("HaraVolume",volume);}GUI.Label(new Rect(w*.2f,h*.43f,w*.6f,40),"Graphics");for(int i=0;i<3;i++){if(GUI.Button(new Rect(w*.2f,h*.49f+i*44,w*.6f,40),(quality==i?"[X] ":"")+new[]{"Low / 30 FPS","Medium / 60 FPS","High / 60 FPS"}[i])){quality=i;ApplyQuality();}}if(GUI.Button(new Rect(w*.2f,h*.69f,w*.6f,44),"Back")){settings=false;PlayerPrefs.Save();}return;}if(menu){if(GUI.Button(new Rect(w-126,16,110,42),"Settings"))settings=true;GUI.Box(new Rect(w*.1f,h*.22f,w*.8f,h*.55f),"HARA RUN");GUI.Label(new Rect(w*.2f,h*.30f,w*.6f,40),"Wallet: "+wallet+"   Best: "+best);for(int i=0;i<3;i++){if(GUI.Button(new Rect(w*.2f,h*.37f+i*48,w*.6f,42),(selected==i?"[X] ":"")+names[i]+(Unlocked(i)?"":" - "+(i*100)+" L"))){if(Unlocked(i)||Buy(i*100)){PlayerPrefs.SetInt("HaraRunUnlock"+i,1);selected=i;PlayerPrefs.SetInt("HaraRunCharacter",i);Setup();}}}GUI.Label(new Rect(w*.15f,h*.12f,w*.7f,36),daily.Label);if(daily.Ready&&GUI.Button(new Rect(w*.2f,h*.17f,w*.6f,36),"Claim 50 lira")){wallet+=daily.Claim();PlayerPrefs.SetInt("HaraRunWallet",wallet);PlayerPrefs.Save();}if(GUI.Button(new Rect(w*.2f,h*.65f,w*.6f,50),"Start run")){menu=false;Setup();}return;}GUI.Label(new Rect(16,12,w-100,36),"Score: "+Score+"   Lira: "+coins);GUI.Label(new Rect(16,h-44,w-32,40),Mathf.FloorToInt(distance)+" m | "+(chaseGap<2?"Guard close!":"Keep running"));if(GUI.Button(new Rect(w-80,12,64,40),paused?"Play":"II"))paused=!paused;if(!ended&&!paused){if(GUI.Button(new Rect(16,106,180,42),magnet>0?"Magnet "+Mathf.CeilToInt(magnet):"Magnet: 30 lira")&&magnet<=0&&Buy(30))magnet=15;if(GUI.Button(new Rect(16,152,180,42),multiplier>0?"2x coins "+Mathf.CeilToInt(multiplier):"2x coin score: 25")&&multiplier<=0&&Buy(25))multiplier=20;if(GUI.Button(new Rect(16,60,180,42),shield>0?"Shield "+Mathf.CeilToInt(shield):"Shield: 20 lira")&&shield<=0&&wallet>=20){wallet-=20;shield=12;PlayerPrefs.SetInt("HaraRunWallet",wallet);PlayerPrefs.Save();}}if(ended||paused){GUI.Box(new Rect(w/2-150,h/2-90,300,180),ended?"Run ended":"Paused");GUI.Label(new Rect(w/2-130,h/2-50,260,40),"Score: "+Score+"   Best: "+best);if(GUI.Button(new Rect(w/2-110,h/2+10,220,50),ended?"Restart":"Resume")){if(ended)Setup();else paused=false;}if(GUI.Button(new Rect(w/2-90,h/2+64,180,30),"Main menu")){menu=true;Setup();}}}finally{GUI.skin=previous;}}
 void OnDestroy(){PlayerPrefs.Save();ui?.Dispose();art?.Dispose();foreach(var m in materials.Values)if(m)Destroy(m);}
 }}
