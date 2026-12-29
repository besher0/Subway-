using UnityEngine;
namespace HaraRun {
/// Fixed project roster. IDs are stable and independent of translated names.
public static class HaraCast {
 public const int Version=2;
 public const int PlayerCount=3,RoadsideCount=8;
 public const string ChaserId="AbuJoudat",ChaserName="أبو جودت";
 static readonly string[] Players={"Motaz","AbuShihab","Issam"};
 static readonly string[] PlayerLabels={"معتز","أبو شهاب","عصام"};
 static readonly string[] Residents={"AbuBashir","AbuHatem","AbuIssam","AbuKhater","AbuAlNar","AbuZafer","UmmIssam","Fawziya"};
 static readonly string[] ResidentLabels={"أبو بشير","أبو حاتم","أبو عصام","أبو خاطر","أبو النار","أبو ظافر","أم عصام","فوزية"};
 static readonly string[] Lines={"دير بالك عالطريق!","الله يعطيك العافية!","على مهلك يا ابني!","شد حيلك!","انتبه من الحاجز!","الله معك!","دير بالك يا ابني!","الله يحميك!"};
 public static string PlayerId(int i)=>Players[i];
 public static string PlayerName(int i)=>PlayerLabels[i];
 public static string ResidentId(int i)=>Residents[i];
 public static string ResidentName(int i)=>ResidentLabels[i];
 public static string ResidentLine(int i)=>Lines[i];
 public static int ResidentSlot(int visit)=>((visit%RoadsideCount)+RoadsideCount)%RoadsideCount;
 public static bool RequiresModel(int i)=>i>=6;
 public static bool HasDedicatedModel(string id)=>Resources.Load<TextAsset>("Characters/Cast/"+id)!=null;
 public static GameObject RunnerPrefab(string id)=>Resources.Load<GameObject>("Cast/"+id+"/Model");
 public static Texture2D Portrait(string id)=>Resources.Load<Texture2D>("Cast/"+id+"/Portrait");
 public static Texture2D ModelPortrait(string id)=>Resources.Load<Texture2D>("Cast/"+id+"/ModelPortrait");
 public static RoadsideCharacter Resident(int slot,RoadsideCharacter supplied){
  string id=ResidentId(slot);
  var model=supplied!=null&&supplied.prefab?supplied.prefab:RunnerPrefab(id);
  var portrait=supplied!=null&&supplied.portrait?supplied.portrait:Portrait(id);
  var voice=supplied!=null&&supplied.voiceClip?supplied.voiceClip:Resources.Load<AudioClip>("Cast/"+id+"/Voice");
  return new RoadsideCharacter{displayName=ResidentName(slot),prefab=model,portrait=model?portrait:null,voiceClip=model?voice:null,caption=supplied!=null&&!string.IsNullOrWhiteSpace(supplied.caption)?supplied.caption:ResidentLine(slot)};
 }
}
}
