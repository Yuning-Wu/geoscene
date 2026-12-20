using UnityEngine;
using System.IO;
using V=UnityEngine.Vector3;
namespace RainCity {
public sealed partial class Fighter {
 // Classic 64px layout, four-pixel arms. Model and overlay share one mesh per joint.
 static Texture2D Decode(byte[] png)=>Skin.Decode(png);
 bool LoadOutfit(bool boss){
  string file=boss?"boss.png":"player.png";
  if(!Skin.Present(file))return false;
  var tex=Skin.Load(file);
  if(!tex){Debug.LogWarning("[skin] Expected a classic 64x64 PNG: "+file);return false;}
  Fit(tex,boss);
  Debug.Log("[skin] loaded "+file);return true;
 }
 void Fit(Texture2D tex,bool boss){
  skin.SetFloat("_Mode",9);skin.mainTexture=tex;
  const float unit=.069f;
  Transform Part(string id,Transform parent,V joint,V offset,int w,int h,int d,int u,int v,int outerU,int outerV){
   var b=new Batch();
   void Cuboid(int x,int y,float grow){
    V p=offset*unit,dx=V.right*((w+grow)*unit),dy=V.up*((h+grow)*unit),dz=V.forward*((d+grow)*unit);
    void Face(V pos,V a,V z,int s,int t,int width,int height){
     b.Quad(pos,a,z,Color.white,s/64f,1-(t+height)/64f,width/64f,height/64f);
    }
    Face(p+dz*.5f,-dx,dy,x+d,y+d,w,h);
    Face(p-dz*.5f,dx,dy,x+2*d+w,y+d,w,h);
    Face(p+dx*.5f,dz,dy,x,y+d,d,h);
    Face(p-dx*.5f,-dz,dy,x+d+w,y+d,d,h);
    Face(p+dy*.5f,-dx,-dz,x+d,y,w,d);
    Face(p-dy*.5f,-dx,dz,x+d+w,y,w,d);
   }
   Cuboid(u,v,0);Cuboid(outerU,outerV,id=="head"?1:.5f);
   var node=b.Draw(id,parent,skin).transform;node.localPosition=joint*unit;return node;
  }
  Part("torso",body,V.zero,V.up*18,8,12,4,16,16,16,32);
  head=Part("head",body,V.up*24,V.up*4,8,8,8,0,0,32,0);
  scarf=new GameObject("accessory").transform;scarf.SetParent(body,false);
  for(int i=0;i<2;i++){
   int j=i*2-1;
   hands[i]=Part("arm",body,new V(6*j,22,0),V.down*4,4,12,4,i==1?40:32,i==1?16:48,i==1?40:48,i==1?32:48);
   feet[i]=Part("leg",boss?body:root,new V(2*j,12,0),V.down*6,4,12,4,i==1?0:16,i==1?16:48,0,i==1?32:48);
  }
 }
 internal static bool CheckLayout(){
  // Round-trip a solid test buffer in memory. No test files in the user's skin folder.
  var buffer=new Texture2D(64,64,TextureFormat.RGBA32,false);
  var png=buffer.EncodeToPNG();Object.Destroy(buffer);
  var tex=Decode(png);if(!tex)return false;
  png[19]=32;
  bool ok=Decode(png)==null;
  Object.Destroy(tex);return ok;
 }
}
}
