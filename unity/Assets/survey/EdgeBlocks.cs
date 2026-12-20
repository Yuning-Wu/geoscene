using UnityEngine;
using UnityEngine.Rendering;
using static RainCity.District;
using V=UnityEngine.Vector3;
namespace RainCity {
public partial class Duel {
 Transform avenues;
 // Four street fronts beyond the two viaducts, sharing the baked street atlas
 // and lighting. Each facade batch has a local bounds for frustum culling.
 void EdgeBlocks(){
  if(avenues)return;
  avenues=new GameObject("West • outer blocks").transform;avenues.SetParent(transform,false);
  Material Source(string label)=>GameObject.Find(label).GetComponent<Renderer>().sharedMaterial;
  var hardware=Source("Street hardware");var tile=Source("West · colonnade & bridge");
  var windows=Source("Glass arcade");var cafe=Source("Cafe · interiors");
  var glow=Source("West · lights");var shadow=Source("Contact shading");
  var marking=Source("Traffic · markings");
  Color steel=C("495055"),ash=C("888985"),ink=C("1d2325"),cream=C("cac8bc"),wood=C("865332");
  var lights=new Batch();var ao=new Batch();var paint=new Batch();
  void Draw(Batch b,string label,Material m,bool cast=true){
   if(b.p.Count==0)return;
   var go=b.Draw(label,avenues,m);var mr=go.GetComponent<MeshRenderer>();
   mr.shadowCastingMode=cast?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;mr.receiveShadows=true;
   go.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
  }
  foreach(int end in new[]{-1,1}){
   float cross=end<0?-88:80;
   for(int j=-13;j<=13;j++)if(j!=0)paint.Quad(new V(j*.811f,.024f,cross),V.right*.413f,V.forward*3.85f,cream);
   for(int i=0;i<2;i++){
    int s=i*2-1;
    float start=end==1?60.5f:68.8f;
    float front=18.87f+(end==s?.37f:0);
    var wall=new Batch();var trim=new Batch();var glass=new Batch();var retail=new Batch();
    for(int bay=0;bay<4;bay++){
     float mid=(start+bay*11.42f+5.67f)*end;
     int row=(bay+(s>0?2:0)+(end>0?1:0))%4;
     float x=front+.27f*(bay%2);
     int floors=2+(row+bay)%3;
     V P(float along,float up,float inset)=>new V(s*(x-inset),.124f+up,mid-s*along);
     void B(Batch b,float a,float y,float dep,float w,float h,float d,Color c)=>b.Box(P(a,y,dep),new V(d,h,w),c);
     V right=-s*V.forward;
     float roof=4+floors*3.18f;
     B(wall,0,roof*.5f,-3.4f,11.412f,roof,4.4f,row==1?ash:cream);
     B(wall,0,roof-.2f,-.4f,11.414f,.44f,2.5f,cream);
     for(int k=-1;k<=1;k+=2){
      B(wall,5.53f*k,roof*.5f,-.31f,.325f,roof,1.69f,ash);
      B(trim,k*5.21f,1.8f,.18f,.106f,3.6f,.17f,steel);
     }
     for(int f=0;f<floors;f++){
      float bottom=3.79f+f*3.18f;
      B(wall,0,bottom+.38f,-.421f,11.2f,.77f,1.63f,row==2?ash:cream);
      for(int j=-3;j<=3;j++){
       float a=j*1.519f;
       glass.Quad(P(a,bottom+1.95f,-.476f),right*1.519f,V.up*2.43f,(j+f+bay)%4==0?C("98a29c"):C("394850"));
       B(trim,a-.732f,bottom+1.95f,-.38f,.087f,2.5f,.25f,steel);
       if(row==1||row==3)B(trim,a,bottom+2.6f,-.364f,1.52f,.078f,.11f,steel);
      }
      if(row==2||row==3)for(int n=0;n<5;n++)B(trim,0,bottom+.15f+n*.118f,.465f,11.32f,.057f,.183f,steel);
     }
     float h=row==1?2.65f:2.87f;float v=.75f-row*.25f;
     retail.Quad(P(0,h*.5f,-.91f),right*10.79f,V.up*h,Color.white,.002f,v+.002f,.996f,h/3.6f*.25f-.003f);
     retail.Quad(P(0,(h+3.6f)*.5f,.186f),right*10.8f,V.up*(3.6f-h),Color.white,.002f,v+h/3.6f*.25f,.996f,(3.6f-h)/3.6f*.25f-.001f);
     B(trim,0,h,-.27f,10.9f,.089f,1.18f,steel);
     B(trim,0,3.71f,.41f,11.4f,.15f,1.76f,row==2?wood:steel);
     for(int j=-3;j<=3;j++){
      float a=j*1.5f;
      B(trim,a,h*.5f,.04f,.058f,h,.09f,steel);
      B(trim,a,h*.5f,.108f,.014f,h,.033f,ash);
      lights.Box(P(a,3.612f,.84f),new V(.09f,.05f,.81f),C("ffe6ac",1.16f));
     }
     for(int j=-1;j<=1;j+=2)B(trim,j*.131f,1.08f,.207f,.043f,.64f,.042f,ash);
     B(trim,0,.071f,-.38f,11.26f,.13f,1.21f,ink);
     ao.Quad(P(0,.012f,.47f),V.right*3.85f,V.forward*17,new Color(0,0,0,.89f));
     if(bay<3){
      var col=new GameObject("Arcade footprint");col.layer=8;col.transform.SetParent(avenues,false);
      var hit=col.AddComponent<BoxCollider>();hit.center=P(0,1.85f,-1.52f);hit.size=new V(3.16f,3.72f,11.4f);
     }
     // Recessed ventilation plant and the railing behind the roofline.
     B(trim,-1,roof+.73f,-3.12f,4.62f,1.46f,2.05f,ash);
     for(int k=0;k<8;k++)B(trim,-1,roof+.2f+k*.147f,-2.05f,4.28f,.075f,.16f,steel);
     B(trim,0,roof+.84f,.035f,11.39f,.053f,.069f,steel);
     for(int k=-3;k<=3;k++)B(trim,1.74f*k,roof+.4f,.035f,.05f,.87f,.055f,steel);
    }
    // Short waiting pavilion, seat slats, backlit route board and a litter bin.
    float at=end*(start+(i==0?10.2f:22.7f));
    float edge=14.31f*s;
    for(int j=-1;j<=1;j+=2){
     trim.Box(new V(edge,1.48f,at+j*2.21f),new V(.17f,2.74f,.145f),steel);
     trim.Box(new V(edge,.39f,at+j*1.39f),new V(.43f,.54f,.086f),ink);
    }
    trim.Box(new V(edge,2.86f,at),new V(1.57f,.135f,5.44f),steel);
    lights.Box(new V(edge,2.777f,at),new V(.117f,.034f,4.81f),C("fff0bd",1.2f));
    for(int j=-2;j<=2;j++)trim.Box(new V(edge+.096f*j,.637f,at),new V(.087f,.077f,3.55f),wood);
    trim.Box(new V(edge,1.62f,at-2.15f),new V(.88f,1.37f,.082f),ash);
    trim.Box(new V(edge,.573f,at+3.18f),new V(.53f,.91f,.53f),steel);
    trim.Box(new V(edge,1.051f,at+3.18f),new V(.58f,.083f,.58f),ink);
    ao.Quad(new V(edge,.138f,at),V.right*2.9f,V.forward*7,new Color(0,0,0,.75f));
    var obstacle=new GameObject("Bench");obstacle.layer=8;obstacle.transform.SetParent(avenues,false);
    var bounds=obstacle.AddComponent<BoxCollider>();bounds.center=new V(edge,.63f,at+.42f);bounds.size=new V(.58f,1.1f,5.96f);
    Draw(trim,"Street • outer hardware",hardware);Draw(wall,"Street • masonry",tile);
    Draw(glass,"Street • upper windows",windows,false);Draw(retail,"Street • retail",cafe,false);
   }
  }
  Draw(lights,"Street • eaves",glow,false);Draw(ao,"Street • ground contact",shadow,false);
  Draw(paint,"Street • crossings",marking,false);
 }
}
}