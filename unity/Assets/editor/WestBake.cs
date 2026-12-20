using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
using System.IO;
using RainCity;
using V=UnityEngine.Vector3;
using static RainCity.District;
public static partial class WestBake {
 const string path="Assets/survey/",outPath=path+"west.unity",asset=path+"west.asset";
 static Transform root;static Shader shader;
 static Batch solids,shop,sign,glass,lines,glows,tile,stone,grit,cracks,paint,metal,foliage,shadows,panes,smoke;
 static Texture2D Tex(string f)=>AssetDatabase.LoadAssetAtPath<Texture2D>(path+"street/"+f);
 static Material MaterialFor(int kind,string name,Texture tex){
  var m=new Material(shader);m.SetFloat("_Mode",kind);m.name=name;
  if(tex)m.SetTexture("_BaseMap",tex);
  if(kind==2||kind==3){
   var f=kind==2?"asphalt_02":"concrete_pavement_02";
   m.SetTexture("_Albedo",Tex(f+".jpg"));m.SetTexture("_Normal",Tex(f+"-n.jpg"));m.SetTexture("_Rough",Tex(f+"-r.jpg"));
  }
  if(kind>=12&&kind<=15){
   string f=new[]{"concrete_tile_facade","rebar_reinforced_concrete","concrete_debris","cracked_concrete"}[kind-12];
   m.SetTexture("_Albedo",Tex(f+".jpg"));m.SetTexture("_Normal",Tex(f+"-n.jpg"));m.SetTexture("_Rough",Tex(f+"-r.jpg"));
  }
  if(kind==11)m.SetTexture("_Rough",Tex("shrub-mask.jpg"));
  if(kind==2||kind==3)m.SetTexture("_Patch",Tex("resurfaced.jpg"));
  if(kind>=16&&kind<=18||kind==23||kind==24){
   m.shader=AssetDatabase.LoadAssetAtPath<Shader>(path+"street/veil.shader");m.SetFloat("_Mode",kind);
   m.renderQueue=kind==16?2990:kind==17?3000:3010;
  }
  if(kind==4)m.SetTexture("_BaseMap",Tex("clouds.hdr"));
  if(!AssetDatabase.LoadMainAssetAtPath(asset))AssetDatabase.CreateAsset(m,asset);else AssetDatabase.AddObjectToAsset(m,asset);
  return m;
 }
 static void Finish(string name,Batch b,int kind,string texture="",bool solid=false){
  if(b.p.Count==0)return;var mat=MaterialFor(kind,name,texture==""?null:Tex(texture));var mesh=b.Bake();mesh.name=name;
  AssetDatabase.AddObjectToAsset(mesh,asset);
  var go=Batch.DrawMesh(name,root,mat,mesh);
  var r=go.GetComponent<MeshRenderer>();r.shadowCastingMode=kind==9||kind==10||kind==4||kind==11||kind>=16&&kind<=18||kind==23||kind==24?ShadowCastingMode.Off:ShadowCastingMode.TwoSided;r.receiveShadows=true;
  if(kind==2||kind==3||kind==16||kind==23||kind==24)go.layer=9;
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
  box(0,h*.5f,-2.16f,w,h,.26f,iron);
  for(int j=-1;j<=1;j+=2)box(j*(w/2-.075f),1.75f,-.96f,.15f,3.54f,2.1f,wall);
  box(0,.026f,-.94f,w,.052f,2.1f,rubber);
  box(0,3,-.96f,w,.2f,2.1f,rubber);
  float div=row==0?.21f:row==1?.26f:row==2?.184f:.229f;
  float body=h*(1-div);
  shop.Quad(P(0,body/2,-1.936f),v*w,up*body,Color.white,u+.001f,.75f-row*.25f+.002f,span-.002f,(1-div)*.25f-.002f);
  panes.Quad(P(0,body/2,.022f),v*(w-.24f),up*body,Color.white);
  for(float a=-w/2+1.05f;a<w/2-.7f;a+=1.62f){
   if(Mathf.Abs(a)<1)continue;
   box(a,.81f,-.79f,1.49f,.096f,.59f,wood);
   for(int l=-1;l<=1;l+=2){
    box(a+l*.64f,.42f,-.79f,.064f,.78f,.51f,iron);
    box(a+l*.34f,.48f,-.33f,.395f,.073f,.32f,wood);
    for(int t=-1;t<=1;t+=2)box(a+l*.34f+t*.135f,.26f,-.33f,.044f,.47f,.25f,iron);
    Tube(lines,P(a+l*.33f,.86f,-.71f),P(a+l*.33f,.98f,-.71f),.048f,cream,12);
   }
   Tube(lines,P(a,2.16f,-.86f),P(a,3,-.86f),.009f,iron,6);
   Tube(lines,P(a,2.05f,-.86f),P(a,2.21f,-.86f),.164f,rubber,20);
   glows.Box(P(a,2.045f,-.86f),new(.25f,.022f,.26f),C("ffd993",3));
  }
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
  if(k==9){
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

 static Mesh Read(BinaryReader rd){
  int n=rd.ReadInt32(),c=rd.ReadInt32();
  var pos=new V[n];var nor=new V[n];var uv=new Vector2[n];var idx=new int[c];
  for(int i=0;i<n;i++){pos[i]=new(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle());nor[i]=new(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle());uv[i]=new(rd.ReadSingle(),rd.ReadSingle());}
  for(int i=0;i<c;i+=3){idx[i]=rd.ReadInt32();idx[i+2]=rd.ReadInt32();idx[i+1]=rd.ReadInt32();}
  var m=new Mesh();if(n>65534)m.indexFormat=IndexFormat.UInt32;
  m.vertices=pos;m.normals=nor;m.uv=uv;m.triangles=idx;m.RecalculateBounds();return m;
 }
 static void City(){
  using var rd=new BinaryReader(File.OpenRead(path+"data/west.bin"));
  int count=rd.ReadInt32(),buildings=rd.ReadInt32();
  for(int k=0;k<count;k++){
   int id=rd.ReadInt32();Mesh m=Read(rd);m.name="West "+id;
   var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(path+"data/atlas"+id+".jpg");
   var mat=MaterialFor(0,m.name,atlas);AssetDatabase.AddObjectToAsset(m,asset);
   var go=Batch.DrawMesh("PLATEAU · "+id,root,mat,m);
   go.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.TwoSided;
   if(m.bounds.SqrDistance(V.zero)<180*180){go.layer=8;go.AddComponent<MeshCollider>().sharedMesh=m;}
  }
  Debug.Log("[west] PLATEAU buildings="+buildings);
 }
 static void Shade(float x,float z,float w,float h,float strength=.64f,float y=.131f){
  shadows.Quad(new V(x,y,z),V.right*w,V.forward*h,new Color(0,0,0,strength));
 }
 static float R(float lo,float hi)=>Random.Range(lo,hi);
 static void Rail(V p,float l){
  for(float z=-l/2;z<=l/2+.01f;z+=2)Tube(solids,p+V.forward*z,p+V.forward*z+V.up*.95f,.046f,iron,10);
  foreach(float y in new[]{.22f,.52f,.89f})Tube(lines,p+V.up*y-V.forward*l/2,p+V.up*y+V.forward*l/2,y>.8f?.042f:.023f,zinc,10);
 }
 static void Green(){
  using var rd=new BinaryReader(File.OpenRead(path+"street/shrubs.bin"));
  var mat=MaterialFor(11,"Rhododendron",Tex("shrub.jpg"));mat.enableInstancing=true;
  var variants=new Mesh[4];
  for(int j=0;j<4;j++){var m=variants[j]=Read(rd);m.name="Hedge "+j;AssetDatabase.AddObjectToAsset(m,asset);}
  foreach(float x in new[]{-12.72f,12.72f,25.9f,-19.58f}){
   foreach(float z in new[]{-75,-42,-23,18,37,77}){
    if(x<-18&&z<0||x>20||x>0&&z==-23)continue;
    int len=z==18?9:13;
    tile.Box(new(x,.29f,z),new(1.63f,.41f,len+.2f),cream);
    Cube(new(x,.48f,z),new(1.47f,.15f,len-.12f),C("29261c"));
    Bed(x,z,len);Shade(x,z,3.8f,len*1.7f,.79f);
    Rail(new(x<0?x+.77f:x-.77f,.13f,z),len-1);
    for(int j=0;j<len+3;j++){
     var m=variants[Random.Range(0,4)];var t=Batch.DrawMesh("Azalea",root,mat,m).transform;
     t.gameObject.layer=10;t.position=new(x+R(-.26f,.26f),.43f,z-len*.5f+.42f+j*(len-.84f)/(len+2));
     t.rotation=Quaternion.Euler(0,R(0,360),0);t.localScale=new V(.92f,R(.54f,.84f),.96f);
     Shade(t.position.x,t.position.z,2.1f,2.2f,.93f,.559f);
    }
   }
  }
 }
 static void Bridge(float z,bool tall){
  float w=98f,h=tall?9.5f:8.1f,d=tall?11:8,baseY=9.76f;
  tile.Box(new(12,baseY,z),new(w,1.56f,d),ivory);
  tile.Box(new(12,baseY+h,z),new(w,1.04f,d+.3f),cream);
  for(float x=-31.5f;x<61;x+=7.0f){
   if(Mathf.Abs(x)<12)continue;
   for(int s=-1;s<=1;s+=2){
    var p=new V(x==-17.5f?-18.7f:x,0,z+s*(d*.5f-1.09f));
    tile.Box(p+V.up*4.74f,new(1.65f,9.52f,1.71f),ivory);
    tile.Box(p+V.up*.41f,new(1.83f,.83f,1.86f),zinc);
    tile.Box(p+V.up*8.83f,new(1.9f,.38f,2.06f),zinc);
    Shade(p.x,p.z,5.3f,5.3f,.96f);
   }
  }
  for(int s=-1;s<=1;s+=2){
   float zz=z+s*d/2;
   for(int i=0;i<56;i++){
    float x=-36.125f+i*1.75f;
    tile.Box(new(x-.69f,baseY+h*.5f,zz),new(i%4==0?.58f:.36f,h,.54f),cream);
    glass.Quad(new(x+.16f,baseY+h*.5f,zz-.21f*s),V.right*1.55f,V.up*h,i%6==1?zinc:C("38565a"));
    metal.Box(new(x+.135f,baseY+h*.5f,zz-.08f*s),new(.071f,h,.15f),iron);
    if(tall){
     for(int j=0;j<3;j++)tile.Box(new(x,baseY+2.01f+j*2.7f,zz+.12f*s),new(1.76f,.65f,.47f),cream);
    }
   }
   for(int k=1;k<=3;k++)metal.Box(new(12,baseY+k*h/4,zz),new(w,.106f,.27f),iron);
   for(int k=0;k<6;k++)metal.Box(new(12,9.19f+k*1.93f,zz+.27f*s),new(w,.044f,.054f),zinc);
  }
  for(float x=-32;x<60;x+=3.5f){
   metal.Box(new(x,8.94f,z),new(.32f,.11f,d-.1f),zinc);
   glows.Box(new(x,8.91f,z-.8f),new(.146f,.11f,1.86f),C("ffe6bf",1.25f));
  }
 }
 static void Civic(){
  Bridge(54,false);Bridge(-61,true);
  Council();
  for(int k=0;k<5;k++){
   float rad=29+k*.46f;
   for(int i=0;i<128;i++){
    var q=Quaternion.Euler(0,i*(360f/128),0);
    stone.Quad(new V(48,.126f,0)+q*V.right*rad,q*V.forward*rad*.0494f,q*V.right*.16f,iron);
   }
  }
  tile.Box(new(-23.6f,4.24f,1),new(4.76f,8.48f,105),zinc);
  for(float z=-49;z<52;z+=3.5f){
   if(z>=-10)tile.Box(new(-20.69f,4.19f,z),new(.96f,8.33f,.78f),cream);
   glass.Quad(new(-21.18f,4.25f,z+1.75f),V.forward*3.42f,V.up*7.97f,C("475f69"));
   metal.Box(new(-20.94f,3.55f,z+1.75f),new(.24f,.207f,3.56f),iron);
   if(z<-8)continue;
   metal.Box(new(-20.97f,4.31f,z+1.75f),new(.19f,8.18f,.085f),zinc);
   for(int l=0;l<3;l++)metal.Box(new(-20.99f,1.38f+l*2.59f,z+1.75f),new(.24f,.084f,3.56f),zinc);
  }
  tile.Box(new(-20,8.17f,1),new(4.98f,.7f,105),ivory);
  Shop(-1,-47.6f,-37.4f,18.88f,2,3,1,0,.69f);
  Shop(-1,-37.37f,-24.26f,18.97f,0,6,1);
  Shop(-1,-24.21f,-13.8f,18.81f,2,9,1,0,.69f);
  for(int k=0;k<5;k++){
   float z=11.4f+k*2.85f;
   metal.Box(new(-18.78f,2.35f,z),new(.38f,4.8f,.4f),iron);
   glows.Box(new(-18.56f,2.8f,z),new(.08f,.75f,.15f),C("ffeacd",2));
  }
  tile.Box(new(-19.42f,4.61f,17.1f),new(3.78f,.42f,13.7f),cream);
  sign.Quad(new(-17.51f,4.62f,17.1f),V.forward*4.3f,V.up*.94f,Color.white,.003f,.251f,.493f,.121f);
 }

 static void Make(){
  Random.InitState(271);
  solids=new();shop=new();sign=new();glass=new();lines=new();glows=new();tile=new();stone=new();
  grit=new();cracks=new();paint=new();metal=new();foliage=new();shadows=new();panes=new();smoke=new();
  City();var sky=new Batch();sky.Box(V.zero,V.one*7400,Color.white);Finish("Overcast · HDR",sky,4);
  Road();Civic();Plaza();Avenue();
  var saved=Random.state;FieldDetails();Random.state=saved;
  Finish("West · structure",solids,5,"",true);
  Finish("West · colonnade & bridge",tile,12,"",true);
  Finish("West · lights",glows,9);glows=new();
  Finish("Traffic · markings",paint,3);
  Finish("Cafe · interiors",shop,6,"shop.png");
  Finish("Direction boards",sign,7,"west.png");
  Finish("Glass arcade",glass,8);
  Finish("Street level glass",panes,17);
  Finish("Street hardware",metal,5);
  Hit(7.7f,-20.3f,4.91f);Hit(-7.3f,31,3.8f);
  Finish("Ash · fragments",grit,14);
  Finish("Ash · split slabs",stone,13,"",true);
  Finish("Ash · scars",cracks,15);
  Finish("Ash · sparks",glows,9);
  Finish("Ash · smoke",smoke,18);
  Finish("Steel and exposed rebar",lines,5);
  Finish("Contact shading",shadows,16);
  Cutaway();
 }
 public static void Build(){
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  shader=AssetDatabase.LoadAssetAtPath<Shader>(path+"street/west.shader");
  if(AssetDatabase.LoadMainAssetAtPath(asset))AssetDatabase.DeleteAsset(asset);
  root=new GameObject("西新宿 · 都庁通り / Aftermath").transform;
  Make();BakeVisibility();
  var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.shadows=LightShadows.Soft;
  light.transform.rotation=Quaternion.Euler(43,-48,0);light.shadowStrength=.97f;RenderSettings.sun=light;
  var cam=new GameObject("Street").AddComponent<Camera>();cam.tag="MainCamera";cam.gameObject.AddComponent<AudioListener>();
  cam.transform.SetPositionAndRotation(new V(-4.2f,1.67f,-47),Quaternion.Euler(-7,9,0));cam.fieldOfView=65;cam.farClipPlane=6700;
  var game=new GameObject("Shinjuku West").AddComponent<Duel>();game.sceneCamera=cam;game.survey=true;game.promenade=true;game.west=true;
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,outPath);
  Player();
 }
 public static void Player(){
  PlayerSettings.runInBackground=false;
  PlayerSettings.companyName="GeoScene";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  PlayerSettings.defaultIsNativeResolution=false;
  PlayerSettings.productName="Shinjuku West";
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;
  PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
  PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(outPath,true)};
  string dataDir=System.Environment.GetEnvironmentVariable("GEO_DATA");
  string folder=string.IsNullOrEmpty(dataDir)?"D:/data/geoscene/exports/shinjuku-west":Path.Combine(dataDir,"exports","shinjuku-west");
  Directory.CreateDirectory(folder);
  var rep=BuildPipeline.BuildPlayer(new[]{outPath},Path.Combine(folder,"shinjuku-west.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
  Debug.Log($"[west] {rep.summary.result} errors={rep.summary.totalErrors} size={rep.summary.totalSize}");
  if(rep.summary.result!=BuildResult.Succeeded||rep.summary.totalErrors>0)throw new System.Exception("build failed");
 }
}