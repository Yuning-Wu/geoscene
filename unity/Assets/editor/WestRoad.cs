using UnityEngine;
using RainCity;
using V=UnityEngine.Vector3;
using static RainCity.District;
public static partial class WestBake {
 static void Signals(){
  var white=C("bfc5c3");
  for(int s=-1;s<=1;s+=2){
   for(int i=-5;i<=5;i++){
    float z=i*20+5*s;if(Mathf.Abs(z)>49&&Mathf.Abs(z)<69)continue;
    V p=new(s*11.97f,.11f,z),a=p+V.up*7.26f,b=a+new V(-s*1.52f,2.32f,0);
    Tube(solids,p,a,.113f,white,16);Tube(lines,a,b,.103f,white,16);
    Tube(lines,p,p+V.up*1.61f,.174f,zinc,16);
    Tube(lines,p+V.up*1.61f,p+V.up*1.66f,.18f,rubber,16);
    metal.Box(b,new(.91f,.167f,.38f),zinc);
    glows.Box(b-V.up*.094f,new(.83f,.037f,.31f),C("ffe2ac",2.5f));
    Shade(p.x,z,1.51f,1.34f,.78f);
   }
   for(int j=0;j<4;j++){
    float z=new[]{-51.2f,-10.7f,10.7f,45.3f}[j];
    V p=new(s*11.81f,0,z),top=p+V.up*6.41f;
    Tube(solids,p,top,.131f,zinc,14);
    Tube(lines,p,p+V.up*1.18f,.186f,iron,14);
    V bar=top+V.right*(-s*7.1f);
    Tube(lines,top,bar,.079f,zinc,12);
    for(int j2=0;j2<13;j2++){
     float u=j2/13f,v=(j2+1)/13f;
     Tube(lines,V.Lerp(top,bar,u)-V.up*(.17f+.19f*Mathf.Sin(3.14f*u)),V.Lerp(top,bar,v)-V.up*(.17f+.19f*Mathf.Sin(3.14f*v)),.014f,rubber,5);
    }
    for(int k=0;k<3;k++)Tube(lines,p+V.up*(1.21f+k*1.92f),p+V.up*(1.31f+k*1.92f),.16f,iron,14);
    metal.Box(p+V.up*1.42f+V.right*s*.26f,new(.34f,.68f,.31f),zinc);
    metal.Box(p+V.up*1.49f+V.right*s*.438f,new(.018f,.103f,.22f),cream);
    Tube(lines,top+V.right*(-s*3.1f),top-V.up*.96f,.053f,zinc,10);
    for(int m=0;m<2;m++){
     V head=bar+new V(s*(m*3.95f+.81f),-.54f,0);
     metal.Box(head,new(1.425f,.53f,.251f),rubber);
     for(int k=-1;k<=1;k+=2)Tube(lines,head+V.right*.54f*k,head+V.right*.54f*k+V.up*.54f,.03f,iron);
     int side=j%2==0?1:-1;
     for(int i=-1;i<=1;i++){
      V lens=head+new V(-side*i*.439f,0,side*.174f);
      Tube(lines,lens-V.forward*.064f,lens+V.forward*.064f,.204f,iron,20);
      metal.Box(lens+new V(0,.204f,side*.066f),new(.374f,.019f,.265f),rubber);
      var color=i==1?C("ff120c",1.12f):C("1f3031",.18f);
      for(int l=0;l<12;l++){
       float u=(l+.5f)/6-1;
       glows.Quad(lens+V.forward*(side*.068f)+V.up*u*.17f,V.right*(.336f*Mathf.Sqrt(1-u*u)),V.up*.0286f,color);
      }
     }
    }
    metal.Box(p+V.up*2.85f,new(.48f,.89f,.52f),rubber);
    for(int l=-1;l<=1;l+=2){
     var h=p+new V(l*.246f,3.04f,0);
     glows.Box(h,new(.028f,.23f,.16f),C("ff1c15",1.1f));
    }
    if(j==1||j==3){
     V h=p+new V(-s*3.81f,7.19f,0);
     metal.Box(h,new(3.92f,1.21f,.134f),iron);
     for(int l=-1;l<=1;l+=2){
      int id=s==1?2:1;
      sign.Quad(h+V.forward*l*.071f,V.right*(-l)*3.81f,V.up*1.121f,Color.white,id%2*.5f+.002f,.502f-id/2*.125f,.496f,.121f);
     }
    }
   }
  }
 }
 static void Road(){
  var floor=new Batch();floor.Quad(new V(0,-.038f,0),V.right*1100,V.forward*1100,Color.gray);
  floor.Quad(V.zero,V.right*23.4f,V.forward*640,Color.gray);Finish("Boulevard",floor,2);
  var pavement=new Batch();
  foreach(int s in new[]{-1,1}){
   pavement.Box(new V(s*65.8f,.048f,0),new V(108.2f,.143f,304),cream);
   for(int k=-110;k<120;k++){
    tile.Box(new(s*11.74f,.067f,k),new(.21f,.159f,.986f),ivory);
    if(k%7==0){
     metal.Box(new(s*11.41f,.011f,k),new(.38f,.016f,.7f),rubber);
     for(int j=0;j<14;j++)metal.Box(new(s*11.41f,.022f,k-.32f+j*.049f),new(.36f,.019f,.018f),zinc);
    }
    pavement.Box(new(s*15.51f,.125f,k),new(.311f,.012f,.993f),C("d7ac42"));
   }
   for(int z=-118;z<120;z+=9){
    if(Mathf.Abs(z)<16)continue;
    for(int l=1;l<3;l++)paint.Quad(new V(s*(.29f+l*3.59f),.009f,z),V.right*.159f,V.forward*4.44f,ivory);
   }
   paint.Quad(new V(s*11.09f,.012f,0),V.right*.162f,V.forward*257,cream);
   paint.Quad(new V(s*.13f,.012f,0),V.right*.097f,V.forward*257,C("df9028"));
   for(int j=-13;j<=13;j++){
    if(j==0)continue;
    paint.Quad(new V(j*.814f,.018f,s*7.5f),V.right*.44f,V.forward*4.41f,ivory);
   }
   paint.Quad(new V(s*5.61f,.011f,s*12.7f),V.right*10.51f,V.forward*.45f,ivory);
   for(int k=0;k<3;k++){
    V p=new(s*(2.27f+k*3.54f),.013f,s*24.8f);
    paint.Quad(p,V.right*.24f,V.forward*4.72f,cream);
    for(int l=-1;l<=1;l+=2)paint.Quad(p+new V(.349f*l,0,-s*1.94f),V.right*.31f,new V(.73f*l,0,1.32f*s),cream);
   }
  }
  Finish("Civic paving",pavement,3);
  Signals();Green();
 }
 static void Scatter(V p,V size,Quaternion rot,Batch target,Color color){
  int from=target.p.Count;target.Box(V.zero,size,color);
  V[] bevel=new V[8];
  for(int i=0;i<8;i++)bevel[i]=Vector3.Scale(Random.insideUnitSphere,size)*.195f;
  for(int i=from;i<from+24;i++){
   V v=target.p[i];int idx=(v.x>0?1:0)+(v.y>0?2:0)+(v.z>0?4:0);
   target.p[i]=p+rot*(v+bevel[idx]);target.n[i]=rot*target.n[i];
  }
 }
 // Build broken faces, bevel and a different footprint for every concrete fragment.
 static void Chip(V p,V size,Quaternion rotation,Batch batch,Color tint){
  int count=Random.Range(5,10);
  V[] a=new V[count],b=new V[count],c=new V[count];
  V Local(float u,float y,float v)=>p+rotation*V.Scale(size,new V(u,y,v));
  for(int j=0;j<count;j++){
   float angle=(j+R(-.23f,.23f))*6.283185f/count;
   float u=Mathf.Cos(angle)*R(.32f,.64f),v=Mathf.Sin(angle)*R(.33f,.67f);
   a[j]=Local(u*.78f,R(-.55f,-.31f),v*.84f);
   b[j]=Local(u,R(.02f,.33f),v);
   c[j]=Local(u*R(.48f,.91f),R(.39f,.51f),v*R(.54f,.94f));
  }
  void Tri(V p0,V p1,V p2,float value){
   int start=batch.p.Count;V n=V.Cross(p1-p0,p2-p0).normalized;
   if(V.Dot(n,(p0+p1+p2)/3-p)<0){n=-n;(p1,p2)=(p2,p1);}
   batch.p.Add(p0);batch.p.Add(p1);batch.p.Add(p2);
   for(int j=0;j<3;j++){batch.n.Add(n);batch.uv.Add(Vector2.zero);batch.c.Add(tint*value);}
   batch.idx.Add(start);batch.idx.Add(start+2);batch.idx.Add(start+1);
  }
  V cap=Local(.043f,.54f,-.025f),bottom=Local(0,-.51f,0);
  for(int j=0;j<count;j++){
   int k=(j+1)%count;
   Tri(bottom,a[k],a[j],.48f);Tri(a[k],a[j],b[j],.68f);Tri(a[k],b[j],b[k],.72f);
   Tri(b[k],b[j],c[j],.81f);Tri(b[k],c[j],c[k],.89f);Tri(c[j],c[k],cap,1.02f);
  }
 }
 static void Hit(float x,float z,float radius){
  V heart=new(x,.024f,z);float ground=Mathf.Abs(x)>11.7f?.127f:.028f;
  for(int j=0;j<43;j++){
   var q=Quaternion.Euler(0,360*j/43f,0);
   V u=q*V.forward;
   float l=R(.77f,1.3f)*radius;
   V end=heart+u*l;
   grit.Quad(heart+u*l*.48f+V.up*R(.001f,.014f),q*V.right*(l*.61f),u*l,cream);
   if(j%2==1){
    V t=heart+u*l*.55f;
    for(int a=0;a<8;a++){
     V b=t+u*R(.22f,1.1f)+q*V.right*R(-.44f,.44f);
     cracks.Quad((b+t)/2,V.Cross(b-t,V.up).normalized*(.098f-.012f*a),b-t,rubber);t=b;
    }
   }
   V anchor=heart+u*l*.68f;
   if(Mathf.Abs(anchor.x)<3.15f||Mathf.Abs(anchor.x)>13.48f)continue;
   float rise=R(.4f,1.69f);
   Chip(anchor,new V(R(.45f,1.21f),rise*.65f,R(1,2.36f)),q*Quaternion.Euler(R(-52,-19),0,R(-24,24)),stone,cream);
   Shade(anchor.x,anchor.z,2.41f,3.29f,.95f,.064f);
   for(int k=0;k<Random.Range(0,3);k++){
    V a=anchor+q*V.right*R(-.37f,.37f),b=a+V.up*rise+u*R(.25f,.76f);
    Tube(lines,a,b,.019f,C("6b4230"),6);Tube(lines,b,b+u*R(.2f,.5f)+V.up*R(-.32f,.11f),.018f,iron,6);
   }
  }
  for(int i=0;i<1850;i++){
   V pos=heart+Quaternion.Euler(0,R(0,360),0)*V.forward*radius*R(.09f,2.1f);
   if(Mathf.Abs(pos.x)>16.01f)continue;
   float a=Mathf.Lerp(.027f,.29f,Mathf.Pow(Random.value,2.5f));if(i<94&&Mathf.Abs(pos.x)>3.4f&&Mathf.Abs(pos.x)<12)a=R(.28f,1.08f);
   pos.y=(Mathf.Abs(pos.x)>11.7f?.13f:.031f)+a*.13f;
   Chip(pos,new V(a,a*R(.24f,.75f),a*R(.5f,1.4f)),Random.rotation,i%3==0?stone:grit,i%4==0?zinc:cream);
   if(a>.16f)Shade(pos.x,pos.z,a*2.7f,a*2.7f,.92f,Mathf.Abs(pos.x)>11.7f?.14f:.059f);
  }
  for(int i=0;i<14;i++){
   V p=heart+new V(R(-2,2),R(.8f,3.5f),R(-2.2f,2.2f));
   smoke.Quad(p,Quaternion.Euler(0,i*38,0)*V.right*R(3,8),V.up*R(3,8),new Color(.39f,.31f,.23f,.22f));
  }
  for(int j=0;j<42;j++){
   V p=heart+new V(R(-2,2),.086f,R(-1.88f,1.88f));
   glows.Box(p,new V(.032f,R(.022f,.16f),R(.026f,.32f)),C("ff580a",R(1,4)));
  }
  for(int j=0;j<6;j++){
   V a=new(x+2,ground+.039f,z+R(-1,1));
   for(int k=0;k<52;k++){
    V b=a+new V(R(-.46f,-.15f),0,R(-.43f,.17f));
    if(b.x<-11.57f)break;
    cracks.Quad((a+b)*.5f,V.Cross(a-b,V.up).normalized*R(.017f,.097f),1.08f*(b-a),C("17161a"));
    a=b;
   }
  }
 }
}
