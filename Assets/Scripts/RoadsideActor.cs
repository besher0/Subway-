using System;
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
 readonly RunnerFigure figure;readonly AudioSource source;
 readonly float phase;
 public bool Triggered{get;private set;}
 float greeting;
 public RoadsideActor(SoukArt art,Transform parent,Vector3 position,int side,int role,RoadsideCharacter data){
  var root=new GameObject("Roadside resident");Root=root.transform;Root.SetParent(parent,false);Root.localPosition=position;Root.localRotation=Quaternion.Euler(0,side>0?-90:90,0);
  bool imported=data!=null&&data.prefab;
  if(imported){var model=UnityEngine.Object.Instantiate(data.prefab,Root);model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;foreach(var anim in model.GetComponentsInChildren<Animator>())anim.applyRootMotion=false;}
  else figure=new RunnerFigure(art,Root,role==0?1:2);
  Name=data!=null&&!string.IsNullOrWhiteSpace(data.displayName)?data.displayName:role==0?"Market merchant":"Market watchman";
  Caption=data!=null&&!string.IsNullOrWhiteSpace(data.caption)?data.caption:role==0?"يا هلا يا جار!":"دير بالك عالطريق!";
  Portrait=data!=null?data.portrait:null;
  if(data!=null&&data.voiceClip){source=root.AddComponent<AudioSource>();source.clip=data.voiceClip;source.playOnAwake=false;source.spatialBlend=.65f;source.minDistance=5;source.maxDistance=28;source.rolloffMode=AudioRolloffMode.Linear;source.dopplerLevel=0;}
  phase=position.z*.23f;
 }
 public void Tick(float dt){greeting=Mathf.Max(0,greeting-dt);if(figure!=null)figure.Idle(Time.time+phase,greeting>0);}
 public float Speak(){Triggered=true;greeting=2.4f;if(source){source.Play();return Mathf.Clamp(source.clip.length+.2f,2.4f,8f);}return 2.8f;}
 public void Pause(bool pause){if(source){if(pause)source.Pause();else source.UnPause();}}
}
}
