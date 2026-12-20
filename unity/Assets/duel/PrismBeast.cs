using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.District;
namespace RainCity {
// 八握剣異戒神将魔虚羅 — original blocky interpretation of the Divine General:
// a towering humanoid with four wings out of its eye sockets, a tail off the
// back of the head, black hakama with a white sash, the Sword of Extermination
// on its forearm, and the eight-handled wheel overhead that turns as it adapts.
// The body samples skins/beast.png; without that file the same mesh renders in
// flat hide colours so a clean build still runs.
sealed class PrismBeast {
 internal readonly Transform root;
 readonly Transform hull,head,tail,wheel;
 readonly Transform[] legs=new Transform[2],arms=new Transform[2];
 readonly Material shell,trim;
 float stride;
 const float Unit=.112f, WheelY=38f, SashY=12f;

 internal PrismBeast(Transform parent,int layer){
  root=new GameObject("DivineGeneral").transform;root.SetParent(parent,false);
  shell=Mat(4);trim=Mat(4);
  Color bone=C("ded6c4"),rim=C("9c8a63"),hide=C("1d1c22"),sash=C("e9e2d3"),edge=C("9ef0de",2.4f);
  Color tint=Color.white;
  var tex=Skin.Load("beast.png");
  if(tex!=null){shell.SetFloat("_Mode",9);shell.mainTexture=tex;}
  else tint=C("2f2e36");

  GameObject Put(GameObject o){o.layer=layer;return o;}
  // One skinned cuboid. The mesh sits on `offset`, the node pivots on `joint`,
  // so limbs rotate at shoulder and hip instead of through their own centre.
  Transform Body(string id,Transform host,V joint,V offset,int w,int h,int d,int u,int v){
   var q=new Batch();
   V p=offset*Unit,dx=V.right*(w*Unit),dy=V.up*(h*Unit),dz=V.forward*(d*Unit);
   void Face(V pos,V a,V z,int s,int t,int width,int height){
    q.Quad(pos,a,z,tint,s/64f,1-(t+height)/64f,width/64f,height/64f);
   }
   Face(p+dz*.5f,-dx,dy,u+d,v+d,w,h);
   Face(p-dz*.5f,dx,dy,u+2*d+w,v+d,w,h);
   Face(p+dx*.5f,dz,dy,u,v+d,d,h);
   Face(p-dx*.5f,-dz,dy,u+d+w,v+d,d,h);
   Face(p+dy*.5f,-dx,-dz,u+d,v,w,d);
   Face(p-dy*.5f,-dx,dz,u+d+w,v,w,d);
   var node=Put(q.Draw(id,host,shell)).transform;node.localPosition=joint*Unit;return node;
  }
  // A flat bar between two points, so rings, wings and blades need not be axis aligned.
  void Bar(Batch b,V a,V c,float t,Color col){
   V d=c-a;if(d.sqrMagnitude<1e-7f)return;
   V rf=Mathf.Abs(d.normalized.y)>.9f?V.forward:V.up;
   b.Quad((a+c)*.5f,d,V.Cross(d.normalized,rf).normalized*t,col);
  }

  for(int i=0;i<2;i++)legs[i]=Body("leg",root,new V(2*(2*i-1),12,0),V.down*6,4,12,4,i==1?0:16,i==1?16:48);

  hull=new GameObject("Waist").transform;hull.SetParent(root,false);hull.localPosition=V.up*SashY*Unit;
  Body("torso",hull,V.zero,V.up*6,8,12,4,16,16);
  var sb=new Batch();sb.Box(V.up*1.1f*Unit,new V(8.6f,1.35f,4.6f)*Unit,sash);
  Put(sb.Draw("Sash",hull,trim));

  head=new GameObject("Head").transform;head.SetParent(hull,false);head.localPosition=V.up*12*Unit;
  Body("skull",head,V.zero,V.up*4,8,8,8,0,0);
  var wb=new Batch();
  for(int j=-1;j<=1;j+=2){
   V eye=new V(j*2.3f,4.0f,3.6f)*Unit;
   Bar(wb,eye,new V(j*7.2f,7.8f,8.6f)*Unit,.78f*Unit,hide);
   Bar(wb,eye,new V(j*2.4f,.8f,9.0f)*Unit,.62f*Unit,hide);
   Bar(wb,eye,new V(j*7.6f,4.2f,5.4f)*Unit,.34f*Unit,bone);
  }
  Put(wb.Draw("SocketWings",head,trim));

  tail=new GameObject("Nape").transform;tail.SetParent(head,false);tail.localPosition=new V(0,5.2f,-3.6f)*Unit;
  var tb=new Batch();
  Bar(tb,V.zero,new V(0,-1.9f,-5.4f)*Unit,.8f*Unit,hide);
  Bar(tb,new V(0,-1.9f,-5.4f)*Unit,new V(0,-4.0f,-8.9f)*Unit,.6f*Unit,hide);
  Bar(tb,new V(0,-4.0f,-8.9f)*Unit,new V(0,-6.4f,-11.3f)*Unit,.42f*Unit,bone);
  Put(tb.Draw("Tail",tail,trim));

  for(int i=0;i<2;i++){
   int j=2*i-1;
   arms[i]=Body("arm",hull,new V(6*j,10,0),V.down*6,4,12,4,i==1?40:32,i==1?16:48);
  }
  var bb=new Batch();
  Bar(bb,new V(0,-8.4f,1.6f)*Unit,new V(0,-11.4f,13.8f)*Unit,.74f*Unit,bone);
  Bar(bb,new V(0,-9.7f,3.2f)*Unit,new V(0,-11.0f,12.8f)*Unit,.32f*Unit,edge);
  Bar(bb,new V(-1.1f,-8.2f,1.2f)*Unit,new V(1.1f,-8.2f,1.2f)*Unit,.5f*Unit,rim);
  Put(bb.Draw("Extermination",arms[1],trim));

  wheel=new GameObject("Halo").transform;wheel.SetParent(root,false);wheel.localPosition=V.up*WheelY*Unit;
  var gb=new Batch();float R=5.4f*Unit;
  for(int i=0;i<8;i++){
   float a1=i*Mathf.PI/4,a2=(i+1)*Mathf.PI/4;
   V d1=new V(Mathf.Cos(a1),Mathf.Sin(a1),0),d2=new V(Mathf.Cos(a2),Mathf.Sin(a2),0);
   Bar(gb,d1*R,d2*R,.8f*Unit,bone);
   Bar(gb,d1*R*.22f,d1*R*1.01f,.5f*Unit,rim);
  }
  gb.Box(V.zero,new V(1.3f,1.3f,.95f)*Unit,rim);
  Put(gb.Draw("EightHandledWheel",wheel,trim));
  root.gameObject.SetActive(false);
 }

 internal void Pose(float t,float dt,float speed,float windup,float struck,float turn){
  stride+=dt*(1.1f+speed*2.1f);
  // The stride rate follows the real speed, but the swing amplitude is capped
  // so a 6 m/s lunge does not fold the legs through the torso.
  float gait=Mathf.Clamp01(speed*.16f);
  float w=Mathf.Sin(stride),w2=Mathf.Sin(stride+Mathf.PI);
  hull.localPosition=V.up*(SashY*Unit-.32f*windup*Unit);
  hull.localRotation=Quaternion.Euler(-17*windup+struck*11,0,2.2f*w);
  head.localRotation=Quaternion.Euler(-9*windup+Mathf.Sin(2.3f*t)*3,3.4f*w,0);
  tail.localRotation=Quaternion.Euler(-12-11*windup,0,7*Mathf.Sin(t*2.1f));
  wheel.localRotation=Quaternion.Euler(0,0,turn);
  for(int i=0;i<2;i++){
   float j=i*2-1;
   legs[i].localRotation=Quaternion.Euler(w*j*26*gait,0,0);
   arms[i].localRotation=Quaternion.Euler(w2*17*gait-windup*(i==1?34:22),0,j*7);
  }
  var glow=Color.white*(1+struck*2);
  shell.SetColor("_Tint",glow);trim.SetColor("_Tint",glow);
 }
}
}
