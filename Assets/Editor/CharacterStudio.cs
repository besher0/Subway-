using UnityEditor;
using UnityEngine;
using System.IO;
namespace HaraRun {
/// Inspect the actual runtime mesh and skinning without entering a run or editing a scene.
public sealed class CharacterStudio : EditorWindow {
 static readonly string[] Poses={"Idle","Run","Jump","Slide","Greeting","Speech preview","Blink"};
 PreviewRenderUtility preview;
 GameObject subject;HumanRig rig;SkinnedMeshRenderer skin;Mesh baked;
 int selected,pose;float angle=0,zoom=0,frame;bool animate=true;
 double last;string error;bool dragging;
 [MenuItem("Hara Run/Character Studio")]
 public static void Open()=>GetWindow<CharacterStudio>("Character Studio");
 string Id=>selected<3?HaraCast.PlayerId(selected):selected==3?HaraCast.ChaserId:HaraCast.ResidentId(selected-4);
 string Name=>selected<3?HaraCast.PlayerName(selected):selected==3?HaraCast.ChaserName:HaraCast.ResidentName(selected-4);
 void OnEnable(){last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
 void OnDisable(){EditorApplication.update-=Tick;Release();if(preview!=null){preview.Cleanup();preview=null;}}
 void Release(){if(subject)DestroyImmediate(subject);if(baked)DestroyImmediate(baked);subject=null;baked=null;skin=null;rig=null;}
 void Load(){
  Release();error=null;
  try{
   if(preview==null){preview=new PreviewRenderUtility();preview.cameraFieldOfView=34;preview.lights[0].intensity=1.45f;preview.lights[0].transform.rotation=Quaternion.Euler(35,160,0);preview.lights[1].intensity=.75f;preview.lights[1].transform.rotation=Quaternion.Euler(18,-35,0);preview.ambientColor=new Color(.38f,.38f,.38f);}
   subject=new GameObject(Id){hideFlags=HideFlags.HideAndDontSave};preview.AddSingleGO(subject);
   if(!HaraCast.HasDedicatedModel(Id))throw new System.Exception("Missing dedicated model: "+Id);
   rig=HumanRig.TryCreate(subject.transform,selected,Id);if(rig==null)throw new System.Exception("Cannot load "+Id);
   skin=subject.GetComponentInChildren<SkinnedMeshRenderer>();if(!skin)throw new System.Exception("No skinned mesh");
   // The preview draws the baked mesh manually; avoid rendering the original renderer twice.
   skin.enabled=false;baked=new Mesh{hideFlags=HideFlags.HideAndDontSave};frame=0;
  }catch(System.Exception ex){error=ex.Message;Release();}
 }
 void Tick(){double now=EditorApplication.timeSinceStartup;float dt=Mathf.Clamp((float)(now-last),0,.05f);last=now;if(!animate||!rigIsReady())return;frame+=dt;Repaint();}
 bool rigIsReady()=>rig!=null&&skin&&baked;
 void SetPose(){
  if(!rigIsReady())return;
  if(pose==0||pose>=4){
   rig.Idle(frame,pose==4,1);
   if(pose==5)rig.Expression(0,FaceMotion.PreviewSpeech(frame),.34f);
   if(pose==6)rig.Expression(Mathf.Pow(Mathf.Max(0,Mathf.Cos(frame*5)),8),0,0);
  }
  else if(pose==1)rig.Pose(frame*2*Mathf.PI/.625f,0,0,0,1);
  else if(pose==2){float u=Mathf.Repeat(frame,.86f)/.86f;rig.Pose(0,0,4*u*(1-u),0,1,u);}
  else{float u=Mathf.Repeat(frame,1.05f)/1.05f;rig.Pose(0,Mathf.SmoothStep(0,1,Mathf.Min(u/.12f,(1-u)/.15f)),0,0,1);}
  skin.BakeMesh(baked);
 }
 void Draw(Rect rect,bool portrait){
  if(!rigIsReady())return;SetPose();
  var bounds=skin.sharedMesh.bounds;float height=Mathf.Max(.1f,bounds.size.y);
  var camera=preview.camera;camera.clearFlags=CameraClearFlags.Color;camera.backgroundColor=new Color(.13f,.15f,.17f);
  float framing=portrait?.46f:Mathf.Lerp(1.10f,.21f,zoom);
  Vector3 target=new Vector3(0,portrait?height*.81f:Mathf.Lerp(height*.5f,height*.89f,zoom),.05f);
  float distance=height*framing/(2*Mathf.Tan(17*Mathf.Deg2Rad));distance*=Mathf.Max(1,rect.height/Mathf.Max(1,rect.width));
  camera.transform.position=target+new Vector3(0,.025f,distance);camera.transform.LookAt(target);
  camera.nearClipPlane=.03f;camera.farClipPlane=20;
  var matrix=Matrix4x4.Rotate(Quaternion.Euler(0,portrait?0:angle,0));
  var mats=skin.sharedMaterials;
  for(int i=0;i<baked.subMeshCount&&i<mats.Length;i++)if(mats[i])preview.DrawMesh(baked,matrix,mats[i],i);
  preview.Render(true);
 }
 void OnGUI(){
  var labels=new string[12];for(int i=0;i<12;i++)labels[i]=i<3?HaraCast.PlayerName(i):i==3?HaraCast.ChaserName:HaraCast.ResidentName(i-4);
  EditorGUILayout.HelpBox("Actual provisional game meshes, not verified likenesses. Drag the preview to rotate; use the zoom control to inspect faces and fabric.",MessageType.Info);
  int next=EditorGUILayout.Popup("Character",selected,labels);if(next!=selected){selected=next;angle=0;zoom=0;Load();}
  if(subject==null&&error==null)Load();
  if(error!=null){EditorGUILayout.HelpBox(error,MessageType.Error);if(GUILayout.Button("Reload"))Load();return;}
  int nextPose=EditorGUILayout.Popup("Pose",pose,Poses);if(nextPose!=pose){pose=nextPose;frame=0;if(pose>=5)zoom=1;}
  animate=EditorGUILayout.Toggle("Animate",animate);
  if(!animate)frame=EditorGUILayout.Slider("Time (seconds)",frame,0,4);
  angle=EditorGUILayout.Slider("Rotation",angle,-180,180);zoom=EditorGUILayout.Slider("Face zoom",zoom,0,1);
  var rect=GUILayoutUtility.GetRect(160,1000,220,1000,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));
  var evt=Event.current;
  if(evt.type==EventType.MouseDown&&rect.Contains(evt.mousePosition)&&evt.button==0){dragging=true;evt.Use();}
  if(evt.type==EventType.MouseDrag&&dragging){angle=Mathf.Repeat(angle+evt.delta.x*.6f+180,360)-180;evt.Use();Repaint();}
  if(evt.rawType==EventType.MouseUp)dragging=false;
  if(evt.type==EventType.Repaint&&rigIsReady()){
   preview.BeginPreview(rect,GUIStyle.none);Draw(rect,false);var tex=preview.EndPreview();GUI.DrawTexture(rect,tex,ScaleMode.StretchToFill,false);
  }
  if(skin)EditorGUILayout.LabelField("Mesh",skin.sharedMesh.vertexCount+" vertices / "+skin.bones.Length+" bones");
  if(GUILayout.Button("Export portrait PNG from this mesh"))ExportPortrait();
  if(GUILayout.Button("Generate all 12 in-game model portraits"))ExportAll();
 }
 void ExportAll(){
  int oldSelected=selected,oldPose=pose;float oldFrame=frame,oldAngle=angle,oldZoom=zoom;bool oldAnimate=animate;animate=false;
  int count=0;
  try{
   for(int i=0;i<12;i++){
    selected=i;Load();if(!rigIsReady())throw new System.Exception("Cannot load "+Id+": "+error);
    pose=0;frame=0;
    string folder="Assets/Resources/Cast/"+Id;Directory.CreateDirectory(folder);
    string path=folder+"/ModelPortrait.png";Rect rect=new Rect(0,0,384,384);
    preview.BeginStaticPreview(rect);Draw(rect,true);var tex=preview.EndStaticPreview();
    if(!tex)throw new System.Exception("No portrait rendered for "+Id);
    try{File.WriteAllBytes(path,tex.EncodeToPNG());}finally{DestroyImmediate(tex);}
    count++;
   }
  }catch(System.Exception ex){Debug.LogException(ex);}
  finally{AssetDatabase.Refresh();selected=oldSelected;Load();pose=oldPose;frame=oldFrame;angle=oldAngle;zoom=oldZoom;animate=oldAnimate;Repaint();}
  Debug.Log("Generated "+count+"/12 provisional model portraits.");
 }
 void ExportPortrait(){
  if(!rigIsReady())return;
  string path=EditorUtility.SaveFilePanel("Export model portrait",Application.dataPath,Id+"-preview","png");if(string.IsNullOrEmpty(path))return;
  int old=pose;float time=frame;pose=0;frame=0;
  try{
   Rect rect=new Rect(0,0,512,512);preview.BeginStaticPreview(rect);Draw(rect,true);var tex=preview.EndStaticPreview();
   if(!tex)throw new System.Exception("No portrait rendered");
   try{File.WriteAllBytes(path,tex.EncodeToPNG());}finally{DestroyImmediate(tex);}
   AssetDatabase.Refresh();Debug.Log("Exported original mesh portrait: "+path);
  }catch(System.Exception ex){Debug.LogException(ex);}
  finally{pose=old;frame=time;Repaint();}
 }
}
}
