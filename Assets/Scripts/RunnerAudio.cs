using UnityEngine;
namespace HaraRun {
public sealed class RunnerAudio : MonoBehaviour {
 AudioSource source,ambience; AudioClip coin,step,hit,jump;bool ambienceRunning;
 void Awake(){source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;coin=Tone("Lira",.14f,950,1600,.18f,false);step=Tone("Footstep",.08f,95,45,.10f,true);hit=Tone("Impact",.22f,110,38,.24f,true);jump=Tone("Jump",.12f,180,420,.10f,false);
 var clip=Resources.Load<AudioClip>("Audio/MarketAmbience");if(clip){ambience=gameObject.AddComponent<AudioSource>();ambience.clip=clip;ambience.playOnAwake=false;ambience.loop=true;ambience.volume=.45f;ambience.spatialBlend=0;}}
 public void ResetAmbience(bool play){if(!ambience)return;ambience.Stop();ambienceRunning=false;if(play){ambience.Play();ambienceRunning=true;}}
 public void SetAmbience(bool play,bool dialogue){if(!ambience)return;if(play&&!ambienceRunning){ambience.UnPause();if(!ambience.isPlaying)ambience.Play();ambienceRunning=true;}else if(!play&&ambienceRunning){ambience.Pause();ambienceRunning=false;}if(play)ambience.volume=Mathf.MoveTowards(ambience.volume,dialogue? .15f:.45f,Time.unscaledDeltaTime*1.6f);}
 static AudioClip Tone(string name,float duration,float start,float end,float volume,bool noise){const int rate=22050;int n=Mathf.CeilToInt(duration*rate);var data=new float[n];var rng=new System.Random(71);float phase=0;for(int i=0;i<n;i++){float t=(float)i/n;phase+=2*Mathf.PI*Mathf.Lerp(start,end,t)/rate;float wave=Mathf.Sin(phase);if(noise)wave=.5f*wave+.5f*(float)(rng.NextDouble()*2-1);data[i]=wave*volume*Mathf.Min(1,t*30)*Mathf.Pow(1-t,2);}var clip=AudioClip.Create(name,n,1,rate,false);clip.SetData(data,0);return clip;}
 public void Coin()=>source.PlayOneShot(coin);
 public void Step()=>source.PlayOneShot(step);
 public void Hit()=>source.PlayOneShot(hit);
 public void Jump()=>source.PlayOneShot(jump);
 void OnDestroy(){foreach(var clip in new[]{coin,step,hit,jump})if(clip)Destroy(clip);}
}}
