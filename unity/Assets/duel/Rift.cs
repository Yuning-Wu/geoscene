using UnityEngine;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 const int StageLayer=12;
 const float FieldTime=5.5f, SlicePeriod=.16f, CourtTime=9.6f;
 GameObject stage,wall;
 Material sky;
 int cityMask, fieldSide, pulses;
 float enemyField, pulseWait, hold,windup,edgeBuffer,dashBuffer;
 V center,pole;
 bool CounterWindow=>enemyField>0||warning>0&&pattern==3;
 void SetupStage(){
  BuildAltar();
  var skin=new Batch();
  for(int j=0;j<96;j++){
   var rot=Quaternion.Euler(0,j*3.75f,0);
   skin.Quad(rot*V.forward+V.up*.5f,rot*V.right*.0656f,V.up,Color.white);
  }
  wall=skin.Draw("Boundary • inner surface",transform,new Material(Resources.Load<Shader>("shell")));
  wall.layer=StageLayer;wall.SetActive(false);
  cityMask=cam.cullingMask;
  foreach(var actor in new[]{hero,enemy})
   foreach(var part in actor.root.GetComponentsInChildren<Renderer>(true))part.gameObject.layer=StageLayer;
  var dome=new Batch();
  dome.Box(new V(0,135,0),new V(560,270,560),Color.white);
  sky=new Material(Resources.Load<Shader>("rift"));
  stage=dome.Draw("Duel • boundary",transform,sky);
  stage.layer=StageLayer;stage.SetActive(false);
 }
 void Boundary(int side){
  if(side==fieldSide)return;
  if(fieldSide==0&&cam)cityMask=cam.cullingMask;
  fieldSide=side;
  // The scene camera and combat props can be destroyed before OnDisable.
  if(stage)stage.SetActive(side==1);
  if(wall)wall.SetActive(side>0);
  Shader.SetGlobalVector("_Truce",Vector4.zero);
  if(altar)altar.SetActive((side==-1||side==2));
  if(cam)cam.cullingMask=side==1?1<<StageLayer:cityMask;
  Shader.SetGlobalVector(OpenUniform,(side==-1||side==2)?new Vector4(anchor.x,anchor.z,Reach,1):Vector4.zero);
  if(side<=0)return;
  center=seal;
  pole=boss+Aim(player,boss)*24+V.up*9.6f;
  sky.SetVector("_Pole",new Vector4(pole.x,pole.y,pole.z,side));
 }
 void OnDisable(){Boundary(0);}
 void SyncStage(){
  Boundary(clash>0?2:ultimate>0?1:enemyField>0?-1:0);
  if(fieldSide==2)Shader.SetGlobalVector("_Truce",new Vector4(seal.x,seal.z,WallRadius,1));
  if(fieldSide==-1||fieldSide==2)CourtFx();
  if(fieldSide>0){
   wall.transform.position=seal;wall.transform.localScale=new V(WallRadius,23,WallRadius);
   Shader.SetGlobalVector("_ShellState",new Vector4(now,fieldSide==2?pressure:1,WallRadius,compressed?1:0));
  }
  if(fieldSide>0){fx.Ring(seal+V.up*.07f,WallRadius,.12f,Ice,V.up,96);}
  if(fieldSide>0)sky.SetVector("_Center",new Vector4(center.x,0,center.z,now));
 }
 void Expand(){
  if(clash>0){Compress();return;}
  if(Sealed){Say("脑负荷到达极限    /    领域封锁");return;}
  if(ultimate>0||Dry)return;
  if(energy<99.9f){Say("领域能量不足   "+(int)energy+" / 100",1);return;}
  if(!CanSeal){Say("超出结界范围    /    靠近对手");return;}
  seal=(player+boss)*.5f;
  // A prepared opponent can answer the player, not just the other way round.
  if(CounterWindow||(turn>=2||elapsed<1.55f&&armor>Life-100)&&now>=nextField&&enemyBurn<=0){Challenge();return;}
  if(auto)fieldUsed=true;
  echoWait=0;
  enemyField=warning=0;ultimate=FieldTime;energy=0;recovery=.78f;inv=1;
  Say("领域展开    /    静止星海",1.55f);
  Wave(player+V.up*.1f,Violet,32);Sound(5);flash=.24f;
  fx.Burst(boss+V.up,Ice,1.3f);shake=.2f;
  Hit(145,Violet);
 }
 void StrikeEffect(V p,V dir,Color tint,float scale){
  V span=dir*scale;
  for(int n=0;n<24;n++){
   V at=p+span*(n/11.5f-1);
   fx.Pop(at,V.up*R.Range(1,7),tint,.24f,.34f);
   fx.Pop(at,V.zero,Color.white*4,.17f,.19f);
  }
 }
 void Boss(float dt){
  enemyMove=0;if(ultimate>0)return;
  FlightAI(dt);
  if(clash>0){
   PushBack(dt);
   if(clash>0)CloseIn(dt,true);
   return;
  }
  if(enemyField>0){Barrage(dt);return;}
  if(enemyBurn>0){EnemyBrawl(dt);return;}
  if(echoWait>0){FollowUp(dt);return;}
  if(handWind>0){CloseIn(dt,false);return;}
  if(warning<=0&&enemyHandCD<=0&&V.Distance(Feet,Opponent)<5.1f&&recovery>0){
   CloseIn(dt,false);return;
  }
  if(warning<=0){
   V dir=Aim(boss,player);float r=V.Distance(player,boss);
   float speed=(phase2?13.3f:10.8f)*(slow>0?.43f:1)*tempo;
   // Cut off the repeated exit instead of chasing directly behind the player.
   float flank=streak>=2?-lastSide*.78f:Mathf.Sin(now*1.5f)*.41f;
   V vel=dir*(r<2.8f?-.23f:charging?1.17f:1)+V.Cross(V.up,dir)*flank;
   boss=Clamp(boss+vel*dt*speed);enemyMove=vel.magnitude;
   recovery-=dt;if(recovery>0)return;
   turn++;
   pattern=Decide(V.Distance(boss,player));
   target=player;attackY=lift;strikeFrom=boss;strikeDir=Aim(boss,player);
   windup=(pattern==3?1.23f:pattern==2?(phase2?.57f:.76f):phase2?.46f:.67f)*poise;warning=windup;
   warningName=pattern==0?"解   ·   横切":pattern==1?"解   ·   十字":"领域展开   ·   E 迎击";
   if(pattern==2)AimAmbush();
   Sound(6);enemy.cast=1;enemy.side=turn%2;
  }
  warning=Mathf.Max(0,warning-dt);float k=warning/windup;
  V floor=V.up*.098f;bool danger=false;
  V origin=Opponent+V.up*2.05f;
  if(pattern==3){
   fx.Ring(boss+floor,1+(1-k)*17,.139f,Red,V.up,64);
   for(int j=0;j<4;j++)fx.Ring(origin,1.2f+k*1.7f,.056f,j%2==0?Gold:Red,Quaternion.Euler(0,j*45,0)*V.right,40,.78f,now*3);
   if(warning<=0){
    OpenCourt();
    flash=.19f;shake=.19f;Wave(boss+floor,Red,30);Sound(5);announcement=0;
   }
   return;
  }
  if(pattern<2){
   V a=pattern==0?strikeFrom:target;
   floor+=V.up*attackY;
   Color slash=SpaceCleave?Violet:Red;
   for(int j=0;j<=pattern;j++){
    V dir=j==0?strikeDir:V.Cross(V.up,strikeDir),side=V.Cross(V.up,dir);
    float width=pattern==0?1.67f:1.42f;
    V first=a+floor-dir*(pattern==0?0:16),last=a+floor+dir*(pattern==0?45:16);
    fx.Quad(first-side*width,last-side*width,last+side*width,first+side*width,Fade(slash,.095f));
    for(int s=-1;s<=1;s+=2)fx.Segment(first+side*width*s,last+side*width*s,.067f,slash);
    fx.Segment(first,V.Lerp(first,last,1-k),.11f,Gold);
    float along=V.Dot(player-first,dir);
    if(along>=0&&along<V.Distance(last,first)&&Mathf.Abs(V.Dot(player-a,side))<width)danger=true;
    if(warning<=0){
     CutLine(target+V.up*(attackY+1.18f),side+V.up*(j==0?.36f:-.68f),8);
     StrikeEffect(target+V.up*(attackY+1.1f),dir+V.up*.045f,slash,10);
     StrikeEffect(target+V.up*(attackY+1.12f),side+V.up*.37f,slash,width);
    }
   }
  }else{
   DrawAmbush(k);
   danger=(player-target).sqrMagnitude<2.65f*2.65f;
  }
  if(warning<=0){
   if(danger&&(pattern==2?Mathf.Abs(lift-bossLift)<2.4f:Mathf.Abs(lift-attackY)<2.2f))Hurt((pattern==2?19:phase2?21:16)*force,SpaceCleave&&pattern<2);
   enemy.lunge=1;recovery=(phase2?.38f:.61f)*poise;Sound(7);shake=Mathf.Max(shake,.135f);
  }
 }
}
}