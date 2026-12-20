using UnityEngine;
using System.IO;
namespace RainCity {
// Single decoder for every external 64x64 skin so the player, the opponent and
// the summoned general validate and sample identically. Classic layout, 64x64.
static class Skin {
 internal static Texture2D Decode(byte[] png){
  if(png.Length<33||png[0]!=137||png[1]!=80||png[2]!=78||png[3]!=71)return null;
  for(int i=16;i<24;i++)if(png[i]!=(i==19||i==23?64:0))return null;
  var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
  if(tex.LoadImage(png,true)&&tex.width==64&&tex.height==64){
   tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Clamp;return tex;
  }
  Object.Destroy(tex);return null;
 }
 internal static string Locate(string file){
  return Path.Combine(Path.GetDirectoryName(Application.dataPath),"skins",file);
 }
 internal static bool Present(string file){
  try{
   string p=Locate(file);
   return File.Exists(p)&&new FileInfo(p).Length<=1048576;
  }catch(System.Exception){return false;}
 }
 internal static Texture2D Load(string file){
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soundcheck")>=0||!Present(file))return null;
  try{return Decode(File.ReadAllBytes(Locate(file)));}
  catch(System.Exception e){Debug.LogWarning("[skin] "+file+": "+e.GetType().Name);return null;}
 }
}
}
