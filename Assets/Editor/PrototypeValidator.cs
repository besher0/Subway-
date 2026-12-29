using UnityEditor;
using UnityEngine;
namespace HaraRun {
 public static class PrototypeValidator {
  [MenuItem("Hara Run/Validate Prototype Assets")]
  public static void Validate(){
   int rows=0,errors=0;
   if(RunnerRules.Score(100.8f,10,0)!=200||RunnerRules.Score(100.8f,10,200)!=400||Mathf.Abs(RunnerRules.DistanceBonus(10,.1f,.05f)-.5f)>.0001f||RunnerRules.DistanceBonus(10,.1f,0)!=0){Debug.LogError("Score multiplier regression.");errors++;}
   for(int seed=1;seed<=4;seed++)for(int segment=0;segment<500;segment++){
    var a=CoursePlanner.Plan(seed,segment);var b=CoursePlanner.Plan(seed,segment);
    if(a.Length!=CoursePlanner.RowsPerSegment)errors++;
    for(int i=0;i<a.Length;i++){
     rows++;var row=a[i];var repeat=b[i];
     if(row.BlockedLane<0||row.BlockedLane>2||row.SafeLane<0||row.SafeLane>2||row.SafeLane==row.BlockedLane||row.Z<0||row.Z>=24||row.PowerKind<0||row.PowerKind>3||row.Skip!=(segment==0&&i==0))errors++;
     if(row.BlockedLane!=repeat.BlockedLane||row.SafeLane!=repeat.SafeLane||row.Overhead!=repeat.Overhead||row.PowerKind!=repeat.PowerKind||row.SecondBlockedLane!=repeat.SecondBlockedLane||row.ObstacleKind!=repeat.ObstacleKind||row.SecondKind!=repeat.SecondKind)errors++;
     if(row.SecondBlockedLane>=0&&(row.SecondBlockedLane>2||row.SecondBlockedLane==row.SafeLane||row.SecondBlockedLane==row.BlockedLane))errors++;
     if(CoursePlanner.IsOverhead(row.ObstacleKind)!=row.Overhead)errors++;
     int absolute=segment*CoursePlanner.RowsPerSegment+i;
     if(absolute>0&&Mathf.Abs(row.SafeLane-CoursePlanner.EscapeLane(seed,absolute-1))>1)errors++;
    }
   }
   foreach(string path in new[]{"Art/MenuBazaar","Art/CharacterRoster","Art/Cast/AbbasAlNoory","Art/Cast/SamerAlMasry"})
    if(!Resources.Load<Texture2D>(path)){Debug.LogError("Missing picture: "+path);errors++;}
   if(!Resources.Load<AudioClip>("Audio/MarketAmbience")){Debug.LogError("Missing ambience loop.");errors++;}
   if(!Resources.Load<Font>("Fonts/NotoNaskhArabic-Regular")){Debug.LogError("Missing Arabic font.");errors++;}
   if(!ArabicSubtitle.HasArabic("يا هلا")||ArabicSubtitle.Visual("لا")!="\uFEFB"){Debug.LogError("Arabic joining regression.");errors++;}
   if(errors==0)Debug.Log("Hara Run validation: "+rows+" planned rows, all expected art assets and basic Arabic shaping passed.");
   else Debug.LogError("Hara Run validation: "+errors+" errors in "+rows+" planned rows.");
  }
 }
}
