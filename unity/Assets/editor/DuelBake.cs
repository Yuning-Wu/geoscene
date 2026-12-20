using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using RainCity;
public static class DuelBake {
 public static void Build(){
  string root="Assets/duel/resources/";
  foreach(string id in AssetDatabase.FindAssets("t:Texture2D",new[]{root.TrimEnd('/')})){
   var p=AssetDatabase.GUIDToAssetPath(id);
   var importer=AssetImporter.GetAtPath(p) as TextureImporter;
   int res=p.EndsWith("tile618.jpg")||p.EndsWith("tile617.jpg")?4096:2048;
   if(importer.maxTextureSize!=res||importer.wrapMode!=TextureWrapMode.Clamp){
    importer.maxTextureSize=res;importer.wrapMode=TextureWrapMode.Clamp;importer.anisoLevel=4;
    importer.SaveAndReimport();
   }
  }
  const string path="Assets/duel/shinjuku.unity";
  // A generated scene, kept separate from the source PLATEAU import tests.
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var duel=new GameObject("AFTER RAIN | 35.69356 N").AddComponent<Duel>();
  var city=new GameObject("靖国通り  |  Yasukuni-dori");
  District.Build(city.transform);
  var meshes=city.GetComponentsInChildren<MeshFilter>();
  const string asset="Assets/duel/street.asset";
  if(AssetDatabase.LoadMainAssetAtPath(asset)!=null) AssetDatabase.DeleteAsset(asset);
  meshes[0].sharedMesh.name="Shinjuku / sky";
  AssetDatabase.CreateAsset(meshes[0].sharedMesh,asset);
  int total=0;
  foreach(var mf in meshes){
   Mesh m=mf.sharedMesh;
   if(!EditorUtility.IsPersistent(m)){
    m.name=mf.name;AssetDatabase.AddObjectToAsset(m,asset);
   }
   var mat=mf.GetComponent<MeshRenderer>().sharedMaterial;
   if(!EditorUtility.IsPersistent(mat)){
    mat.name=mf.name+" · material";AssetDatabase.AddObjectToAsset(mat,asset);
   }
   total+=m.vertexCount;
  }
  var camera=new GameObject("Follow").AddComponent<Camera>();camera.tag="MainCamera";
  camera.transform.position=new Vector3(1.78f,2.87f,-72.6f);camera.transform.rotation=Quaternion.Euler(7,0,0);
  camera.farClipPlane=820;camera.fieldOfView=62;
  camera.gameObject.AddComponent<AudioListener>();
  duel.sceneCamera=camera;
  AssetDatabase.SaveAssets();
  EditorSceneManager.SaveScene(scene,path);
  Debug.Log($"[duel] baked {meshes.Length} renderers / {total} vertices");
  PlayerSettings.companyName="GeoScene";
  PlayerSettings.productName="After Rain - Shinjuku";
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  PlayerSettings.runInBackground=true;
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  AssetDatabase.SaveAssets();
  string exe="D:/data/geoscene/exports/after-rain/after-rain.exe";
  Directory.CreateDirectory(Path.GetDirectoryName(exe));
  var report=BuildPipeline.BuildPlayer(new[]{path},exe,BuildTarget.StandaloneWindows64,BuildOptions.None);
  Debug.Log($"[duel] {report.summary.result} errors={report.summary.totalErrors} time={report.summary.totalTime} size={report.summary.totalSize}");
  if(report.summary.result!=BuildResult.Succeeded)throw new Exception("build failed");
  string folder=Path.GetDirectoryName(exe);
  File.Copy("../tools/shinjuku-sources.md",Path.Combine(folder,"credits.md"),true);
  File.Copy("Assets/duel/resources/streets.txt",Path.Combine(folder,"streets.txt"),true);
  File.Copy("../tools/roads.py",Path.Combine(folder,"roads.py"),true);
 }
}


