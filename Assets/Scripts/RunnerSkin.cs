using System;
using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
public sealed class RunnerSkin : IDisposable {
 public GUISkin Skin{get;} readonly List<Texture2D> textures=new List<Texture2D>();
 Texture2D Tex(Color c){var t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();textures.Add(t);return t;}
 public RunnerSkin(Font font=null){Skin=UnityEngine.Object.Instantiate(GUI.skin);if(font){Skin.font=font;Skin.label.font=font;Skin.button.font=font;Skin.box.font=font;}var gold=new Color(1,.85f,.53f);Skin.label.fontSize=20;Skin.label.normal.textColor=Color.white;Skin.label.fontStyle=FontStyle.Bold;Skin.box.normal.background=Tex(new Color(.10f,.075f,.055f,.94f));Skin.box.normal.textColor=gold;Skin.box.fontSize=24;Skin.box.fontStyle=FontStyle.Bold;Skin.box.alignment=TextAnchor.UpperCenter;Skin.button.fontSize=18;Skin.button.fontStyle=FontStyle.Bold;Skin.button.normal.background=Tex(new Color(.26f,.16f,.08f,.97f));Skin.button.hover.background=Tex(new Color(.43f,.28f,.12f));Skin.button.active.background=Tex(new Color(.55f,.35f,.14f));Skin.button.normal.textColor=gold;Skin.button.hover.textColor=Color.white;Skin.button.active.textColor=Color.white;}
 public void Dispose(){foreach(var t in textures)UnityEngine.Object.Destroy(t);UnityEngine.Object.Destroy(Skin);}
}}
