using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
public sealed class RunnerGame : MonoBehaviour {
 const float LaneWidth=2.4f, TileLength=24f;
 sealed class TileInstance { public GameObject root,gameplay;public string key;public Light lamp; }
 readonly Queue<TileInstance> tiles=new Queue<TileInstance>();
 readonly Dictionary<string,Stack<TileInstance>> tilePool=new Dictionary<string,Stack<TileInstance>>();
 int runSeed;float originZ,impactPulse,visualLean;
 float LocalDistance=>distance-originZ;
 Texture2D menuArt,rosterArt,abbasPhoto,samerPhoto;
 readonly Texture2D[] humanPortraits=new Texture2D[3];
 readonly Texture2D[] modelPortraits=new Texture2D[3];int portraitIndex;bool portraitsDone;
 Font arabicFont;
 bool castReferences;
 readonly RoadsideCharacter[] defaultCast=new RoadsideCharacter[HaraCast.RoadsideCount];
 readonly List<RoadsideActor> residents=new List<RoadsideActor>();
 RoadsideActor activeResident;float subtitleTime;bool residentsPaused;

 static readonly string[] QualityNames={"منخفضة - 30 إطار","متوسطة - 60 إطار","عالية - 60 إطار"};
 readonly List<Pickup> pickups=new List<Pickup>();
 readonly List<Obstacle> obstacles=new List<Obstacle>();
 MarketLoot loot; MarketObjectPool marketPool; PickupEffects effects; float lootClock,coinAngle,awardTime; string award;
 [SerializeField] GameObject characterPrefab; [SerializeField] ArtCatalog artCatalog; Transform world,player,body,citadel; RunnerAudio audioFx; float saveTimer,stride,landing;
 struct Trail { public float z,x,y,phase,air,duck,land,jumpPhase; }
 readonly Queue<Trail> trail=new Queue<Trail>();
 Trail lastTrail; Animator characterAnimator; float characterAnimatorSpeed=1; bool animatorSpeed,animatorSlide,animatorJump; static readonly int SpeedParam=Animator.StringToHash("Speed"), SlideParam=Animator.StringToHash("Slide"), JumpParam=Animator.StringToHash("Jump"); Camera cam; Light sun; Material cycleSky; SoukArt art; RunnerFigure figure;
 int lane,coins,best,wallet,selected; bool menu=true; const float chaseGap=4; float magnet,multiplier; float bonusScore; DailyProgress daily; RunnerFigure pursuer; float distance,speed,jumpY,slide,nextZ,jumpClock=-1,laneVelocity,jumpBuffer,slideBuffer; bool ended,paused;
 Vector2 touchStart; bool tracking;
 struct Pickup { public Transform t; public int kind; }
 struct Obstacle { public Transform t; public CoursePlanner.Kind kind; }
 void Start(){if(!artCatalog)artCatalog=Resources.Load<ArtCatalog>("HaraArtCatalog");menuArt=Resources.Load<Texture2D>("Art/MenuBazaar");rosterArt=Resources.Load<Texture2D>("Art/CharacterRoster");abbasPhoto=Resources.Load<Texture2D>("Art/Cast/AbbasAlNoory");samerPhoto=Resources.Load<Texture2D>("Art/Cast/SamerAlMasry");arabicFont=Resources.Load<Font>("Fonts/NotoNaskhArabic-Regular");for(int i=0;i<3;i++)humanPortraits[i]=Resources.Load<Texture2D>("Art/Characters/Runner"+i);
 for(int i=0;i<defaultCast.Length;i++)defaultCast[i]=HaraCast.Resident(i,artCatalog?artCatalog.Roadside(i):null);audioFx=gameObject.AddComponent<RunnerAudio>();daily=new DailyProgress();quality=Mathf.Clamp(PlayerPrefs.GetInt("HaraQuality",1),0,2);ApplyQuality();AudioListener.volume=PlayerPrefs.GetFloat("HaraVolume",1); best=PlayerPrefs.GetInt("HaraRunBest",0);wallet=PlayerPrefs.GetInt("HaraRunWallet",0);selected=Mathf.Clamp(PlayerPrefs.GetInt("HaraRunCharacter",0),0,2); Setup();}
 void Setup(){
 if(world){world.gameObject.SetActive(false);Destroy(world.gameObject);} daily?.Flush();PlayerPrefs.Save();
 tiles.Clear();tilePool.Clear(); pickups.Clear(); obstacles.Clear();runSeed=menu?81342:System.Environment.TickCount;residents.Clear();activeResident=null;subtitleTime=0;residentsPaused=false;
 world=new GameObject("Generated world").transform;
 effects=world.gameObject.AddComponent<PickupEffects>();
 lane=1;coins=0;distance=0;originZ=0;impactPulse=0;visualLean=0;speed=8;jumpClock=-1;jumpY=0;slide=0;laneVelocity=0;jumpBuffer=0;slideBuffer=0;nextZ=0;ended=false;paused=false;tracking=false;magnet=0;multiplier=0;bonusScore=0;lootClock=0;coinAngle=0;stride=0;landing=0;trail.Clear();lastTrail=new Trail{jumpPhase=-1};awardTime=0;saveTimer=0;
 player=new GameObject("Runner").transform;player.SetParent(world);
 if(loot==null)loot=new MarketLoot();if(art==null) art=new SoukArt();marketPool=new MarketObjectPool(world,art,loot); figure=null; characterAnimator=null;animatorSpeed=animatorSlide=animatorJump=false; var chosen=artCatalog?artCatalog.Character(selected):null;if(!chosen)chosen=HaraCast.RunnerPrefab(HaraCast.PlayerId(selected));if(!chosen)chosen=characterPrefab;if(chosen){body=Instantiate(chosen,player).transform;body.localPosition=Vector3.zero;body.localRotation=Quaternion.identity;characterAnimator=body.GetComponentInChildren<Animator>();if(characterAnimator){characterAnimatorSpeed=characterAnimator.speed;characterAnimator.applyRootMotion=false;if(characterAnimator.runtimeAnimatorController)foreach(var p in characterAnimator.parameters){if(p.nameHash==SpeedParam&&p.type==AnimatorControllerParameterType.Float)animatorSpeed=true;if(p.nameHash==SlideParam&&p.type==AnimatorControllerParameterType.Bool)animatorSlide=true;if(p.nameHash==JumpParam&&p.type==AnimatorControllerParameterType.Bool)animatorJump=true;}}}else{figure=new RunnerFigure(art,player,selected,null,HaraCast.PlayerId(selected));body=figure.Root;} citadel=artCatalog&&artCatalog.citadel?Instantiate(artCatalog.citadel,world).transform:art.BuildCitadel(world);var guardModel=artCatalog&&artCatalog.castVersion==HaraCast.Version?artCatalog.chaser:null;if(!guardModel)guardModel=HaraCast.RunnerPrefab(HaraCast.ChaserId);pursuer=new RunnerFigure(art,world,2,guardModel,HaraCast.ChaserId);pursuer.Root.name=HaraCast.ChaserName+(guardModel?"":" (نموذج مؤقت)");
 if(!cam){var c=new GameObject("Runner camera");cam=c.AddComponent<Camera>();cam.fieldOfView=65;c.AddComponent<AudioListener>();cam.farClipPlane=140;cam.clearFlags=CameraClearFlags.Skybox;cam.backgroundColor=new Color(.65f,.78f,.87f);
 var l=new GameObject("Sun").AddComponent<Light>();sun=l;l.type=LightType.Directional;l.intensity=1.25f;l.color=new Color(1,.87f,.70f);l.shadows=LightShadows.Soft;RenderSettings.ambientLight=new Color(.58f,.58f,.58f);RenderSettings.fog=true;RenderSettings.fogColor=cam.backgroundColor;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=95;RenderSettings.fogEndDistance=140;l.transform.rotation=Quaternion.Euler(45,-35,0);}
 for(int i=0;i<6;i++) SpawnTile();
 audioFx.ResetAmbience(!menu);
 Follow(true);
 }
 void SpawnTile(){
 float z=nextZ;nextZ+=TileLength;int segmentIndex=Mathf.RoundToInt(z/TileLength);int variant=segmentIndex%4;
 var prefab=artCatalog?artCatalog.Street(segmentIndex):null;
 string key=prefab?"prefab:"+prefab.GetInstanceID():"souk:"+variant;
 TileInstance tile;
 if(tilePool.TryGetValue(key,out var pool)&&pool.Count>0){
  tile=pool.Pop();tile.root.transform.position=new Vector3(0,0,z-originZ);tile.root.SetActive(true);
 }else{
  tile=new TileInstance{root=new GameObject("Souk segment"),key=key};tile.root.transform.SetParent(world,false);tile.root.transform.position=new Vector3(0,0,z-originZ);
  var scenery=new GameObject("Static scenery");scenery.transform.SetParent(tile.root.transform,false);
  if(prefab){var instance=Instantiate(prefab,scenery.transform);instance.transform.localPosition=Vector3.zero;instance.transform.localRotation=Quaternion.identity;}
  else{art.BuildStreet(scenery.transform,variant);if(!ProceduralTileMesh.TryMerge(scenery.transform))StaticBatchingUtility.Combine(scenery);}
 }
 if(!tile.lamp){var lamp=new GameObject("Market night lantern");lamp.transform.SetParent(tile.root.transform,false);lamp.transform.localPosition=new Vector3(-3.1f,3.1f,12f);tile.lamp=lamp.AddComponent<Light>();tile.lamp.type=LightType.Point;tile.lamp.range=13;tile.lamp.color=new Color(1,.66f,.30f);tile.lamp.intensity=0;tile.lamp.shadows=LightShadows.None;}
 tiles.Enqueue(tile);
 tile.gameplay=new GameObject("Gameplay objects");tile.gameplay.transform.SetParent(tile.root.transform,false);
 var parent=tile.gameplay.transform;
 if(segmentIndex%2==0){
  int visit=segmentIndex/2,role=HaraCast.ResidentSlot(visit),side=visit%2==0?-1:1;
  var data=defaultCast[role];
  if(data.prefab||HaraCast.HasDedicatedModel(HaraCast.ResidentId(role))||!HaraCast.RequiresModel(role))residents.Add(new RoadsideActor(art,parent,new Vector3(side*3.86f,.16f,9f),side,role,data,visit/HaraCast.RoadsideCount));
 }
 foreach(var row in CoursePlanner.Plan(runSeed,segmentIndex)){
  if(row.Skip)continue;float p=row.Z;int blocked=row.BlockedLane,safe=row.SafeLane;
  AddObstacle(parent,blocked,p,row.ObstacleKind);
  if(row.SecondBlockedLane>=0)AddObstacle(parent,row.SecondBlockedLane,p,row.SecondKind);
  if(row.PowerKind>0){int kind=row.PowerKind;var power=marketPool.Pickup(parent,kind,new Vector3((safe-1)*LaneWidth,1.05f,p));pickups.Add(new Pickup{t=power,kind=kind});continue;}
  for(int k=0;k<3;k++){
   var coin=marketPool.Pickup(parent,0,new Vector3((safe-1)*LaneWidth,.85f,p-2+k*1.2f));pickups.Add(new Pickup{t=coin});
  }
 }
 }
 void AddObstacle(Transform parent,int blocked,float z,CoursePlanner.Kind kind){
  var o=marketPool.Obstacle(parent,kind,new Vector3((blocked-1)*LaneWidth,0,z));
  obstacles.Add(new Obstacle{t=o,kind=kind});
 }
 void RecycleTile(TileInstance tile){
  tile.root.SetActive(false);
  if(tile.gameplay){
   var parent=tile.gameplay.transform;
   // Unregister before reuse, otherwise an old record could target a new tile's object.
   for(int i=pickups.Count-1;i>=0;i--)if(!pickups[i].t||pickups[i].t.parent==parent)pickups.RemoveAt(i);
   for(int i=obstacles.Count-1;i>=0;i--)if(!obstacles[i].t||obstacles[i].t.parent==parent)obstacles.RemoveAt(i);
   for(int i=residents.Count-1;i>=0;i--)if(!residents[i].Root||residents[i].Root.parent==parent){if(activeResident==residents[i]){activeResident=null;subtitleTime=0;}residents.RemoveAt(i);}
   tile.gameplay.SetActive(false);
   for(int i=parent.childCount-1;i>=0;i--)marketPool.TryRelease(parent.GetChild(i));
   Destroy(tile.gameplay);tile.gameplay=null;
  }
  if(!tilePool.TryGetValue(tile.key,out var pool)){pool=new Stack<TileInstance>();tilePool.Add(tile.key,pool);}
  if(pool.Count>=1)Destroy(tile.root);else pool.Push(tile);
 }
 bool OverHud(Vector2 point){
  Rect safe=Screen.safeArea;
  float scale=Mathf.Max(.1f,Mathf.Min(safe.width/480f,safe.height/800f));
  float x=(point.x-safe.x)/scale,y=(safe.yMax-point.y)/scale;
  return (x<200&&y>=102&&y<=198)||(x>safe.width/scale-85&&y<=56);
 }
 void Update(){
 if(menu&&!portraitsDone&&cam)BuildMenuPortrait();
 if(Input.GetKeyDown(KeyCode.R)&&!settings&&!castReferences){menu=false;Setup();return;}
 if(Input.GetKeyDown(KeyCode.Escape)){if(settings){settings=false;PlayerPrefs.Save();}else if(castReferences)castReferences=false;else if(!menu&&!ended)paused=!paused;}
 if(ended||paused||menu||settings||castReferences){if(ended&&!menu)effects.Tick(Mathf.Min(Time.deltaTime,.1f));if(characterAnimator)characterAnimator.speed=0;pursuer?.Pause(true);audioFx.SetAmbience(false,false);tracking=false;if(!residentsPaused){foreach(var resident in residents)resident.Pause(true);residentsPaused=true;}return;}
 if(characterAnimator)characterAnimator.speed=characterAnimatorSpeed;pursuer?.Pause(false);
 if(residentsPaused){foreach(var resident in residents)resident.Pause(false);residentsPaused=false;}audioFx.SetAmbience(true,activeResident!=null);
 if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A)) Move(-1);
 if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)) Move(1);
 if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.Space)) Jump();
 if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S)) Slide();
 if(Input.touchCount>0){var t=Input.GetTouch(0);if(t.phase==TouchPhase.Began){touchStart=t.position;tracking=!OverHud(t.position);}if(tracking&&t.phase!=TouchPhase.Canceled){var d=t.position-touchStart;if(d.magnitude>Mathf.Max(22,Mathf.Min(Screen.width,Screen.height)*.035f)){tracking=false;if(Mathf.Abs(d.x)>Mathf.Abs(d.y))Move(d.x>0?1:-1);else if(d.y>0)Jump();else Slide();}}if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)tracking=false;}else tracking=false;
 float dt=Mathf.Min(Time.deltaTime,.10f);float oldDistance=LocalDistance;float oldX=player.position.x;float oldY=jumpY;float oldDuck=DuckAmount(slide);speed=Mathf.Min(20,speed+dt*.12f);distance+=speed*dt;daily.AddDistance(speed*dt);bonusScore+=RunnerRules.DistanceBonus(speed,dt,multiplier);magnet=Mathf.Max(0,magnet-dt);multiplier=Mathf.Max(0,multiplier-dt);
 AdvanceMotion(dt);saveTimer+=dt;if(saveTimer>=10){daily.Flush();PlayerPrefs.Save();saveTimer=0;}
 float oldStride=stride;
 stride+=dt*Mathf.Lerp(3.2f,4.4f,Mathf.InverseLerp(8,20,speed));
 if((int)stride!=(int)oldStride&&jumpClock<0&&slide<=0)audioFx.Step();
 player.position=new Vector3(Mathf.SmoothDamp(player.position.x,(lane-1)*LaneWidth,ref laneVelocity,.085f,24f,dt),jumpY,LocalDistance);
 float lateral=dt>0?(player.position.x-oldX)/dt:0;
 visualLean=Mathf.Lerp(visualLean,Mathf.Clamp(-lateral*.85f,-9,9),1-Mathf.Exp(-11*dt));
 impactPulse=Mathf.MoveTowards(impactPulse,0,dt*3.4f);
 if(body)body.localRotation=Quaternion.Euler(0,0,visualLean);
 float duck=DuckAmount(slide);
 float air=jumpY/JumpHeight;
 float jumpPhase=jumpClock>=0?Mathf.Clamp01(jumpClock/JumpDuration):-1;
 if(dt>0&&pursuer!=null)trail.Enqueue(new Trail{z=distance,x=player.position.x,y=jumpY,phase=stride*Mathf.PI,air=air,duck=duck,land=landing,jumpPhase=jumpPhase});
 if(figure!=null)figure.Pose(stride*Mathf.PI,duck,air,landing,dt,jumpPhase);else if(characterAnimator){if(animatorSpeed)characterAnimator.SetFloat(SpeedParam,speed);if(animatorSlide)characterAnimator.SetBool(SlideParam,slide>0);if(animatorJump)characterAnimator.SetBool(JumpParam,jumpY>0);}
 awardTime=Mathf.Max(0,awardTime-dt);
 effects.Tick(dt);
 lootClock=Mathf.Repeat(lootClock+dt,Mathf.PI*2);coinAngle=Mathf.Repeat(coinAngle+dt*150f,360f);
 for(int i=pickups.Count-1;i>=0;i--){var t=pickups[i].t;if(!t||t.position.z<LocalDistance-3){pickups.RemoveAt(i);continue;}if(magnet>0&&pickups[i].kind==0&&t.position.z>LocalDistance-.7f&&t.position.z<LocalDistance+8){var target=player.position+Vector3.up*.85f+Vector3.forward*.25f;t.position=Vector3.MoveTowards(t.position,target,dt*(24f+speed));}
 t.localRotation=Quaternion.Euler(12,pickups[i].kind==0?Mathf.Repeat(coinAngle+t.localPosition.z*24,360):Mathf.Sin(lootClock*3+t.localPosition.z*.42f)*14f,0);if(t.position.z>=oldDistance-.7f&&t.position.z<=LocalDistance+.7f&&((magnet>0&&pickups[i].kind==0&&Vector3.Distance(t.position,player.position+Vector3.up*.85f)<1.05f)||(Mathf.Abs(t.position.x-Mathf.Lerp(oldX,player.position.x,Mathf.InverseLerp(oldDistance,LocalDistance,t.position.z)))<.65f&&Mathf.Abs(t.position.y-(.85f+Mathf.Lerp(oldY,jumpY,Mathf.InverseLerp(oldDistance,LocalDistance,t.position.z))))<.85f))){int kind=pickups[i].kind;if(kind>0){awardTime=1.35f;award=kind==1?"مغناطيس لمدة 15 ثانية":kind==2?"مضاعفة النقاط لمدة 20 ثانية":"ربحت 10 ليرات";}if(kind==1)magnet=15;else if(kind==2)multiplier=20;else if(kind==3){wallet+=10;coins+=10;if(multiplier>0)bonusScore+=100;for(int n=0;n<10;n++)daily.AddCoin();PlayerPrefs.SetInt("HaraRunWallet",wallet);}else{coins++;wallet++;daily.AddCoin();if(multiplier>0)bonusScore+=10;PlayerPrefs.SetInt("HaraRunWallet",wallet);}effects.Burst(t.position,kind);if(kind==0)audioFx.Coin();else audioFx.Reward();pickups.RemoveAt(i);marketPool.TryRelease(t);}}
 for(int i=obstacles.Count-1;i>=0;i--){
  var o=obstacles[i];if(!o.t||o.t.position.z<oldDistance-1.2f){obstacles.RemoveAt(i);continue;}
  if(!RunnerRules.ObstacleHit(o.kind,o.t.position,new Vector3(oldX,oldY,oldDistance),player.position,oldDuck,duck))continue;
  impactPulse=1;effects.Burst(player.position+Vector3.up*.8f,4);audioFx.Hit();ended=true;best=Mathf.Max(best,Score);PlayerPrefs.SetInt("HaraRunBest",best);daily.Flush();PlayerPrefs.Save();break;
 }

 while(tiles.Count>0&&tiles.Peek().root.transform.position.z+TileLength<LocalDistance-12)RecycleTile(tiles.Dequeue());
 while(nextZ-distance<120)SpawnTile();
 RebaseIfNeeded();
 TickResidents(dt);
 Follow(false);
 }
 int Score=>RunnerRules.Score(distance,coins,bonusScore);
 bool Buy(int price){if(wallet<price)return false;wallet-=price;PlayerPrefs.SetInt("HaraRunWallet",wallet);PlayerPrefs.Save();return true;}
 bool Unlocked(int i)=>i==0||PlayerPrefs.GetInt("HaraRunUnlock"+i,0)==1;
 void Move(int d){lane=Mathf.Clamp(lane+d,0,2);}
 const float JumpDuration=.86f,JumpHeight=1.85f,SlideDuration=1.05f;
 void Jump(){if(jumpClock<0){slide=0;StartJump();}else jumpBuffer=.15f;}
 void StartJump(){landing=0;jumpClock=0;jumpBuffer=0;audioFx.Jump();}
 void Slide(){jumpBuffer=0;if(jumpClock>=0){slideBuffer=.45f;jumpClock=Mathf.Max(jumpClock,JumpDuration-jumpClock);}else{if(slide<=0){audioFx.Slide();slide=SlideDuration;}slideBuffer=0;}}
 static float DuckAmount(float remaining)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min((SlideDuration-remaining)/.11f,remaining/.16f)));
 void AdvanceMotion(float dt){
  landing=Mathf.Max(0,landing-dt/.16f);jumpBuffer=Mathf.Max(0,jumpBuffer-dt);slide=Mathf.Max(0,slide-dt);
  if(jumpClock>=0){jumpClock+=dt*(slideBuffer>0?2.2f:1f);float u=Mathf.Clamp01(jumpClock/JumpDuration);jumpY=4*JumpHeight*u*(1-u);if(u>=1){audioFx.Land();landing=1;jumpClock=-1;jumpY=0;if(slideBuffer>0){audioFx.Slide();slide=SlideDuration;slideBuffer=0;}else if(jumpBuffer>0)StartJump();}}
  slideBuffer=Mathf.Max(0,slideBuffer-dt);
 }
 void RebaseIfNeeded(){
  // Shift only active world roots in whole-tile increments; distance/score and deterministic plan stay absolute.
  if(LocalDistance<960)return;
  float shift=Mathf.Floor(LocalDistance/TileLength)*TileLength;
  Vector3 delta=new Vector3(0,0,shift);
  foreach(var tile in tiles)tile.root.transform.position-=delta;
  player.position-=delta;if(cam)cam.transform.position-=delta;
  if(citadel)citadel.position-=delta;if(pursuer!=null)pursuer.Root.position-=delta;
  effects.Shift(delta);
  originZ+=shift;
 }
 void Follow(bool snap){
  float local=LocalDistance;
  // Start at noon; sunset at 300m, midnight at 600m, sunrise at 900m.
  float phase=Mathf.Repeat(distance/1200f+.25f,1f);
  float elevation=Mathf.Sin(phase*Mathf.PI*2f);
  float daylight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.12f,.45f,elevation));
  float twilight=Mathf.Clamp01(1-Mathf.Abs(elevation)*4);
  Color sky=Color.Lerp(new Color(.025f,.045f,.12f),new Color(.24f,.58f,.94f),daylight);
  sky=Color.Lerp(sky,new Color(.92f,.43f,.22f),twilight*.65f);
  cam.backgroundColor=sky;RenderSettings.fogColor=Color.Lerp(new Color(.045f,.055f,.10f),new Color(.66f,.74f,.82f),daylight);
  RenderSettings.fogStartDistance=Mathf.Lerp(65,105,daylight);RenderSettings.fogEndDistance=140;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
  RenderSettings.ambientLight=Color.Lerp(new Color(.12f,.16f,.28f),new Color(.68f,.70f,.74f),daylight);
  if(sun){sun.transform.rotation=Quaternion.Euler(phase*360f,-35,0);sun.color=Color.Lerp(new Color(1,.94f,.82f),new Color(1,.48f,.22f),twilight);sun.intensity=daylight*1.45f;}
  if(!cycleSky){var shader=Shader.Find("Skybox/Procedural");if(shader){cycleSky=new Material(shader);RenderSettings.skybox=cycleSky;}}
  if(cycleSky){cycleSky.SetColor("_SkyTint",sky);cycleSky.SetColor("_GroundColor",Color.Lerp(new Color(.03f,.04f,.08f),new Color(.48f,.40f,.30f),daylight));cycleSky.SetFloat("_Exposure",Mathf.Lerp(.12f,1.2f,daylight));RenderSettings.sun=sun;}
  foreach(var tile in tiles)if(tile.lamp){
   float night=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.10f,.22f,elevation));
   tile.lamp.intensity=night*2.4f;
   float lampDistance=Mathf.Abs(tile.root.transform.position.z+12-local);
   tile.lamp.enabled=night>.015f&&quality>0&&lampDistance<(quality==1?34:54);
  }
  art?.SetLanternGlow(1-daylight);
  if(pursuer!=null){
   float targetZ=distance-chaseGap;
   while(trail.Count>0&&trail.Peek().z<=targetZ) lastTrail=trail.Dequeue();
   Trail a=lastTrail,b=trail.Count>0?trail.Peek():a;
   float t=Mathf.InverseLerp(a.z,b.z,targetZ);
   pursuer.Root.position=new Vector3(Mathf.Lerp(a.x,b.x,t),Mathf.Lerp(a.y,b.y,t),local-chaseGap);
   float guardPhase=targetZ<0?targetZ*Mathf.PI*.4f:Mathf.Lerp(a.phase,b.phase,t);
   float guardJump=a.jumpPhase>=0&&b.jumpPhase>=0?Mathf.Lerp(a.jumpPhase,b.jumpPhase,t):(t<.5f?a.jumpPhase:b.jumpPhase);
   pursuer.Pose(guardPhase,Mathf.Lerp(a.duck,b.duck,t),Mathf.Lerp(a.air,b.air,t),Mathf.Lerp(a.land,b.land,t),Time.deltaTime,guardJump,speed);
  }
  if(citadel)citadel.position=new Vector3(0,0,local+94);
  float velocity01=Mathf.InverseLerp(8,20,speed);float desiredFov=Mathf.Lerp(62,71,velocity01);
  cam.fieldOfView=snap?desiredFov:Mathf.Lerp(cam.fieldOfView,desiredFov,1-Mathf.Exp(-4*Time.deltaTime));
  float shake=impactPulse*impactPulse;float sideShake=Mathf.Sin(Time.time*71f)*.10f*shake;
  var target=new Vector3(player.position.x*.48f+sideShake,4.35f+jumpY*.27f+Mathf.Sin(Time.time*43f)*.07f*shake,local-Mathf.Lerp(6.7f,7.8f,velocity01));
  cam.transform.position=snap?target:Vector3.Lerp(cam.transform.position,target,1-Mathf.Exp(-12*Time.deltaTime));
  cam.transform.LookAt(new Vector3(player.position.x*.26f,1.40f+jumpY*.18f,local+8));
  cam.transform.rotation*=Quaternion.Euler(0,0,visualLean*.12f);
 }
 void OnApplicationPause(bool value){if(value){daily?.Flush();PlayerPrefs.Save();if(!menu&&!ended)paused=true;}}
 void OnApplicationFocus(bool value){if(!value&&!menu&&!ended){paused=true;daily?.Flush();PlayerPrefs.Save();}}
 void OnApplicationQuit(){daily?.Flush();PlayerPrefs.Save();}
 RunnerSkin ui; bool settings; int quality=1;
 void ApplyQuality(){Application.targetFrameRate=quality==0?30:60;QualitySettings.vSyncCount=0;QualitySettings.shadowDistance=quality==0?0:quality==1?25:45;QualitySettings.antiAliasing=quality==0?0:quality==1?2:4;QualitySettings.anisotropicFiltering=quality==0?AnisotropicFiltering.Disable:AnisotropicFiltering.Enable;PlayerPrefs.SetInt("HaraQuality",quality);}
 void OnGUI(){var previousMatrix=GUI.matrix;Rect safe=Screen.safeArea;float s=Mathf.Max(.1f,Mathf.Min(safe.width/480f,safe.height/800f));GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x,Screen.height-safe.yMax,0),Quaternion.identity,new Vector3(s,s,1));float w=safe.width/s,h=safe.height/s;if(ui==null)ui=new RunnerSkin(arabicFont);var previous=GUI.skin;GUI.skin=ui.Skin;try{if(settings){ArBox(new Rect(w*.1f,h*.2f,w*.8f,h*.6f),"الإعدادات");ArLabel(new Rect(w*.2f,h*.3f,w*.6f,40),"الصوت");float volume=GUI.HorizontalSlider(new Rect(w*.2f,h*.36f,w*.6f,30),AudioListener.volume,0,1);if(volume!=AudioListener.volume){AudioListener.volume=volume;PlayerPrefs.SetFloat("HaraVolume",volume);}ArLabel(new Rect(w*.2f,h*.43f,w*.6f,40),"جودة الرسومات");for(int i=0;i<3;i++){if(ArButton(new Rect(w*.2f,h*.49f+i*44,w*.6f,40),(quality==i?"✓ ":"")+QualityNames[i])){quality=i;ApplyQuality();}}if(ArButton(new Rect(w*.2f,h*.69f,w*.6f,44),"رجوع")){settings=false;PlayerPrefs.Save();}return;}if(castReferences){DrawCast(w,h);return;}if(menu){DrawMainMenu(w,h);return;}ArLabel(new Rect(16,12,w-100,36),"النقاط: "+Score+"   الليرات: "+coins);ArLabel(new Rect(16,h-44,w-32,40),Mathf.FloorToInt(distance)+" متر | "+"تابع الركض");if(ArButton(new Rect(w-80,12,64,40),paused?"متابعة":"Ⅱ"))paused=!paused;if(!ended&&!paused){if(ArButton(new Rect(16,106,180,42),magnet>0?"المغناطيس "+Mathf.CeilToInt(magnet):"مغناطيس: 30 ليرة")&&magnet<=0&&Buy(30))magnet=15;if(ArButton(new Rect(16,152,180,42),multiplier>0?"مضاعفة النقاط "+Mathf.CeilToInt(multiplier):"مضاعفة: 25 ليرة")&&multiplier<=0&&Buy(25))multiplier=20;ArLabel(new Rect(16,60,180,42),"الرصيد: "+wallet);}if(!ended&&!paused){DrawSubtitle(w,h);if(awardTime>0)ArLabel(new Rect(w/2-160,h*.26f,320,44),award,new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter});}if(ended||paused){ArBox(new Rect(w/2-150,h/2-90,300,180),ended?"انتهى السباق":"توقف مؤقت");ArLabel(new Rect(w/2-130,h/2-50,260,40),"النقاط: "+Score+"   الرقم القياسي: "+best);if(ArButton(new Rect(w/2-110,h/2+10,220,50),ended?"إعادة المحاولة":"متابعة")){if(ended)Setup();else paused=false;}if(ArButton(new Rect(w/2-90,h/2+64,180,30),"القائمة الرئيسية")){menu=true;Setup();}}}finally{GUI.skin=previous;GUI.matrix=previousMatrix;}}
 static string Ar(string value)=>ArabicSubtitle.HasArabic(value)?ArabicSubtitle.Visual(value):value;
 static void ArLabel(Rect r,string value,GUIStyle style=null){GUI.Label(r,Ar(value),style??GUI.skin.label);}
 static bool ArButton(Rect r,string value,GUIStyle style=null)=>GUI.Button(r,Ar(value),style??GUI.skin.button);
 static void ArBox(Rect r,string value)=>GUI.Box(r,Ar(value));
 void TickResidents(float dt){
  subtitleTime=Mathf.Max(0,subtitleTime-dt);
  if(subtitleTime<=0)activeResident=null;
  for(int i=residents.Count-1;i>=0;i--){
   var resident=residents[i];if(!resident.Root||resident.Root.position.z<LocalDistance-35){residents.RemoveAt(i);continue;}
   float ahead=resident.Root.position.z-LocalDistance;
   if((ahead<35&&ahead>-15)||resident==activeResident)resident.Tick(dt,player.position);
   if(!resident.Triggered&&ahead<12&&ahead>-2&&activeResident==null){activeResident=resident;subtitleTime=resident.Speak();}
  }
 }
 void DrawSubtitle(float w,float h){
  if(activeResident==null||subtitleTime<=0)return;
  float bw=Mathf.Min(w-36,470),x=(w-bw)*.5f,y=h-140;
  ArBox(new Rect(x,y,bw,75),"");
  float offset=activeResident.Portrait?54:0;
  if(activeResident.Portrait)GUI.DrawTexture(new Rect(x+7,y+7,49,61),activeResident.Portrait,ScaleMode.ScaleAndCrop);
  var nameStyle=new GUIStyle(GUI.skin.label){fontSize=17,alignment=TextAnchor.MiddleCenter};
  nameStyle.normal.textColor=new Color(1,.83f,.52f);
  ArLabel(new Rect(x+offset,y+4,bw-offset,23),activeResident.Name,nameStyle);
  var style=new GUIStyle(GUI.skin.label){fontSize=25,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Normal};
  string line=activeResident.Caption;
  if(arabicFont)style.font=arabicFont;
  ArLabel(new Rect(x+offset,y+25,bw-offset,45),line,style);
 }
 void DrawCast(float w,float h){
  float panel=Mathf.Min(w-32,520),x=(w-panel)*.5f,y=Mathf.Max(20,h*.14f),cw=(panel-28)*.5f,ch=Mathf.Min(285,h*.39f);
  ArBox(new Rect(x,y,panel,ch+210),"صور الممثلين");
  if(abbasPhoto)GUI.DrawTexture(new Rect(x+10,y+45,cw,ch),abbasPhoto,ScaleMode.ScaleAndCrop);
  if(samerPhoto)GUI.DrawTexture(new Rect(x+18+cw,y+45,cw,ch),samerPhoto,ScaleMode.ScaleAndCrop);
  var label=new GUIStyle(GUI.skin.label){fontSize=16,alignment=TextAnchor.MiddleCenter,wordWrap=true};
  ArLabel(new Rect(x+10,y+ch+48,cw,34),"عباس النوري",label);ArLabel(new Rect(x+18+cw,y+ch+48,cw,34),"سامر المصري",label);
  var captionStyle=new GUIStyle(label){fontSize=20,font=arabicFont};
  if(arabicFont){ArLabel(new Rect(x+10,y+ch+81,cw,31),"يا عيب الشوم",captionStyle);ArLabel(new Rect(x+18+cw,y+ch+81,cw,31),"حلوانك عندي",captionStyle);}
  ArLabel(new Rect(x+10,y+ch+113,panel-20,26),"صور مرجعية وجمل نصية فقط",label);
  ArLabel(new Rect(x+10,y+ch+138,panel-20,25),"الصور: أحمد زاير - CC BY 2.0",label);
  if(ArButton(new Rect(x+panel*.25f,y+ch+166,panel*.5f,36),"رجوع"))castReferences=false;
 }
 void BuildMenuPortrait(){
  if(portraitIndex>=HaraCast.PlayerCount){portraitsDone=true;return;}
  int i=portraitIndex++;string id=HaraCast.PlayerId(i);
  var supplied=artCatalog?artCatalog.Character(i):null;if(!supplied)supplied=HaraCast.RunnerPrefab(id);
  if(!supplied){var saved=HaraCast.ModelPortrait(id);if(saved)modelPortraits[i]=saved;else modelPortraits[i]=CastPortraitRenderer.Render(id,i);}
 }
 void DrawMainMenu(float w,float h){
  if(menuArt)GUI.DrawTexture(new Rect(0,0,w,h),menuArt,ScaleMode.ScaleAndCrop);
  float panelW=Mathf.Min(w-28,510),left=(w-panelW)*.5f;
  var prior=GUI.color;
  GUI.color=new Color(.08f,.06f,.045f,.84f);GUI.DrawTexture(new Rect(0,0,w,124),Texture2D.whiteTexture);
  GUI.DrawTexture(new Rect(0,h-350,w,350),Texture2D.whiteTexture);GUI.color=prior;
  var title=new GUIStyle(GUI.skin.label){fontSize=34,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
  title.normal.textColor=new Color(1,.86f,.57f);
  ArLabel(new Rect(0,16,w,52),"عداء الحارة",title);
  var center=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=19};
  ArLabel(new Rect(0,69,w,28),"حلب القديمة",center);
  if(ArButton(new Rect(left+panelW-100,10,100,34),"الإعدادات"))settings=true;
  
  ArLabel(new Rect(left,100,panelW,28),"الرصيد: "+wallet+"   |   الرقم القياسي: "+best,center);
  ArLabel(new Rect(left,h-344,panelW,29),"اختر شخصيتك",center);
  float gap=8,cardW=(panelW-gap*2)/3,cardY=h-308,cardH=143;
  for(int i=0;i<3;i++){
   float x=left+(2-i)*(cardW+gap);
   GUI.color=selected==i?new Color(.89f,.68f,.34f,1):new Color(.34f,.27f,.20f,1);
   GUI.DrawTexture(new Rect(x,cardY,cardW,cardH+8),Texture2D.whiteTexture);GUI.color=prior;
   var model=artCatalog?artCatalog.Character(i):null;if(!model)model=HaraCast.RunnerPrefab(HaraCast.PlayerId(i));
   var portrait=artCatalog?artCatalog.Portrait(i):null;if(!portrait)portrait=HaraCast.Portrait(HaraCast.PlayerId(i));
   bool preview=!model||!portrait;
   if(!model)portrait=modelPortraits[i]?modelPortraits[i]:humanPortraits[i];
   else if(!portrait)portrait=humanPortraits[i];
   if(portrait)GUI.DrawTexture(new Rect(x+3,cardY+3,cardW-6,cardH-2),portrait,ScaleMode.ScaleAndCrop);
   else if(rosterArt)GUI.DrawTextureWithTexCoords(new Rect(x+3,cardY+3,cardW-6,cardH-2),rosterArt,new Rect(i/3f,.13f,1/3f,.78f));
   else ArLabel(new Rect(x+3,cardY+3,cardW-6,cardH-2),HaraCast.PlayerName(i),center);
   if(preview){GUI.color=new Color(.05f,.04f,.03f,.82f);GUI.DrawTexture(new Rect(x+3,cardY+cardH-25,cardW-6,26),Texture2D.whiteTexture);GUI.color=prior;ArLabel(new Rect(x+3,cardY+cardH-25,cardW-6,26),"نموذج مؤقت",new GUIStyle(center){fontSize=14});}
   string displayName=HaraCast.PlayerName(i);string label=Unlocked(i)?displayName:displayName+" • "+i*100+" ليرة";
   var buttonStyle=new GUIStyle(GUI.skin.button){fontSize=17,wordWrap=true};
   if((Unlocked(i)&&GUI.Button(new Rect(x,cardY,cardW,cardH+8),GUIContent.none,GUIStyle.none))||ArButton(new Rect(x,cardY+cardH+12,cardW,44),label,buttonStyle)){
    if(Unlocked(i)||Buy(i*100)){PlayerPrefs.SetInt("HaraRunUnlock"+i,1);selected=i;PlayerPrefs.SetInt("HaraRunCharacter",i);PlayerPrefs.Save();Setup();}
   }
  }
  ArLabel(new Rect(left,h-102,panelW,25),daily.Label,center);
  if(daily.Ready&&ArButton(new Rect(left,h-133,panelW,28),"استلم 50 ليرة")){wallet+=daily.Claim();PlayerPrefs.SetInt("HaraRunWallet",wallet);PlayerPrefs.Save();}
  if(ArButton(new Rect(left,h-70,panelW,50),"ابدأ الركض")){menu=false;Setup();}
 }
 void OnDestroy(){daily?.Flush();PlayerPrefs.Save();ui?.Dispose();foreach(var portrait in modelPortraits)if(portrait&&portrait.name.StartsWith("Runtime portrait "))Destroy(portrait);if(world)Destroy(world.gameObject);if(cam)Destroy(cam.gameObject);if(sun)Destroy(sun.gameObject);if(cycleSky){if(RenderSettings.skybox==cycleSky)RenderSettings.skybox=null;Destroy(cycleSky);}art?.Dispose();loot?.Dispose();}
 }}
