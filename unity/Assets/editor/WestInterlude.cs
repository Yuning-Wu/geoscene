using UnityEditor;
using UnityEngine;
using RainCity;
using V=UnityEngine.Vector3;
using static RainCity.District;
public static partial class WestBake {
 // Separate, illustrative miniature. No city coordinates or structural simulation.
 static void Cutaway(){
  Transform main=root;
  root=new GameObject("Interlude").transform;root.position=new V(1800,0,0);
  var ground=new Batch();ground.Box(new(0,-.31f,8),new(390,.56f,380),zinc);Finish("Courtyard",ground,15);
  var tree=new Batch();
  foliage=new();
  for(int j=0;j<61;j++){
   var p=new V(R(-39,39),0,R(26,41));if(j%2==0)p=new V((j%4==0?1:-1)*R(18,30),0,R(-8,23));
   var top=p+V.up*R(6,15);Tube(tree,p,top,.32f,C("48392b"),9);
   for(int l=0;l<12;l++){
    var dir=Quaternion.Euler(0,l*137,0)*V.right;
    var b=top-V.up*l*.48f+dir*R(1,3.8f);
    Tube(tree,top-V.up*(l*.48f+2.25f),b,.093f,C("3c3528"),6);
    Crown(b+V.up*.62f,new V(2.94f,2.24f,2.94f),113,false);
   }
  }
  Finish("Grove",tree,5);Finish("Canopy",foliage,19);
  var dust=new Batch();
  for(int i=0;i<32;i++){
   var p=new V(R(-14,14),R(.8f,5.4f),R(-4,17));
   dust.Quad(p,Quaternion.Euler(0,R(-40,40),0)*V.right*R(5,12),V.up*R(6,17),new Color(.47f,.33f,.25f,.61f));
  }
  Finish("Vapour",dust,18);
  var mat=MaterialFor(5,"Cinder",null);int num=0;
  void Piece(Batch b,V pos){
   for(int i=0;i<b.p.Count;i++)b.p[i]-=pos;
   var m=b.Bake();m.name="Fragment "+(++num);AssetDatabase.AddObjectToAsset(m,asset);
   var go=Batch.DrawMesh(m.name,root,mat,m);go.transform.localPosition=pos;
   go.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.TwoSided;
  }
  Color bronze=C("3a5249"),brass=C("ce9c40"),cedar=C("643a27");
  for(int k=-10;k<=10;k++){
   float x=k*1.03f;
   var hall=new Batch();
   hall.Box(new(x,.42f,14),new(1.032f,.87f,9.25f),zinc);
   hall.Box(new(x,3.8f,15),new(1.033f,5.97f,4.24f),cedar);
   if(k%2==0){
    hall.Box(new(x,3.85f,10.81f),new(.43f,6,.47f),wood);
    hall.Box(new(x,1,10.81f),new(.49f,.31f,.53f),brass);
   }
   for(int j=-3;j<=3;j++)hall.Box(new(x+j*.142f,3.68f,12.76f),new(.055f,4.65f,.29f),wood);
   hall.Box(new(x,6.53f,10.82f),new(1.035f,.46f,.58f),wood);
   hall.Box(new(x,5.39f,10.71f),new(1.035f,.234f,.58f),brass);
   Piece(hall,new(x,3.1f,13));
  }
  for(int k=-13;k<=13;k++){
   float x=k*1.03f;
   var roof=new Batch();
   for(int i=-13;i<=13;i++){
    float u=Mathf.Abs(i)/13f,y=6.9f+4.9f*(1-u)*(1-u*.46f)+Mathf.Pow(Mathf.Abs(x)/14,6)*1.45f;
    roof.Box(new(x,y,14+i*.51f),new(1.038f,.75f,.61f),i==0?brass:bronze);
    if(i==-13)roof.Box(new(x,y-.41f,14+i*.51f),new(1.038f,.12f,.64f),brass);
   }
   Piece(roof,new(x,7,14));
  }
  for(int s=-1;s<=1;s+=2){
   for(int j=0;j<4;j++){
    var b=new Batch();V p=new V(6.5f*s,j*3,0);
    Tube(b,p,p+V.up*3,.56f,bronze,24);Piece(b,p+V.up*1.5f);
   }
  }
  for(int j=-7;j<=7;j++){
   var b=new Batch();V p=new V(j*1.33f,12,0);
   b.Box(p,new(1.332f,.733f,1.4f),bronze);
   b.Box(p+V.up*.37f,new(1.332f,.11f,1.46f),iron);
   if(Mathf.Abs(j)<7)b.Box(p-V.up*2.65f,new(1.332f,.54f,.5f),bronze);
   if(j==0){
    b.Box(p-V.up*1.38f,new(1.46f,2.38f,.76f),brass);
    b.Box(p-V.up*1.38f-V.forward*.14f,new(1.29f,2.21f,.54f),rubber);
   }
   Piece(b,p);
  }
  var petals=new Batch();
  for(int j=0;j<16;j++){
   var q=Quaternion.Euler(0,0,j*22.5f);
   petals.Quad(new V(0,6.8f,7)+q*V.up*.48f,q*V.right*.153f,q*V.up*.76f,brass);
  }
  Piece(petals,new V(0,6.8f,7));
  root=main;
 }
}
