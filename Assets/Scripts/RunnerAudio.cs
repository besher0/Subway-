using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
public sealed class RunnerAudio : MonoBehaviour {
 AudioSource source,ambience;
 AudioClip coin,hit,jump,slide,land,reward;
 readonly AudioClip[] steps=new AudioClip[4];
 readonly List<AudioClip> generated=new List<AudioClip>();
 bool ambienceRunning;int stepIndex;
 void Awake(){
  source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;
  coin=Load("Lira",()=>Metal("Lira",.26f,1250,0.17f));
  reward=Load("Reward",()=>Metal("Reward",.42f,750,.19f));
  hit=Load("Impact",()=>Noise("Impact",.24f,95,.32f,71));
  jump=Load("Jump",()=>Noise("Jump",.10f,170,.095f,12));
  slide=Load("Slide",()=>Noise("Slide",.32f,330,.10f,127));
  land=Load("Land",()=>Noise("Land",.14f,75,.18f,151));
  for(int i=0;i<steps.Length;i++){int variant=i;steps[i]=Load("Step"+(i+1),()=>Noise("Stone step "+variant,.115f,90+variant*9,.13f,43+variant*17));}
  var clip=Resources.Load<AudioClip>("Audio/MarketAmbience");
  if(clip){ambience=gameObject.AddComponent<AudioSource>();ambience.clip=clip;ambience.playOnAwake=false;ambience.loop=true;ambience.volume=.45f;ambience.spatialBlend=0;}
 }
 AudioClip Load(string name,System.Func<AudioClip> fallback){
  var imported=Resources.Load<AudioClip>("Audio/Effects/"+name);if(imported)return imported;
  var made=fallback();generated.Add(made);return made;
 }
 public void ResetAmbience(bool play){if(!ambience)return;ambience.Stop();ambienceRunning=false;if(play){ambience.Play();ambienceRunning=true;}}
 public void SetAmbience(bool play,bool dialogue){
  if(!ambience)return;if(play&&!ambienceRunning){ambience.UnPause();if(!ambience.isPlaying)ambience.Play();ambienceRunning=true;}else if(!play&&ambienceRunning){ambience.Pause();ambienceRunning=false;}
  if(play)ambience.volume=Mathf.MoveTowards(ambience.volume,dialogue?.15f:.45f,Time.unscaledDeltaTime*1.6f);
 }
 const int Rate=22050;
 static AudioClip Clip(string name,float[] data){var c=AudioClip.Create(name,data.Length,1,Rate,false);c.SetData(data,0);return c;}
 static AudioClip Metal(string name,float duration,float frequency,float volume){
  var data=new float[Mathf.CeilToInt(duration*Rate)];
  for(int i=0;i<data.Length;i++){
   float t=i/(float)Rate;
   float wave=.55f*Mathf.Sin(2*Mathf.PI*frequency*t)*Mathf.Exp(-14*t)+.3f*Mathf.Sin(2*Mathf.PI*frequency*1.57f*t)*Mathf.Exp(-23*t)+.15f*Mathf.Sin(2*Mathf.PI*frequency*2.23f*t)*Mathf.Exp(-35*t);
   data[i]=wave*volume*Mathf.Clamp01(t*900)*Mathf.Clamp01((duration-t)*80);
  }return Clip(name,data);
 }
 static AudioClip Noise(string name,float duration,float low,float volume,int seed){
  var rng=new System.Random(seed);var data=new float[Mathf.CeilToInt(duration*Rate)];float smooth=0;
  for(int i=0;i<data.Length;i++){
   float t=i/(float)Rate,u=t/duration,n=(float)(rng.NextDouble()*2-1);
   smooth=Mathf.Lerp(smooth,n,.16f);
   float thud=Mathf.Sin(2*Mathf.PI*low*t*(1-.23f*u))*Mathf.Exp(-30*t);
   float grit=(n-smooth)*Mathf.Exp(-15*t);
   data[i]=(.65f*thud+.35f*grit)*volume*Mathf.Clamp01(t*450)*Mathf.Pow(1-u,1.8f);
  }return Clip(name,data);
 }
 public void Coin()=>source.PlayOneShot(coin);
 public void Reward()=>source.PlayOneShot(reward);
 public void Step(){source.PlayOneShot(steps[stepIndex]);stepIndex=(stepIndex+1)%steps.Length;}
 public void Hit()=>source.PlayOneShot(hit);
 public void Jump()=>source.PlayOneShot(jump);
 public void Slide()=>source.PlayOneShot(slide);
 public void Land()=>source.PlayOneShot(land);
 void OnDestroy(){foreach(var c in generated)if(c)Destroy(c);generated.Clear();}
}}
