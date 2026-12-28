using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace HaraRun {
public static class PrototypeBuilder {
 [MenuItem("Hara Run/Create Prototype Scene")]
 public static void Create() {
 if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 new GameObject("Hara Run").AddComponent<RunnerGame>();
 if(!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets","Scenes");
 EditorSceneManager.SaveScene(scene,"Assets/Scenes/Prototype.unity");
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Prototype.unity",true)};
 PlayerSettings.productName="Hara Run";
 PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
 PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.hararun.game");
 AssetDatabase.SaveAssets();
 }
}}
