using UnityEngine;
using UnityEngine.Rendering;
namespace HaraRun {
/// Small reusable collection/impact sparks. No colliders or per-burst allocations.
public sealed class PickupEffects : MonoBehaviour {
 const int Capacity=48;
 sealed class Spark { public Transform t;public MeshRenderer renderer;public Vector3 velocity;public float age,life,size; }
 readonly Spark[] pool=new Spark[Capacity];readonly Material[] materials=new Material[5];Mesh mesh;int cursor;System.Random rng=new System.Random(271);
 void Awake(){
  var shader=Shader.Find("Unlit/Color");if(!shader)shader=Shader.Find("Standard");
  if(!shader){enabled=false;return;}
  var colors=new[]{new Color(1,.77f,.23f),new Color(.95f,.19f,.12f),new Color(.25f,.75f,1),new Color(1,.88f,.50f),new Color(.86f,.43f,.20f)};
  for(int i=0;i<5;i++)materials[i]=new Material(shader){color=colors[i]};
  mesh=new Mesh{name="Spark diamond",vertices=new[]{new Vector3(0,.5f,0),new Vector3(.3f,0,0),new Vector3(0,-.5f,0),new Vector3(-.3f,0,0)},triangles=new[]{0,1,2,0,2,3,2,1,0,3,2,0}};
  mesh.RecalculateNormals();mesh.RecalculateBounds();
  for(int i=0;i<Capacity;i++){
   var go=new GameObject("Pooled spark");go.transform.SetParent(transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;
   var mr=go.AddComponent<MeshRenderer>();mr.shadowCastingMode=ShadowCastingMode.Off;mr.receiveShadows=false;mr.sharedMaterial=materials[0];go.SetActive(false);
   pool[i]=new Spark{t=go.transform,renderer=mr};
  }
 }
 float RandomRange(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
 public void Burst(Vector3 p,int kind){
  if(!enabled||pool[0]==null)return;
  kind=Mathf.Clamp(kind,0,4);int count=kind==0?5:11;
  for(int i=0;i<count;i++){
   var spark=pool[cursor++%Capacity];spark.t.position=p;spark.velocity=new Vector3(RandomRange(-1.7f,1.7f),RandomRange(.5f,2.5f),RandomRange(-1.5f,1.5f));
   spark.age=0;spark.life=RandomRange(.22f,.50f);spark.size=RandomRange(.08f,.20f);spark.t.localScale=Vector3.one*spark.size;spark.renderer.sharedMaterial=materials[kind];spark.t.gameObject.SetActive(true);
  }
 }
 public void Tick(float dt){
  if(!enabled)return;
  foreach(var spark in pool){if(spark==null||!spark.t.gameObject.activeSelf)continue;spark.age+=dt;if(spark.age>=spark.life){spark.t.gameObject.SetActive(false);continue;}
   spark.velocity+=Vector3.down*dt*4;spark.t.position+=spark.velocity*dt;spark.t.localRotation=Quaternion.Euler(0,180,spark.age*400);spark.t.localScale=Vector3.one*spark.size*(1-spark.age/spark.life);
  }
 }
 public void Shift(Vector3 delta){foreach(var s in pool)if(s!=null&&s.t.gameObject.activeSelf)s.t.position-=delta;}
 void OnDestroy(){foreach(var m in materials)if(m)Destroy(m);if(mesh)Destroy(mesh);}
}
}
