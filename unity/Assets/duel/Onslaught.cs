using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;

namespace RainCity {
public partial class Duel {
 float bossLift,handWind,enemyHandCD,impactZoom,detonation;
 int handStep,closeAttacks,fireBursts,ticksHit;
 V handTarget,emberAt;
 bool heating,furnaceFired,courtSeen;
 V Opponent=>boss+V.up*bossLift;
 struct Scar {public V p,d;public float age,length;}
 readonly Scar[] scars=new Scar[26];
 int scarCursor;
 void ResetShow(){
  if(flame)flame.SetActive(false);
  handWind=bossLift=enemyHandCD=detonation=impactZoom=0;
  handStep=0;heating=furnaceFired=courtSeen=false;
  cardTime=0;queue.Clear();System.Array.Clear(scars,0,scars.Length);
 }
 void CutLine(V p,V dir,float length){
  scars[scarCursor++%scars.Length]=new Scar{p=p,d=dir.normalized,length=length,age=.31f};
 }
 void CombatFx(float dt){
  impactZoom=Mathf.MoveTowards(impactZoom,0,dt*25);
  for(int i=0;i<scars.Length;i++){
   ref Scar s=ref scars[i];if(s.age<=0)continue;
   s.age-=dt;float k=Mathf.Max(0,s.age/.31f);
   V a=s.p-s.d*s.length*k,b=s.p+s.d*s.length*Mathf.Min(1,(1-k)*5);
   fx.Segment(a,b,.27f*k,Fade(Red,k*.59f));
   fx.Segment(a,b,.069f*k,Fade(Color.white*7,k));
   fx.Star(b,.15f*k,Gold);
  }
  if(detonation>0){
   detonation=Mathf.Max(0,detonation-dt);
   float r=1-detonation/1.18f;
   float bloom=Mathf.SmoothStep(.23f,1,r*3);
   if(!flame){
    plume=new Material(Resources.Load<Shader>("pyre"));
    var sheet=new Batch();
    sheet.Quad(V.up*.5f,V.right,V.up,Color.white);
    flame=sheet.Draw("Cinder storm",transform,plume);flame.layer=StageLayer;
   }
   plume.SetFloat("_Age",r);flame.SetActive(detonation>0);
   flame.transform.SetPositionAndRotation(emberAt-V.up*.45f,Quaternion.LookRotation(Aim(cam.transform.position,emberAt)));
   flame.transform.localScale=new V(21*bloom,16*bloom+r*3,1);
   for(int i=0;i<9;i++){
    float a=i*2.4f+r*2;
    V d=new V(Mathf.Cos(a),0,Mathf.Sin(a));
    V p=emberAt+d*(2+r*6);
    fx.Pop(p,d*5+V.up*(8+16*Mathf.Sin(r*Mathf.PI)),i%2==0?Red:Gold,(1-r)*.44f,.44f);
   }
  }
 }
 Material plume;
 GameObject flame;
 void FlightAI(float dt){
  enemyHandCD-=dt;
  peakFlight=Mathf.Max(peakFlight,bossLift);
  float goal=enemyBurn>0?0:lift;
  if(heating)goal=Mathf.Min(14,lift+3.4f);
  if(!heating&&!Enclosed&&enemyBurn<=0&&warning<=0&&handWind<=0&&echoWait<=0&&V.Distance(boss,player)>6)
   goal=Mathf.Max(goal,3.4f+1.6f*Mathf.Sin(now*2.4f));
  if(west&&(Mathf.Abs(boss.z-54)<6||Mathf.Abs(boss.z+61)<7.6f))goal=Mathf.Min(5.8f,goal);
  bossLift=Mathf.MoveTowards(bossLift,goal,dt*13.7f);
  if(bossLift>.15f){
   fx.Ring(Opponent,.82f,.045f,Red,V.up,32,.74f,-now*5);
   fx.Pop(Opponent,V.down*4,Gold,.11f,.33f);
  }
 }
 // Close combat is independent of spell recovery and still runs in a clash.
 void CloseIn(float dt,bool chase){
  if(handWind<=0){
   var to=Aim(boss,player);
   if(V.Distance(player,boss)>2.95f){
    boss=Clamp(V.MoveTowards(boss,player-to*2.55f,dt*(phase2?15:12)));
    enemyMove=1;
   }
   if(enemyHandCD>0||V.Distance(Feet,Opponent)>4.1f||(!chase&&warning>0))return;
   handStep=handStep%3+1;handWind=handStep==3?.46f:.29f;handTarget=Feet;
   enemy.side=handStep%2;Sound(6,.26f);
  }
  handWind=Mathf.Max(0,handWind-dt);
  V dir=Aim(boss,handTarget),side=V.Cross(V.up,dir);
  Mark(handTarget,handWind/(handStep==3?.46f:.29f),handStep==3?2.25f:1.66f,handStep==3?Red:Gold);
  if(handWind>.14f)return;
  boss=Clamp(V.MoveTowards(boss,Flat(handTarget)-dir*1.98f,dt*19));
  if(handWind>0)return;
  closeAttacks++;enemy.lunge=enemy.cast=1;
  bool finisher=handStep==3;
  enemyHandCD=finisher?.88f:.24f;
  if(!chase)recovery=finisher?.12f:.29f;
  V p=handTarget+V.up*1.21f;
  if(finisher){
   Slash();
   for(int i=-2;i<=2;i++)CutLine(p+V.up*i*.27f,side+V.up*(.43f*i),3.8f);
  }else fx.Burst(p,Gold,.48f);
  Sound(finisher?7:4,.48f);
  if(V.Distance(Feet,handTarget)<(finisher?2.5f:1.95f)&&V.Distance(Feet,Opponent)<4.45f)
   Hurt(finisher?18:11,false,finisher);
 }
 // Continuous guaranteed cuts are not ordinary impacts: no shared hit cooldown,
 // knockback or energy farming. A short blink can skip individual slices.
 void Barrage(float dt){
  enemyField=Mathf.Max(0,enemyField-dt);pulseWait-=dt;
  if(Inside){
   for(int i=0;i<7;i++){
    float a=now*6+i*5.2f;
    V d=new V(Mathf.Cos(a),.39f*Mathf.Sin(a*3),Mathf.Sin(a));
    V point=Feet+V.up*(.32f+i*.37f);
    fx.Segment(point-d*4,point+d*4,.018f,Fade(Red,.54f));
   }
  }
  if(pulseWait<=0){
   pulses++;pulseWait+=SlicePeriod;barrageCount++;
   V p=Inside?Feet:anchor;
   for(int j=0;j<5;j++){
    float q=pulses*11+j*2.33f;
    V side=cam.transform.right+V.up*Mathf.Sin(q);
    V spot=p+V.up*(1.13f+.49f*Mathf.Sin(q*3))+cam.transform.forward*(j*4);
    CutLine(spot,side,3.4f+j*1.6f);
    fx.Pop(spot,V.up*8,Gold,.19f,.31f);
   }
   if(!Inside)escaped++;
   else{
    if((pulses&1)==0)Slash();
    if(inv<=0){
     penetrations++;ticksHit++;hp=Mathf.Max(0,hp-1.45f);
     damage=.14f;shake=.052f;hero.hit=.35f;
     if(hp<=0){Result(false);return;}
    }
   }
  }
  if(!furnaceFired&&enemyField<=3.65f){
   Furnace(dt);if(mode!=Mode.Fight)return;
  }else if(!heating)CloseIn(dt,true);
  if(enemyField<=0){FatigueEnemy();enemy.lunge=1;}
 }
 void Furnace(float dt){
  if(!heating){
   heating=true;handWind=0;emberAt=Feet;Sound(5,.52f);
   Cue(1,"灶，开。",1.67f);
  }
  float remain=enemyField-1.32f;
  if(remain>1.18f){
   emberAt=Feet;
   if(V.Distance(boss,player)<9.7f)boss=Clamp(boss+Aim(player,boss)*dt*7.9f);
  }
  V start=Opponent+V.up*2.35f,end=emberAt+V.up;
  V axis=(end-start).normalized,side=V.Cross(axis,V.up).normalized;
  float k=Mathf.Clamp01(1-remain/2.33f);
  V tip=V.Lerp(start,end,Mathf.Clamp01(1-remain/.38f));
  fx.Orb(tip,.46f+k*.91f,Gold,now);
  fx.Segment(start,tip,.22f,Gold);
  for(int j=-1;j<=1;j+=2){
   V bow=start+side*j*(1+2*k)+axis*1.23f;
   fx.Segment(start-axis*1.8f,bow,.09f,Red);
   fx.Segment(bow,start+axis*2.4f,.14f,Gold);
  }
  V cross=V.Cross(axis,side);
  for(int i=0;i<4;i++){
   V last=tip;
   for(int n=1;n<=15;n++){
    float a=i*Mathf.PI*.5f+.23f*n+now*6;
    V next=tip-axis*(n*.27f)+(side*Mathf.Cos(a)+cross*Mathf.Sin(a))*(.082f*n);
    fx.Segment(last,next,.045f+.092f*k,i%2==0?Red:Gold);
    last=next;
   }
   fx.Pop(last,axis*7,Gold,.26f,.34f);
  }
  Mark(emberAt,1-k,7.4f,Red);
  for(int j=0;j<26;j++){
   float a=j*2.4f+now*3;
   V d=new V(Mathf.Cos(a),0,Mathf.Sin(a));
   fx.Pop(emberAt+d*(7.4f-j%4*.38f),V.up*(4+j%7)-d*2,j%2==0?Red:Gold,.22f,.4f);
  }
  if(remain>0)return;
  heating=false;furnaceFired=true;fireBursts++;detonation=1.18f;impactZoom=11;
  fx.Burst(end,Gold,2.6f);fx.Burst(end,Red,2.4f);
  for(int i=0;i<5;i++)Wave(end+V.up*i*.85f,i%2==0?Red:Gold,11-i);
  Boom();Sound(7,.52f);Sound(2,.52f);shake=.39f;flash=.116f;
  if(Inside&&V.Distance(Feet,emberAt)<7.4f)Hurt(38,true);
 }
}
}
