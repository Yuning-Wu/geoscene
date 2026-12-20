using UnityEditor;
using UnityEngine;
class AtlasSettings : AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/survey/data/atlas"))return;
  string id=System.IO.Path.GetFileNameWithoutExtension(assetPath).Substring(5);
  var ti=(TextureImporter)assetImporter;
  ti.maxTextureSize=id=="618"||id=="617"||id=="588"||id=="620"||id=="619"||id=="587"||id=="613"||id=="632"?4096:2048;
  ti.wrapMode=TextureWrapMode.Clamp;ti.anisoLevel=6;ti.mipmapEnabled=true;
  ti.textureCompression=TextureImporterCompression.Compressed;ti.compressionQuality=65;
 }
}
