using UnityEngine;
namespace HaraRun {
/// <summary>Score bonus accumulates only for the portion of a frame with an active multiplier.</summary>
public static class RunnerRules {
 public static float DistanceBonus(float speed,float dt,float remaining)=>Mathf.Max(0,speed)*Mathf.Max(0,Mathf.Min(dt,remaining));
 // Clip a moving point against a single horizontal interval, returning the overlapping frame fractions.
 static bool Clip(float from,float to,float min,float max,ref float enter,ref float exit){
  float d=to-from;if(Mathf.Abs(d)<.00001f)return from>=min&&from<=max;
  float a=(min-from)/d,b=(max-from)/d;
  enter=Mathf.Max(enter,Mathf.Min(a,b));exit=Mathf.Min(exit,Mathf.Max(a,b));return enter<=exit;
 }
 public static bool ObstacleHit(CoursePlanner.Kind kind,Vector3 obstacle,Vector3 from,Vector3 to,float duckFrom,float duckTo){
  bool overhead=CoursePlanner.IsOverhead(kind);
  float halfWidth=overhead?1.04f:kind==CoursePlanner.Kind.Barrel?.52f:kind==CoursePlanner.Kind.Handcart?.79f:.78f;
  float halfDepth=kind==CoursePlanner.Kind.Handcart?.64f:overhead?.46f:.55f;
  float enter=0,exit=1;
  if(!Clip(from.x,to.x,obstacle.x-halfWidth-.24f,obstacle.x+halfWidth+.24f,ref enter,ref exit)||
     !Clip(from.z,to.z,obstacle.z-halfDepth-.20f,obstacle.z+halfDepth+.20f,ref enter,ref exit))return false;
  float y1=Mathf.Lerp(from.y,to.y,enter),y2=Mathf.Lerp(from.y,to.y,exit);
  if(overhead){
   float d1=Mathf.Lerp(duckFrom,duckTo,enter),d2=Mathf.Lerp(duckFrom,duckTo,exit);
   return Mathf.Min(d1,d2)<.68f||Mathf.Max(y1,y2)>.16f;
  }
  float top=kind==CoursePlanner.Kind.Handcart?1.18f:kind==CoursePlanner.Kind.Barrel?1.12f:1.10f;
  return Mathf.Min(y1,y2)<top-.04f;
 }
 public static int Score(float distance,int coins,float bonus)=>Mathf.FloorToInt(distance+bonus)+coins*10;
}
}
