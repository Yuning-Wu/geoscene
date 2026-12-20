using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;

namespace RainCity {
public class Batch {
 public List<V> p=new(), n=new(); public List<Vector2> uv=new(); public List<Color> c=new(); public List<int> idx=new();
 public void Quad(V center,V width,V height,Color color,float x=0,float y=0,float u=1,float v=1){
  int i=p.Count; V a=width*.5f,b=height*.5f,normal=V.Cross(width,height).normalized;
  p.Add(center-a-b); p.Add(center+a-b); p.Add(center+a+b);p.Add(center-a+b);
  for(int j=0;j<4;j++){n.Add(normal);c.Add(color);}
  uv.Add(new(x,y));uv.Add(new(x+u,y));uv.Add(new(x+u,y+v));uv.Add(new(x,y+v));
  idx.Add(i);idx.Add(i+2);idx.Add(i+1);idx.Add(i);idx.Add(i+3);idx.Add(i+2);
 }
 public void Box(V t,V s,Color col){
  var x=V.right*s.x;var y=V.up*s.y;var z=V.forward*s.z;
  Quad(t+x*.5f,-z,y,col*.85f+new Color(0,0,0,.15f));Quad(t-x*.5f,z,y,col);
  Quad(t+y*.5f,x,-z,new Color(col.r*1.23f,col.g*1.23f,col.b*1.23f,1));Quad(t-y*.5f,x,z,col);
  Quad(t+z*.5f,x,y,col);Quad(t-z*.5f,-x,y,col);
 }
 public Mesh Bake(){
  var m=new Mesh();if(p.Count>65500)m.indexFormat=IndexFormat.UInt32;
  m.SetVertices(p);m.SetNormals(n);m.SetUVs(0,uv);m.SetColors(c);m.SetTriangles(idx,0);m.RecalculateBounds();return m;
 }
 public GameObject Draw(string label,Transform root,Material mat,bool mirror=false){
  var mesh=Bake();var o=DrawMesh(label,root,mat,mesh);
  if(mirror)DrawMesh(label+" · reflection",root,mat,mesh).transform.localScale=new(1,-1,1);
  return o;
 }
 public static GameObject DrawMesh(string label,Transform root,Material mat,Mesh mesh){
  var o=new GameObject(label);o.transform.SetParent(root,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;
  var mr=o.AddComponent<MeshRenderer>();mr.sharedMaterial=mat;mr.shadowCastingMode=ShadowCastingMode.Off;mr.receiveShadows=false;return o;
 }
}
public static class District {
 public static Material Mat(int mode,string atlas=null,int order=2000){
  var m=new Material(Resources.Load<Shader>("neon"));m.SetFloat("_Mode",mode);
  if(atlas!=null)m.mainTexture=Resources.Load<Texture2D>(atlas);
  m.renderQueue=order; if(order>=3000)m.SetFloat("_ZWrite",0);return m;
 }
 public static Color C(string hex,float power=1){
  ColorUtility.TryParseHtmlString("#"+hex,out var c);var a=c.linear*power;a.a=1;return a;
 }
 public static void Setup(Transform root,Camera cam){
  R.InitState(2109);
  var camData=cam.GetUniversalAdditionalCameraData();camData.renderPostProcessing=true;camData.renderShadows=false;
  var vol=root.gameObject.AddComponent<Volume>();vol.isGlobal=true;
  var bloom=vol.profile.Add<Bloom>();bloom.intensity.Override(.42f);bloom.threshold.Override(.85f);bloom.scatter.Override(.71f);
  var tone=vol.profile.Add<Tonemapping>();tone.mode.Override(TonemappingMode.ACES);
  var vign=vol.profile.Add<Vignette>();vign.intensity.Override(.235f);
  cam.farClipPlane=820;cam.nearClipPlane=.065f;cam.allowHDR=true;cam.clearFlags=CameraClearFlags.SolidColor;
 }
 public static void Build(Transform root){
  R.InitState(2109);
  var sky=new Batch();sky.Box(new(0,0,0),new(790,640,790),Color.white);sky.Draw("Blue hour",root,Mat(7));
  using var rd=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("shinjuku").bytes));
  int count=rd.ReadInt32();
  for(int t=0;t<count;t++){
   var b=new Batch();int key=rd.ReadInt32(),n=rd.ReadInt32();
   for(int i=0;i<n;i++){
    b.p.Add(new(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle()));b.n.Add(new(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle()));
    b.uv.Add(new(rd.ReadSingle(),rd.ReadSingle()));b.idx.Add(i);b.c.Add(Color.white);
   }
   b.Draw("PLATEAU "+key,root,Mat(1,"tile"+key),true);
  }
  var city=new Batch();var signs=new Batch();var boards=new Batch();var paint=new Batch();var floor=new Batch();
  var glass=C("264358");var lamp=C("ffe1a5",1.3f);
  var pole=C("344169");var white=C("baccda",.95f);var hot=C("ff285b",5);var cyan=C("4bdfff",5);var amber=C("ffbd54",4);var tar=C("303953");
  void Box(float x,float y,float z,float a,float b,float c,Color color)=>city.Box(new(x,y,z),new(a,b,c),color);
  void Line(float x,float z,float w,float l,Color color,float y=.012f)=>paint.Quad(new(x,y,z),V.right*w,V.forward*l,color);
  void Billboard(V pos,V span,float h,int k,bool poster=false,bool vertical=false){
   V y=V.up*h;
   if(poster)boards.Quad(pos,span,y,Color.white*2.35f,(k%2)*.5f+.002f,.502f-k/2*.5f,.496f,.496f);
   else if(vertical)signs.Quad(pos,span,y,Color.white*2.1f,k/16f+.001f,.002f,.0605f,.246f);
   else signs.Quad(pos,span,y,Color.white*1.9f,k%4*.25f+.001f,.876f-k/4*.125f,.248f,.123f);
  }
  floor.Quad(new(0,0,0),V.right*560,V.forward*600,Color.white);
  foreach(var row in Resources.Load<TextAsset>("streets").text.Split('\n')){
   var v=Array.ConvertAll(row.Trim().Split(' '),s=>float.Parse(s,CultureInfo.InvariantCulture));
   V a=new(v[0],.002f,v[1]),b=new(v[2],.002f,v[3]),dir=b-a;
   if(Mathf.Abs(a.x)<16&&Mathf.Abs(b.x)<16)continue;
   paint.Quad((a+b)/2,V.Cross(dir.normalized,V.up)*v[4],dir,new Color(.065f,.078f,.113f,.59f));
  }
  for(int j=-1;j<=1;j+=2){
   float s=j;
   Line(.25f*s,0,.12f,234,C("ffad3a",1.2f));Line(13.8f*s,0,.15f,234,white);
   for(int z=-110;z<125;z+=8){
    if(Math.Abs(z)<13)continue;
    for(int i=1;i<4;i++)Line(s*3.45f*i,z,.135f,4.4f,C("a9b9d5",.87f));
   }
   for(int z=-115;z<150;z+=2){
    bool gap=(s<0&&(Math.Abs(z+49)<5||Math.Abs(z+2)<8||Math.Abs(z+91)<5))||(s>0&&Math.Abs(z-17)<4);
    if(gap)continue;
    Box(s*17.55f,.07f,z,6.8f,.14f,2,tar);Box(s*14.25f,.13f,z,.26f,.24f,1.93f,C("8893a5"));
    Box(s*16.65f,.15f,z,.32f,.03f,1.93f,C("be9544"));
    if(Math.Abs(z%16)<2){
     Box(s*14.72f,3.85f,z,.14f,7.7f,.14f,pole);
     Box(s*13.62f,7.68f,z,2.34f,.12f,.23f,pole);
     Box(s*12.93f,7.55f,z,1.29f,.10f,.33f,C("afebff",6));
     Box(s*14.7f,4,z,.21f,1.1f,.21f,amber);
     Billboard(new(s*14.45f,5.81f,z+.09f),V.right*.8f,2.1f,R.Range(0,16),false,true);
    }
    if(Math.Abs(z)>11&&Math.Abs(z+49)>7){
     Box(s*14.58f,.57f,z,.09f,.91f,.09f,pole);
     Box(s*14.58f,.97f,z,.08f,.065f,2.02f,C("708aa0"));
     Box(s*14.58f,.51f,z,.06f,.05f,2.02f,pole);
    }
   }
   // Recessed shop fronts and projecting blade signs along Yasukuni-dori.
   for(float z=-106;z<145;){
    float w=R.Range(5.6f,10.5f);float k=z+w*.5f;z+=w;
    if((s<0&&(Mathf.Abs(k+49)<7||Mathf.Abs(k+1)<10||Mathf.Abs(k+90)<7))||(s>0&&Mathf.Abs(k-17)<4))continue;
    float x=19.9f+R.Range(-.5f,.23f);float h=R.Range(12f,25f);var edge=R.value>.5f?cyan:hot;
    Box(s*(x+1.15f),h/2,k,2.25f,h,w-.08f,C("252944"));
    V along=V.forward*(-s);
    for(int l=0;l<5;l++){
     float r=k-w*.5f+(l+.5f)*w/5;
     bool cafe=Mathf.FloorToInt(k/7)%2==0;
     bool door=l==(cafe?2:3);
     Box(s*(x-.06f),1.74f,r,.15f,3.1f,w/5-.10f,door?C("182136"):cafe?C("6c4838"):glass);
     Box(s*(x-.15f),.45f,r,.11f,.46f,w/5,tar);
     Box(s*(x-.14f),2.72f,r,.15f,.11f,w/5,pole);
     Box(s*(x-.16f),2.96f,r,.11f,.29f,w/5-.21f,cafe?lamp:C("c7faff",1.2f));
     if(door){
      for(int o=-1;o<=1;o+=2)Box(s*(x-.27f),1.37f,r+o*.18f,.1f,.55f,.052f,white);
     }else{
      for(int row=0;row<3;row++){
       Box(s*(x-.16f),.79f+row*.54f,r,.095f,.051f,w/5-.05f,pole);
       for(int m=0;m<4;m++){
        int val=Mathf.Abs((int)(k*13)+l*7+row*3+m*13)%11;
        Box(s*(x-.167f),.98f+row*.54f,r+(m-1.5f)*w/21,.05f,.14f+.024f*val,w/23-.036f,
         val<2?lamp:val<4?C("d25147"):val<7?C("cb9647"):C("6d99bf"));
       }
      }
     }
     if(cafe)Box(s*(x-.71f),2.99f,r,1.39f,.39f,w/5-.04f,l%2==0?C("a42846"):C("eceacf"));
    }
    Box(s*(x-.6f),3.3f,k,1.28f,.25f,w,edge);
    Billboard(new(s*(x-.2f),4.49f,k),along*(w-.12f),2.1f,R.Range(0,24));
    for(float l=6;l<h-1;l+=3.35f){
     Box(s*(x-.1f),l,k,.3f,.23f,w,pole);
     for(int ix=0;ix<5;ix++)Box(s*(x-.03f),l+1.38f,k+(ix-2)*w/5,.15f,2.24f,w/5-.19f,R.value>.6?C("8a98f8",1.12f):C("2d517f"));
    }
    if(R.value>.3f)Billboard(new(s*(x-.36f),9,k),along*w,5,R.Range(0,4),true);
    float bh=R.Range(5.3f,10.5f);
    Box(s*(x-1.25f),8.62f,k-w*.4f,2.4f,bh+.22f,.37f,pole);
    for(int flip=-1;flip<=1;flip+=2){
     int boardId=R.Range(0,16);
     Billboard(new(s*(x-1.25f),8.62f,k-w*.4f+.24f*flip),V.right*(-flip*2.24f),bh,(boardId+(int)k+160)%16,false,true);
    }
    if(R.value>.43)Billboard(new(s*(x-.3f),h+2.1f,k),along*(w+.1f),4.6f,R.Range(0,24));
   }
  }

  foreach(float z in new[]{-93f,-48f,-7.4f,8.7f,80f}){
   for(int n=-14;n<=14;n++)Line(n*.95f,z,.53f,4.45f,C("c1cbe0",.79f),.023f);
   Line(0,z-3.45f,27,.29f,white);Line(0,z+3.45f,27,.29f,white);
  }
  foreach(int z in new[]{-60,-20,24,62}){
   for(int i=-3;i<=3;i++){
    if(i==0)continue;float x=(Mathf.Abs(i)-.5f)*Mathf.Sign(i)*3.45f,dir=-Mathf.Sign(i);
    Line(x,z,.19f,2.9f,white);
    for(int f=0;f<12;f++)Line(x,z+dir*(.87f+f*.09f),1.02f-f*.081f,.10f,white);
   }
  }
  foreach(float z in new[]{-53,-11,12,84}){
   float s=z<0?-1:1;Box(s*14.7f,4.43f,z,.22f,8.86f,.22f,pole);
   Box(s*11,6.45f,z,7.4f,.16f,.17f,pole);Box(s*8.2f,6.18f,z,2.48f,.88f,.6f,C("151729"));
   for(int i=0;i<3;i++)Box(s*8.2f+i*.74f-.74f,6.2f,z,.49f,.49f,.69f,i==2?hot:tar);
   Billboard(new(s*12.1f,6.94f,z-.13f),V.right*3.74f,1.16f,3);
  }
  // Red arch, Kabukicho Ichibangai, and the Central Road LED landmark.
  for(int k=-1;k<=1;k+=2){
   Box(-19.7f,3.5f,-49+k*4.1f,.55f,7,.56f,hot);
   Box(-19.6f,7.64f,-49+k*4,.65f,1.4f,1.02f,hot);
   for(int h=0;h<10;h++)Box(-19.31f,h*.6f+1,-49+k*4.1f,.18f,.16f,.16f,amber);
  }
  Box(-19.7f,6.36f,-49,.74f,1.92f,8.68f,hot);
  Billboard(new(-19.28f,6.34f,-49),V.forward*7.9f,1.67f,10);
  for(int k=0;k<33;k++)Box(-19.27f,7.59f+Mathf.Sin(k*Mathf.PI/32)*.58f,-53+k*.25f,.33f,.25f,.26f,hot);
  Billboard(new(-19.05f,17,16.1f),V.forward*14.2f,8,0,true);
  Billboard(new(-26,19,7.85f),V.right*14.2f,8.3f,2,true);
  Billboard(new(20.5f,25,-43),V.back*22,11,1,true);
  Billboard(new(25.4f,16,19),V.right*10,7,3,true);
  for(int k=0;k<64;k++){
   var side=k%2==0?1:-1;float z=R.Range(-130,164),x=side*R.Range(42f,150f);
   float h=R.Range(30,105);Box(x,h/2,z,17,h,17,C("242d58"));
   for(int w=0;w<7;w++)Box(x-8.6f*side,h-w*3.3f-2,z,.2f,.44f,16,cyan);
   Box(x,h+.3f,z,.5f,.5f,.5f,hot);
  }
  // Distant skyline, signal barriers and vending machines on the pavement.
  for(int s=-1;s<=1;s+=2){
   for(int b=-4;b<=4;b++){
    float height=R.Range(19f,77f),z=s*R.Range(148f,205f);
    Box(18*b,height*.5f,z,17.8f,height,17,C("202641"));
    for(int n=1;n<height/3.5f;n++){
     Box(18*b,n*3.5f,z-s*8.6f,16,.54f,.3f,n%4==0?C("edb85d"):C("6184b0"));
    }
    Box(18*b,height,z,.56f,.82f,.61f,hot);
   }
   for(int n=-4;n<=4;n++){
    float x=3.1f*n,z=s==1?85:-94;
    Box(x,.68f,z,2.9f,.6f,.54f,pole);
    for(int b=-2;b<=2;b++)Box(x+b*.55f,.7f,z,.27f,.55f,.61f,amber);
    for(int b=-1;b<=1;b+=2)Box(x+b, .38f,z,.14f,.76f,.29f,pole);
    Box(x,1.13f,z,.21f,.23f,.19f,hot);
   }
   foreach(int loc in new[]{-76,-35,-15,33,64}){
    int z=loc+(s<0?1:0);
    for(int a=0;a<2;a++){
     float k=z+a*1.42f;
     Box(s*17.59f,1.26f,k,.91f,2.15f,1.37f,a==0?C("ad1b30"):C("c7d3e8"));
     Box(s*17.11f,1.67f,k,.075f,1.06f,1.22f,white);
     Box(s*17.08f,.51f,k,.14f,.34f,.95f,tar);
     for(int row=0;row<3;row++)for(int slot=-3;slot<=3;slot++){
      var color=slot==row?hot:slot<0?C("2678ff"):C("ee8536");
      Box(s*17.04f,1.35f+row*.32f,k+slot*.155f,.09f,.25f,.108f,color);
     }
     Box(s*17.05f,.98f,k-.37f,.11f,.10f,.26f,cyan);
    }
    Box(s*15.93f,.83f,z,.39f,1.39f,1.02f,pole);
    Billboard(new(s*15.93f,1.13f,z-.22f),V.right*.88f,1.42f,(loc+160)%16,false,true);
   }
  }
  city.Draw("Yasukuni / fittings",root,Mat(0),true);
  signs.Draw("Blade signs",root,Mat(2,"type"),true);
  boards.Draw("LED",root,Mat(2,"posters"),true);
  floor.Draw("Wet asphalt",root,Mat(3,null,2450));
  paint.Draw("Roads",root,Mat(0,null,2460));
  var rain=new Batch();
  for(int i=0;i<1950;i++)rain.Quad(new(R.Range(-22f,22f),R.Range(0,23f),R.Range(-22f,22f)),new V(.009f,0,.004f),new V(.034f,.35f,0),white);
  var lines=rain.Draw("Rain",root,Mat(6,null,3100));lines.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(V.zero,V.one*1000);
 }
}
}
