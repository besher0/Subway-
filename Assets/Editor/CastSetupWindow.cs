using UnityEditor;
using UnityEngine;
namespace HaraRun {
public sealed class CastSetupWindow : EditorWindow {
 const string Path="Assets/Resources/HaraArtCatalog.asset";
 readonly GameObject[] players=new GameObject[HaraCast.PlayerCount];
 readonly Texture2D[] portraits=new Texture2D[HaraCast.PlayerCount];
 readonly RoadsideCharacter[] residents=new RoadsideCharacter[HaraCast.RoadsideCount];
 GameObject chaser;Vector2 scroll;
 [MenuItem("Hara Run/Configure Cast")]
 static void Open()=>GetWindow<CastSetupWindow>("Hara Run Cast");
 void OnEnable(){
  var c=AssetDatabase.LoadAssetAtPath<ArtCatalog>(Path);
  for(int i=0;i<players.Length;i++){players[i]=c?c.Character(i):null;if(!players[i])players[i]=HaraCast.RunnerPrefab(HaraCast.PlayerId(i));portraits[i]=c?c.Portrait(i):null;if(!portraits[i])portraits[i]=HaraCast.Portrait(HaraCast.PlayerId(i));}
  chaser=c&&c.castVersion==HaraCast.Version?c.chaser:null;if(!chaser)chaser=HaraCast.RunnerPrefab(HaraCast.ChaserId);
  for(int i=0;i<residents.Length;i++)residents[i]=HaraCast.Resident(i,c?c.Roadside(i):null);
 }
 void OnGUI(){
  EditorGUILayout.HelpBox("Assign each authorized model to its fixed role. Runners and Abu Joudat need an Animator with Speed (float), Jump and Slide (bool). NPCs may use Greeting (bool). Generic previews are marked; women now have dedicated original costume prototypes. Existing version-1 catalog assignments are not silently reused.",MessageType.Info);
  scroll=EditorGUILayout.BeginScrollView(scroll);
  EditorGUILayout.LabelField("Playable characters",EditorStyles.boldLabel);
  for(int i=0;i<players.Length;i++){
   EditorGUILayout.LabelField(HaraCast.PlayerName(i)+" / "+HaraCast.PlayerId(i),EditorStyles.boldLabel);
   players[i]=(GameObject)EditorGUILayout.ObjectField("Runner prefab",players[i],typeof(GameObject),false);
   portraits[i]=(Texture2D)EditorGUILayout.ObjectField("Portrait",portraits[i],typeof(Texture2D),false);
  }
  EditorGUILayout.Space(8);EditorGUILayout.LabelField("Chaser: "+HaraCast.ChaserName,EditorStyles.boldLabel);
  chaser=(GameObject)EditorGUILayout.ObjectField("Chaser prefab",chaser,typeof(GameObject),false);
  EditorGUILayout.Space(8);EditorGUILayout.LabelField("Roadside characters",EditorStyles.boldLabel);
  for(int i=0;i<residents.Length;i++){
   var e=residents[i];EditorGUILayout.LabelField(HaraCast.ResidentName(i)+" / "+HaraCast.ResidentId(i),EditorStyles.boldLabel);
   e.prefab=(GameObject)EditorGUILayout.ObjectField("Model / prefab",e.prefab,typeof(GameObject),false);
   e.portrait=(Texture2D)EditorGUILayout.ObjectField("Portrait",e.portrait,typeof(Texture2D),false);
   e.voiceClip=(AudioClip)EditorGUILayout.ObjectField("Recorded dialogue",e.voiceClip,typeof(AudioClip),false);
   e.caption=EditorGUILayout.TextField("Subtitle",e.caption);
   if(!e.prefab)EditorGUILayout.LabelField(HaraCast.HasDedicatedModel(HaraCast.ResidentId(i))?"Dedicated provisional mesh available":"Model required to appear");
   EditorGUILayout.Space(5);
  }
  EditorGUILayout.EndScrollView();
  if(GUILayout.Button("Save fixed cast catalog"))Save();
 }
 void Save(){
  if(!AssetDatabase.IsValidFolder("Assets/Resources"))AssetDatabase.CreateFolder("Assets","Resources");
  var c=AssetDatabase.LoadAssetAtPath<ArtCatalog>(Path);
  if(!c){c=CreateInstance<ArtCatalog>();AssetDatabase.CreateAsset(c,Path);}
  Undo.RecordObject(c,"Configure fixed Hara Run cast");
  c.castVersion=HaraCast.Version;c.characters=(GameObject[])players.Clone();c.characterPortraits=(Texture2D[])portraits.Clone();
  c.characterDisplayNames=new string[players.Length];for(int i=0;i<players.Length;i++)c.characterDisplayNames[i]=HaraCast.PlayerName(i);
  c.chaser=chaser;c.roadsideCharacters=new RoadsideCharacter[residents.Length];
  for(int i=0;i<residents.Length;i++){var e=residents[i];c.roadsideCharacters[i]=new RoadsideCharacter{displayName=HaraCast.ResidentName(i),prefab=e.prefab,portrait=e.portrait,caption=e.caption,voiceClip=e.voiceClip};}
  EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();Selection.activeObject=c;Debug.Log("Fixed 12-role cast catalog saved.");
 }
}
}
