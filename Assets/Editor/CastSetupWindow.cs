using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
namespace HaraRun {
/// <summary>Builds a catalog from actor models and recordings supplied by the project owner.</summary>
public sealed class CastSetupWindow : EditorWindow {
 sealed class Entry {
  public string assetName,displayName,caption;
  public GameObject model;public AudioClip voice;public AnimationClip idle,greeting;public Texture2D portrait;
 }
 readonly Entry[] entries={
  new Entry{assetName="AbbasAlNoory",displayName="Abu Issam / Abbas Al-Noory",caption="يا عيب الشوم"},
  new Entry{assetName="SamerAlMasry",displayName="Abu Shihab / Samer Al-Masry",caption="حلوانك عندي"}
 };
 Vector2 scroll;bool publishPlayable;
 [MenuItem("Hara Run/Configure Cast")]
 static void Open(){GetWindow<CastSetupWindow>("Hara Run Cast");}
 void OnEnable(){
  var catalog=AssetDatabase.LoadAssetAtPath<ArtCatalog>("Assets/Resources/HaraArtCatalog.asset");
  for(int i=0;i<entries.Length;i++){
   var e=entries[i];e.portrait=Resources.Load<Texture2D>("Art/Cast/"+e.assetName);
   if(catalog&&catalog.roadsideCharacters!=null&&i<catalog.roadsideCharacters.Length){
    var d=catalog.roadsideCharacters[i];if(d!=null){e.model=d.prefab;e.voice=d.voiceClip;e.caption=d.caption;e.portrait=d.portrait;}
   }
  }
 }
 void OnGUI(){
  EditorGUILayout.LabelField("Roadside cast",EditorStyles.boldLabel);
  EditorGUILayout.HelpBox("Import your permitted FBX/prefab, clean voice clip and optional idle/greeting animation. The runtime keeps fictional residents when no actual asset is assigned. Photo references are not 3D models.",MessageType.Info);
  scroll=EditorGUILayout.BeginScrollView(scroll);
  foreach(var e in entries){
   EditorGUILayout.Space(8);EditorGUILayout.LabelField(e.displayName,EditorStyles.boldLabel);
   e.model=(GameObject)EditorGUILayout.ObjectField("Model / prefab",e.model,typeof(GameObject),false);
   e.portrait=(Texture2D)EditorGUILayout.ObjectField("Portrait",e.portrait,typeof(Texture2D),false);
   e.voice=(AudioClip)EditorGUILayout.ObjectField("Recorded dialogue",e.voice,typeof(AudioClip),false);
   e.caption=EditorGUILayout.TextField("Exact subtitle",e.caption);
   e.idle=(AnimationClip)EditorGUILayout.ObjectField("Optional idle clip",e.idle,typeof(AnimationClip),false);
   e.greeting=(AnimationClip)EditorGUILayout.ObjectField("Optional gesture clip",e.greeting,typeof(AnimationClip),false);
   if(e.voice)EditorGUILayout.LabelField("Voice length",e.voice.length.ToString("0.0")+" s");
   if(e.greeting&&!e.idle)EditorGUILayout.HelpBox("Provide an idle animation to build a simple gesture controller.",MessageType.Warning);
  }
  EditorGUILayout.EndScrollView();
  publishPlayable=EditorGUILayout.ToggleLeft("Use supplied models in playable slots 2 and 3",publishPlayable);
  if(publishPlayable)EditorGUILayout.HelpBox("Playable prefabs need a runner Animator with Speed, Jump and Slide parameters. The optional roadside controller is not a running controller.",MessageType.Warning);
  if(GUILayout.Button("Save cast catalog"))Save();
 }
 static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;string parent=Path.GetDirectoryName(path).Replace('\\','/');Folder(parent);AssetDatabase.CreateFolder(parent,Path.GetFileName(path));}
 void Save(){
  Folder("Assets/Resources");Folder("Assets/Generated/Cast");
  const string path="Assets/Resources/HaraArtCatalog.asset";
  var catalog=AssetDatabase.LoadAssetAtPath<ArtCatalog>(path);
  if(!catalog){catalog=CreateInstance<ArtCatalog>();AssetDatabase.CreateAsset(catalog,path);}
  Undo.RecordObject(catalog,"Configure Hara Run cast");
  var cast=new RoadsideCharacter[entries.Length];
  for(int i=0;i<entries.Length;i++){
   var e=entries[i];if(!e.model&&!e.voice)continue;
   GameObject model=e.model;
   if(e.model&&e.idle){
    string controllerPath=AssetDatabase.GenerateUniqueAssetPath("Assets/Generated/Cast/"+e.assetName+".controller");
    var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
    controller.AddParameter("Greeting",AnimatorControllerParameterType.Bool);
    var machine=controller.layers[0].stateMachine;var idle=machine.AddState("Idle");idle.motion=e.idle;machine.defaultState=idle;
    if(e.greeting){
     var greeting=machine.AddState("Greeting");greeting.motion=e.greeting;
     var enter=idle.AddTransition(greeting);enter.hasExitTime=false;enter.duration=.15f;enter.AddCondition(AnimatorConditionMode.If,0,"Greeting");
     var exit=greeting.AddTransition(idle);exit.hasExitTime=false;exit.duration=.2f;exit.AddCondition(AnimatorConditionMode.IfNot,0,"Greeting");
    }
    var temp=(GameObject)PrefabUtility.InstantiatePrefab(e.model);
    if(!temp)temp=Instantiate(e.model);
    try{
     var animator=temp.GetComponentInChildren<Animator>();if(!animator)animator=temp.AddComponent<Animator>();
     animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;
     string prefabPath=AssetDatabase.GenerateUniqueAssetPath("Assets/Generated/Cast/"+e.assetName+".prefab");
     model=PrefabUtility.SaveAsPrefabAsset(temp,prefabPath);
    }finally{DestroyImmediate(temp);}
   }
   cast[i]=new RoadsideCharacter{displayName=e.displayName,prefab=model,portrait=e.portrait,caption=e.caption,voiceClip=e.voice};
  }
  catalog.roadsideCharacters=cast;
  if(publishPlayable){
   if(catalog.characters==null||catalog.characters.Length<3)System.Array.Resize(ref catalog.characters,3);
   if(catalog.characterPortraits==null||catalog.characterPortraits.Length<3)System.Array.Resize(ref catalog.characterPortraits,3);
   if(catalog.characterDisplayNames==null||catalog.characterDisplayNames.Length<3)System.Array.Resize(ref catalog.characterDisplayNames,3);
   for(int i=0;i<entries.Length;i++)if(entries[i].model){int slot=i+1;catalog.characters[slot]=entries[i].model;catalog.characterPortraits[slot]=entries[i].portrait;catalog.characterDisplayNames[slot]=entries[i].displayName;}
  }
  EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();Selection.activeObject=catalog;EditorGUIUtility.PingObject(catalog);
  Debug.Log("Hara Run cast catalog saved. Runtime loads it automatically; press Play to check models and recordings.");
 }
}
}
