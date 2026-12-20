using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using static RainCity.District;
namespace RainCity {
public class Sparks {
 public struct Shard {public V p,v;public float left,total,size;public Color tint;}
 Shard[] pool=new Shard[860]; int index;
 Mesh mesh; struct Vertex { public V p; public Color color; }
 Vertex[] verts=new Vertex[32768]; int cursor;Transform view;
 public Sparks(Transform parent,Transform cam){
  view=cam;mesh=new Mesh();mesh.MarkDynamic();mesh.SetVertexBufferParams(verts.Length,
   new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
   new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.Float32,4));
  int[] tri=new int[verts.Length/4*6];
  for(int i=0;i<verts.Length/4;i++){
   int n=i*4,k=i*6;tri[k]=tri[k+3]=n;tri[k+1]=n+1;tri[k+2]=tri[k+4]=n+2;tri[k+5]=n+3;
  }
  mesh.SetIndices(tri,MeshTopology.Triangles,0,false);mesh.bounds=new Bounds(V.zero,V.one*600);
  Batch.DrawMesh("Pixels",parent,Mat(5,null,3010),mesh).layer=12;
 }
 public void Clear(){System.Array.Clear(pool,0,pool.Length);cursor=0;}
 public void Pop(V pos,V vel,Color color,float size,float life){
  pool[index]=new Shard{p=pos,v=vel,left=life,total=life,size=size,tint=color};index=(index+1)%pool.Length;
 }
 public void Burst(V p,Color c,float amt=1){
  for(int i=0;i<55*amt;i++)Pop(p,Random.insideUnitSphere*Random.Range(4,18)*amt,c,Random.Range(.06f,.245f)*amt,Random.Range(.18f,.64f));
 }
 public void Quad(V a,V b,V c,V d,Color col){
  if(cursor>verts.Length-4){Dropped++;return;}
  verts[cursor].p=a;verts[cursor+1].p=b;verts[cursor+2].p=c;verts[cursor+3].p=d;
  for(int i=0;i<4;i++)verts[cursor++].color=col;
 }
 public void Segment(V from,V to,float size,Color c){
  V dir=V.Cross(to-from,view.forward).normalized*size*.5f;
  Quad(from-dir,from+dir,to+dir,to-dir,c);
 }
 public void Star(V p,float r,Color c){
  V x=view.right*r,y=view.up*r;
  Quad(p-x-y,p+x-y,p+x+y,p-x+y,c);
 }
 public void Ring(V p,float r,float width,Color c,V axis,int steps=48,float part=1,float phase=0){
  V u=V.Cross(axis,Mathf.Abs(axis.y)>.9f?V.right:V.up).normalized,v=V.Cross(axis,u);
  float delta=part*Mathf.PI*2/steps,cs=Mathf.Cos(delta),sn=Mathf.Sin(delta),x=Mathf.Cos(phase),y=Mathf.Sin(phase);
  V prev=V.zero;
  for(int i=0;i<=steps;i++){
   V next=x*u+y*v;float nx=x*cs-y*sn;y=y*cs+x*sn;x=nx;
   if(i>0)Quad(p+prev*r,p+next*r,p+next*(r+width),p+prev*(r+width),c);
   prev=next;
  }
 }
 public static Color Fade(Color c,float a){c.a=a;return c;}
 public void Orb(V p,float r,Color c,float t){
  Star(p,r*.61f,c);Star(p-view.forward*.07f,r*.38f,Color.white*7);
  for(int i=0;i<3;i++){
   V axis=Quaternion.Euler(t*160+i*60,t*91,i*35)*view.forward;
   Ring(p,r*(1+i*.16f),r*.105f,c,axis,24,.76f,t*9);
  }
  Segment(p-view.right*r*2,p+view.right*r*2,r*.09f,c);
 }
 public int PeakVertices{get;private set;}
 public int Dropped{get;private set;}
 int previous=-1;
 public void End(float dt){
  float decay=Mathf.Exp(-dt*2.6f);
  for(int i=0;i<pool.Length;i++){
   ref var f=ref pool[i];if(f.left<=0)continue;
   float k=f.left/f.total;
   V p=f.p;f.left-=dt;f.p+=f.v*dt; f.v*=decay;
   float size=f.size*k;Star(p,size*.55f,f.tint);
   if(f.v.sqrMagnitude>13)Segment(p,p-f.v*.036f,size*.53f,Fade(f.tint,.62f));
  }
  const MeshUpdateFlags flags=MeshUpdateFlags.DontRecalculateBounds|MeshUpdateFlags.DontValidateIndices;
  PeakVertices=Mathf.Max(PeakVertices,cursor);
  if(cursor>0)mesh.SetVertexBufferData(verts,0,0,cursor,0,flags);
  if(previous!=cursor){
   mesh.SetSubMesh(0,new SubMeshDescriptor(0,cursor/4*6){bounds=mesh.bounds,vertexCount=cursor},flags);
   previous=cursor;
  }
  cursor=0;
 }
}
}