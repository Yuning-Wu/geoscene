using UnityEngine;
using RainCity;
using V=UnityEngine.Vector3;
using static RainCity.District;
public static partial class WestBake {
 static void Crown(V center,V spread,int count,bool blooms){
  Color[] green={C("48552a"),C("4d6726"),C("6c8037"),C("3d5328"),C("233e1d"),C("a5a960")};
  for(int j=0;j<count;j++){
   V d=Random.insideUnitSphere;
   V p=center+V.Scale(d,spread);
   Color c=green[Random.Range(0,6)]*(.71f+d.y*.34f);c.a=1;
   var q=Random.rotation;float size=R(.05f,.126f);
   var u=q*V.right*size;var v=q*V.up*size*.57f;
   if(blooms&&d.y>.35f&&j%9==0)c=j%3==0?C("c84268"):C("f6c9c1");
   foliage.Quad(p,u,v,c);
   foliage.Quad(p+u*.36f+v*.45f,u*.7f+v,-u*.35f+v*.42f,c*.76f);
  }
 }
 static void Bed(float x,float z,float len){
  for(float a=.23f;a<len;a+=.39f)
   Crown(new(x+R(-.12f,.12f),R(.82f,.91f),z+a-len/2),new(.82f,.446f,.61f),156,true);
 }
 static void Plaza(){
  for(int j=-7;j<=7;j++){
   if(Mathf.Abs(j)<2)continue;
   float z=5.1f*j;
   var p=new V(22.84f,.117f,z);
   tile.Box(p+V.up*.22f,new(2.84f,.44f,4.62f),cream);
   metal.Box(p+V.up*.443f,new(2.39f,.074f,4.08f),C("29261c"));
   Bed(p.x,z,3.98f);
   Shade(p.x,z,5.1f,7.85f,.88f);
   for(int l=-1;l<=1;l+=2)for(int i=0;i<5;i++){
    metal.Box(p+new V(1.33f*l+.086f*i*l,.51f,0),new(.074f,.075f,3.86f),C("82512f"));
   }
  }
  for(int k=-6;k<=6;k++){
   float z=k*7.9f;
   if(k==0)continue;
   foreach(float x in new[]{18.12f,34.8f}){
    var p=new V(x,.125f,z);
    Tube(solids,p,p+V.up*.86f,.112f,iron,14);
    Tube(glows,p+V.up*.74f,p+V.up*.815f,.115f,C("ffdeaa",1.3f),14);
    metal.Box(p+V.up*.863f,new(.19f,.021f,.19f),zinc);
    Shade(x,z,1.53f,1.47f,.83f);
   }
  }
  // Slim fins and reveals at the lower levels of the civic towers.
  // Back the projecting stone frame with boxed spandrels & inset office bays.
  tile.Box(new(-30.8f,8.52f,0),new(17.02f,.76f,93.22f),cream);
  tile.Box(new(-30.8f,64.16f,0),new(17.02f,.73f,93.22f),cream);
  for(int s=-1;s<=1;s+=2)tile.Box(new(-30.86f,36.3f,s*46.37f),new(16.88f,55.55f,.42f),zinc);
  for(int k=0;k<54;k++){
   float z=-45.58f+k*1.72f;
   for(int floor=0;floor<14;floor++){
    float y=8.77f+3.946f*floor;
    float dist=Mathf.Abs(y+1.9f-30-z*.452f);
    if(dist<2.1f){
     stone.Box(new(-23.19f,y+2,z),new(.97f,3.98f,1.76f),iron);
     for(int j=0;j<4;j++)Scatter(new(-22.36f,y+R(.25f,3.65f),z+R(-.66f,.66f)),new(R(.44f,1.26f),.63f,.91f),Random.rotation,stone,zinc);
     continue;
    }
    Color glassTint=Random.value<.17f?C("72828a"):C("3d5060");
    glass.Quad(new(-22.54f,y+2.04f,z),V.forward*1.75f,V.up*3.94f,glassTint);
    tile.Box(new(-22.46f,y+.36f,z),new(.61f,.83f,1.75f),dist<4?zinc:cream);
    tile.Box(new(-22.44f,y+3.58f,z),new(.54f,.742f,1.75f),cream);
    metal.Box(new(-22.32f,y+2.63f,z),new(.26f,.094f,1.72f),iron);
    metal.Box(new(-22.32f,y+.83f,z),new(.41f,.12f,1.72f),zinc);
    if(k%3==0)metal.Box(new(-22.32f,y+1.83f,z),new(.36f,2.52f,.074f),iron);
   }
   z-=.859f;
   float baseY=9.1f;
   float cut=30+z*.452f;
   for(int j=0;j<2;j++){
    float lo=j==0?baseY:Mathf.Max(baseY,cut+R(1.1f,2.1f)),hi=j==0?cut-R(1.2f,2.4f):64;
    if(hi>lo)tile.Box(new(-22.23f,(lo+hi)*.5f,z),new(.82f,hi-lo,k%4==0?.46f:.24f),ivory);
   }
   if(cut>baseY+2){
    for(int i=0;i<3;i++){
     V a=new(-21.92f,cut+R(-.85f,.85f),z+R(-.6f,.6f));
     Scatter(a,new(.41f,R(.32f,1.41f),.78f),Random.rotation,stone,zinc);
     Tube(lines,a,a+new V(R(.29f,1.59f),R(-2.51f,.51f),R(-1,1)),.03f,iron,5);
    }
   }
  }
  for(float z=-80;z<=80;z+=12.9f){
   if(Mathf.Abs(z)<14)continue;
   // Thin, jointed service rails and drains across the edge of the plaza.
   for(int j=0;j<4;j++)metal.Box(new(16.33f+j*.059f,.129f,z),new(.028f,.012f,12.88f),iron);
  }
  Finish("Azalea crowns and tree canopy",foliage,19);
 }
}
