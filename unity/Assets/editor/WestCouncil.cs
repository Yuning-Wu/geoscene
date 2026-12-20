using UnityEngine;
using RainCity;
using V=UnityEngine.Vector3;
using static RainCity.District;
public static partial class WestBake {
 // Set the recessed gallery in front of the survey shell instead of inside it.
 static void Council(){
  var stoneTint=C("e2e1d9");
  for(int i=-24;i<24;i++){
   float degrees=(i+.5f)*2.5f;
   var q=Quaternion.Euler(0,degrees,0);
   V a=q*V.right,b=q*V.forward,p=new V(16,0,0)+a*51;
   const float w=2.228f;
   void Panel(Batch m,float dep,float y,float h,Color col){
    m.Quad(p+V.up*y+a*dep,b*(w+.044f*dep+.015f),V.up*h,col);
   }
   void Reveal(float u,float y,float dep,float h,Color shade){
    tile.Quad(p+V.up*y+b*u+a*dep*.5f,a*dep,V.up*h,shade);
   }
   Panel(tile,1.55f,13.25f,26.8f,iron);
   tile.Quad(p+a*3.7f+V.up*26.48f,b*2.9f,a*8.75f,stoneTint);
   for(int j=0;j<4;j++){
    float y=5.24f+j*5.29f;
    Panel(glass,.62f,y+2.23f,4.59f,(i+3*j)%8==0?C("889a97"):C("264257"));
    Panel(tile,-.17f,y+.13f,.84f,stoneTint);
    Panel(metal,-.19f,y+.62f,.136f,zinc);
    Panel(metal,.47f,y+3.04f,.129f,rubber);
    for(int l=0;l<2;l++)metal.Quad(p+V.up*(y+2.46f)+a*.52f+b*(l*.97f-.41f),b*.068f,V.up*4.25f,iron);
    tile.Quad(p+V.up*(y+.564f)+a*.25f,b*2.28f,a*.98f,cream);
   }
   Panel(glass,.99f,2.4f,4.98f,iron);
   Panel(tile,.1f,.42f,.76f,zinc);
   Panel(tile,-.21f,25.98f,1.31f,stoneTint);
   Panel(metal,-.26f,26.52f,.1f,zinc);
   float edge=i%4==0?.64f:.313f;
   tile.Quad(p+V.up*13.28f-b*1.114f-a*.24f,b*edge,V.up*26.54f,stoneTint);
   Reveal(-1.114f+edge*.5f,13.26f,1.25f,26.52f,cream);
   Reveal(-1.114f-edge*.5f,13.26f,1.25f,26.52f,cream);
   if(Mathf.Abs(degrees)<12)continue;
   tile.Quad(p-a*2.8f+V.up*5.65f,b*2.27f,a*5.86f,zinc);
   Panel(tile,-5.63f,5.95f,.67f,cream);
   if(i%3!=0)continue;
   var pier=p-a*4.19f;
   Tube(tile,pier,pier+V.up*5.72f,.56f,stoneTint,12);
   Shade(pier.x,pier.z,3.8f,3.8f,.78f);
  }
  // Shallow circular drum, band windows, projecting soffit and radial seams.
  for(int i=-22;i<22;i++){
   var q=Quaternion.Euler(0,180+(i+.5f)*4.2f,0);
   V a=q*V.right,b=q*V.forward,center=new V(69,0,0);
   V p=center+a*16.3f;
   void Band(Batch m,float dr,float h,float size,Color col){
    m.Quad(p+V.up*h+a*dr,b*(1.209f+dr*.074f),V.up*size,col);
   }
   Band(tile,.06f,20.54f,1.69f,stoneTint);
   Band(metal,.13f,19.71f,.19f,zinc);
   Band(glass,-.24f,22.15f,1.71f,C("425368"));
   Band(tile,.06f,24.03f,2.26f,stoneTint);
   Band(metal,.17f,25.14f,.17f,zinc);
   Band(metal,.13f,21.28f,.14f,iron);
   metal.Quad(p+V.up*22.13f-b*.594f,b*.092f,V.up*1.74f,zinc);
   for(int j=0;j<12;j++){
    float r=(j+.5f)*1.37f;
    tile.Quad(center+a*r+V.up*19.66f,b*(r*.074f+.114f),a*1.39f,j%3==0?zinc:cream);
   }
   if(i%4==0)glows.Quad(p-a*1.92f+V.up*19.63f,b*.22f,a*.24f,C("ffdfc6",2));
  }
  for(int s=-1;s<=1;s+=2){
   for(int j=0;j<3;j++){
    V pier=new(57.8f+3.52f*j,0,s*10.18f);
    tile.Box(pier+V.up*9.82f,new(1.78f,19.64f,1.82f),stoneTint);
    tile.Box(pier+V.up*.32f,new(1.9f,.63f,1.94f),iron);
   }
   for(int j=0;j<9;j++){
    var p=new V(54-j*.61f,.119f,s*6.1f);
    tile.Box(p+V.up*(9-j)*.072f,new(.61f,(9-j)*.144f,4.89f),cream);
   }
  }
  for(int j=-8;j<=8;j++){
   V a=new V(62.1f,0,j*1.11f);
   glass.Quad(a+V.up*2.65f,V.forward*1.118f,V.up*5.28f,C("1f2c34"));
   metal.Box(a+V.up*2.63f-V.forward*.55f,new(.2f,5.31f,.09f),zinc);
   Cube(a+V.up*2.32f+V.right*.32f,new(.32f,4.63f,1.13f),rubber);
  }
  tile.Box(new(61.32f,5.14f,0),new(4.71f,.52f,19.19f),cream);
  metal.Box(new(58.95f,5.16f,0),new(.12f,.37f,19.28f),iron);
 }
}
