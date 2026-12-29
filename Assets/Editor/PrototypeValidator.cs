using UnityEditor;
using UnityEngine;
namespace HaraRun {
 public static class PrototypeValidator {
  [MenuItem("Hara Run/Validate Prototype Assets")]
  public static void Validate(){Check();}
  internal static bool Check(){
   int rows=0,errors=0;
   var castIds=new System.Collections.Generic.HashSet<string>();
   for(int i=0;i<HaraCast.PlayerCount;i++)castIds.Add(HaraCast.PlayerId(i));
   castIds.Add(HaraCast.ChaserId);
   for(int i=0;i<HaraCast.RoadsideCount;i++){castIds.Add(HaraCast.ResidentId(i));if(HaraCast.ResidentSlot(i)!=i||HaraCast.ResidentSlot(i+8)!=i)errors++;}
   if(castIds.Count!=12){Debug.LogError("Cast role IDs must be unique.");errors++;}
   foreach(string id in castIds){if(id=="UmmIssam"||id=="Fawziya")continue;if(!Resources.Load<TextAsset>("Characters/Cast/"+id)){Debug.LogError("Missing dedicated cast model: "+id);errors++;}}
   if(RunnerRules.Score(100.8f,10,0)!=200||RunnerRules.Score(100.8f,10,200)!=400||Mathf.Abs(RunnerRules.DistanceBonus(10,.1f,.05f)-.5f)>.0001f||RunnerRules.DistanceBonus(10,.1f,0)!=0){Debug.LogError("Score multiplier regression.");errors++;}
   Vector3 o=Vector3.zero,approach=new Vector3(0,0,-2),passed=new Vector3(0,0,2);
   if(!RunnerRules.ObstacleHit(CoursePlanner.Kind.Crate,o,approach,passed,0,0)||
      RunnerRules.ObstacleHit(CoursePlanner.Kind.Crate,o,approach+Vector3.up*1.5f,passed+Vector3.up*1.5f,0,0)||
      RunnerRules.ObstacleHit(CoursePlanner.Kind.Barrel,o,approach+Vector3.right*2.4f,passed+Vector3.right*2.4f,0,0)||
      !RunnerRules.ObstacleHit(CoursePlanner.Kind.Canopy,o,approach,passed,0,0)||
      RunnerRules.ObstacleHit(CoursePlanner.Kind.Canopy,o,approach,passed,1,1)||
      !RunnerRules.ObstacleHit(CoursePlanner.Kind.Canopy,o,approach+Vector3.up*.8f,passed+Vector3.up*.8f,1,1)){Debug.LogError("Swept obstacle regression.");errors++;}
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
   foreach(string path in new[]{"Characters/Runner0","Characters/Runner1","Characters/Runner2","Art/MarketLoot"}){
    var asset=Resources.Load<TextAsset>(path);if(!asset||asset.bytes.Length<16){Debug.LogError("Missing model data: "+path);errors++;}
   }
   if(errors==0)Debug.Log("Hara Run validation: "+rows+" planned rows, all expected art assets and basic Arabic shaping passed.");
   else Debug.LogError("Hara Run validation: "+errors+" errors in "+rows+" planned rows.");
   return errors==0;
  }
 }
}
