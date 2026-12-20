using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;
using V=UnityEngine.Vector3;

namespace RainCity {
 public partial class Duel {
  public bool west;
  RenderTexture qa,qaCube;
  Camera mirrorQA;
  bool cubeReady;
  Camera wetCam;
  RenderTexture wetTex;
  V wetAt;
  Quaternion wetAim;
  float wetFov,wetSun,nextReflection;
  void PuddleReflection(){
   if(!wetCam){
    wetCam=new GameObject("Asphalt · mirrored street").AddComponent<Camera>();
    wetCam.enabled=false;
    wetCam.cullingMask=cam.cullingMask&~((1<<9)|(1<<10)|(1<<11));
    wetTex=new RenderTexture(800,450,24,RenderTextureFormat.ARGBHalf){
     useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
    wetCam.targetTexture=wetTex;
    wetCam.nearClipPlane=.15f;wetCam.farClipPlane=cam.farClipPlane;
    wetCam.clearFlags=CameraClearFlags.SolidColor;wetCam.backgroundColor=cam.backgroundColor;
    var data=wetCam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
    data.renderPostProcessing=false;data.renderShadows=false;
   }
   var t=cam.transform;
   if(wetFov>0&&Time.unscaledTime<nextReflection&&Quaternion.Angle(wetAim,t.rotation)<1f&&(wetAt-t.position).sqrMagnitude<.1f)return;
   if(wetFov==cam.fieldOfView&&Quaternion.Angle(wetAim,t.rotation)<.12f&&(wetAt-t.position).sqrMagnitude<.0064f&&wetSun==evening&&Mathf.Abs(wetCam.aspect-cam.aspect)<.001f)return;
   nextReflection=Time.unscaledTime+.032f;
   wetAt=t.position;wetAim=t.rotation;wetFov=cam.fieldOfView;wetSun=evening;
   wetCam.fieldOfView=wetFov;wetCam.aspect=cam.aspect;
   wetCam.transform.SetPositionAndRotation(V.Reflect(wetAt,V.up),Quaternion.LookRotation(V.Reflect(t.forward,V.up),-V.Reflect(t.up,V.up)));
   Shader.SetGlobalFloat("_Planar",0);
   wetCam.Render();
   Shader.SetGlobalMatrix("_WetVP",GL.GetGPUProjectionMatrix(wetCam.projectionMatrix,false)*wetCam.worldToCameraMatrix);
   Shader.SetGlobalTexture("_WetTex",wetTex);Shader.SetGlobalFloat("_Planar",1);
  }
  void LateUpdate(){
   if(parked)return;
   if(uiProof){ProofFrame();return;}
   if(!auto&&!soundCheck)DrawFrame(Screen.width,Screen.height);
   if(west&&viewing&&interludeTime<0)PuddleReflection();
   else if(west)Shader.SetGlobalFloat("_Planar",0);
   if(west&&qa&&auto){
    cam.Render();
   }
  }
  void StepQAProbe(){
   if((sampled-position).sqrMagnitude<112)return;
   sampled=position;
   mirrorQA.transform.position=new V(Mathf.Clamp(position.x,-12,12),3.3f,position.z);
   cubeReady=mirrorQA.RenderToCubemap(qaCube);
   Shader.SetGlobalTexture("_StreetCube",qaCube);Shader.SetGlobalFloat("_StreetReady",cubeReady?1:0);
  }
  int shotIndex;
  float shotTimer,startTime,interludeTime=-1;
  Transform miniature;
  Transform[] pieces;
  V[] rest;
  bool QAStarted;
  void WestDebris(bool enabled){
   var root=GameObject.Find("西新宿 · 都庁通り / Aftermath");
   if(!root)return;
   foreach(Transform child in root.transform)if(child.name.StartsWith("Ash ·"))child.gameObject.SetActive(enabled);
  }
  void InitWest(){
   EdgeBlocks();wetFov=0;
   var distances=cam.layerCullDistances;
   distances[10]=29f;cam.layerCullDistances=distances;
   local.cullingMask=cam.cullingMask&~((1<<10)|(1<<11));
   if(!miniature){
    miniature=GameObject.Find("Interlude").transform;
    var list=new System.Collections.Generic.List<Transform>();
    foreach(Transform child in miniature)if(child.name.StartsWith("Fragment "))list.Add(child);
    pieces=list.ToArray();rest=System.Array.ConvertAll(pieces,t=>t.localPosition);
   }
   miniature.gameObject.SetActive(false);
   if(auto&&!qa){
    qa=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32);qa.Create();cam.targetTexture=qa;cam.enabled=false;
    qaCube=new RenderTexture(256,256,24,RenderTextureFormat.ARGBHalf){dimension=UnityEngine.Rendering.TextureDimension.Cube,useMipMap=true,autoGenerateMips=true};qaCube.Create();
    mirrorQA=new GameObject("QA cube").AddComponent<Camera>();mirrorQA.cullingMask=local.cullingMask;mirrorQA.enabled=false;mirrorQA.farClipPlane=6500;mirrorQA.nearClipPlane=.3f;
   }
   sampled=V.one*500;
  }
  void WestAt(int n){
   var p=n switch{
    9=>new Vector4(-9.31f,61.7f,-31,-6),
    10=>new Vector4(9.42f,-68,151,-5),
    1=>new Vector4(-3.9f,-46,9,-6),
    2=>new Vector4(-16.41f,-46.78f,-29,-3),
    3=>new Vector4(1.7f,-28.45f,35,3),
    4=>new Vector4(15.7f,25,178,-11),
    5=>new Vector4(37.8f,-8,-78,-25),
    8=>new Vector4(-9.91f,-40.5f,14.1f,-4.2f),
    7=>new Vector4(7,-3,87,-12),
    _=>new Vector4(19.5f,61.4f,-158,-11)
   };
   position=new V(p.x,1.67f+(Mathf.Abs(p.x)>11.7f?.12f:0),p.y);
   tilt=p.w;bearing=p.z;stride=jump=vertical=duck=0;cam.fieldOfView=n==8?48:64;
  }
  float returnLens;
  void BeginInterlude(){
   returnLens=cam.fieldOfView;
   miniature.gameObject.SetActive(true);interludeTime=0;
   for(int i=0;i<pieces.Length;i++)pieces[i].SetLocalPositionAndRotation(rest[i],Quaternion.identity);
  }
  void Interlude(float dt,Keyboard kb){
   interludeTime+=dt;float t=interludeTime;Shader.SetGlobalFloat("_Echo",t);
   if(t>=5.6f||!auto&&kb!=null&&kb.escapeKey.wasPressedThisFrame){
    miniature.gameObject.SetActive(false);interludeTime=-1;Shader.SetGlobalFloat("_Pulse",0);Shader.SetGlobalFloat("_Echo",0);wetFov=0;
    cam.fieldOfView=returnLens;cam.transform.SetPositionAndRotation(position,Quaternion.Euler(tilt,bearing,0));
    if(auto){Debug.Log("[west] interlude returned; pieces="+pieces.Length);Application.Quit(pieces.Length>50?0:4);}
    return;
   }
   float pulse=Mathf.Exp(-Mathf.Pow((t-1.42f)*4.7f,2));
   Shader.SetGlobalFloat("_Pulse",pulse);
   V eye=new V(-6+t*1.07f,3.8f+t*.5f,-27-t);
   cam.fieldOfView=46+6*pulse;
   cam.transform.SetPositionAndRotation(miniature.position+eye,Quaternion.LookRotation(new V(0,5.9f,8)-eye));
   for(int i=0;i<pieces.Length;i++){
    var p=rest[i];
    float q=Mathf.Max(0,t-1.34f-.013f*Mathf.Abs(p.x)-.072f*Mathf.Sin(i*84));
    float f=1-Mathf.Exp(-q*.97f);
    var a=p+new V((p.x*.82f+Mathf.Sin(13*i)*9)*f,0,(p.z*.45f+Mathf.Cos(5*i)*15)*f);
    a.y=Mathf.Max(.27f+.34f*Mathf.Sin(i),p.y+(4+6*Mathf.Sin(i*7))*q-q*q*9.2f);
    pieces[i].SetLocalPositionAndRotation(a,Quaternion.Euler(f*86,f*(i%9)*53,f*(159*Mathf.Sin(i))));
   }
   if(auto&&t>.68f&&captures.Add("before"))SaveFrame("before");
   if(auto&&t>1.91f&&captures.Add("burst"))SaveFrame("burst");
   if(auto&&t>4.5f&&captures.Add("after"))SaveFrame("after");
  }
  void SaveFrame(string file){
   var previous=RenderTexture.active;RenderTexture.active=qa;
   var pixels=new Texture2D(qa.width,qa.height,TextureFormat.RGB24,false);
   pixels.ReadPixels(new Rect(0,0,qa.width,qa.height),0,0);pixels.Apply();RenderTexture.active=previous;
   File.WriteAllBytes(Path.Combine(dest,file+".png"),pixels.EncodeToPNG());Destroy(pixels);
  }
  static readonly string[] views={"axis","arcade","impact","crossing","plaza","columns","evening","rotunda","street","north","south"};
  bool Tour(float dt){
   if(shotIndex<views.Length){
    if(shotTimer==0){WestAt(shotIndex==6?1:shotIndex>=7?shotIndex:shotIndex+1);late=shotIndex==6;}
    shotTimer+=dt;
    cam.transform.SetPositionAndRotation(position,Quaternion.Euler(tilt,bearing,0));Relight(dt);
    if(shotTimer>1.13f&&request<0){
     SaveFrame(views[shotIndex++]);shotTimer=0;
     if(shotIndex==views.Length){
      late=false;position=new V(-16.7f,1.79f,-50);bearing=0;tilt=-3;
      startTime=Time.realtimeSinceStartup;
     }
    }
    if(walkClock>28&&shotIndex<views.Length){Debug.LogError("[west] probe timed out");Application.Quit(5);}
    return false;
   }
   if(QAStarted)return false;
   float seconds=Time.realtimeSinceStartup-startTime;
   if(seconds>.5f)frames.Add(Time.unscaledDeltaTime*1000);
   if(position.z>=49.999f||seconds>48){
    QAStarted=true;frames.Sort();
    bool pass=position.z>=49.999f&&Mathf.Abs(position.x+16.7f)<.01f&&cubeReady&&silentRun&&AudioListener.volume==0;
    Debug.Log($"[west] distance={position.z+50:F3}m, x={position.x:F2} frames={frames.Count} avg={frames.Count/(seconds-.5f):F1}fps p95={frames[(int)(frames.Count*.95f)]:F2}ms probe={cubeReady} volume={AudioListener.volume} PASS={pass}");
    SaveFrame("finish");
    if(!pass)Application.Quit(3);else BeginInterlude();
    return false;
   }
   return true;
  }
 }
}