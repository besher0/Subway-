using UnityEngine;
namespace HaraRun {
/// <summary>Score bonus accumulates only for the portion of a frame with an active multiplier.</summary>
public static class RunnerRules {
 public static float DistanceBonus(float speed,float dt,float remaining)=>Mathf.Max(0,speed)*Mathf.Max(0,Mathf.Min(dt,remaining));
 public static int Score(float distance,int coins,float bonus)=>Mathf.FloorToInt(distance+bonus)+coins*10;
}
}
