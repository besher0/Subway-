using UnityEngine;
namespace HaraRun {
/// <summary>Original stylized-realistic mannequin with articulated limbs; replaceable with an imported rig.</summary>
public sealed class RunnerFigure {
 public Transform Root{get;}
 readonly Transform torso,head,hips,scarfTail;
 readonly HumanRig human;
 readonly Animator importedAnimator;readonly bool imported;readonly float importedSpeed;readonly bool hasSpeed,hasJump,hasSlide;
 static readonly int SpeedParam=Animator.StringToHash("Speed"),JumpParam=Animator.StringToHash("Jump"),SlideParam=Animator.StringToHash("Slide");
 readonly Transform[] shoulders=new Transform[2],elbows=new Transform[2],thighs=new Transform[2],knees=new Transform[2],feet=new Transform[2];
 public RunnerFigure(SoukArt a,Transform parent,int variant=0,GameObject prefab=null,string castId=null){
  Root=Joint(parent,"Aleppine character",Vector3.zero);
  if(prefab){imported=true;var model=Object.Instantiate(prefab,Root);model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;importedAnimator=model.GetComponentInChildren<Animator>();if(importedAnimator){importedSpeed=importedAnimator.speed;importedAnimator.applyRootMotion=false;if(importedAnimator.runtimeAnimatorController)foreach(var p in importedAnimator.parameters){if(p.nameHash==SpeedParam&&p.type==AnimatorControllerParameterType.Float)hasSpeed=true;if(p.nameHash==JumpParam&&p.type==AnimatorControllerParameterType.Bool)hasJump=true;if(p.nameHash==SlideParam&&p.type==AnimatorControllerParameterType.Bool)hasSlide=true;}}return;}
  human=HumanRig.TryCreate(Root,variant,castId);if(human!=null)return;
  Color[] skins={new Color(.70f,.47f,.32f),new Color(.56f,.35f,.23f),new Color(.66f,.42f,.29f)};
  variant=Mathf.Clamp(variant,0,2);
  var skin=a.Mat("skin"+variant,skins[variant]);var hair=a.Mat("hair",new Color(.09f,.065f,.045f));
  var vest=a.Mat("vest"+variant,variant==1?new Color(.31f,.14f,.075f):variant==2?new Color(.16f,.23f,.22f):new Color(.20f,.22f,.19f));
  var shirt=a.Mat("linen"+variant,variant==2?new Color(.49f,.47f,.39f):new Color(.82f,.75f,.63f));
  var pants=a.Mat("sirwal"+variant,variant==1?new Color(.24f,.20f,.17f):new Color(.15f,.14f,.13f));
  var sash=a.Mat("sash"+variant,variant==2?new Color(.35f,.34f,.23f):new Color(.55f,.21f,.12f));
  var boot=a.Mat("boots",new Color(.12f,.09f,.065f));var eye=a.Mat("eye white",new Color(.75f,.71f,.63f));
  var brass=a.Mat("buttons",new Color(.64f,.48f,.23f));
  hips=Joint(Root,"Pelvis",new Vector3(0,.92f,0));
  torso=Joint(hips,"Spine",Vector3.zero);
  a.Geometry.Profile(torso,"Fitted waistcoat",Vector3.zero,"torso",new[]{new Vector3(.02f,.22f,.135f),new Vector3(.10f,.24f,.14f),new Vector3(.29f,.265f,.15f),new Vector3(.48f,.28f,.135f),new Vector3(.55f,.22f,.10f)},vest);
  a.Part(torso,"Linen front",PrimitiveType.Capsule,new Vector3(0,.31f,.122f),new Vector3(.21f,.245f,.09f),shirt);
  a.Part(torso,"Waist sash",PrimitiveType.Cylinder,new Vector3(0,.055f,0),new Vector3(.50f,.055f,.31f),sash);
  // Visible garment tailoring and satchel silhouette on the rear-facing runner.
  var leather=a.Mat("satchel",new Color(.31f,.18f,.095f));var lining=a.Mat("seam"+variant,new Color(.38f,.31f,.22f));
  var strap=a.Part(torso,"Leather shoulder strap",PrimitiveType.Cube,new Vector3(0,.29f,-.155f),new Vector3(.045f,.51f,.025f),leather);strap.localRotation=Quaternion.Euler(0,0,-34);
  a.Geometry.Profile(torso,"Leather market satchel",new Vector3(.19f,.02f,-.12f),"small satchel",new[]{new Vector3(0,.095f,.065f),new Vector3(.03f,.12f,.080f),new Vector3(.21f,.12f,.08f),new Vector3(.24f,.105f,.06f)},leather,16);
  a.Part(torso,"Satchel flap",PrimitiveType.Cube,new Vector3(.19f,.22f,-.17f),new Vector3(.21f,.08f,.055f),lining);
  for(int side=-1;side<=1;side+=2){var seam=a.Part(torso,"Waistcoat seam",PrimitiveType.Cube,new Vector3(side*.13f,.29f,-.13f),new Vector3(.016f,.40f,.012f),lining);seam.localRotation=Quaternion.Euler(0,0,side*5);}
  scarfTail=Joint(torso,"Loose sash tail",new Vector3(-.18f,.06f,-.12f));
  a.Part(scarfTail,"Cloth fold",PrimitiveType.Cube,new Vector3(0,-.12f,-.02f),new Vector3(.115f,.245f,.025f),sash);
  for(int i=0;i<3;i++)a.Part(torso,"Bronze button",PrimitiveType.Sphere,new Vector3(.025f,.19f+i*.095f,.177f),Vector3.one*.027f,brass);
  a.Part(torso,"Neck",PrimitiveType.Capsule,new Vector3(0,.58f,0),new Vector3(.13f,.10f,.13f),skin);
  head=Joint(torso,"Head pivot",new Vector3(0,.63f,0));
  a.Part(head,"Face",PrimitiveType.Sphere,new Vector3(0,.10f,.015f),new Vector3(.255f,.32f,.25f),skin);
  a.Part(head,"Nose",PrimitiveType.Sphere,new Vector3(0,.095f,.142f),new Vector3(.055f,.075f,.045f),skin);
  var lip=a.Mat("lips"+variant,Color.Lerp(skins[variant],new Color(.30f,.11f,.08f),.42f));a.Part(head,"Mouth",PrimitiveType.Sphere,new Vector3(0,.052f,.13f),new Vector3(.074f,.016f,.016f),lip);
  a.Part(head,"Hair",PrimitiveType.Sphere,new Vector3(0,.204f,-.015f),new Vector3(.266f,.17f,.27f),hair);
  for(int i=0;i<2;i++){
   int sign=i==0?-1:1;
   a.Part(head,"Ear",PrimitiveType.Sphere,new Vector3(sign*.124f,.09f,0),new Vector3(.045f,.084f,.05f),skin);
   a.Part(head,"Eye",PrimitiveType.Sphere,new Vector3(sign*.052f,.13f,.127f),new Vector3(.046f,.024f,.018f),eye);
   a.Part(head,"Iris",PrimitiveType.Sphere,new Vector3(sign*.052f,.13f,.136f),new Vector3(.019f,.019f,.013f),hair);
   var brow=a.Part(head,"Brow",PrimitiveType.Sphere,new Vector3(sign*.054f,.157f,.126f),new Vector3(.055f,.015f,.018f),hair);brow.localRotation=Quaternion.Euler(0,0,sign*-8);
   if(variant!=0){var moustache=a.Part(head,"Moustache",PrimitiveType.Sphere,new Vector3(sign*.034f,.064f,.132f),new Vector3(.075f,.022f,.027f),hair);moustache.localRotation=Quaternion.Euler(0,0,sign*-12);}
   shoulders[i]=Joint(torso,"Shoulder",new Vector3(sign*.255f,.47f,0));
   a.Part(shoulders[i],"Linen upper sleeve",PrimitiveType.Capsule,new Vector3(0,-.125f,0),new Vector3(.16f,.15f,.16f),shirt);
   elbows[i]=Joint(shoulders[i],"Elbow",new Vector3(0,-.26f,0));
   a.Part(elbows[i],"Rolled sleeve cuff",PrimitiveType.Capsule,new Vector3(0,-.045f,0),new Vector3(.14f,.06f,.14f),shirt);
   a.Part(elbows[i],"Forearm",PrimitiveType.Capsule,new Vector3(0,-.14f,0),new Vector3(.112f,.12f,.11f),skin);
   a.Part(elbows[i],"Hand",PrimitiveType.Sphere,new Vector3(0,-.26f,0),new Vector3(.105f,.13f,.095f),skin);
   thighs[i]=Joint(hips,"Hip joint",new Vector3(sign*.135f,0,0));
   a.Part(thighs[i],"Loose trouser thigh",PrimitiveType.Capsule,new Vector3(0,-.19f,0),new Vector3(.24f,.235f,.24f),pants);
   knees[i]=Joint(thighs[i],"Knee",new Vector3(0,-.42f,0));
   a.Part(knees[i],"Tapered lower trousers",PrimitiveType.Capsule,new Vector3(0,-.17f,0),new Vector3(.17f,.20f,.17f),pants);
   feet[i]=Joint(knees[i],"Ankle",new Vector3(0,-.36f,0));
   a.Part(feet[i],"Leather shoe",PrimitiveType.Sphere,new Vector3(0,-.055f,.065f),new Vector3(.16f,.15f,.32f),boot);
  }
  if(variant==1){
   a.Part(head,"Cloth cap",PrimitiveType.Cylinder,new Vector3(0,.228f,-.015f),new Vector3(.255f,.06f,.25f),sash);
  }else{
   a.Part(head,"Wrapped headcloth",PrimitiveType.Sphere,new Vector3(0,.226f,-.03f),new Vector3(.31f,.17f,.31f),variant==2?shirt:sash);
  }
 }
 static Transform Joint(Transform parent,string name,Vector3 local){var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=local;return t;}
 public void Pause(bool value){if(importedAnimator)importedAnimator.speed=value?0:importedSpeed;}
 public void Idle(float time,bool greeting,float jaw=0,float dt=-1){
  if(imported)return;
  if(human!=null){human.Idle(time,greeting,dt<0?Time.deltaTime:dt,jaw);return;}
  hips.localPosition=new Vector3(0,.92f+Mathf.Sin(time*1.6f)*.008f,0);
  torso.localRotation=Quaternion.Euler(0,Mathf.Sin(time*.8f)*4f,0);
  head.localRotation=Quaternion.Euler(0,Mathf.Sin(time*1.1f)*7f,0);
  for(int i=0;i<2;i++){
   shoulders[i].localRotation=Quaternion.Euler(i==1&&greeting?-75:0,0,i==0?-9:9);
   elbows[i].localRotation=Quaternion.Euler(i==1&&greeting?-52+Mathf.Sin(time*9)*12:-12,0,0);
   thighs[i].localRotation=Quaternion.Euler(0,0,0);knees[i].localRotation=Quaternion.identity;feet[i].localRotation=Quaternion.identity;
  }
 }
 static void Blend(Transform t,Quaternion target,float weight){t.localRotation=Quaternion.Slerp(t.localRotation,target,weight);}
 public void Pose(float phase,float duck,float air,float landing,float dt,float jumpPhase=-1,float speed=8){
  if(imported){if(importedAnimator){if(hasSpeed)importedAnimator.SetFloat(SpeedParam,speed);if(hasJump)importedAnimator.SetBool(JumpParam,jumpPhase>=0||air>.05f);if(hasSlide)importedAnimator.SetBool(SlideParam,duck>.3f);}return;}
  if(human!=null){human.Pose(phase,duck,air,landing,dt,jumpPhase);return;}
  bool slide=duck>.3f,jump=air>.05f;
  float bob=Mathf.Abs(Mathf.Sin(phase))*.035f;
  float blend=1-Mathf.Exp(-18*Mathf.Max(0,dt));
  Root.localScale=Vector3.one;
  hips.localPosition=Vector3.Lerp(hips.localPosition,new Vector3(0,slide? .45f:jump? .90f:.92f+bob,0),blend);
  Blend(torso,Quaternion.Euler(slide?54:jump?12:9,slide?0:Mathf.Sin(phase)*4,slide?0:Mathf.Sin(phase)*3),blend);
  Blend(head,Quaternion.Euler(slide?-35:-6,0,0),blend);
  Blend(scarfTail,Quaternion.Euler(slide?25:jump?35:18+Mathf.Sin(phase*1.7f)*12,Mathf.Sin(phase)*12,0),blend);
  for(int i=0;i<2;i++){
   float p=phase+i*Mathf.PI,s=Mathf.Sin(p);
   Blend(shoulders[i],Quaternion.Euler(slide?-54:jump?-38:-s*42,0,i==0?-8:8),blend);
   Blend(elbows[i],Quaternion.Euler(slide?-28:jump?-75:-68+s*17,0,0),blend);
   Blend(thighs[i],Quaternion.Euler(slide?-65:jump?-28:s*43,0,0),blend);
   Blend(knees[i],Quaternion.Euler(slide?82:jump?55:Mathf.Max(5,Mathf.Sin(p+.9f)*70),0,0),blend);
   Blend(feet[i],Quaternion.Euler(slide?-20:jump?-10:-Mathf.Max(0,s)*12,0,0),blend);
  }
 }
}
}
