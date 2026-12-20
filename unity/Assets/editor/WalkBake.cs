using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
using System.IO;
using RainCity;
using V=UnityEngine.Vector3;
using static RainCity.District;
public static class WalkBake {
 const string path="Assets/survey/",outPath=path+"walk.unity",asset=path+"walk.asset";
 static Transform root;static Shader shader;
 static Batch solids,shop,sign,glass,leaves,lines,glows;
 static Texture2D Tex(string f)=>AssetDatabase.LoadAssetAtPath<Texture2D>(path+"street/"+f);
 static Material MaterialFor(int kind,string name,Texture tex){
  var m=new Material(shader);m.SetFloat("_Mode",kind);m.name=name;
  if(tex)m.SetTexture("_BaseMap",tex);
  if(kind==2||kind==3){
   var f=kind==2?"asphalt_02":"concrete_pavement_02";
   m.SetTexture("_Albedo",Tex(f+".jpg"));m.SetTexture("_Normal",Tex(f+"-n.jpg"));m.SetTexture("_Rough",Tex(f+"-r.jpg"));
  }
  if(kind==4)m.SetTexture("_BaseMap",Tex("clouds.hdr"));
  if(!AssetDatabase.LoadMainAssetAtPath(asset))AssetDatabase.CreateAsset(m,asset);else AssetDatabase.AddObjectToAsset(m,asset);
  return m;
 }
 static void Finish(string name,Batch b,int kind,string texture="",bool solid=false){
  var mat=MaterialFor(kind,name,texture==""?null:Tex(texture));var mesh=b.Bake();mesh.name=name;
  AssetDatabase.AddObjectToAsset(mesh,asset);
  var go=Batch.DrawMesh(name,root,mat,mesh);
  var r=go.GetComponent<MeshRenderer>();r.shadowCastingMode=kind==9||kind==10?ShadowCastingMode.Off:ShadowCastingMode.TwoSided;r.receiveShadows=true;
  if(solid){go.layer=8;go.AddComponent<MeshCollider>().sharedMesh=mesh;}
 }
 static void Cube(V p,V size,Color c)=>solids.Box(p,size,c);
 static readonly Color zinc=C("777e80"),iron=C("354047"),rubber=C("1e262a"),wood=C("935b38"),cream=C("dbd7c8"),ivory=C("efeee4");
 static void Shop(int s,float start,float end,float x,int row,int k,int steps,float u=0,float span=1){
  float mid=(start+end)*.5f,w=end-start,h=3.66f;
  V v=V.forward*-s,front=V.right*-s,up=V.up,baseP=new(s*x,.118f,mid);
  Color trim=row==1?C("56331f"):row==0?C("b5bcb8"):row==2?iron:C("f2ebe2");
  Color wall=new[]{C("b8b5a9"),C("53535b"),C("8d989a"),C("a79d90"),C("697580"),C("7e685b")}[k%6];
  V P(float a,float y,float depth)=>baseP+v*a+up*y+front*depth;
  void box(float a,float y,float dep,float width,float height,float depth,Color c)=>Cube(P(a,y,dep),new(depth,height,width),c);
  box(0,h*.5f,-.98f,w,h,1.95f,iron);
  float div=row==0?.21f:row==1?.26f:row==2?.184f:.229f;
  float body=h*(1-div);
  shop.Quad(P(0,body/2,.018f),v*w,up*body,Color.white,u+.001f,.75f-row*.25f+.002f,span-.002f,(1-div)*.25f-.002f);
  box(0,body+(h-body)/2,.15f,w,h-body,.35f,trim);
  shop.Quad(P(0,body+(h-body)/2,.34f),v*w,up*(h-body-.03f),Color.white,u+.001f,.75f-row*.25f+(1-div)*.25f,span-.002f,div*.25f-.002f);
  // Floor, recessed glass, door hardware, lintel and the underside of a projecting canopy.
  box(0,.05f,.11f,w,.1f,.45f,zinc);
  for(int l=-1;l<=1;l+=2){
   box(l*(w/2-.091f),1.88f,.117f,.184f,3.76f,.34f,wall);
   box(l*(w/2-.215f),body/2,.085f,.058f,body,.16f,trim);
  }
  float[] splits=row==0?new[]{.08f,.196f,.302f,.412f,.5f,.588f,.706f,.81f,.925f}:row==1?new[]{.079f,.163f,.24f,.315f,.405f,.546f,.65f,.734f,.822f,.903f}:row==2?new[]{.068f,.164f,.27f,.37f,.476f,.568f,.654f,.693f,.882f}:new[]{.103f,.227f,.313f,.402f,.499f,.584f,.719f,.886f};
  foreach(float a in splits){
   if(a<=u||a>=u+span)continue;
   float z=((a-u)/span-.5f)*w;
   box(z,body/2,.064f,.056f,body,.089f,trim);
   if(Mathf.Abs(a-.5f)<.011f||a==.568f){
    box(z+.09f,1.17f,.162f,.031f,.65f,.041f,zinc);
    box(z+.09f,.87f,.109f,.033f,.034f,.14f,zinc);
    box(z+.09f,1.46f,.109f,.033f,.034f,.14f,zinc);
   }
  }
  box(0,body-.035f,.10f,w,.096f,.16f,iron);
  box(0,h+.08f,.49f,w+.04f,.158f,1.26f,trim);
  box(0,h-.037f,1.06f,w,.08f,.108f,rubber);
  for(float z=-w/2+.86f;z<w/2;z+=2.25f){
   box(z,h-.078f,.76f,.33f,.12f,.22f,iron);
   glows.Box(P(z,h-.147f,.76f),new(.17f,.023f,.25f),C("ffe5b4",4));
  }
  // Recessed upper floors anchored to the individual surveyed frontage.
  int bays=Mathf.Clamp(Mathf.RoundToInt(w/(1.5f+(k%3)*.29f)),3,14);
  float bw=w/bays;
  for(int l=0;l<steps;l++){
   float y=h+.21f+l*3.33f;
   box(0,y+1.63f,-1.27f,w,3.39f,1.8f,wall);
   box(0,y+.41f,-.17f,w,.79f,.53f,wall);
   box(0,y+3.14f,-.18f,w,.35f,.51f,wall);
   box(0,y+.84f,.017f,w,.087f,.39f,zinc);
   box(0,y+2.93f,.018f,w,.088f,.39f,iron);
   for(int m=0;m<bays;m++){
    float z=(m+.5f)*bw-w*.5f;
    box(z-bw/2+.064f,y+1.99f,-.058f,.139f,2.32f,.42f,(k%3==0?wall:iron));
    var tint=(m+l*13+k)%7==1?C("c1a880"):((m*7+l+k)%5==2?C("8597a1"):C("374956"));
    glass.Quad(P(z,y+1.9f,-.19f),v*(bw-.034f),up*2.18f,tint);
    box(z,y+2.52f,-.102f,bw,.05f,.11f,iron);
    if(k%3==0)box(z,y+1.92f,-.072f,.044f,2.14f,.13f,iron);
   }
   box(w/2-.076f,y+1.99f,-.058f,.16f,2.32f,.42f,wall);
   if((l+k)%3==0)box(0,y+.05f,.12f,w,.081f,.48f,iron);
  }
  box(0,h+.27f+steps*3.33f,0,w,.16f,.38f,zinc);
  if(k%3!=0){
   float z=w*.5f-.48f,sy=6.85f,hh=k%2==1?4.52f:5.53f;
   for(int l=-1;l<=1;l+=2)box(z,sy+l*1.7f,.51f,.16f,.114f,1.5f,iron);
   box(z,sy,1.38f,.294f,hh+.11f,1.23f,rubber);
   for(int l=-1;l<=1;l+=2){
    int id=(k*3+16+l)%16;
    sign.Quad(P(z+l*.16f,sy,1.38f),front*(-l)*1.17f,up*hh,Color.white,id/16f+.001f,.752f,.0605f,.246f);
   }
  }
  if(k%2==1){
   V a=P(-w*.29f,.03f,1.19f);
   Cube(a+up*.59f,new(.41f,1.15f,.76f),wood);
   sign.Quad(a-v*.39f+up*.641f,front*.664f,up*.87f,Color.white,(row==2?1:row==1?2:0)*.25f+.003f,.002f,.244f,.245f);
   sign.Quad(a+v*.39f+up*.641f,-front*.664f,up*.87f,Color.white,(row==2?1:row==1?2:0)*.25f+.003f,.002f,.244f,.245f);
  }
 }
 static void Tube(Batch b,V a,V end,float r,Color col,int n=8){
  V d=end-a,t=V.Cross(d,Mathf.Abs(d.normalized.y)>.96f?V.right:V.up).normalized*r;
  for(int j=1;j<=n;j++){
   V u=Quaternion.AngleAxis(360f/n,d)*t;
   b.Quad((a+end+t+u)*.5f,u-t,d,col);t=u;
  }
 }
 static void Tree(float x,float z,float sz){
  V a=new(x,.136f,z);Color bark=C("534637");
  bool full=sz>2;
  float r=full?.125f:.044f;
  Cube(a+V.up*.078f,full?new V(1.19f,.18f,2.4f):new V(.56f,.52f,.56f),full?iron:wallPot);
  Cube(a+V.up*(full?.18f:.36f),full?new V(1.05f,.054f,2.23f):new V(.505f,.04f,.505f),C("39382d"));
  if(!full){
   Cube(a+V.up*.323f,new(.597f,.058f,.597f),C("754637"));
   Cube(a+V.up*.024f,new(.573f,.043f,.573f),C("56301d"));
  }
  V top=a+V.up*sz*.6f;
  Tube(solids,a,top,r,bark);
  int count=full?14:6;
  var shades=new[]{C("526831"),C("758444"),C("263d29"),C("496338"),C("93a64a"),C("3d5433")};
  for(int i=0;i<count;i++){
   V dir=Quaternion.Euler(0,i*137f,0)*V.forward;
   V p=top+dir*Random.Range(.09f,.32f)*sz+V.up*sz*Random.Range(-.02f,.32f);
   V b=V.Lerp(a,top,.57f+i*.033f);
   V mid=V.Lerp(b,p,.39f)+V.up*sz*.064f;
   Tube(lines,b,mid,r*.43f,bark,5);Tube(lines,mid,p,r*.24f,bark,4);
   for(int l=0;l<(full?226:82);l++){
    V off=Random.insideUnitSphere*sz*.159f;
    V c=p+off;
    Color co=shades[Random.Range(0,shades.Length)]*(.83f+off.y/sz*2.27f);co.a=1;
    float radius=sz*Random.Range(.018f,.042f);
    Quaternion rot=Random.rotation;
    leaves.Quad(c,rot*V.right*radius,rot*V.up*radius*.79f,co);
    leaves.Quad(c,rot*V.forward*radius,rot*V.up*radius*.86f,co);
   }
  }
 }
 static Color wallPot=C("986c4a");
 static void MakeStreet(){
  Random.InitState(137);
  solids=new();shop=new();sign=new();glass=new();leaves=new();lines=new();glows=new();
  Shop(-1,-77.4f,-70.1f,21.18f,3,7,3,0,.50f);
  Shop(-1,-69.8f,-62.1f,21.62f,1,8,3,.54f,.46f);
  Shop(-1,-62,-54.6f,21.34f,2,6,4,0,.69f);
  Shop(-1,-44.1f,-36.6f,21.67f,1,1,3,0,.54f);
  Shop(-1,-36.55f,-28.6f,21.60f,1,2,2,.54f,.46f);
  Shop(-1,-28.32f,-22.02f,21.04f,3,4,1,0,.50f);
  Shop(-1,-21.84f,-11.9f,21.78f,2,5,4,0,.69f);
  Shop(-1,9.75f,24.14f,20.81f,0,9,4);
  Shop(-1,24.6f,38.5f,20.85f,2,10,2);
  Shop(-1,39,46,21.15f,3,12,4,.50f,.5f);
  Shop(-1,46.28f,53.65f,20.75f,1,13,3,0,.54f);
  Shop(1,-65,-49,21.6f,2,1,4);
  Shop(1,-49,-36.5f,21.6f,0,2,3);
  Shop(1,-36.3f,-28.8f,21.92f,3,3,2,.5f,.5f);
  Shop(1,-28.47f,-20.06f,20.86f,1,4,4,0,.54f);
  Shop(1,-6.81f,4.9f,20.9f,2,6,2);
  Shop(1,5,15.4f,21.68f,1,7,3);
  Shop(1,20.6f,32,20.85f,0,8,3);
  Shop(1,32.5f,52,20.81f,3,9,4);
  foreach(var z in new[]{-74,-60,-31,-15,17,34,51})Tree(-15.55f,z,Random.Range(4.3f,6.1f));
  foreach(var z in new[]{-57,-40,-24,7,28,43})Tree(15.6f,z,Random.Range(4.5f,6.5f));
  foreach(var z in new[]{-42,-35,-31,-21,-13,21,26,38})Tree(-19.84f,z,Random.Range(1.36f,1.99f));
  for(int s=-1;s<=1;s+=2){
   for(int k=-1;k<=1;k+=2){
    float z=k<0?-12:12;
    var p=new V(s*12,5.97f,z);
    Cube(p+new V(0,.786f,0),new V(3.67f,1.12f,.105f),zinc);
    for(int l=-1;l<=1;l+=2){
     int i=s<0?2:1;
     sign.Quad(p+new V(0,.786f,.061f*l),V.right*(-l)*3.59f,V.up*1.037f,Color.white,i%2*.5f+.002f,.502f-i/2*.125f,.496f,.121f);
    }
   }
   for(int z=-78;z<64;z+=8){
    if(Mathf.Abs(z)<14)continue;
    Cube(new(s*13.93f,.027f,z),new(.28f,.034f,.75f),iron);
    for(int i=0;i<12;i++)Cube(new(s*13.93f,.047f,z+i*.057f-.31f),new(.27f,.016f,.025f),zinc);
   }
  }
  // A continuous walkable entrance from Yasukuni-dori into the first side street.
  var alley=new Batch();
  alley.Quad(new(-44,.022f,-49.1f),V.forward*8.7f,V.right*59.8f,C("555555"));Finish("Ichibangai · apron",alley,2);
  for(int s=-1;s<=1;s+=2){
   float z=-49.1f+s*3.74f;
   Tube(solids,new(-21,0,z),new(-21,7.26f,z),.231f,C("90211d"),14);
   for(int j=0;j<13;j++)glows.Box(new(-20.762f,.61f+j*.41f,z),new(.048f,.109f,.109f),C("ffb679",4));
   for(int j=0;j<6;j++)Tube(lines,new(-22.2f-j*6,4.86f,z),new(-25.2f-j*6,4.19f,z-s*3.7f),.025f,iron,4);
  }
  Cube(new(-21,6.3f,-49.1f),new(.63f,1.64f,7.98f),C("ad231b"));
  sign.Quad(new(-20.668f,6.34f,-49.1f),V.forward*7.70f,V.up*1.53f,Color.white,.002f,.626f,.496f,.121f);
  for(int i=0;i<36;i++){
   float u=i/35f;float y=7.5f+.61f*Mathf.Sin(u*Mathf.PI);
   Cube(new(-21,y,-53.04f+7.88f*u),new(.49f,.42f,.244f),C("a92b1e"));
   glows.Box(new(-20.74f,y,-53.04f+7.88f*u),V.one*.1f,C("ffab67",3));
  }
  // Real scale side lane; fit a separate row along each wall.
  var batches=new Batch[]{solids,shop,sign,glass,glows};
  int[] begin=System.Array.ConvertAll(batches,b=>b.p.Count);
  Shop(1,22,29.6f,3.78f,3,6,3,.5f,.5f);
  Shop(1,29.7f,37.1f,3.77f,1,7,2,0,.54f);
  Shop(1,37.21f,51.5f,3.85f,0,4,4);
  Shop(-1,22,32,3.78f,2,13,3,0,.69f);
  Shop(-1,32.1f,39.3f,3.89f,3,8,4,0,.5f);
  Shop(-1,39.4f,48.2f,3.80f,1,11,3,.54f,.46f);
  Shop(-1,48.3f,56,3.76f,1,6,2,0,.54f);
  var rot=Quaternion.Euler(0,-90,0);
  for(int i=0;i<batches.Length;i++)for(int j=begin[i];j<batches[i].p.Count;j++){
   batches[i].p[j]=rot*batches[i].p[j]+new V(0,-.088f,-49.1f);
   batches[i].n[j]=rot*batches[i].n[j];
  }
  for(int j=0;j<5;j++){
   float x=-25.2f-j*6;
   for(int m=-2;m<=2;m++){
    V p=new V(x+Mathf.Abs(m)*.855f,3.86f+Mathf.Abs(m)*.204f,-49.1f+m*1.06f);
    Tube(lines,p+V.up*.23f,p+V.up*.4f,.015f,iron,5);
    Tube(glows,p-V.up*.22f,p+V.up*.22f,.154f,m%2==0?C("e64121",2.2f):C("ffd595",1.69f),12);
    for(int l=-1;l<=1;l+=2)Tube(lines,p+V.up*.22f*l,p+V.up*.26f*l,.142f,iron,10);
   }
  }
  Finish("Street · masonry & fittings",solids,5,"",true);
  Finish("Retail · recessed façades",shop,6,"shop.png");
  Finish("Tenant signs & direction boards",sign,7,"lettering.png");
  Finish("Window bays",glass,8);
  Finish("Luminaries",glows,9);
  Finish("Canopies",leaves,11);
  Finish("Branches & cables",lines,5);
 }
 public static void Build(){
  var scene=EditorSceneManager.OpenScene(path+"shinjuku.unity");
  shader=AssetDatabase.LoadAssetAtPath<Shader>(path+"street/walk.shader");
  if(AssetDatabase.LoadMainAssetAtPath(asset))AssetDatabase.DeleteAsset(asset);
  var cache=new System.Collections.Generic.Dictionary<Material,Material>();
  foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   Material old=r.sharedMaterial;if(old.shader.name!="Survey/Daylight")continue;
   if(!cache.TryGetValue(old,out Material m)){
    m=MaterialFor((int)old.GetFloat("_Mode"),r.name,old.GetTexture("_BaseMap"));cache[old]=m;
   }
   r.sharedMaterial=m;
   if(r.name=="Pavements · scale reference"){r.gameObject.layer=8;r.gameObject.AddComponent<MeshCollider>().sharedMesh=r.GetComponent<MeshFilter>().sharedMesh;}
  }
  root=new GameObject("Shinjuku · street level").transform;
  MakeStreet();
  var game=UnityEngine.Object.FindAnyObjectByType<Duel>();game.promenade=true;
  game.sceneCamera.transform.SetPositionAndRotation(new V(-16.93f,1.79f,-43),Quaternion.Euler(-3,-14,0));
  RenderSettings.sun.transform.rotation=Quaternion.Euler(44,-37,0);
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,outPath);
  Debug.Log("[walk] street built");Player();
 }
 public static void Player(){
  PlayerSettings.productName="Shinjuku Walk";
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(outPath,true)};
  string folder="D:/data/geoscene/exports/shinjuku-walk";Directory.CreateDirectory(folder);
  var rep=BuildPipeline.BuildPlayer(new[]{outPath},folder+"/shinjuku-walk.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  Debug.Log($"[walk] {rep.summary.result} errors={rep.summary.totalErrors} size={rep.summary.totalSize}");
  if(rep.summary.result!=BuildResult.Succeeded||rep.summary.totalErrors>0)throw new System.Exception("build failed");
 }
}
