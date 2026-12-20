using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 const float RestTime=4.8f, BreakDamage=172;
 const int Limit=3;
 float burn,enemyBurn,jabWait,parryTime,fistCD,fistChain,slashTrail,pressure,clashDamage;
 int trauma,fist;
 bool compressed,guarding,resetQueued;
 V jabAt,punchAt,punchDir;
 float WallRadius=>clash>0&&compressed?8:Prison;
 bool Dry=>burn>0;
 bool Sealed=>trauma>=Limit;
 void ResetCombat(){
  burn=enemyBurn=jabWait=parryTime=fistCD=fistChain=slashTrail=clashDamage=0;
  pressure=1;trauma=fist=0;compressed=guarding=resetQueued=false;
  hero.guard=0;strikeTimer=counterTime=heavyQueue=lightQueue=0;
 }
 void Exhaust(){
  if(mode!=Mode.Fight||Dry)return;
  burn=RestTime;charging=false;hold=lastHold=charge=0;
  fx.Burst(Feet+V.up,Red,.51f);Say("术式熔断   /   F 体术 · R 反转重置",1.48f);
  if(auto)burnCount++;
 }
 void Rebuild(){
  if(!Dry||Sealed)return;
  trauma++;burn=blueCD=redCD=blinkCD=0;purpleCD=false;
  fx.Burst(Feet+V.up,Ice,.72f);Wave(Feet+V.up*.14f,Ice,3.8f);
  flash=.09f;Sound(8);
  Say(Sealed?"脑负荷到达极限    /    本轮领域封锁":"反转修复    /    脑负荷 "+trauma+" / 3",1.55f);
  if(auto)rebuilds++;
 }
 void FatigueEnemy(){
  handWind=0;enemyBurn=3.8f;jabWait=.86f;warning=echoWait=0;recovery=.56f;
 }
 void EnemyBrawl(float dt){
  enemyBurn=Mathf.Max(0,enemyBurn-dt);jabWait-=dt;
  if(jabWait>.41f){
   if((boss-player).sqrMagnitude>2.7f*2.7f){
    boss=Clamp(V.MoveTowards(boss,player,dt*11.2f));enemyMove=1;
   }
   jabAt=player;
  }else{
   enemy.guard=1;
   Mark(jabAt,Mathf.Clamp01(jabWait/.41f),1.85f,Gold);
   if(jabWait<=0){
    jabWait=1.15f;enemy.lunge=1;enemy.cast=1;enemy.side=1-enemy.side;
    if((player-jabAt).sqrMagnitude<3.42f&&(boss-player).sqrMagnitude<13&&Mathf.Abs(lift-bossLift)<2.25f){
     StrikeEffect(Feet+V.up*1.2f,cam.transform.right,Gold,.86f);Hurt(14);
    }
   }
  }
 }
 void Compress(){
  if(clash<=0||compressed)return;
  if((player-seal).sqrMagnitude>7.45f*7.45f||(boss-seal).sqrMagnitude>7.45f*7.45f){
   Say("距离太远    /    无法压缩结界");return;
  }
  compressed=true;
  Wave(seal+V.up*.11f,Ice,8);fx.Burst(Feet+V.up,Ice,.54f);Sound(8);
  if(auto)compressions++;
 }
 void CombatTick(float dt,bool attack,bool block,bool justBlock,bool restore){
  counterTime-=dt;heavyQueue-=dt;lightQueue-=dt;burn=Mathf.Max(0,burn-dt);parryTime-=dt;fistCD-=dt;fistChain-=dt;
  if(restore)Rebuild();
  if(justBlock)parryTime=.19f;
  guarding=block&&!charging&&fistCD<.14f;
  hero.guard=guarding?1:0;
  if(guarding){
   V p=Feet+V.up*1.25f+face*.85f;
   fx.Ring(p,.64f,.053f,parryTime>0?Gold:Fade(Ice,.62f),face,16,.76f,now*.92f);
  }
  if(strikeTimer>0){
   strikeTimer-=dt;
   if(strikeTimer<=0)Connect();
  }
  if(attack&&!guarding&&fistCD<=0&&!charging&&strikeTimer<=0){
   bool riposte=counterTime>0;
   fist=riposte?5:heavyQueue>0?(fistChain>0?4:3):fistChain<=0||fist>=3?1:fist+1;
   lightQueue=heavyQueue=counterTime=0;
   fistChain=.87f;fistCD=fist==5?.39f:fist==4?.64f:fist==3?.48f:.235f;
   strikeTimer=fist==5?.052f:fist>=3?.145f:.074f;
   hero.side=fist%2;
   punchDir=locked?Aim(player,FocusTarget):Quaternion.Euler(0,yaw,0)*V.forward;
   attackPet=Hunting&&(locked?aimBeast:(V.Dot(Aim(player,beastAt),punchDir)>.55f&&
    (V.Dot(Aim(player,boss),punchDir)<.55f||(beastAt-player).sqrMagnitude<(boss-player).sqrMagnitude)));
   V victim=attackPet?BeastFeet:Opponent;
   float gap=Flat(player-victim).magnitude;
   if(gap>2.42f)player=LimitHero(player+punchDir*Mathf.Min(gap-2.42f,fist==5?5.5f:fist>=3?2.65f:1.34f));
   if(locked&&!Dry&&gap<6.1f)lift=Mathf.MoveTowards(lift,victim.y,1.45f);
   Sound(3,.21f);
  }
  if(slashTrail>0){
   slashTrail-=dt;
   V side=V.Cross(V.up,punchDir)*(fist==2?-1:1);
   V prev=punchAt+side;
   for(int i=0;i<=13;i++){
    float a=i*.194f+.3f;
    V pt=punchAt+2.1f*(side*Mathf.Cos(a)+punchDir*Mathf.Sin(a))+V.up*(fist==4?.118f*i-.76f:fist==3?.045f*i:0);
    if(i>0)fx.Segment(prev,pt,.082f,Fade(fist>=3?Gold:Ice,Mathf.Clamp01(slashTrail*6)));
    prev=pt;
   }
  }
 }

 bool attackPet;
 float strikeTimer,lightQueue,heavyQueue,counterTime;
 int uppercuts,ripostes;
 void Connect(){
  bool heavy=fist>=3;
  V victim=attackPet?BeastFeet:Opponent;
  punchAt=Feet+V.up*(heavy?1.06f:1.33f);slashTrail=heavy?.21f:.14f;
  hero.cast=1;hero.lunge=heavy?1:.54f;
  if(attackPet&&!Hunting||Mathf.Abs(victim.y-lift)>2.25f||
   Flat(player-victim).magnitude>(attackPet?4.45f:3.85f)||V.Dot(punchDir,Aim(player,victim))<.41f)return;
  float amount=fist switch{1=>30,2=>34,3=>67,4=>93,_=>116};
  V contact=V.Lerp(punchAt,victim+V.up*1.23f,.64f);
  fx.Burst(contact,heavy?Gold:Ice,heavy?.78f:.36f);
  energy=Mathf.Min(100,energy+(heavy?10:5));
  hitStop=heavy?.061f:.027f;shake=heavy?.164f:.062f;impactZoom=heavy?6:2;
  Sound(4,heavy?.77f:.44f);
  if(fist==5||fist==4){
   if(fist==5)ripostes++;else uppercuts++;
   for(int i=0;i<9;i++){
    V d=Quaternion.AngleAxis(i*40,cam.transform.forward)*cam.transform.up;
    V elbow=contact+d*1.7f+cam.transform.right*.53f;
    fx.Segment(contact,elbow,.15f,Red);fx.Segment(elbow,contact+d*4,.091f,Gold);
   }
   Wave(contact,fist==5?Violet:Gold,4.8f);
   hitStop=.092f;Sound(7,.46f);
  }
  if(auto){meleeHits++;if(heavy)finishers++;}
  if(attackPet)StrikeBeast(-1,punchDir,Gold,amount);
  else{
   if(heavy){
    boss=Clamp(boss+punchDir*(fist==4?.72f:1.67f));jabWait=Mathf.Max(jabWait,.69f);
    handWind=0;enemyHandCD=.59f;
    if(fist==4)bossLift=Mathf.Min(14,bossLift+3.7f);
    if(fist==5){inv=.29f;recovery=Mathf.Max(recovery,.6f);}
   }
   Hit(amount,Gold);
  }
 }
 void PoseStrikes(){
  if(handWind>0){
   enemy.body.localRotation=Quaternion.Euler(-9,handStep==2?-39:39,4);
   enemy.hands[handStep%2].localRotation=Quaternion.Euler(45,0,handStep%2==1?48:-48);
  }
  if(strikeTimer<=0&&slashTrail<=0)return;
  float k=strikeTimer>0?-.46f:Mathf.Clamp01(slashTrail/(fist>=3?.21f:.14f));
  float sign=hero.side==0?-1:1;
  hero.body.localRotation=Quaternion.Euler(fist==4?-19*k:12*k,sign*(fist==3?64:34)*k,-sign*8*k);
  hero.hands[hero.side].localRotation=Quaternion.Euler(fist==4?-152*k:-94*k,sign*17*k,sign*23);
  hero.hands[1-hero.side].localRotation=Quaternion.Euler(-54,-sign*23,-sign*15);
  if(fist==3||fist==5)hero.feet[hero.side].localRotation=Quaternion.Euler(-106*k,-sign*27,sign*16);
 }
}
}
