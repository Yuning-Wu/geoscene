using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 const float ClashSpan=3.45f, EchoTime=.54f;
 const string Farewell="抱歉啊，没能让你尽兴，宿傩大人。";
 const float CutAt=1.56f, LineAt=1.91f, EndAt=5.45f;
 float clash,echoWait,nextField;
 int lastSide,streak;
 V ambush;
 bool predicted,followThrough;
 bool Speaking=>mode>=Mode.Win&&cut&&elapsed>=LineAt&&elapsed<EndAt;
 void ResetTactics(){
  clash=echoWait=enemy.guard=0;streak=lastSide=0;predicted=followThrough=false;nextField=0;
 }
 void RememberDodge(V dir){
  // Store the sidestep relative to the opponent, not a world direction.
  if(mode!=Mode.Fight||ultimate>0||clash>0)return;
  float x=V.Dot(dir,V.Cross(V.up,Aim(player,boss)));
  int side=Mathf.Abs(x)<.52f?0:x>0?1:-1;
  streak=side==0?0:side==lastSide?Mathf.Min(streak+1,2):1;
  lastSide=side;
 }
 int Decide(float distance){
  if(turn>=3&&now>=nextField){
   nextField=now+17;followThrough=true;return 3;
  }
  if(followThrough||streak>=2||charging&&distance<6&&turn>2){
   followThrough=false;return 2;
  }
  if(turn==2)return 1;
  if(distance>8)return 0;
  if(distance<4||phase2&&pattern!=2)return 2;
  return pattern==1?0:1;
 }
 void AimAmbush(){
  predicted=streak>=2;
  // Freeze both dangers at the start of the tell. Never read the next input.
  ambush=predicted?Clamp(target+V.Cross(V.up,Aim(target,boss))*lastSide*7.6f):target;
  if(predicted){streak=0;if(auto)reads++;}
  warningName=predicted?(lastSide>0?"封右路    /    向左换步":"封左路    /    向右换步"):"突进二连    /    脱离白圈";
 }
 void Mark(V p,float k,float radius,Color c){
  p+=V.up*.104f;
  fx.Ring(p,.02f,radius,Fade(c,.085f),V.up);
  fx.Ring(p,radius,.055f,c,V.up);
  fx.Ring(p,radius*k,.072f,Color.white*2,V.up);
 }
 void DrawAmbush(float k){
  Mark(target+V.up*attackY,k,2.65f,Red);
  V flank=V.Cross(V.up,strikeDir);
  V anchor=target-strikeDir*1.56f;
  for(int j=-1;j<=1;j+=2){
   V off=flank*j*.64f+V.up*.11f;
   fx.Segment(strikeFrom+off,anchor+off,.038f,Fade(Red,.8f));
  }
  if(predicted){
   Mark(ambush+V.up*attackY,1,2.65f,Gold);
   for(int i=0;i<6;i++){
    V p=V.Lerp(target,ambush,i/6f)+V.up*.13f;
    fx.Segment(p,p+(ambush-target)*.086f,.085f,Gold);
   }
  }
  if(k<.24f)boss=Clamp(V.Lerp(strikeFrom,anchor,1-k/.24f));
  if(k>0)return;
  CutLine(target+V.up*(attackY+1),flank+V.up*.26f,4);
  StrikeEffect(target+V.up*(1.12f+attackY),flank+V.up*.26f,Red,2.75f);
  echoWait=EchoTime;
 }
 void FollowUp(float dt){
  echoWait=Mathf.Max(0,echoWait-dt);
  float k=echoWait/EchoTime;
  Mark(ambush+V.up*attackY,k,2.65f,Gold);
  V side=V.Cross(V.up,strikeDir);
  for(int j=-1;j<=1;j+=2){
   V a=ambush+V.up*(attackY+.85f+k*.8f);
   V span=side*2.5f+V.up*j*.97f;
   fx.Segment(a-span,a+span,.029f,Fade(Gold,.7f));
  }
  if(echoWait>0)return;
  CutLine(ambush+V.up*(attackY+1),side-V.up*.36f,5);
  StrikeEffect(ambush+V.up*(attackY+1),side-V.up*.36f,Gold,2.75f);
  Wave(ambush+V.up*.1f,Gold,3);Sound(6);
  bool caught=Mathf.Abs(lift-bossLift)<2.4f&&(player-ambush).sqrMagnitude<2.65f*2.65f&&inv<=0;
  if(caught)Hurt(23);
  if(auto){echoes++;Debug.Log($"[duel] followup predicted={predicted} caught={caught}");}
 }
 void Challenge(){
  if(enemyField<=0)OpenCourt();
  nextField=Mathf.Max(nextField,now+17);handWind=0;enemyHandCD=.38f;
  compressed=false;clashDamage=0;
  pressure=1;
  clash=ClashSpan;warning=echoWait=0;energy=0;
  blueCD=redCD=0;charge=0;charging=false;purpleCD=false;
  // The field holds the enemy's slashes back, but does not yet stop time.
  fx.Burst(boss+V.up,Gold);Wave(player+V.up*.1f,Ice,18);Sound(5);flash=.15f;
 }
 void BreakSeal(){
  FatigueEnemy();heating=false;clash=0;ultimate=FieldTime;enemyField=warning=echoWait=0;recovery=.78f;
  flash=.15f;shake=.22f;inv=1;
  Say("破界成功    /    对手冻结",1.6f);Wave(boss+V.up*.08f,Violet,18);
  if(auto)counterSeen=true;
 }
 void PushBack(float dt){
  // Only the open field extending beyond the shell can erode it from outside.
  // Sample perimeter arcs against the actual, stationary open-field centre.
  int exposed=0;
  for(int j=0;j<24;j++){
   V dir=Quaternion.Euler(0,j*15,0)*V.forward;
   V edge=seal+dir*(WallRadius+.25f);
   if((edge-anchor).sqrMagnitude>Reach*Reach)continue;
   exposed++;
   V p=edge+V.up*(.24f+Mathf.Repeat(now*7+j*1.5f,6));
   fx.Segment(p+dir*2.35f,p-dir*.4f+V.up*.62f,.089f,Red);
   fx.Segment(edge,edge+V.up*8,.071f,Fade(Ice,.66f));
  }
  // No exterior coverage means no exterior damage. The original field
  // clock and centre survive both compression and the shell breaking.
  enemyField=Mathf.Max(0,enemyField-dt);
  if(enemyField<=0){BreakSeal();return;}
  float force=exposed/24f*(compressed?.55f:1);
  pressure=Mathf.Max(0,pressure-dt*force/ClashSpan);
  clash=Mathf.Min(enemyField,pressure*ClashSpan/Mathf.Max(.001f,force));
  if(clash>0)return;
  Exhaust();Say("外壳破裂    /    术式熔断");flash=.1f;
  OpenCourt(true);handWind=0;
  for(int j=0;j<44;j++){
   V dir=Quaternion.Euler(0,j*8.18f,0)*V.forward;
   fx.Pop(seal+dir*WallRadius+V.up*(j%8),-dir*13+V.up*5,Ice,.5f,.72f);
  }
  Sound(7);Cue(1,"壳裂了。",1.36f);
  if(auto)sealLost=true;
 }
}
}