using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.Rendering;
using RainCity;
using V=UnityEngine.Vector3;
public static partial class WestBake {
 static void Avenue(){
  using var rd=new BinaryReader(File.OpenRead(path+"street/canopy.bin"));
  foreach(var tex in new[]{"limb","leaf","trunk"}){
   Mesh m=Read(rd);m.name="Tree · "+tex;AssetDatabase.AddObjectToAsset(m,asset);
   var mat=MaterialFor(tex=="leaf"?21:20,"Tree · "+tex,Tex(tex+".jpg"));
   if(tex=="leaf")mat.SetTexture("_Rough",Tex("leaf-alpha.jpg"));
   int id=0;
   foreach(int j in new[]{-6,-4,-2,2,4,6}){
    var t=Batch.DrawMesh(m.name,root,mat,m).transform;
    t.localPosition=new V(22.86f,.46f,j*5.1f);
    t.localRotation=Quaternion.Euler(Mathf.Sin(j*4)*2,j*77,Mathf.Sin(j*2)*3.5f);
    float sz=1.57f+.22f*Mathf.Cos(j*1.41f);
    t.localScale=new V(id++%2==0?sz:-sz,sz*1.05f,sz);
    if(tex=="leaf")t.gameObject.layer=11;
    var r=t.GetComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.TwoSided;r.receiveShadows=true;
   }
  }
 }
 const string work="D:/data/geoscene/derived/westlight/";
 static void ExportOccluders(){
  Directory.CreateDirectory(work);
  using var wr=new BinaryWriter(File.Create(work+"world.bin"));
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
   int k=(int)r.sharedMaterial.GetFloat("_Mode");
   if(k!=0&&k!=5&&k!=8&&k!=12&&k!=13&&k!=14&&k!=20&&k!=21&&k!=22)continue;
   var mesh=r.GetComponent<MeshFilter>().sharedMesh;
   var p=mesh.vertices;var n=mesh.normals;var t=mesh.triangles;
   wr.Write(k);wr.Write(p.Length);wr.Write(t.Length);
   var m=r.localToWorldMatrix;
   for(int j=0;j<p.Length;j++){
    var a=m.MultiplyPoint3x4(p[j]);var b=m.MultiplyVector(n[j]).normalized;
    wr.Write(a.x);wr.Write(a.y);wr.Write(a.z);wr.Write(b.x);wr.Write(b.y);wr.Write(b.z);
   }
   foreach(int i in t)wr.Write(i);
  }
 }
 static void BakeVisibility(){
  ExportOccluders();
  var psi=new System.Diagnostics.ProcessStartInfo("D:/software/devtool/gis/qgis/4.4.1/apps/python312/python.exe","D:/projects/geoscene/tools/west-light.py"){
   UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,
   WindowStyle=System.Diagnostics.ProcessWindowStyle.Hidden};
  psi.EnvironmentVariables["PYTHONPATH"]="D:/data/geoscene/cache/westlight";
  using(var proc=System.Diagnostics.Process.Start(psi)){
   proc.OutputDataReceived+=(s,e)=>{if(e.Data!=null)Debug.Log("[visibility] "+e.Data);};
   proc.BeginOutputReadLine();string error=proc.StandardError.ReadToEnd();proc.WaitForExit();
   if(proc.ExitCode!=0)throw new System.Exception(error);
  }
  using var rd=new BinaryReader(File.OpenRead(work+"vertex.bin"));
  var floor=new Texture2D(1024,2048,TextureFormat.RG16,false,true){name="Sky · pedestrian level",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
  floor.LoadRawTextureData(File.ReadAllBytes(work+"floor.bin"));floor.Apply(false,true);AssetDatabase.AddObjectToAsset(floor,asset);
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
   int k=(int)r.sharedMaterial.GetFloat("_Mode");
   if(k==2||k==3)r.sharedMaterial.SetTexture("_GroundSky",floor);
   if(k!=5&&k!=8&&k!=12&&k!=13&&k!=14)continue;
   var m=r.GetComponent<MeshFilter>().sharedMesh;
   var v=new Vector2[m.vertexCount];
   for(int j=0;j<v.Length;j++)v[j]=new(rd.ReadSingle(),rd.ReadSingle());
   m.uv3=v;EditorUtility.SetDirty(m);
  }
  if(rd.BaseStream.Position!=rd.BaseStream.Length)throw new System.Exception("Baked vertex layout changed");
 }
}