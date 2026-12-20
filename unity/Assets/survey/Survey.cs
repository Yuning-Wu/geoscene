using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;
using V=UnityEngine.Vector3;
namespace RainCity {
public partial class Duel {
 public bool survey;
 bool viewing,walking,hidePanel,photo;
 Renderer[] detail;
 void Layers(){
  if(detail==null)detail=new[]{
   GameObject.Find("Yasukuni · carriageway").GetComponent<Renderer>(),
   GameObject.Find("Pedestrian crossings").GetComponent<Renderer>(),
   GameObject.Find("Pavements · scale reference").GetComponent<Renderer>()};
  cam.cullingMask=photo?~(1<<8):-1;
  foreach(var r in detail)r.enabled=!photo&&(!viewing||position.y<39);
 }
 float bearing,tilt,surveySeconds;int surveyFrames;
 V position;
 void OpenSurvey(){
  ResetRound();viewing=true;if(west)WestDebris(true);Capture(false);
  if(!silentRun&&!rain.isPlaying)rain.Play();sfx.Stop();hero.root.gameObject.SetActive(false);enemy.root.gameObject.SetActive(false);
  fx.Clear();fx.End(0);
  var data=cam.GetUniversalAdditionalCameraData();
  data.renderShadows=true;data.renderPostProcessing=true;data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
  var pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
  if(pipeline)pipeline.shadowDistance=360;
  cam.farClipPlane=6800;cam.nearClipPlane=.2f;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.68f,.766f,.846f);
  if(promenade){InitStreet();return;}
  View(1);
 }
 void View(int point){
  photo=false;walking=point==2;cam.fieldOfView=walking?65:51;
  position=point==1?new V(66,117,-140):point==2?new V(2.8f,1.67f,-32):point==3?new V(-86,79,106):new V(0,475,0);
  V target=point==1?new V(-27,18,13):point==2?new V(-10,9,15):point==3?new V(6,21,-6):new V(-1,0,0);
  var angle=Quaternion.LookRotation(target-position).eulerAngles;
  bearing=angle.y;tilt=Mathf.DeltaAngle(0,angle.x);
  cam.transform.SetPositionAndRotation(position,Quaternion.Euler(tilt,bearing,0));Layers();
 }
 void SurveyInput(float dt,Keyboard k,Mouse mouse){
  if(promenade){WalkInput(dt,k,mouse);return;}
  if(auto){
   elapsed+=dt;
   if(elapsed>.36f){surveySeconds+=Time.unscaledDeltaTime;surveyFrames++;}
   if(elapsed>.55f)ShotAt("overview");
   if(elapsed>1.1f&&elapsed<2.2f){View(2);if(elapsed>1.6f)ShotAt("eye");}
   if(elapsed>2.2f&&elapsed<3.3f){View(3);if(elapsed>2.65f)ShotAt("reverse");}
   if(elapsed>3.3f&&elapsed<4.4f){View(4);if(elapsed>3.75f)ShotAt("plan");}
   if(elapsed>4.4f){photo=true;Layers();if(elapsed>4.85f)ShotAt("aerial");}
   if(elapsed>5.5f){Debug.Log($"[survey] view sample {surveyFrames} frames {surveyFrames/surveySeconds:F1} fps");StartDuel();}
   return;
  }
  if(k==null||mouse==null)return;
  if(k.escapeKey.wasPressedThisFrame){Application.Quit();return;}
  if(k.bKey.wasPressedThisFrame){StartDuel();return;}
  if(k.gKey.wasPressedThisFrame)photo=!photo;
  if(k.hKey.wasPressedThisFrame)hidePanel=!hidePanel;
  if(k.digit1Key.wasPressedThisFrame||k.homeKey.wasPressedThisFrame)View(1);
  if(k.digit2Key.wasPressedThisFrame)View(2);
  if(k.digit3Key.wasPressedThisFrame)View(3);
  if(k.digit4Key.wasPressedThisFrame)View(4);
  if(mouse.rightButton.isPressed||mouse.leftButton.isPressed){
   Vector2 delta=mouse.delta.ReadValue();bearing+=delta.x*.121f;tilt=Mathf.Clamp(tilt-delta.y*.12f,-87,90);
  }
  var q=Quaternion.Euler(tilt,bearing,0);
  var v=new V((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.eKey.isPressed?1:0)-(k.qKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
  if(v.y!=0)walking=false;
  float wheel=Mathf.Clamp(mouse.scroll.ReadValue().y,-1,1);
  if(walking)cam.fieldOfView=Mathf.Clamp(cam.fieldOfView-wheel*3,32,76);
  float speed=(k.leftShiftKey.isPressed?3.4f:1)*dt*(walking?2.45f:Mathf.Clamp(position.y*.36f,6,86));
  V step=(Quaternion.Euler(0,bearing,0)*v.normalized)*speed;
  if(!walking)step+=q*V.forward*wheel*Mathf.Clamp(position.y*.075f,1.4f,25);
  if(step.sqrMagnitude>0&&!Physics.SphereCast(position,.25f,step.normalized,out _,step.magnitude+.08f,1<<8))position+=step;
  position.y=Mathf.Clamp(position.y,1.67f,690);
  if(position.y<1.68f)walking=true;
  V offset=V.ClampMagnitude(Flat(position),431);
  position=offset+V.up*position.y;
  cam.transform.SetPositionAndRotation(position,q);Layers();
 }
 void StartDuel(){
  viewing=photo=false;if(west)WestDebris(false);else Layers();hero.root.gameObject.SetActive(true);ResetRound();cam.nearClipPlane=.09f;
  if(west){
   var pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
   if(pipeline){pipeline.shadowDistance=65;pipeline.mainLightShadowmapResolution=2048;}
   cam.GetUniversalAdditionalCameraData().antialiasing=AntialiasingMode.FastApproximateAntialiasing;
  }
 }
 void SurveyGui(float w,float h){
  if(promenade){WalkGui(w,h);return;}
  if(hidePanel)return;
  Bar(25,25,328,77,new Color(.021f,.047f,.065f,.76f));
  Word("东京   /   新宿区",44,50,21,snow);
  double a=15.4*System.Math.PI/180,s=System.Math.Sin(a),c=System.Math.Cos(a);
  double lat=35.69356-(c*position.x+s*position.z)/110950.0,lon=139.70149+(c*position.z-s*position.x)/90480.0;
  Word($"{(photo?"PHOTO":"3D")}     {lat:F5} N    {lon:F5} E",44,79,13,snow,0,false,true);
  Bar(0,h-64,w,64,new Color(.021f,.047f,.065f,.8f));
  Word("1  鸟瞰    2  街面    3  反向    4  俯视       拖动转向   WASD 移动   QE 升降   滚轮缩放",26,h-43,15,snow);
  Word("PLATEAU  2023   /   国土地理院 · 全国最新写真（加工）      相对地面  "+position.y.ToString("0.0")+" m",26,h-18,12,snow,0,false);
  Word("G  对照航拍     B  对决     H  隐藏     ESC  退出",w-29,h-32,15,snow,2);
 }
}
}