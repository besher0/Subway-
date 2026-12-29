using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HaraRun {
public static class PrototypeBuilder {
 internal const string ScenePath = "Assets/Scenes/Prototype.unity";
 const string PlayMenu = "Hara Run/Play Prototype";
 const string CreateMenu = "Hara Run/Create Prototype Scene";

 [MenuItem(PlayMenu, true)]
 static bool CanOpen() => !EditorApplication.isPlayingOrWillChangePlaymode &&
                          !EditorApplication.isCompiling && !EditorApplication.isUpdating;

 [MenuItem(CreateMenu, true)]
 static bool CanCreate() => CanOpen();

 [MenuItem(PlayMenu, false, 1)]
 public static void Play() {
  if (!OpenOrCreate()) return;
  foreach (var obj in SceneManager.GetActiveScene().GetRootGameObjects()) {
   foreach (var runner in obj.GetComponentsInChildren<RunnerGame>(true)) {
    if (!runner.isActiveAndEnabled) continue;
    EditorApplication.isPlaying = true;
    return;
   }
  }
  EditorUtility.DisplayDialog("Hara Run", "مشهد اللعبة بحاجة إلى تفعيل أو إضافة RunnerGame. تم الاحتفاظ بالمشهد الحالي.", "OK");
 }

 [MenuItem(CreateMenu, false, 2)]
 public static void Create() { OpenOrCreate(); }

 internal static bool OpenOrCreate() {
  if (!CanOpen()) return false;
  if (SceneManager.sceneCount == 1 && SceneManager.GetActiveScene().path == ScenePath) return true;
  if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
  if (File.Exists(ScenePath)) {
   var existing = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
   return existing.IsValid() && existing.isLoaded;
  }
  if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
  var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
  new GameObject("Hara Run").AddComponent<RunnerGame>();
  if (!EditorSceneManager.SaveScene(scene, ScenePath)) {
   Debug.LogError("Could not save " + ScenePath);
   return false;
  }
  var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
  if (!scenes.Exists(entry => entry.path == ScenePath)) {
   scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
   EditorBuildSettings.scenes = scenes.ToArray();
  }
  PlayerSettings.productName = "Hara Run";
  PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
  PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.hararun.game");
  AssetDatabase.SaveAssets();
  return true;
 }
}
}
