using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
public sealed class RunnerGame : MonoBehaviour {
 const float LaneWidth=2.4f, TileLength=24f;
 readonly Queue<GameObject> tiles=new Queue<GameObject>();
 readonly List<Pickup> pickups=new List<Pickup>();
 readonly List<Obstacle> obstacles=new List<Obstacle>();
 readonly Dictionary<Color,Material> materials=new Dictionary<Color,Material>();
 Transform world,player,body; Camera cam;
 int lane,coins,best; float distance,speed,vertical,jumpY,slide,nextZ; bool ended,paused;
 Vector2 touchStart; bool tracking;
 struct Pickup { public Transform t; }
 struct Obstacle { public Transform t; public int lane; public bool overhead; }
 void Start(){Application.targetFrameRate=60; best=PlayerPrefs.GetInt("HaraRunBest",0); Setup();}
 void Setup(){
 if(world) Destroy(world.gameObject);
 tiles.Clear(); pickups.Clear(); obstacles.Clear();
 world=new GameObject("Generated world").transform;
 lane=1;coins=0;distance=0;speed=8;vertical=0;jumpY=0;slide=0;nextZ=0;ended=false;paused=false;tracking=false;
 player=new GameObject("Runner").transform;player.SetParent(world);
 body=Shape(PrimitiveType.Capsule,"Placeholder runner",player,new Vector3(0,1,0),new Vector3(.65f,1,.65f),new Color(.18f,.15f,.12f)).transform;
 if(!cam){var c=new GameObject("Runner camera");cam=c.AddComponent<Camera>();cam.fieldOfView=65;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.65f,.78f,.87f);
 var l=new GameObject("Sun").AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.3f;l.transform.rotation=Quaternion.Euler(45,-35,0);}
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
 var stone=new Color(.61f,.52f,.39f);var wood=new Color(.38f,.23f,.12f);
 Shape(PrimitiveType.Cube,"Stone street",root.transform,new Vector3(0,-.25f,12),new Vector3(8,.5f,24),stone);
 for(int side=-1;side<=1;side+=2)for(int j=0;j<4;j++){
 float p=3+j*6;Shape(PrimitiveType.Cube,"Stone house",root.transform,new Vector3(side*5,2.7f,p),new Vector3(2,5.4f,5.8f),stone);
 Shape(PrimitiveType.Cube,"Shop door",root.transform,new Vector3(side*3.95f,1.2f,p),new Vector3(.15f,2.4f,1.8f),wood);}
 for(int j=0;j<3;j++){
 float p=5+j*7;if(z==0&&j==0)continue;
 int blocked=Random.Range(0,3);bool overhead=Random.value<.35f;
 var o=Shape(PrimitiveType.Cube,overhead?"Overhead barrier":"Market crate",root.transform,new Vector3((blocked-1)*LaneWidth,overhead?1.65f:.55f,p),new Vector3(1.65f,overhead?.55f:1.1f,1.1f),wood);
 obstacles.Add(new Obstacle{t=o.transform,lane=blocked,overhead=overhead});
 int safe=(blocked+Random.Range(1,3))%3;
 for(int k=0;k<3;k++){var coin=Shape(PrimitiveType.Cylinder,"Gold lira",root.transform,new Vector3((safe-1)*LaneWidth,.85f,p-2+k*1.2f),new Vector3(.42f,.08f,.42f),new Color(1,.68f,.08f));coin.transform.localRotation=Quaternion.Euler(90,0,0);pickups.Add(new Pickup{t=coin.transform});}
 }
 }
 void Update(){
 if(Input.GetKeyDown(KeyCode.R)){Setup();return;}
 if(Input.GetKeyDown(KeyCode.Escape))paused=!paused;
 if(ended||paused)return;
 if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A)) Move(-1);
 if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)) Move(1);
 if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.Space)) Jump();
 if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S)) Slide();
 if(Input.touchCount>0){var t=Input.GetTouch(0);if(t.phase==TouchPhase.Began){touchStart=t.position;tracking=true;}if(tracking&&(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)){tracking=false;var d=t.position-touchStart;if(t.phase==TouchPhase.Ended&&d.magnitude>Mathf.Max(25,Screen.width*.05f)){if(Mathf.Abs(d.x)>Mathf.Abs(d.y))Move(d.x>0?1:-1);else if(d.y>0)Jump();else Slide();}}}
 float dt=Mathf.Min(Time.deltaTime,.05f);speed=Mathf.Min(20,speed+dt*.12f);distance+=speed*dt;
 if(jumpY>0||vertical>0){vertical-=24*dt;jumpY=Mathf.Max(0,jumpY+vertical*dt);if(jumpY==0)vertical=0;}
 slide=Mathf.Max(0,slide-dt);
 player.position=new Vector3(Mathf.MoveTowards(player.position.x,(lane-1)*LaneWidth,12*dt),jumpY,distance);
 body.localScale=new Vector3(.65f,slide>0?.4f:1,.65f);body.localPosition=new Vector3(0,slide>0?.4f:1,0);
 for(int i=pickups.Count-1;i>=0;i--){var t=pickups[i].t;if(!t||t.position.z<distance-3){pickups.RemoveAt(i);continue;}if(Mathf.Abs(t.position.z-distance)<.7f&&Mathf.Abs(t.position.x-player.position.x)<.65f&&jumpY<1.2f){coins++;Destroy(t.gameObject);pickups.RemoveAt(i);}}
 for(int i=obstacles.Count-1;i>=0;i--){var o=obstacles[i];if(!o.t||o.t.position.z<distance-3){obstacles.RemoveAt(i);continue;}if(Mathf.Abs(o.t.position.z-distance)<.75f&&Mathf.Abs(o.t.position.x-player.position.x)<1f&&(o.overhead?slide<=0:jumpY<1.15f)){ended=true;best=Mathf.Max(best,Score);PlayerPrefs.SetInt("HaraRunBest",best);PlayerPrefs.Save();break;}}
 while(nextZ-distance<120)SpawnTile();
 while(tiles.Count>0&&tiles.Peek().transform.position.z+TileLength<distance-12)Destroy(tiles.Dequeue());
 Follow(false);
 }
 int Score=>Mathf.FloorToInt(distance)+coins*10;
 void Move(int d){lane=Mathf.Clamp(lane+d,0,2);}
 void Jump(){if(jumpY<=0&&slide<=0)vertical=10;}
 void Slide(){if(jumpY<=0)slide=.85f;}
 void Follow(bool snap){var target=new Vector3(player.position.x*.45f,4.5f,distance-7);cam.transform.position=snap?target:Vector3.Lerp(cam.transform.position,target,1-Mathf.Exp(-12*Time.deltaTime));cam.transform.LookAt(new Vector3(player.position.x*.25f,1.4f,distance+8));}
 void OnGUI(){float s=Mathf.Min(Screen.width/480f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(s,s,1));float w=Screen.width/s,h=Screen.height/s;GUI.skin.label.fontSize=22;GUI.skin.button.fontSize=20;GUI.Label(new Rect(16,12,w-100,36),"Score: "+Score+"   Lira: "+coins);if(GUI.Button(new Rect(w-80,12,64,40),paused?"Play":"II"))paused=!paused;if(ended||paused){GUI.Box(new Rect(w/2-150,h/2-90,300,180),ended?"Run ended":"Paused");GUI.Label(new Rect(w/2-130,h/2-50,260,40),"Score: "+Score+"   Best: "+best);if(GUI.Button(new Rect(w/2-110,h/2+10,220,50),ended?"Restart":"Resume")){if(ended)Setup();else paused=false;}}}
 void OnDestroy(){foreach(var m in materials.Values)if(m)Destroy(m);}
 }}
