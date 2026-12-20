using UnityEngine;
using V=UnityEngine.Vector3;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
namespace RainCity {
public partial class Duel {
 float testClimb,maxLift;
 int blocks,brokenCount,penetrations,escaped;
 bool testingRange,rangeSafe,testingBeast,savedWard,didSwitch;
 bool testFist,testGuard,testRestore,testParry,testingHands;
 int burnCount,rebuilds,meleeHits,finishers,parries,compressions;
 bool rested,blockedCast,wonByFist;
 int testPhase;
 void TestHands(){
  if(elapsed>13){Debug.LogError("[hands] Timeout phase "+testPhase);Application.Quit(11);return;}
  if(testPhase==0){
   if(jabWait>0&&jabWait<.145f&&elapsed<1){testGuard=true;testParry=true;}
   if(elapsed>.27f&&elapsed<.58f){testLeft=true;testUlt=true;}
   if(elapsed>.64f&&elapsed<.76f)blockedCast=Dry&&shots.Count==0&&ultimate<=0;
   if(elapsed>.89f&&elapsed<2.54f)testFist=true;
   if(elapsed>1.67f&&elapsed<1.89f)ShotAt("melee");
   if(elapsed>5.05f){
    rested=!Dry&&trauma==0;
    player=V.back*3;boss=V.zero;energy=100;inv=0;OpenCourt();Expand();testPhase=1;
   }
   return;
  }
  if(testPhase==1){
   if(clash>0&&!compressed){testUlt=true;return;}
   if(compressed&&clash>0){
    truceSeen|=enemyField>0&&altar.activeSelf&&wall.activeSelf&&!stage.activeSelf&&cam.cullingMask==cityMask;
    if(pressure<.953f)ShotAt("compact");
    if(pressure<.89f)testFist=true;
    return;
   }
   wonByFist=ultimate>0&&enemyBurn>0&&clashDamage>=BreakDamage;
   testPhase=2;ultimate=0;Exhaust();return;
  }
  if(Dry){testRestore=true;return;}
  if(trauma<Limit){Exhaust();return;}
  energy=100;Expand();
  bool ok=rested&&blockedCast&&wonByFist&&parries>0&&finishers>=2&&compressions>0&&Sealed&&ultimate==0&&energy==100;
  Debug.Log($"[hands] PASS={ok} blockedCast={blockedCast} natural={rested} fists={meleeHits} finishers={finishers} parries={parries} compressed={compressions} brokeByFist={wonByFist} resets={trauma} sealed={Sealed}");
  if(!ok){Application.Quit(12);return;}
  testingHands=false;ResetRound();
  player=V.back*9;boss=V.zero;BeginFight();pitch=12;OpenCourt();player=anchor-V.forward*(Reach+4);testingRange=true;
 }
 int calls,beastHits,resistedHits,beastKills,slams,fieldBreaks;
 bool manualView,freeShot,closedCheck,openCheck;
 bool auto,testDash,testLeft,testRight,testNext,testUlt;
 int fusions,attempt,testBlinks;
 bool counterSeen,skipReadback,sealLost;int barrageCount,echoes,reads,speeches;
 List<float> liveFrames=new(2200);
 Vector2 testMove;
 string dest;
 HashSet<string> captures=new();
 List<float> frames=new List<float>(12000);
 bool fieldUsed,chargedSeen;
 Mode lastMode;float nextLog;bool drill;
 void InitTest(){
  auto=Array.Exists(Environment.GetCommandLineArgs(),x=>x=="-dueltest"||x=="-walktest");
  if(!auto)return;
  drill=Array.Exists(Environment.GetCommandLineArgs(),x=>x=="-drill");
  if(!Fighter.CheckLayout())throw new InvalidDataException("Outfit validation failed");
  dest=Path.Combine(Application.persistentDataPath,"verification");Directory.CreateDirectory(dest);
  Debug.Log("[duel] testing "+dest);
  Debug.Log($"[duel] fpsLimit={Application.targetFrameRate} gpu={SystemInfo.graphicsDeviceName}");
 }
 void ShotAt(string label){
  if(!captures.Add(label))return;
  skipReadback=true;
  if(qa)SaveFrame(label);else ScreenCapture.CaptureScreenshot(Path.Combine(dest,label+".png"));
 }
 void TestUpdate(float dt){
  testClimb=0;testMove=Vector2.zero;testDash=testLeft=testRight=testUlt=testNext=false;
  testFist=testGuard=testParry=testRestore=false;
  if(showTest>0){CheckShow();return;}
  if(drill){
   drill=false;
   ResetRound();player=V.back*9;boss=V.zero;BeginFight();recovery=36;pitch=9;
   nextLog=0;testingBeast=true;CallBeast();return;
  }
  if(testingHands){TestHands();return;}
  if(testingBeast){
   testRestore=Dry;
   if(elapsed<1.08f)testMove=Vector2.down;
   if(handWind>0&&handWind<.13f&&elapsed<2)testGuard=testParry=true;
   if(elapsed>6.4f&&elapsed<7.33f)testMove=Vector2.down;
   if(elapsed>7.75f&&elapsed<8.7f){testFist=true;if(V.Distance(Feet,BeastFeet)>3)testMove=Vector2.up;}
   if(elapsed>nextLog){nextLog=elapsed+1;Debug.Log($"[trial] {elapsed:F2} ward={study[3]:F2} hp={vitality} blue={study[0]:F2} red={study[1]:F2}");}
   if(Hunting&&!didSwitch){
    CycleTarget();didSwitch=true;
   }
   if(elapsed>1.72f&&elapsed<2)ShotAt("guardian");
   if(elapsed>2.02f&&elapsed<2.25f)testUlt=true;
   if(elapsed>2.42f&&elapsed<2.8f)ShotAt("guardian-field");
   if(elapsed>2.52f&&elapsed<7.24f)testLeft=true;
   if(elapsed>7.44f&&elapsed<7.66f)testRight=true;
   if(elapsed>8.91f)testLeft=testRight=true;
   if(elapsed>12&&Present){testLeft=false;testRight=false;testFist=true;testMove=Vector2.up;}
   if(!Present||elapsed>16){
    bool success=didSwitch&&beastKills>0&&savedWard&&resistedHits>0&&fieldBreaks>0&&!aimBeast&&study[0]>=1&&study[1]>0;
    Debug.Log($"[beast] PASS={success} hits={beastHits} resisted={resistedHits} kills={beastKills} wardKept={savedWard} fieldBreaks={fieldBreaks} blue={study[0]:F2} red={study[1]:F2}");
    if(!success){Application.Quit(9);return;}
    testingBeast=false;ResetRound();
    if(Present||study[0]>0||beast.root.gameObject.activeSelf){Application.Quit(10);return;}
    player=V.back*3;boss=V.zero;BeginFight();pitch=10;locked=true;
    testingHands=true;Exhaust();FatigueEnemy();
   }
   return;
  }
  if(testingRange){
   if(elapsed<.61f)testClimb=1;
   if(elapsed<.79f){
    rangeSafe=hp==100&&!Inside;
    if(elapsed>.66f)ShotAt("escape");
    return;
   }
   testMove=Vector2.up;
   if(elapsed<1.67f)return;
   bool ok=rangeSafe&&escaped>=1&&Inside&&hp<98&&lift>2;
   Debug.Log($"[duel] radiusCheck={ok} outsideSafe={rangeSafe} reentryHp={hp} lift={lift:F1}");
   if(!ok){Application.Quit(7);return;}
   testingRange=false;StartShow(1);return;
  }
  if(mode==Mode.Fight&&elapsed>nextLog){
   nextLog=elapsed+1;Debug.Log($"[trace] {elapsed:F1} turn={turn} pattern={pattern} hp={hp} boss={armor} energy={energy} field={fieldSide} dist={(Feet-Opponent).magnitude:F1} guard={vitality} reads={reads} echoes={echoes}");
  }
  if(lastMode!=mode){nextLog=0;Debug.Log($"[duel] t={Time.realtimeSinceStartup} state={mode} hp={hp} boss={armor} turn={turn}");lastMode=mode;}
  if(mode==Mode.Walk){
   testMove=Vector2.up;
   if(attempt==0&&elapsed>.7f&&elapsed<1.48f)testClimb=1;
   if(attempt==0&&elapsed>1.65f)ShotAt("flight");
   if(elapsed>2.04f)testClimb=-1;
  }else if(mode==Mode.Talk){
   if(elapsed>.58f)ShotAt(step==1?"player":"challenger");
   if(elapsed>.77f)testNext=true;
  }else if(mode==Mode.Fight){
   if(elapsed>1.3f){
    frames.Add(Time.unscaledDeltaTime);
    if(!skipReadback)liveFrames.Add(Time.unscaledDeltaTime);
   }
   skipReadback=false;
   if(attempt==0){
    testRestore=Dry;
    if(elapsed<.134f){
     manualView|=!locked;
     if(!locked)ToggleLock();
     testLeft=true;
    }
    else if(elapsed>.155f&&elapsed<.35f)testRight=true;
    else if(elapsed>1.8f&&(blueCD<=0&&redCD<=0||charging)&&!counterSeen&&armor>790&&clash<=0&&fieldSide!=-1)testLeft=testRight=true;
    if(handWind>0&&handWind<.13f&&handStep==3&&clash<=0&&ultimate<=0){
     testGuard=testParry=true;testLeft=testRight=false;
    }
    if(clash>0){
     if(!compressed)testUlt=true;
     testFist=true;
    }
    if(counterSeen){
     if(Hunting&&!aimBeast)CycleTarget();
     testMove=Vector2.up;testFist=true;
     if((Feet-FocusTarget).magnitude>6&&blinkCD<=0)testDash=true;
     if((Feet-FocusTarget).magnitude<3.5f)testMove=Vector2.zero;
    }
    if(!fieldUsed&&elapsed>1.17f)testUlt=true;
    if(fieldSide==1&&ultimate<4.98f){
     ShotAt("domain");
     closedCheck|=stage.activeSelf&&!altar.activeSelf&&cam.cullingMask==(1<<StageLayer)&&(LimitHero(seal+V.forward*50)-seal).magnitude<=Prison;
     if(elapsed<2.7f)testClimb=1;
     if(elapsed>3.8f)testClimb=-1;
    }
    if(fieldSide==-1&&enemyField<CourtTime-.18f){
     ShotAt("barrage");
     openCheck|=!stage.activeSelf&&altar.activeSelf&&cam.cullingMask==cityMask;
    }
    if(fieldSide==-1&&enemyField<CourtTime-.30f&&barrageCount>0&&energy>=99.9f)testUlt=true;
    if(fieldSide==2&&clash<5.94f){
     ShotAt("clash");
     truceSeen|=enemyField>0&&altar.activeSelf&&wall.activeSelf&&!stage.activeSelf&&cam.cullingMask==cityMask;
    }
    if(pattern==2&&predicted&&warning>.4f&&warning<.69f)ShotAt("ambush");
    if(!counterSeen&&warning>.04f&&warning<.21f&&pattern!=3&&blinkCD<=0){testDash=true;testMove=pattern==2&&predicted?Vector2.left:Vector2.right;}
    if(charge>.7f)chargedSeen=true;
    if(pattern==1&&warning>.31f&&warning<.68f)ShotAt("crosscut");
   }
   if(attempt==1&&elapsed<.35f){
    yaw=145;testLeft=true;
    foreach(var q in shots)if(!q.guided&&V.Dot(q.v,Aim(player,boss))<0)freeShot=true;
   }
   if(heating&&enemyField<2.7f)ShotAt("furnace");
   if(attempt==1&&elapsed>.4f&&!locked)ToggleLock();
   if(attempt==1&&handWind>0&&handStep==3&&handWind<.15f&&!sealLost)testGuard=testParry=true;
   if(attempt==1&&pattern==3&&warning>.2f&&energy>=99.9f&&!sealLost)testUlt=true;
  }else if(mode>=Mode.Win){
   if(Speaking&&speeches==attempt){speeches++;Debug.Log("[duel] epilogue "+mode+" "+(mode==Mode.Win?"这一次，算你赢。":Farewell));}
   if(elapsed>EndAt+.2f){
    if(!cut||fieldSide!=0){Application.Quit(6);return;}
    if(attempt==0&&mode==Mode.Win){attempt++;ResetRound();return;}
    Debug.Log($"[beast] real fights summons={calls} slams={slams}");
    bool features=calls>=2&&slams>0&&manualView&&freeShot&&closedCheck&&openCheck&&maxLift>3&&blocks>0&&brokenCount>0&&penetrations>0;
    Debug.Log($"[duel] mechanics={features} free={manualView} aimedAway={freeShot} closed={closedCheck} open={openCheck} altitude={maxLift:F1} blocked={blocks} breached={brokenCount} bypass={penetrations}");
    frames.Sort();liveFrames.Sort();
    Debug.Log($"[duel] FINAL mode={mode} wins={attempt} fusions={fusions} charge={chargedSeen} field={fieldUsed} counter={counterSeen} broken={sealLost} reads={reads} echoes={echoes} lines={speeches} pulses={barrageCount} blinks={testBlinks} silent={silentRun} frames={frames.Count} avg={1/frames.Average():F1} p95ms={frames[(int)(frames.Count*.95f)]*1000:F2} noReadbackFPS={1/liveFrames.Average():F1} liveP95ms={liveFrames[(int)(liveFrames.Count*.95f)]*1000:F2} vertices={fx.PeakVertices} dropped={fx.Dropped}");
    bool passed=features&&attempt==1&&mode==Mode.Loss&&fieldUsed&&counterSeen&&sealLost&&echoes>=2&&speeches==2&&barrageCount>=4&&chargedSeen&&fusions>0&&testBlinks>0&&silentRun&&fx.Dropped==0;
    if(!passed){Application.Quit(4);return;}
    // Real movement, no teleports between pulses. Re-enter at the same height.
    ResetRound();player=V.back*9;boss=V.zero;BeginFight();recovery=36;pitch=9;
    nextLog=0;testingBeast=true;CallBeast();return;
   }
  }
  if(Time.realtimeSinceStartup>167){Debug.LogError("[duel] Timeout");Application.Quit(3);}
 }
}
}