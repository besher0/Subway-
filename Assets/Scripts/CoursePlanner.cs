using System;
namespace HaraRun {
/// <summary>Deterministic obstacle rows and a guaranteed adjacent-lane escape route.</summary>
public static class CoursePlanner {
 public const int RowsPerSegment=3;
 public enum Kind { Crate, Barrel, Handcart, Canopy, HangingRug }
 public struct Row {
  public float Z;public int BlockedLane,SafeLane,PowerKind,SecondBlockedLane;
  public bool Overhead,Skip;public Kind ObstacleKind,SecondKind;
 }
 static Random Rng(int seed,int row){unchecked{return new Random(seed*486187739+row*16777619);}}
 public static int EscapeLane(int seed,int absoluteRow){
  // Every even row allows the middle lane. Odd rows may bend to either outer lane.
  // Therefore any consecutive pair of escape lanes differs by at most one lane.
  if((absoluteRow&1)==0)return 1;
  return Rng(seed,absoluteRow).Next(0,2)==0?0:2;
 }
 static Kind ChooseKind(Random rng,bool overhead)=>overhead?(rng.Next(0,2)==0?Kind.Canopy:Kind.HangingRug):(Kind)rng.Next(0,3);
 public static bool IsOverhead(Kind kind)=>kind==Kind.Canopy||kind==Kind.HangingRug;
 public static Row[] Plan(int runSeed,int segmentIndex){
  var rows=new Row[RowsPerSegment];int first=segmentIndex*RowsPerSegment;
  for(int j=0;j<rows.Length;j++){
   int absolute=first+j;var rng=Rng(runSeed,absolute);
   int safe=EscapeLane(runSeed,absolute),blocked=(safe+rng.Next(1,3))%3;
   bool overhead=segmentIndex>=1&&rng.NextDouble()<.35;
   double doubleChance=Math.Min(.38,Math.Max(0,segmentIndex-5)*.025);
   int second=segmentIndex>=6&&rng.NextDouble()<doubleChance?(3-safe-blocked):-1;
   var primary=ChooseKind(rng,overhead);var secondary=ChooseKind(rng,rng.NextDouble()<.35);
   rows[j]=new Row{Z=5+j*7,BlockedLane=blocked,SafeLane=safe,SecondBlockedLane=second,Overhead=overhead,ObstacleKind=primary,SecondKind=secondary,Skip=segmentIndex==0&&j==0,
    PowerKind=j==1&&segmentIndex>0&&segmentIndex%3==0?rng.Next(1,4):0};
  }
  return rows;
 }
}
}
