using UnityEngine;
using V=UnityEngine.Vector3;
namespace RainCity {
public partial class Duel {
 int showTest,firstHits,firstFire,firstCatch;
 float peakFlight,priorArmor;
 bool showGood;
 int flashProbes;
 bool truceSeen,linkTest;
 void StartShow(int phase){
  ResetRound();player=V.back*12;boss=V.zero;BeginFight();pitch=7;locked=true;
  showTest=phase;
  if(phase==1){
   firstHits=ticksHit;firstFire=fireBursts;
   OpenCourt();
  }else if(phase==2){
   firstCatch=intercepts;CallBeast();
   priorArmor=armor;Hit(100,Gold);
   linkTest=Mathf.Abs(priorArmor-armor-58)<.01f&&linkGlow>0;
  }else if(phase==4){
   flashProbes=0;player=V.back*15;recovery=3.4f;enemyHandCD=3.4f;
  }else{
   player=V.back*3;recovery=2.63f;enemyHandCD=2.8f;
  }
 }
 void CheckShow(){
  if(mode!=Mode.Fight||elapsed>13){Debug.LogError("[show] failed phase="+showTest);Application.Quit(15);return;}
  if(showTest==1){
   if(handWind>0&&handWind<.13f&&handStep==3)testGuard=testParry=true;
   if(heating&&enemyField<2.7f)ShotAt("furnace");
   if(heating&&enemyField<1.83f){testDash=blinkCD<=0;testMove=Vector2.down;}
   if(detonation>.48f&&detonation<.79f)ShotAt("detonation");
   if(elapsed>8.95f){
    bool good=fireBursts>firstFire&&ticksHit-firstHits>=35;
    Debug.Log($"[show] continuous={ticksHit-firstHits} ignition={fireBursts-firstFire} hp={hp:F1}");
    if(!good){Application.Quit(16);return;}
    StartShow(2);
   }
  }else if(showTest==2){
   if(elapsed>1.18f&&elapsed<1.24f&&blinkCD<=0){testMove=Vector2.down;testDash=true;}
   if(elapsed>1.24f&&elapsed<1.50f)testLeft=true;
   if(coverTime>0&&coverTime<.39f||intercepts>firstCatch)ShotAt("protect");
   if(elapsed>2.24f){
    Debug.Log($"[show] intercepted={intercepts-firstCatch} link={linkTest}");
    StartShow(3);
   }
  }else if(showTest==3){
   if(elapsed<.08f)testFist=true;
   if(elapsed>.26f&&elapsed<.35f&&fist==1)heavyQueue=.19f;
   if(elapsed>.78f&&elapsed<2.4f&&blinkCD<=0){testMove=Vector2.right;testDash=true;}
   if(predicted&&warning>.19f)ShotAt("ambush");
   if(handWind>0&&handWind<.12f)testGuard=testParry=true;
   if(counterTime>0)testFist=true;
   if(elapsed>8.4f){
    showGood=truceSeen&&linkTest&&intercepts>firstCatch&&peakFlight>2&&closeAttacks>0&&leaps>0&&scenes>=3&&uppercuts>0&&ripostes>0&&reads>0&&echoes>0&&fx.Dropped==0;
    Debug.Log($"[show] PASS={showGood} dual={truceSeen} protected={guardHits} height={peakFlight:F1} melee={closeAttacks} dives={leaps} cutins={scenes} launches={uppercuts} ripostes={ripostes} reads={reads} echoes={echoes} dropped={fx.Dropped}");
    StartShow(4);
   }
  }else{
   // Beat drill: walk the fight through all five beats and check the multipliers
   // and the Black Flash actually fire.
   inv=1.2f;
   if(elapsed>.8f)OpenCourt();
   if(elapsed>1.6f&&!called)CallBeast();
   if(elapsed>2.6f&&!shattered)BeginBreach();
   if(elapsed>4.6f&&elapsed<6.6f){
    int want=(int)((elapsed-4.6f)/.26f);
    while(flashProbes<want){flashProbes++;Hit(30.5f,Gold);}
   }
   if(elapsed>6.8f)armor=Mathf.Min(armor,Life*.25f);
   if(elapsed>8.2f){
    bool good=showGood&&(beatMask&31)==31&&flashCount>0&&SpaceCleave;
    Debug.Log($"[beat] PASS={good} mask=0x{beatMask:X} flashes={flashCount} aura={aura:F2} tempo={tempo:F2} force={force:F2} cleave={SpaceCleave} pierce={penetrations} prev={showGood}");
    Application.Quit(good?0:18);
   }
  }
 }
}
}
