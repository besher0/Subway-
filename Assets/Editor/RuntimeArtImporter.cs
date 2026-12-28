using UnityEditor;
using UnityEngine;
namespace HaraRun {
public sealed class RuntimeArtImporter : AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/Resources/Art/",System.StringComparison.Ordinal))return;
  var importer=(TextureImporter)assetImporter;
  importer.textureType=TextureImporterType.Default;
  importer.npotScale=TextureImporterNPOTScale.None;
  importer.mipmapEnabled=false;
  importer.wrapMode=TextureWrapMode.Clamp;
  importer.filterMode=FilterMode.Bilinear;
  importer.maxTextureSize=2048;
  importer.textureCompression=TextureImporterCompression.Compressed;
 }
}
}
