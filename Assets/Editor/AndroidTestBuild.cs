using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace HaraRun {
public static class AndroidTestBuild {
 const string Menu="Hara Run/Build Android Test APK";
 const string MaterialFolder="Assets/Resources/HaraBuildMaterials";
 [MenuItem(Menu,true)]
 static bool Ready()=>!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating;
 [MenuItem(Menu,false,30)]
 public static void Build(){
  if(!Ready())return;
  if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android)){
   EditorUtility.DisplayDialog("Hara Run","Install Android Build Support, SDK, NDK and OpenJDK via Unity Hub.","OK");return;
  }
  if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android){
   EditorUtility.DisplayDialog("Hara Run","Open File > Build Profiles, switch the active platform to Android, and run this command again.","OK");return;
  }
  if(!PrototypeBuilder.OpenOrCreate()||!PrototypeValidator.Check())return;
  var scene=SceneManager.GetActiveScene();int count=0;
  foreach(var root in scene.GetRootGameObjects())foreach(var runner in root.GetComponentsInChildren<RunnerGame>(true))if(runner.isActiveAndEnabled)count++;
  if(count!=1){Debug.LogError("Android test build needs exactly one active RunnerGame.");return;}
  if(scene.isDirty&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  string directory=Path.GetFullPath("Builds/Android");Directory.CreateDirectory(directory);
  string path=EditorUtility.SaveFilePanel("Hara Run test APK",directory,"HaraRun-Test","apk");if(string.IsNullOrWhiteSpace(path))return;
  bool originalBundle=EditorUserBuildSettings.buildAppBundle;
  try{
   PrepareShaderMaterials();
   EditorUserBuildSettings.buildAppBundle=false;
   var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{PrototypeBuilder.ScenePath},locationPathName=path,target=BuildTarget.Android,options=BuildOptions.Development});
   var summary=report.summary;
   if(summary.result==BuildResult.Succeeded){Debug.Log("Android test APK: "+summary.outputPath+" ("+summary.totalSize+" bytes)");EditorUtility.DisplayDialog("Hara Run","Test APK created: "+summary.outputPath,"OK");}
   else Debug.LogError("Android test build "+summary.result+": "+summary.totalErrors+" errors. Check Console.");
  }catch(Exception e){Debug.LogException(e);}
  finally{EditorUserBuildSettings.buildAppBundle=originalBundle;}
 }
 // Keep small representative material references instead of forcing every Standard shader variant into the build.
 static void PrepareShaderMaterials(){
  if(!AssetDatabase.IsValidFolder("Assets/Resources"))AssetDatabase.CreateFolder("Assets","Resources");
  if(!AssetDatabase.IsValidFolder(MaterialFolder))AssetDatabase.CreateFolder("Assets/Resources","HaraBuildMaterials");
  Keep("StandardPlain","Standard",false,false);
  Keep("StandardNormal","Standard",true,false);
  Keep("StandardEmission","Standard",false,true);
  Keep("StandardNormalEmission","Standard",true,true);
  Keep("ProceduralSky","Skybox/Procedural",false,false);
  Keep("UnlitSpark","Unlit/Color",false,false);
  AssetDatabase.SaveAssets();
 }
 static void Keep(string name,string shaderName,bool normal,bool emission){
  var shader=Shader.Find(shaderName);
  if(!shader)throw new InvalidOperationException("Required shader missing: "+shaderName);
  string path=MaterialFolder+"/"+name+".mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(mat){if(mat.shader!=shader)throw new InvalidOperationException("Unexpected material shader: "+path);return;}
  mat=new Material(shader){name=name};
  if(normal)mat.EnableKeyword("_NORMALMAP");
  if(emission){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",Color.white);}
  AssetDatabase.CreateAsset(mat,path);
 }
}
}
