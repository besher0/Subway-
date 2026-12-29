using System;
using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
/// <summary>Assign an authorized 3D actor prefab, portrait and recorded line through the Art Catalog.</summary>
[Serializable] public sealed class RoadsideCharacter {
 public string displayName;
 public GameObject prefab;
 public Texture2D portrait;
 [TextArea] public string caption;
 public AudioClip voiceClip;
}
public sealed class RoadsideActor {
 public Transform Root{get;}
 public readonly string Name,Caption;
 public readonly Texture2D Portrait;
 readonly RunnerFigure figure;readonly AudioSource source;readonly Animator[] animators;readonly List<int> greetingAnimators=new List<int>();readonly float[] animatorSpeeds;static readonly int GreetingParam=Animator.StringToHash("Greeting");
 readonly float phase;
 public bool Triggered{get;private set;}
 float greeting;bool paused;
 static readonly string[] Merchant={"يا هلا بأهل حلب!","تفضل دوق من فستقنا!","على مهلك يا جار!","من هون طريق القلعة!"};
 static readonly string[] Keeper={"دير بالك عالطريق!","شد حيلك يا بطل!","الله يعطيك العافية!","لسا فيك تسبق الحارس!"};
 public RoadsideActor(SoukArt art,Transform parent,Vector3 position,int side,int role,RoadsideCharacter data,int visit=0){
  var root=new GameObject("Roadside resident");Root=root.transform;Root.SetParent(parent,false);Root.localPosition=position;Root.localRotation=Quaternion.Euler(0,side>0?-90:90,0);
  bool imported=data!=null&&data.prefab;
  if(imported){
   var model=UnityEngine.Object.Instantiate(data.prefab,Root);model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;
   animators=model.GetComponentsInChildren<Animator>(true);animatorSpeeds=new float[animators.Length];
   for(int i=0;i<animators.Length;i++){var anim=animators[i];anim.applyRootMotion=false;animatorSpeeds[i]=anim.speed;if(!anim.runtimeAnimatorController)continue;foreach(var p in anim.parameters)if(p.nameHash==GreetingParam&&p.type==AnimatorControllerParameterType.Bool){greetingAnimators.Add(i);break;}}
  }else figure=new RunnerFigure(art,Root,role==0?1:2);
  Name=data!=null&&!string.IsNullOrWhiteSpace(data.displayName)?data.displayName:role==0?"أبو الورد":"حارس الخان";
  Caption=data!=null&&!string.IsNullOrWhiteSpace(data.caption)?data.caption:role==0?Merchant[visit%Merchant.Length]:Keeper[visit%Keeper.Length];
  Portrait=data!=null?data.portrait:Resources.Load<Texture2D>("Art/Characters/Runner"+(role==0?1:2));
  if(data!=null&&data.voiceClip){source=root.AddComponent<AudioSource>();source.clip=data.voiceClip;source.playOnAwake=false;source.spatialBlend=.65f;source.minDistance=5;source.maxDistance=28;source.rolloffMode=AudioRolloffMode.Linear;source.dopplerLevel=0;}
  phase=position.z*.23f;
 }
 public void Tick(float dt){if(paused)return;greeting=Mathf.Max(0,greeting-dt);if(figure!=null)figure.Idle(Time.time+phase,greeting>0);if(greeting<=0)SetGreeting(false);}
 public float Speak(){Triggered=true;greeting=source?Mathf.Clamp(source.clip.length+.2f,2.4f,8f):2.8f;SetGreeting(true);if(source)source.Play();return greeting;}
 void SetGreeting(bool value){foreach(int i in greetingAnimators)if(animators[i])animators[i].SetBool(GreetingParam,value);}
 public void Pause(bool pause){if(paused==pause)return;paused=pause;if(source){if(pause)source.Pause();else source.UnPause();}if(animators!=null)for(int i=0;i<animators.Length;i++)if(animators[i])animators[i].speed=pause?0:animatorSpeeds[i];}
}
}
