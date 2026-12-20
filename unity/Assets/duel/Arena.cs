using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.District;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 const float Reach=68f, Prison=14f;
 float lift,airSpeed,attackY,wardGlow,breach;
 bool shattered;
 V anchor,seal;
 GameObject altar;
 static readonly int OpenUniform=Shader.PropertyToID("_OpenCourt");
 V Feet=>player+V.up*lift;
 bool Inside=>Flat(player-anchor).sqrMagnitude<=Reach*Reach;
 bool CanSeal=>Flat(boss-player).sqrMagnitude<=(Prison*2-1)*(Prison*2-1);
 bool Enclosed=>ultimate>0||clash>0;
 void ResetArena(){
  lift=airSpeed=wardGlow=attackY=breach=0;shattered=false;
  anchor=seal=V.zero;locked=false;
 }
 void ToggleLock(){
  if(locked){
   V e=cam.transform.eulerAngles;
   yaw=e.y;pitch=Mathf.Clamp(Mathf.DeltaAngle(0,e.x),-12,72);
  }
  locked=!locked;
 }
 V LimitHero(V to){
  to=Clamp(to);
  if(Enclosed)to=seal+V.ClampMagnitude(to-seal,WallRadius-.42f);
  if(west&&lift>6.15f){
   foreach(float z in Bridges){
    float gap=z>0?4.55f:6.05f;
    if(player.z<=z-gap&&to.z>z-gap)to.z=z-gap;
    if(player.z>=z+gap&&to.z<z+gap)to.z=z+gap;
   }
  }
  return to;
 }
 static readonly float[] Bridges={54,-61};
 void Fly(float dt,float input){
  float max=14;
  if(west&&(Mathf.Abs(player.z-54)<4.55f||Mathf.Abs(player.z+61)<6.05f))max=6.15f;
  airSpeed=Mathf.MoveTowards(airSpeed,input*8.5f,dt*(input==0?55:32));
  lift=Mathf.Clamp(lift+airSpeed*dt,0,max);
  if(lift==0&&airSpeed<0||lift>=max&&airSpeed>0)airSpeed=0;
  if(auto)maxLift=Mathf.Max(maxLift,lift);
  if(lift<.12f)return;
  fx.Ring(Feet+V.up*.05f,.58f,.034f,Ice,V.up,28,.73f,now*3);
  fx.Ring(player+V.up*.08f,.54f,.043f,Fade(Ice,.46f),V.up,28);
  fx.Pop(Feet+UnityEngine.Random.insideUnitSphere*.37f,V.down*2,Ice,.055f,.46f);
 }
 V ShotVector(V source){
  if(locked)return (FocusTarget-source).normalized;
  // Use screen centre, not the character's forward. Correct shoulder parallax
  // only along the reticle ray; turning away never curves a shot back.
  var ray=cam.ViewportPointToRay(new V(.5f,.5f,0));
  V aim=Opponent+V.up*1.39f;
  if(Hunting){
   V other=BeastFeet+V.up*1.39f;
   float height=V.Dot(other-ray.origin,ray.direction);
   float depth=V.Dot(aim-ray.origin,ray.direction);
   if(height>0&&(depth<=0||(ray.GetPoint(height)-other).sqrMagnitude<(ray.GetPoint(depth)-aim).sqrMagnitude))aim=other;
  }
  float along=V.Dot(aim-ray.origin,ray.direction);
  bool near=along>0&&(ray.GetPoint(along)-aim).sqrMagnitude<6.25f;
  V end=ray.GetPoint(near?along:70);
  if(!near&&ray.direction.y<-.012f)end=ray.GetPoint(Mathf.Min(70,(.18f-ray.origin.y)/ray.direction.y));
  return (end-source-V.up*1.39f).normalized;
 }
 void BeginBreach(){
  if(!shattered&&breach<=0){
   breach=1.65f;Say("屏障正在瓦解    /    准备闪避",1.65f);
  }
 }
 void Ward(float dt){
  if(breach>0){
   breach=Mathf.Max(0,breach-dt);
   if(breach<=0){
    shattered=true;fx.Burst(Feet+V.up,Ice,.94f);Say("屏障已破    /    普通攻击生效",2);
    if(auto)brokenCount++;
   }
  }
  wardGlow=Mathf.Max(0,wardGlow-dt);
  if(shattered||wardGlow<=0&&breach<=0)return;
  for(int j=0;j<5;j++){
   V axis=Quaternion.Euler(39*j,now*87+j*16,28)*V.up;
   fx.Ring(Feet+V.up*1.12f,1.48f,.04f,breach>0?Gold:Ice,axis,40,breach>0?.54f:.9f,now*4);
  }
 }
 void PlaceCourt(){
  // A stationary centre offset behind the caster so the central architecture
  // does not overlap either fighter. The painted edge is also the hit test.
  var heading=Aim(player,boss);
  anchor=boss+heading*5.6f;
  anchor.x=Mathf.Clamp(anchor.x,-9.6f,9.6f);
  altar.transform.SetPositionAndRotation(anchor,Quaternion.LookRotation(-heading));
 }
 void OpenCourt(bool resume=false){
  if(!resume){
   PlaceCourt();enemyField=CourtTime;pulses=0;furnaceFired=heating=false;
   if(!courtSeen){courtSeen=true;Cue(1,"你尽管逃。整条街，都是刀口。",2.1f);}
  }
  pulseWait=.10f;
 }
 void CourtFx(){
  var p=anchor+V.up*.077f;
  fx.Ring(p,Reach,.17f,Red,V.up,112);
  fx.Ring(p,Reach-.4f,.05f,Gold,V.up,112);
  fx.Ring(p,4.8f,.12f,Red,V.up,64,.77f,now);
  for(int i=0;i<28;i++){
   V radial=Quaternion.Euler(0,i*360f/28,0)*V.forward;
   V foot=p+radial*Reach;
   fx.Segment(foot,foot+V.up*(.7f+.38f*Mathf.Sin(now*5+i)),.045f,Red);
   fx.Pop(p+radial*UnityEngine.Random.Range(3,13),V.up*UnityEngine.Random.Range(2,7),i%3==0?Gold:Red,.087f,.81f);
  }
 }
 void BuildAltar(){
  // One static batch. Stacked slate roofs with curved copper eaves, a gold
  // grating, steps, hanging lamps and a suspended sun disc.
  var b=new Batch();
  Color red=C("902518"),black=C("1e1720"),stone=C("53454d"),bronze=C("b98439"),light=C("ff751e",4);
  void Box(float x,float y,float z,float w,float h,float d,Color c)=>b.Box(new V(x,y,z),new V(w,h,d),c);
  for(int i=0;i<5;i++)Box(0,.09f+.18f*i,0,6.7f-.38f*i,.18f,5.8f-.48f*i,i==4?bronze:stone);
  Box(0,2.32f,-.72f,4.24f,3.02f,1.72f,black);
  for(int j=-1;j<=1;j+=2){
   for(int n=-1;n<=1;n+=2){
    float x=2.23f*j,z=1.24f*n;
    Box(x,2.29f,z,.35f,3.45f,.35f,red);
    foreach(float y in new[]{1.06f,1.23f,3.33f,3.81f})Box(x,y,z,.43f,.104f,.43f,bronze);
    Box(x,3.88f,z,.77f,.31f,.78f,black);
   }
   for(int i=0;i<7;i++)Box(j*(1.13f+i*.146f),2.25f,.24f,.052f,2.7f,.09f,bronze);
   Box(j*2.95f,3.39f,1.62f,.04f,1.82f,.04f,bronze);
   Box(j*2.95f,2.7f,1.62f,.42f,.66f,.42f,light);
   foreach(float y in new[]{2.33f,3.05f})Box(j*2.95f,y,1.62f,.52f,.1f,.52f,black);
  }
  for(int i=0;i<32;i++){
   float a=i*Mathf.PI/16;
   Box(.83f*Mathf.Cos(a),2.34f+.83f*Mathf.Sin(a),.43f,.162f,.162f,.121f,light);
  }
  Box(0,4.1f,0,6.78f,.31f,4.1f,red);
  for(int k=0;k<2;k++){
   float y=4.31f+k*1.35f,w=k==0?7.72f:5.67f;
   if(k==1)Box(0,y-.48f,0,3.86f,1.08f,2.24f,red);
   for(int j=-12;j<=12;j++){
    float t=j/12f;
    for(int r=0;r<6;r++){
     float h=y+r*.16f+Mathf.Pow(t,4)*.53f;
     Box(t*w*.48f,h,0,w/24,.186f,4.86f-r*.802f-k*.14f,r==0?bronze:black);
     if(r==0)Box(t*w*.48f,h-.147f,0,w/32,.116f,4.68f-k*.14f,red);
    }
   }
  }
  Box(0,6.98f,0,.143f,1.27f,.143f,bronze);
  Box(0,7.52f,0,.32f,.32f,.32f,light);
  altar=b.Draw("Open court • lantern shrine",transform,Mat(4));
  altar.SetActive(false);
 }
}
}