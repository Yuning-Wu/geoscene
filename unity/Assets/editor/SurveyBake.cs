using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEditor.Build.Reporting;
using RainCity;
using V=UnityEngine.Vector3;
public static class SurveyBake {
 const string baseDir="Assets/survey/", raw="D:/data/geoscene/raw/shinjuku/", asset=baseDir+"district.asset";
 static Transform root;static Shader shader;
 static GameObject Add(string name,Mesh m,int kind,Texture t=null,bool casts=false){
  var mat=new Material(shader);mat.SetFloat("_Mode",kind);mat.name=name;
  if(t)mat.SetTexture("_BaseMap",t);
  m.name=name;
  if(!AssetDatabase.LoadMainAssetAtPath(asset))AssetDatabase.CreateAsset(m,asset);else AssetDatabase.AddObjectToAsset(m,asset);
  AssetDatabase.AddObjectToAsset(mat,asset);
  var o=Batch.DrawMesh(name,root,mat,m);var r=o.GetComponent<MeshRenderer>();
  r.shadowCastingMode=casts?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;r.receiveShadows=true;
  return o;
 }
 static void Ortho(int z,int side,float dx,float dy,float height){
  int size=256*side;var tex=new Texture2D(size,size,TextureFormat.RGB24,true,false);
  var tile=new Texture2D(2,2);
  for(int x=-side/2;x<side/2;x++)for(int y=-side/2;y<side/2;y++){
   if(!tile.LoadImage(File.ReadAllBytes(raw+$"gsi/{z}_{x}_{y}.jpg")))throw new Exception("GSI "+x+" "+y);
   tex.SetPixels32((x+side/2)*256,(side/2-1-y)*256,256,256,tile.GetPixels32());
  }
  UnityEngine.Object.DestroyImmediate(tile);tex.Apply(true);tex.Compress(true);tex.Apply(false,true);
  tex.name="GSI seamlessphoto "+z;tex.wrapMode=TextureWrapMode.Clamp;tex.anisoLevel=8;
  AssetDatabase.AddObjectToAsset(tex,asset);
  float angle=15.4f*Mathf.Deg2Rad;
  V east=new(-Mathf.Sin(angle),0,Mathf.Cos(angle)), north=new(-Mathf.Cos(angle),0,-Mathf.Sin(angle));
  float scale=124.16f*(z==18?1:8);
  var ground=new Batch();
  ground.Quad(new V(0,height,0)+(east*dx+north*dy)*scale,east*size/256f*scale,north*size/256f*scale,Color.white);
  Add("GSI · orthophoto "+z,ground.Bake(),1,tex);
 }
 static void Streets(){
  var road=new Batch();var paint=new Batch();var stuff=new Batch();
  Color grey=District.C("898c8b"),rail=District.C("6e7778"),white=District.C("dbd9ce"),yellow=District.C("c58b2a"),black=District.C("3c4141");
  void line(float x,float z,float a,float b,Color c,float h=.028f)=>paint.Quad(new(x,h,z),V.right*a,V.forward*b,c);
  void box(float x,float y,float z,float a,float b,float c,Color tint)=>stuff.Box(new(x,y,z),new(a,b,c),tint);
  road.Quad(new(0,.011f,6),V.right*28.4f,V.forward*222,District.C("595956"));
  for(int s=-1;s<=1;s+=2){
   for(int z=-104;z<117;z+=4){
    if(Math.Abs(z)<13||Math.Abs(z+48)<7||Math.Abs(z-78)<7)continue;
    line(.13f*s,z,.125f,4.03f,yellow);line(s*13.61f,z,.143f,4,white);
    for(int j=1;j<4;j++)line(s*(.16f+j*3.29f),z,.126f,2.12f,white);
   }
   for(int z=-102;z<116;z+=2){
    if(Math.Abs(z)<11||(s<0&&(Math.Abs(z+48)<6||Math.Abs(z+90)<5||Math.Abs(z-78)<6))||(s>0&&(Math.Abs(z-18)<5||Math.Abs(z-76)<6)))continue;
    box(s*17.64f,.03f,z,6.94f,.17f,2,grey);
    box(s*14.18f,.084f,z,.31f,.15f,1.985f,District.C("a4a498"));
    line(s*16.76f,z,.31f,1.992f,yellow,.124f);
    box(s*14.62f,.56f,z,.061f,.9f,.061f,rail);
    box(s*14.62f,1,z,.066f,.066f,2.02f,rail);
    box(s*14.62f,.48f,z,.046f,.046f,2.02f,rail);
    if((z+32)%28==0){
     box(s*14.91f,4.46f,z,.15f,8.89f,.15f,rail);box(s*13.62f,8.85f,z,2.67f,.106f,.115f,rail);
     box(s*12.4f,8.83f,z,.86f,.16f,.42f,grey);
    }
   }
   foreach(int z in new[]{-53,-12,12,82}){
    box(s*14.89f,3.58f,z,.19f,7.16f,.19f,rail);
    box(s*11.67f,6.04f,z,6.52f,.132f,.14f,rail);box(s*9.21f,5.74f,z,1.46f,.58f,.36f,black);
    for(int j=-1;j<2;j++)box(s*9.21f+j*.46f,5.75f,z,.29f,.29f,.4f,j==1?District.C("f4402e",2):District.C("20292a"));
   }
  }
  foreach(int z in new[]{-48,-9,9,78}){
   for(int i=-15;i<=15;i++)line(i*.884f,z,.44f,4.22f,white);
   line(0,z-3.6f,26.98f,.29f,white);line(0,z+3.6f,26.98f,.29f,white);
  }
  for(int s=-1;s<=1;s+=2)for(int i=-17;i<=17;i++){
   float p=i*.85f;V v=new V(.81f,0,s*.586f);
   paint.Quad(v*p+V.up*.037f,v*.4f,new V(-s*.586f,0,.81f)*3.86f,white);
  }
  Add("Yasukuni · carriageway",road.Bake(),2);Add("Pedestrian crossings",paint.Bake(),3);
  Add("Pavements · scale reference",stuff.Bake(),3,null,true);
 }
 public static void Build(){
  shader=AssetDatabase.LoadAssetAtPath<Shader>(baseDir+"daylight.shader");
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  root=new GameObject("新宿区 / PLATEAU · 2023").transform;
  if(AssetDatabase.LoadMainAssetAtPath(asset))AssetDatabase.DeleteAsset(asset);
  var sky=new Batch();sky.Box(V.zero,V.one*7400,Color.white);Add("Daylight",sky.Bake(),4);
  using var rd=new BinaryReader(File.OpenRead(baseDir+"data/district.bin"));
  int count=rd.ReadInt32(),buildings=rd.ReadInt32(),tris=0;
  for(int k=0;k<count;k++){
   int id=rd.ReadInt32(),n=rd.ReadInt32(),c=rd.ReadInt32();
   var pos=new V[n];var nor=new V[n];var uv=new Vector2[n];var idx=new int[c];tris+=c/3;
   for(int i=0;i<n;i++){pos[i]=new(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle());nor[i]=new(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle());uv[i]=new(rd.ReadSingle(),rd.ReadSingle());}
   for(int i=0;i<c;i+=3){idx[i]=rd.ReadInt32();idx[i+2]=rd.ReadInt32();idx[i+1]=rd.ReadInt32();}
   Mesh m=new Mesh();if(n>65534)m.indexFormat=IndexFormat.UInt32;
   m.vertices=pos;m.normals=nor;m.uv=uv;m.triangles=idx;m.RecalculateBounds();
   var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(baseDir+"data/atlas"+id+".jpg");
   var o=Add("PLATEAU · "+id,m,0,atlas,true);
   o.layer=8;o.AddComponent<MeshCollider>().sharedMesh=m;
  }
  Ortho(18,14,.47945956f,.49308954f,0);Ortho(15,6,.05993244f,-.06336381f,-1);
  Streets();
  var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.shadows=LightShadows.Soft;
  light.transform.rotation=Quaternion.Euler(53,-68,0);light.shadowStrength=.94f;RenderSettings.sun=light;
  var cam=new GameObject("Survey").AddComponent<Camera>();cam.tag="MainCamera";cam.gameObject.AddComponent<AudioListener>();
  cam.transform.position=new V(83,142,-176);cam.transform.LookAt(new V(0,24,2));cam.fieldOfView=54;cam.farClipPlane=7200;
  var duel=new GameObject("Shinjuku").AddComponent<Duel>();duel.sceneCamera=cam;duel.survey=true;
  string path=baseDir+"shinjuku.unity";AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,path);
  Debug.Log($"[survey] {buildings} buildings, {tris} triangles, {count} tiles.");
  PlayerSettings.companyName="GeoScene";PlayerSettings.productName="Shinjuku - Survey";
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  AssetDatabase.SaveAssets();
  Player();
 }
 public static void Player(){
  string path=baseDir+"shinjuku.unity";
  string folder="D:/data/geoscene/exports/shinjuku";Directory.CreateDirectory(folder);
  var rep=BuildPipeline.BuildPlayer(new[]{path},folder+"/shinjuku.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  Debug.Log($"[survey] {rep.summary.result} errors={rep.summary.totalErrors} size={rep.summary.totalSize}");
  if(rep.summary.result!=BuildResult.Succeeded||rep.summary.totalErrors>0)throw new Exception("build failed");
 }
}
