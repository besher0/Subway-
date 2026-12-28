using System;
namespace HaraRun {
/// <summary>Deterministic, independently testable obstacle and reward placement.</summary>
public static class CoursePlanner {
 public const int RowsPerSegment=3;
 public struct Row {
  public float Z;public int BlockedLane,SafeLane,PowerKind;public bool Overhead,Skip;
 }
 public static Row[] Plan(int runSeed,int segmentIndex){
  int seed;unchecked{seed=runSeed*486187739+segmentIndex*16777619;}
  var rng=new Random(seed);var rows=new Row[RowsPerSegment];
  for(int j=0;j<rows.Length;j++){
   int blocked=rng.Next(0,3),safe=(blocked+rng.Next(1,3))%3;
   rows[j]=new Row{Z=5+j*7,BlockedLane=blocked,SafeLane=safe,Overhead=rng.NextDouble()<.35,Skip=segmentIndex==0&&j==0,
    PowerKind=j==1&&segmentIndex>0&&segmentIndex%3==0?rng.Next(1,4):0};
  }
  return rows;
 }
}
}
