using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;
using V=UnityEngine.Vector3;
namespace RainCity {
 public partial class Duel {
  public bool promenade;
  bool grab,late;
  float stride,vertical,jump,duck,evening,showControls;
  ReflectionProbe local;int request=-1;
  V sampled;
  bool walkTest;
  void InitStreet(){
   if(local&&west){var pipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;if(pipeline){pipeline.shadowDistance=115;pipeline.mainLightShadowmapResolution=4096;}}
   if(!local){
    var post=gameObject.AddComponent<Volume>();post.isGlobal=true;post.priority=20;
    var tone=post.profile.Add<Tonemapping>();tone.mode.Override(TonemappingMode.ACES);
    var bloom=post.profile.Add<Bloom>();bloom.threshold.Override(1.2f);bloom.intensity.Override(.134f);bloom.scatter.Override(.56f);
    var color=post.profile.Add<ColorAdjustments>();color.postExposure.Override(west?.67f:.45f);color.contrast.Override(west?1:4);color.saturation.Override(west?-7:-4);
    var vig=post.profile.Add<Vignette>();vig.intensity.Override(west?.128f:.166f);
    var data=cam.GetUniversalAdditionalCameraData();data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
    var pipe=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
    if(pipe){pipe.shadowDistance=west?115:145;if(west)pipe.mainLightShadowmapResolution=4096;pipe.renderScale=west?1:1.12f;}
    QualitySettings.realtimeReflectionProbes=true;
    local=new GameObject("Street reflections").AddComponent<ReflectionProbe>();
    local.mode=ReflectionProbeMode.Realtime;local.refreshMode=ReflectionProbeRefreshMode.ViaScripting;
    local.timeSlicingMode=ReflectionProbeTimeSlicingMode.IndividualFaces;
    local.resolution=256;local.hdr=true;local.nearClipPlane=.3f;local.farClipPlane=6400;local.size=V.one*100;
    sampled=V.one*1000;
   }
   walkTest=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-walktest")>=0;
   grab=false;walkClock=0;showControls=11;cam.nearClipPlane=.047f;
   StreetAt(1);Capture(false);if(west)InitWest();
  }
  void StreetAt(int spot){
   if(west){WestAt(spot);return;}
   position=spot==1?new V(-17.21f,0,-43.6f):spot==2?new V(2.8f,0,-32):spot==3?new V(-12,0,-52):spot==4?new V(-17.18f,0,-15.8f):new V(16.86f,0,-34);
   bearing=spot==1?-13:spot==2?-15.24f:spot==3?-73:spot==4?208:14;
   tilt=spot==1?-3:spot==2?-9.5f:spot==3?-12:-5;
   if(spot==6){position=new V(-23.4f,1.67f,-49.55f);bearing=-85;tilt=-4;}
   cam.fieldOfView=spot==2?65:64;
   stride=jump=vertical=duck=0;position.y=1.67f;
  }
  void Relight(float dt){
   evening=Mathf.MoveTowards(evening,late?1:0,dt*1.2f);
   Shader.SetGlobalFloat("_Evening",evening);
   RenderSettings.sun.transform.rotation=Quaternion.Euler(Mathf.Lerp(west?41:46,west?15:13,evening),Mathf.Lerp(west?-56:-29,west?-21:-12,evening),0);
   if(west&&qa){StepQAProbe();return;}
   if(request>=0&&local.IsFinishedRendering(request)&&local.texture!=null){
    Shader.SetGlobalTexture("_StreetCube",local.texture);Shader.SetGlobalFloat("_StreetReady",1);request=-1;
   }
   if(request<0&&(sampled-position).sqrMagnitude>112){
    sampled=position;local.transform.position=new V(Mathf.Clamp(position.x,-12,12),3.3f,position.z);request=local.RenderProbe();
   }
  }
  bool Block(V dir){
   V p=Flat(position);
   return dir.sqrMagnitude>.00000001f&&Physics.CapsuleCast(p+V.up*.49f,p+V.up*1.5f,.246f,dir.normalized,dir.magnitude+.018f,1<<8,QueryTriggerInteraction.Ignore);
  }
  float walkClock;
  void WalkInput(float dt,Keyboard kb,Mouse mouse){
   walkClock+=dt;showControls-=dt;Vector2 axes=Vector2.zero;bool run=false,crouch=false;
   if(west&&interludeTime>=0){Interlude(dt,kb);return;}
   if(west&&auto&&walkTest){
    if(!Tour(dt))return;
    run=true;axes.y=1;dt=Mathf.Min(dt,(50-position.z)/5.64f);
   }else if(auto){
    if(walkClock>.42f){surveySeconds+=Time.unscaledDeltaTime;surveyFrames++;}
    if(walkClock>1)ShotAt("walk");
    if(walkClock>1.35f&&walkClock<3.35f){axes.y=1;bearing=0;}
    if(walkClock>3.35f&&walkClock<4.6f){bearing=-54;if(walkClock>3.95f)ShotAt("retail");}
    if(walkClock>4.6f&&walkClock<6.1f){StreetAt(2);if(walkClock>5.46f)ShotAt("match");}
    if(walkClock>6.1f&&walkClock<7.75f){StreetAt(3);if(walkClock>7.04f)ShotAt("arch");}
    if(walkClock>7.75f&&walkClock<10.3f){StreetAt(4);late=true;if(walkClock>9.42f)ShotAt("dusk");}
    if(walkClock>10.3f&&walkClock<11.85f){StreetAt(5);if(walkClock>11.35f)ShotAt("across");}
    if(walkClock>11.85f&&walkClock<13.6f){StreetAt(6);if(walkClock>12.8f)ShotAt("lane");}
    if(walkClock>13.6f){
     position=new V(-16.75f,1.67f,-38);
     bool check=Block(V.right*3)&&Block(V.left*6)&&!Block(V.forward*2);
     Debug.Log($"[walk] {surveyFrames} frames {surveyFrames/surveySeconds:F1} fps; collision {check}; probe {local.texture!=null}, ready={Shader.GetGlobalFloat("_StreetReady")}");
     if(walkTest)Application.Quit(check?0:3);else StartDuel();return;
    }
   }else if(kb!=null&&mouse!=null){
    if(kb.escapeKey.wasPressedThisFrame){if(!grab){Application.Quit();return;}grab=false;Capture(false);showControls=8;return;}
    if(mouse.leftButton.wasPressedThisFrame&&!grab){Capture(true);grab=true;}
    if(west&&kb.f8Key.wasPressedThisFrame){BeginInterlude();return;}
    if(kb.bKey.wasPressedThisFrame){StartDuel();return;}
    if(kb.tKey.wasPressedThisFrame){late=!late;sampled=V.one*500;}
    if(kb.hKey.wasPressedThisFrame){hidePanel=!hidePanel;showControls=120;}
    if(kb.digit1Key.wasPressedThisFrame||kb.homeKey.wasPressedThisFrame)StreetAt(1);
    if(kb.digit2Key.wasPressedThisFrame)StreetAt(2);
    if(kb.digit3Key.wasPressedThisFrame)StreetAt(3);
    if(kb.digit4Key.wasPressedThisFrame)StreetAt(4);
    if(kb.digit5Key.wasPressedThisFrame)StreetAt(5);
    if(kb.digit6Key.wasPressedThisFrame)StreetAt(6);
    if(west&&kb.digit7Key.wasPressedThisFrame)StreetAt(7);
    if(west&&kb.digit8Key.wasPressedThisFrame)StreetAt(8);
    if(west&&kb.digit9Key.wasPressedThisFrame)StreetAt(9);
    if(west&&kb.digit0Key.wasPressedThisFrame)StreetAt(10);
    if(grab||mouse.rightButton.isPressed){
     var delta=mouse.delta.ReadValue();bearing+=delta.x*.102f;tilt=Mathf.Clamp(tilt-delta.y*.092f,-81,78);
    }
    if(Application.isFocused){
     axes=new Vector2((kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0),(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0));
     run=kb.leftShiftKey.isPressed;crouch=kb.cKey.isPressed;
     if(kb.spaceKey.wasPressedThisFrame&&jump<=.001f)vertical=3.58f;
    }else{grab=false;Capture(false);}
   }
   var dir=Quaternion.Euler(0,bearing,0)*new V(axes.x,0,axes.y).normalized;
   var speed=run?5.64f:crouch?1.21f:2.76f;
   V deltaP=dir*speed*dt;
   V before=position;
   if(!Block(V.right*deltaP.x))position.x+=deltaP.x;
   if(!Block(V.forward*deltaP.z))position.z+=deltaP.z;
   position.x=Mathf.Clamp(position.x,west?-20:-54,west?75:26);position.z=Mathf.Clamp(position.z,-90,89);
   if(west&&position.x>24)position.z=Mathf.Clamp(position.z,-42,42);
   float moved=V.Distance(before,position);float old=stride;
   stride+=moved*(run?2.98f:4.03f);
   if(jump<=0&&Mathf.FloorToInt(stride/Mathf.PI)!=Mathf.FloorToInt(old/Mathf.PI)&&stepSound&&!silentRun)sfx.PlayOneShot(stepSound,run?.59f:.31f);
   vertical-=dt*10.4f;jump=Mathf.Max(0,jump+vertical*dt);if(jump==0)vertical=0;
   duck=Mathf.MoveTowards(duck,crouch?.52f:0,2.7f*dt);
   float pavement=west?(Mathf.Abs(position.x)>11.7f?.12f:0):(Mathf.Abs(position.x)>14.18f&&Mathf.Abs(position.z)>10?.11f:0);
   position.y=Mathf.Lerp(position.y,1.67f+pavement-duck+jump+Mathf.Sin(stride*2)*.021f,1-Mathf.Exp(-dt*24));
   cam.transform.SetPositionAndRotation(position,Quaternion.Euler(tilt,bearing,Mathf.Sin(stride)*.17f));
   Relight(dt);
  }
  void WalkGui(float w,float h){
   if(hidePanel||showControls<0||west&&interludeTime>=0||auto)return;
   VerticalFade(w,h,174,true,.83f);
   Bar(39,h-84,2,51,orange);
   Word("西 新 宿",57,h-69,24,snow,0,true,false,250,true);
   Word("点击环视     WASD 行走     Shift 跑     空格 跳     C 蹲",57,h-39,15,snow,0,false);
   Word("B   进入对决",w-43,h-69,23,orange,2);
   Word("1 – 0   机位       T   光照       H   隐藏       M   "+(muted?"静音":"有声")+"       Esc   释放 / 退出",w-43,h-39,15,snow,2,false);
  }
 }
}
