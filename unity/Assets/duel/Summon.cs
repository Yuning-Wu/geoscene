using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 const float BeastLife=360, Rise=1.16f, Pounce=.85f;
 const int ShieldTrack=3, FieldTrack=4;
 static readonly string[] StudyNames={"苍","赤","紫","屏障","领域"};
 static readonly float[] Rates={.105f,.091f,.064f,.106f,.247f};
 readonly float[] study=new float[5];
 PrismBeast beast;
 bool called,aimBeast;
 float vitality,rising,pounce,prowl,flinch,stagger,spin,wheelAngle;
 V beastAt,leapFrom,landing;
 bool Present=>vitality>0;
 bool Hunting=>Present&&rising<=0;
 float jumpY,apex,linkGlow,coverTime,coverCD;
 int guardHits,intercepts,leaps;
 bool spoke;
 V BeastFeet=>beastAt+V.up*jumpY;
 V FocusTarget=>aimBeast&&Hunting?BeastFeet:Opponent;
 void Protect(float dt){
  coverCD-=dt;coverTime-=dt;
  if(coverCD<=0&&jumpY<.1f&&stagger<=0&&bossLift<2.5f){
   // Read a visible charge before launch, not the player's future input.
   if(charging&&charge>.49f&&(!locked||!aimBeast)&&
      (boss-beastAt).sqrMagnitude<196&&Flat(player-boss).magnitude>4){
    coverTime=.93f;coverCD=2.25f;pounce=0;prowl=.15f;
   }
   foreach(var shot in shots){
    V delta=Opponent-shot.p;
    if(shot.pet||delta.sqrMagnitude<4||delta.sqrMagnitude>361||V.Dot(shot.v.normalized,delta.normalized)<.81f)continue;
    if((boss-beastAt).sqrMagnitude>196)continue;
    coverTime=.56f;coverCD=2.25f;pounce=0;prowl=.15f;break;
   }
  }
  if(coverTime<=0)return;
  V goal=Clamp(boss+Aim(boss,player)*2.18f);
  V previous=beastAt;
  beastAt=V.MoveTowards(beastAt,goal,dt*39);
  fx.Segment(previous+V.up,beastAt+V.up,.32f,Gold);
  fx.Ring(beastAt+V.up*1.68f,1.74f,.115f,Gold,Aim(boss,player),6);
 }
 void Bond(float dt){
  linkGlow=Mathf.Max(0,linkGlow-dt);
  var at=Opponent+V.up*1.25f;
  var normal=Aim(boss,player);
  fx.Ring(at,1.49f,.037f,Fade(Gold,.39f),normal,6,.84f,now*.8f);
  if(linkGlow<=0)return;
  float a=linkGlow/.42f;
  fx.Segment(BeastFeet+V.up*2,at,.12f*a,Gold);
  for(int i=0;i<4;i++){
   V axis=Quaternion.Euler(17*i,i*47+now*63,0)*normal;
   fx.Ring(at,1.6f,.09f*a,Fade(Gold,a),axis,6);
  }
 }
 void ClearBeast(){
  if(beast!=null)beast.root.gameObject.SetActive(false);
  spoke=false;jumpY=linkGlow=coverTime=coverCD=0;called=aimBeast=false;vitality=rising=pounce=prowl=stagger=flinch=spin=wheelAngle=0;
  System.Array.Clear(study,0,study.Length);
 }
 void CycleTarget(){
  if(!Hunting)return;
  aimBeast=!aimBeast;locked=true;
  Say(aimBeast?"锁定 · 魔虚罗":"锁定 · 宿傩",.82f);
 }
 void CallBeast(){
  if(called||mode!=Mode.Fight)return;
  called=true;vitality=BeastLife;rising=Rise;prowl=.47f;Cue(1,"魔虚罗。",1.9f);
  V flank=V.Cross(V.up,Aim(player,boss))*4.15f;
  if(Mathf.Abs(boss.x+flank.x)>11)flank=-flank;
  beastAt=Clamp(boss+flank+Aim(player,boss)*1.35f);
  beast.root.gameObject.SetActive(true);beast.root.position=beastAt+V.down*3.7f;
  Say("T 切换目标",2.1f);Sound(8);
  if(auto)calls++;
 }
 // Time only counts after first exposure. Progress is separate for each
 // phenomenon and switching skills never erases it.
 void Study(int track,float add){
  float before=study[track];if(before>=1)return;
  float after=study[track]=Mathf.Min(1,before+add);
  if((int)(after*4)==(int)(before*4))return;
  Bell();spin=.41f;Wave(beastAt+V.up*.16f,Gold,2.72f);
  if(after<1)return;
  if(!spoke){spoke=true;Cue(2,"「"+StudyNames[track]+"」……已经适应了。",2.04f);Sound(5,.33f);}
  if(auto)Debug.Log("[beast] adapted "+StudyNames[track]);
  if(track==ShieldTrack){BeginBreach();return;}
  Say("魔虚罗已适应  /  "+StudyNames[track],1.32f);
 }
 void StrikeBeast(int kind,V velocity,Color color,float hand=0){
  if(!Hunting)return;
  if(coverTime>0&&kind>=0){intercepts++;linkGlow=.42f;coverTime=0;}
  float resist=kind<0?0:study[kind];
  float scale=resist>=1?.1f:1-.55f*resist;
  float amount=kind<0?hand:(kind==2?238:kind==1?64:42)*scale;
  vitality=Mathf.Max(0,vitality-amount);
  numbers.Add(new Digit{p=BeastFeet+V.up*3.6f,label=Mathf.CeilToInt(amount).ToString(),c=color,ttl=.82f});
  flinch=1;fx.Burst(BeastFeet+V.up*1.45f,color,.83f);
  Wave(beastAt+V.up*.12f,color,3.82f);Sound(4);
  if(ultimate<=0&&clash<=0)energy=Mathf.Min(100,energy+amount*.18f);
  if(auto){beastHits++;if(resist>=1)resistedHits++;}
  if(!Present){
   beast.root.gameObject.SetActive(false);aimBeast=false;pounce=0;
   fx.Burst(beastAt+V.up*1.7f,Gold,1.4f);
    Say(shattered||breach>0?"魔虚罗已击破":"魔虚罗已击破    /    屏障保留",2);
   if(auto){beastKills++;if(!shattered&&breach<=0)savedWard=true;}
   return;
  }
  if(kind<0&&hand<50)return;
  if(resist<1){
   float shift=(kind==0?2.68f:kind==1?4.4f:1.1f)*scale;
   V dir=kind==0?Aim(beastAt,player):Flat(velocity).normalized;
   beastAt=Clamp(beastAt+dir*shift);
   if(pounce>0&&kind!=0){pounce=0;prowl=1.28f;Say("击退    /    扑击打断",.85f);}
   stagger=kind==0?.42f:.2f;
  }
  if(kind>=0)Study(kind,resist==0?.16f:.24f);
 }
 void BeastUpdate(float dt){
  if(!called&&ultimate<=0&&(armor<=Life*.7f||elapsed>=7.5f))CallBeast();
  if(!Present)return;
  Bond(dt);V foot=beastAt+V.up*.075f;
  if(rising>0){
   rising=Mathf.Max(0,rising-dt);
   float k=1-rising/Rise;
   for(int i=0;i<3;i++)fx.Ring(foot+V.up*i*.095f,2.1f+i*.46f,.094f,i==1?Ice:Gold,V.up,6,1,now*(i-1));
   fx.Ring(foot,.02f,2.8f,Fade(Violet,.21f),V.up,44);
   beast.root.SetPositionAndRotation(beastAt-V.up*3.7f*(1-Mathf.SmoothStep(0,1,k)),Quaternion.LookRotation(Aim(beastAt,player)));
   for(int j=0;j<4;j++)fx.Pop(foot+Quaternion.Euler(0,now*277+j*90,0)*V.right*2.34f,V.up*6,Gold,.12f,.38f);
   if(rising==0){Wave(foot,Ice,5);fx.Burst(foot,Gold,.78f);shake=.12f;}
   return;
  }
  if(ultimate>0&&study[FieldTrack]==0)Study(FieldTrack,.04f);
  for(int i=0;i<study.Length;i++)if(study[i]>0&&study[i]<1)Study(i,dt*Rates[i]);
  if(ultimate>0&&study[FieldTrack]>=1){
   Exhaust();ultimate=0;pounce=0;prowl=.9f;recovery=.96f;
   flash=.18f;Say("魔虚罗适应完成    /    结界破碎",1.52f);
   fx.Burst(foot+V.up,Ice,1.25f);if(auto)fieldBreaks++;
  }
  float speed=0,arc=0;
  flinch=Mathf.Max(0,flinch-dt*5);spin=Mathf.Max(0,spin-dt);stagger-=dt;
  bool pausedBeast=ultimate>0;

  if(pausedBeast&&pounce>0){pounce=0;prowl=.8f;}
  if(!pausedBeast&&stagger<=0&&coverTime<=0){
   if(pounce<=0){
    prowl-=dt;
    V flank=V.Cross(V.up,Aim(player,boss))*4.36f;
    if(Mathf.Abs(player.x+flank.x)>11.2f)flank=-flank;
    V goal=Clamp(player+flank+Aim(player,boss)*2.86f);
    speed=Mathf.Min(14.4f,(goal-beastAt).magnitude*3);
    beastAt=V.MoveTowards(beastAt,goal,speed*dt);
    if(prowl<=0&&(beastAt-player).sqrMagnitude<441){
     leapFrom=beastAt;landing=player;pounce=Pounce;apex=Mathf.Max(5.6f,lift+1.6f);leaps++;
    }
   }else{
    pounce=Mathf.Max(0,pounce-dt);
    float k=pounce/Pounce;
    Mark(landing,k,3.35f,Ice);
    float travel=1-Mathf.Clamp01(k/.79f);
    arc=4*apex*travel*(1-travel);
    if(west&&(Mathf.Abs(beastAt.z-54)<5||Mathf.Abs(beastAt.z+61)<7))arc=Mathf.Min(3.5f,arc);
    if(travel>.3f&&travel<.82f&&lift>2&&Mathf.Abs(lift-arc)<2.3f&&
     Flat(beastAt-player).sqrMagnitude<18&&inv<=0){
     Hurt(16);if(mode!=Mode.Fight)return;
    }
    beastAt=V.Lerp(leapFrom,V.MoveTowards(landing,leapFrom,2.6f),travel);
    if(pounce<=0){
     prowl=1.04f;CutLine(landing+V.up*1.15f,cam.transform.right+V.up*.41f,4);Wave(landing+V.up*.08f,Ice,3.35f);Sound(6);
     if(auto)slams++;
     if((player-landing).sqrMagnitude<=3.35f*3.35f&&lift<2.5f&&inv<=0){
      Hurt(17);
      if(mode!=Mode.Fight)return;
     }
    }
   }
  }
  jumpY=pounce>0?arc:Mathf.MoveTowards(jumpY,0,dt*26);
  if(Enclosed)beastAt=seal+V.ClampMagnitude(beastAt-seal,WallRadius-1.55f);
  beast.root.SetPositionAndRotation(BeastFeet,Quaternion.LookRotation(Aim(beastAt,player)));
  // The wheel answers to adaptation: a slow creep while a phenomenon is being
  // parsed, and a hard turn on every completed step or newly contacted skill.
  float adapting=0;
  for(int i=0;i<study.Length;i++)if(study[i]>0&&study[i]<1)adapting++;
  wheelAngle=Mathf.Repeat(wheelAngle+dt*(45f*adapting+2400f*spin),360f);
  beast.Pose(now,dt,speed,pounce/Pounce,flinch,wheelAngle);
  // A thick segmented dial, tilted towards the fight. Each track fills its own arc.
  V badge=BeastFeet+V.up*4.928f;
  V axis=beast.root.forward;
  fx.Ring(badge,1.02f,.053f,Fade(Gold,.83f),axis,60);
  for(int i=0;i<5;i++){
   float a=i*Mathf.PI*.4f+.02f;
   if(study[i]>0)fx.Ring(badge,1.12f,.104f,i==0?Blue:i==1?Red:i==2?Violet:Gold,axis,12,study[i]*.19f,a);
  }
  if(spin>.02f)fx.Ring(badge,1.12f+(.41f-spin)*1.6f,.09f,Fade(Gold,spin*2),axis,36,.91f,wheelAngle*Mathf.Deg2Rad);
  if(locked&&aimBeast)fx.Ring(beastAt+V.up*.067f,1.86f,.081f,Gold,V.up);
 }
}
}
