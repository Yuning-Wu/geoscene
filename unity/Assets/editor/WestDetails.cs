using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using RainCity;
using System.IO;
using V=UnityEngine.Vector3;
using static RainCity.District;

public static partial class WestBake {
 static void PropRow(string id,params (float x,float z,float yaw,float scale)[] instances){
  using var rd=new BinaryReader(File.OpenRead(path+"street/"+id+".bin"));
  var mesh=Read(rd);mesh.name=id;
  var material=MaterialFor(22,id,Tex(id+".jpg"));AssetDatabase.AddObjectToAsset(mesh,asset);
  foreach(var (x,z,yaw,scale) in instances){
   bool pave=Mathf.Abs(x)>11.7f;
   var go=Batch.DrawMesh((pave?"Civic · ":"Ash · ")+id,root,material,mesh);
   go.transform.SetPositionAndRotation(new V(x,pave?.119f:.002f,z),Quaternion.Euler(0,yaw,0));
   go.transform.localScale=V.one*scale;
   var r=go.GetComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.TwoSided;r.receiveShadows=true;
   go.layer=8;
   var box=go.AddComponent<BoxCollider>();box.center=mesh.bounds.center;box.size=mesh.bounds.size;
   Shade(x,z,pave?1.7f:1.8f,pave?1.93f:3.41f,.79f,pave?.135f:.023f);
  }
 }
 static void Delineator(V p,float yaw,float scale){
  var q=Quaternion.Euler(0,yaw,0);
  int start=metal.p.Count;
  metal.Box(V.up*.032f,new(.392f,.064f,.392f),C("202325"));
  metal.Box(V.up*.072f,new(.33f,.026f,.33f),C("571c11"));
  float[] bands={.082f,.212f,.291f,.39f,.46f,.552f,.62f,.693f};
  const int count=20;
  for(int a=0;a<count;a++){
   V r=Quaternion.Euler(0,a*360f/count,0)*V.right;
   V s=Quaternion.Euler(0,(a+1)*360f/count,0)*V.right;
   V Point(V v,float h)=>v*(.159f-h*.19f)+V.up*h;
   for(int j=1;j<bands.Length;j++){
    int b=metal.p.Count;
    var color=j%2==0?C("c4cac3"):C("ce3618");
    V p0=Point(r,bands[j-1]),p1=Point(s,bands[j-1]),p2=Point(s,bands[j]),p3=Point(r,bands[j]);
    metal.Quad(V.zero,p1-p0,p3-p0,color);
    metal.p[b]=p0;metal.p[b+1]=p1;metal.p[b+2]=p2;metal.p[b+3]=p3;
   }
  }
  for(int i=start;i<metal.p.Count;i++){metal.p[i]=p+q*metal.p[i]*scale;metal.n[i]=q*metal.n[i];}
  Shade(p.x,p.z,.92f,.92f,.89f,p.y+.012f);
 }
 static void FieldDetails(){
  PropRow("service",(-12.23f,-47.1f,94,1.03f),(-12.38f,-11.51f,82,1.17f),(12.28f,9.92f,-90,.97f),(13.11f,46.8f,-92,1.02f));
  PropRow("switchgear",(-12.51f,-32.51f,90,1.14f),(12.62f,-40.74f,-90,1.14f),(-19.65f,3.62f,90,1.32f),(-12.71f,26.11f,90,.99f));
  PropRow("barricade",(-10.54f,-31.91f,88,.79f),(-10.68f,-30.38f,91,.79f),(10.51f,12.53f,-94,.75f),(10.68f,14.11f,-90,.75f),(10.58f,15.59f,-90,.75f));
  foreach(var p in new[]{new V(-10.47f,0,-34.1f),new V(-10.63f,0,-28.86f),new V(-11.09f,0,-26.65f),new V(10.53f,0,11.1f),new V(10.59f,0,17.36f),new V(-18.08f,.12f,-35.26f),new V(18.3f,.12f,8.74f)})
   Delineator(p,R(-17,22),R(.9f,1.07f));
  var covers=new Batch();
  foreach(var p in new[]{new V(-4.71f,.013f,-40.02f),new V(7.11f,.013f,-35.44f),new V(-8.52f,.013f,-9.14f),new V(2.1f,.013f,8.45f),new V(-3.96f,.013f,27.63f),new V(-14.32f,.138f,-40.79f),new V(-17.4f,.133f,-25.55f),new V(14.07f,.139f,15.7f)}){
   float diameter=p.y>.1f?.57f:.81f;
   covers.Quad(p,V.right*diameter,V.forward*diameter,zinc);
  }
  Finish("Cast iron access covers",covers,23);
  var leaves=new Batch();
  for(int j=0;j<1180;j++){
   float x=(j%2==0?-1:1)*R(10.95f,13.52f);
   float z=R(-63,64);
   if(Mathf.Abs(z)<10||Mathf.PerlinNoise(z*.41f,x*.15f)<.45f)continue;
   var a=new V(x,Mathf.Abs(x)>11.71f?.136f:.017f,z);
   var rot=Quaternion.Euler(R(-7,7),R(0,360),R(-6,6));
   float size=R(.042f,.136f);
   Color c=j%3==0?C("826738"):j%3==1?C("67502b"):C("b5974a");
   leaves.Quad(a,rot*V.right*size,rot*V.forward*size*.52f,c);
  }
  Finish("Windfall",leaves,24);
  // Curved conduits, clamps and service hatches low on the viaduct piers.
  foreach(float x in new[]{-18.7f,17.5f,24.5f}){
   foreach(float z in new[]{51.09f,56.91f,-65.41f,-56.59f}){
    var baseP=new V(x+.893f,0,z+.44f);
    Tube(lines,baseP+V.up*.15f,baseP+V.up*8.81f,.057f,zinc,12);
    for(int k=0;k<5;k++)Tube(lines,baseP+V.up*(.65f+1.76f*k),baseP+V.up*(.74f+1.76f*k),.073f,iron,12);
    metal.Box(baseP+new V(-.052f,.847f,-.65f),new(.044f,.71f,.51f),iron);
    metal.Box(baseP+new V(-.02f,.847f,-.65f),new(.038f,.689f,.492f),zinc);
    for(int j=0;j<7;j++)metal.Box(baseP+new V(.003f,.59f+j*.031f,-.65f),new(.02f,.013f,.405f),rubber);
   }
  }
 }
}