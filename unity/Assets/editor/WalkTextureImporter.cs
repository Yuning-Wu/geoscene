using UnityEngine;
using UnityEditor;
class WalkTextureImporter:AssetPostprocessor{
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/survey/street/"))return;
  var ti=(TextureImporter)assetImporter;
  ti.textureShape=TextureImporterShape.Texture2D;
  ti.sRGBTexture=!(assetPath.EndsWith("-r.jpg")||assetPath.EndsWith("-n.jpg")||assetPath.EndsWith(".hdr"));
  ti.mipmapEnabled=true;ti.anisoLevel=12;ti.npotScale=TextureImporterNPOTScale.None;
  ti.wrapMode=assetPath.EndsWith(".png")?TextureWrapMode.Clamp:TextureWrapMode.Repeat;
  ti.maxTextureSize=4096;ti.textureCompression=TextureImporterCompression.Uncompressed;
 }
}
