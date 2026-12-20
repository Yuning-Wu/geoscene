using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Networking;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
using static RainCity.District;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel : MonoBehaviour {
 enum Mode {Walk,Talk,Fight,Win,Loss}
 Mode mode;
 Fighter hero,enemy;
 public Camera sceneCamera;
 Camera cam;
 AudioSource song,sfx,rain;
 AudioClip stepSound;
 AudioClip[] clips=new AudioClip[9];
 Sparks fx;
 static readonly Color Blue=C("199bff",7),Red=C("ff141e",5),Violet=C("bf4eff",8),Gold=C("ffbe47",5),Ice=C("45fcff",4);
 float now,elapsed,yaw,pitch,shake,flash,damage,moveBlend,enemyMove,orbit,hitStop;
 float hp,armor,energy,blinkCD,inv,ultimate,warning,recovery,slow,charge,blueCD,redCD;
 bool cut;
 bool roam,purpleCD;float footstep;
 bool charging,paused,locked,muted,phase2,details;
 int step,pattern,turn,chain;
 float combo,sceneFade,announcement;
 string message="",warningName="";
 V player,boss,target,strikeFrom,strikeDir,cameraAt,face;
 const float Life=1650;
 struct Shot {public bool guided,pet;public V p,v;public int kind;public float time;}
 List<Shot> shots=new();
 struct Blast {public V p;public Color c;public float ttl,size;}
 List<Blast> waves=new();
 struct Digit {public V p;public string label;public Color c;public float ttl;}
 List<Digit> numbers=new();
 static V Flat(V a){a.y=0;return a;}
 static V Aim(V from,V to){V dir=Flat(to-from).normalized;return dir.sqrMagnitude>.1f?dir:V.forward;}
 static V Clamp(V a){return new V(Mathf.Clamp(a.x,-13.15f,13.15f),0,Mathf.Clamp(a.z,-91f,82f));}
 bool silentRun;
 void Awake(){
  // Silence before creating any AudioSource (also covers editor play mode).
  silentRun=Application.isEditor||Application.isBatchMode||Array.Exists(Environment.GetCommandLineArgs(),
    a=>a=="-walktest"||a=="-dueltest"||a=="-silent"||a=="-noaudio");
  muted=silentRun;AudioListener.volume=muted?0:1;
  AudioListener.pause=false;
  QualitySettings.vSyncCount=0;
  bool unattended=Application.isBatchMode||Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-walktest"||a=="-dueltest");
  Application.targetFrameRate=unattended?30:60;
  soundCheck=!silentRun&&Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-soundcheck");
  Application.runInBackground=unattended||soundCheck;
  cam=sceneCamera;
  if(!cam){cam=new GameObject("Follow").AddComponent<Camera>();cam.tag="MainCamera";cam.gameObject.AddComponent<AudioListener>();
   District.Build(transform);}
  if(!survey)District.Setup(transform,cam);fx=new Sparks(transform,cam.transform);
  hero=new Fighter("Player",false,transform);enemy=new Fighter("Opponent",true,transform);
  SetupStage();beast=new PrismBeast(transform,StageLayer);LoadPrints();
  sfx=gameObject.AddComponent<AudioSource>();song=gameObject.AddComponent<AudioSource>();song.loop=true;song.volume=.56f;
  rain=gameObject.AddComponent<AudioSource>();if(!silentRun){
  bell=Design("Resonance",0,1.52f);crack=Design("Edge",1,.21f);roar=Design("Cinder",2,1.94f);
  rain.clip=Resources.Load<AudioClip>("rain");rain.loop=true;rain.volume=.38f;rain.Play();
  stepSound=Resources.Load<AudioClip>("step");
  song.clip=Resources.Load<AudioClip>("nightdrive");for(int i=0;i<9;i++)clips[i]=Resources.Load<AudioClip>("fx"+i);
  string file=Path.Combine(Path.GetDirectoryName(Application.dataPath),"battle.wav");
  if(File.Exists(file))StartCoroutine(Track(file));
  }
  SetupUI();InitTest();
  if(!silentRun)StartCoroutine(Meter());
  else Debug.Log($"[audio] silentRun={silentRun} listenerVolume={AudioListener.volume}");
  if(survey){OpenSurvey();if(auto&&west&&!walkTest){Relight(0);StartDuel();}}else ResetRound();
 }
  IEnumerator Track(string path){
   using var req=UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri,AudioType.WAV);
   yield return req.SendWebRequest();
   if(req.result!=UnityWebRequest.Result.Success){Debug.LogWarning("[audio] track failed: "+req.error);yield break;}
   var clip=DownloadHandlerAudioClip.GetContent(req);
   if(!clip){Debug.LogWarning("[audio] track decoded empty");yield break;}
   // The external track replaces the built-in loop; log it so a run can prove which one played.
   song.clip=clip;song.loop=true;
   Debug.Log($"[audio] track {Path.GetFileName(path)} {clip.length:F1}s {clip.frequency}Hz {clip.channels}ch");
   if(mode==Mode.Fight)song.Play();
  }
 void ResetRound(){
  ResetShow();ResetTactics();ResetCombat();Boundary(0);enemyField=edgeBuffer=dashBuffer=0;ClearBeast();cut=false;
  footstep=0;roam=purpleCD=false;enemy.root.gameObject.SetActive(true);
  hold=lastHold=enemyMove=moveBlend=windup=0;wasBlue=false;
  hero.hit=hero.cast=hero.lunge=enemy.cast=enemy.hit=enemy.lunge=0;
  mode=Mode.Walk;now=elapsed=yaw=orbit=shake=flash=damage=hitStop=0;pitch=7;
  hp=100;armor=Life;energy=100;blinkCD=inv=ultimate=warning=slow=charge=blueCD=redCD=combo=announcement=0;
  charging=paused=phase2=details=false;ResetArena();ResetBeats();step=turn=chain=0;pattern=-1;recovery=.74f;
  sceneFade=.48f;player=new V(1,0,-29);boss=new V(-2,0,5);face=V.forward;
  hero.root.rotation=Quaternion.identity;enemy.root.rotation=Quaternion.Euler(0,180,0);
  shots.Clear();waves.Clear();numbers.Clear();fx.Clear();song.Stop();AudioListener.pause=false;
  Capture(true);Position(1);hero.Pose(0,0,false,1,false);enemy.Pose(0,0,false,1,false);
 }
 void Capture(bool on){
  if(auto||soundCheck)return;
  Cursor.lockState=on?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!on;
 }
 float lastActive;
 bool parked;
 void OnApplicationFocus(bool focus){
  if(soundCheck||auto||Application.isBatchMode||Application.isEditor)return;
  parked=!focus;
  if(cam)cam.enabled=focus;
  Application.targetFrameRate=focus?60:3;
  lastActive=Time.unscaledTime;
  if(viewing){AudioListener.pause=!focus;if(!focus){grab=false;Capture(false);}}
  if(!viewing&&!focus&&hero!=null&&mode<=Mode.Fight)Pause(true);
 }
 void Pause(bool v){details=false;paused=v;AudioListener.pause=v;Capture(!v);}
 void Sound(int i,float gain=.69f){if(clips[i])sfx.PlayOneShot(clips[i],gain);}
 void Say(string s,float duration=1.45f){message=s;announcement=duration;}
 void Wave(V pos,Color color,float size){waves.Add(new Blast{p=pos,c=color,size=size,ttl=.48f});}
 void Blink(V dir){
  if(blinkCD>0)return;
  RememberDodge(dir);
  if(Dry){
   player=LimitHero(player+dir*3.2f);inv=.215f;blinkCD=1.16f;
   Wave(Feet+V.up*.11f,Gold,1.44f);return;
  }
  V to=LimitHero(player+dir*7.6f);
  for(int i=0;i<=15;i++){
   V p=V.Lerp(player,to,i/15f)+V.up*(1+lift);
   fx.Pop(p+R.insideUnitSphere*.7f,V.up*R.Range(1,4),Ice,.17f,.31f);
   if(i%3==0)Wave(p-V.up*.95f,Ice,1.3f);
  }
  if(auto)testBlinks++;if(warning>0&&pattern!=3&&warning<.32f||enemyField>0&&clash<=0&&Inside&&pulseWait<.067f){energy=Mathf.Min(100,energy+16);Say("极限闪避  +16");}
  player=to;blinkCD=1.38f;inv=.415f;shake=.11f;Sound(3);
 }
 void BeginFight(){
  mode=Mode.Fight;elapsed=0;
  V towards=Aim(player,boss);yaw=Mathf.Atan2(towards.x,towards.z)*Mathf.Rad2Deg;
  pitch=5;Sound(5);if(!silentRun)song.Play();announcement=0;
  fx.Burst(boss+V.up*1.4f,Red,1.5f);Wave(boss+V.up*.11f,Red,8);shake=.25f;
 }
 void Result(bool win){
  bossLift=0;cardTime=0;mode=win?Mode.Win:Mode.Loss;elapsed=0;lift=airSpeed=0;ResetTactics();Boundary(0);enemyField=warning=ultimate=0;charging=false;shots.Clear();
  song.Stop();Sound(win?5:7);hitStop=.14f;shake=.15f;flash=.06f;ClearBeast();
  if(win)fx.Burst(boss+V.up,Violet,1.5f);
 }
 void Hit(float amount,Color c){
  if(mode!=Mode.Fight||armor<=0)return;
  BlackFlash(ref amount);
  if(Present){amount*=.58f;linkGlow=.42f;guardHits++;}
  if(clash>0){clashDamage+=amount;if(clashDamage>=BreakDamage)BreakSeal();}
  if(ultimate>0&&c!=Violet)amount*=1.25f;
  armor=Mathf.Max(0,armor-amount);combo=2.7f;chain++;enemy.hit=1;
  numbers.Add(new Digit{p=Opponent+V.up*3.1f+V.right*R.Range(-.52f,.52f),label=((int)amount).ToString(),c=c,ttl=.86f});
  if(ultimate<=0)energy=Mathf.Min(100,energy+amount*.21f);
  if(armor==0)Result(true);
  else if(armor<Life*.5f&&!phase2){phase2=true;Cue(1,"再快一点。别让我先腻了。",1.95f);fx.Burst(boss+V.up,Gold,1.5f);Sound(7);}
 }
 void Hurt(float amt,bool pierce=false,bool contact=false){
  if(mode!=Mode.Fight||inv>0||ultimate>0)return;
  if(!contact&&!pierce&&!shattered&&!Dry&&!(guarding&&parryTime>0)){
   if(Hunting)Study(ShieldTrack,study[ShieldTrack]==0?.07f:.11f);
   wardGlow=.57f;fx.Burst(Feet+V.up+Aim(player,boss),Ice,.46f);
   if(auto)blocks++;return;
  }
  if(!pierce&&guarding){
   if(parryTime>0){
    parryTime=0;counterTime=.68f;hitStop=.072f;inv=.36f;energy=Mathf.Min(100,energy+13);jabWait=1.21f;
    fx.Burst(Feet+V.up,Gold,.72f);Say("精准格挡   +13");if(auto)parries++;return;
   }
   amt=Mathf.Ceil(amt*.32f);
  }
  if(auto&&pierce)penetrations++;
  hp=Mathf.Max(0,hp-amt);damage=.5f;shake=.34f;hero.hit=1;inv=.58f;Sound(4);combo=0;
  player=LimitHero(player+Aim(boss,player)*1.65f);energy=Mathf.Min(100,energy+9);
  if(hp<=0)Result(false);
 }
 void Fire(int kind){
  var dir=locked?Aim(player,FocusTarget):Quaternion.Euler(0,yaw,0)*V.forward; V right=V.Cross(V.up,dir);
  V from=Feet+dir*.94f+right*(kind==0?-.47f:kind==1?.47f:0);
  shots.Add(new Shot{guided=locked,pet=locked&&aimBeast,kind=kind,p=from,v=ShotVector(from)*(kind==0?15:kind==1?34:39),time=2.75f});
  hero.side=kind==0?0:1;hero.cast=1;hero.lunge=.4f;
  purpleCD=kind==2;
  if(kind!=1)blueCD=kind==2?2.9f:.85f;
  if(kind!=0)redCD=kind==2?2.9f:1.18f;
  Sound(kind);if(kind==2){shake=.18f;Say("虚式 · 紫");}
 }
 void Skills(float dt,bool left,bool right,bool ult){
  blueCD=Mathf.Max(0,blueCD-dt);redCD=Mathf.Max(0,redCD-dt);
  if(ultimate<=0&&clash<=0)energy=Mathf.Min(100,energy+dt*4);
  if(Dry)return;
  if(ult)Expand();
  if(mode!=Mode.Fight)return;
  if(left&&right&&blueCD<=0&&redCD<=0){
   if(!charging)Sound(8);charging=true;charge+=dt;
   if(charge>=1.08f){Fire(2);charging=false;charge=0;}
  }else if(charging){charging=false;if(charge>.6f&&blueCD<=0&&redCD<=0)Fire(2);charge=0;}
  else if(left&&!right&&blueCD<=0)Fire(0);
  else if(right&&!left&&redCD<=0)Fire(1);
  if(charging){
   V dir=locked?Aim(player,FocusTarget):Quaternion.Euler(0,yaw,0)*V.forward,side=V.Cross(V.up,dir);
   V p=Feet+V.up*(2.65f+.51f*charge)+dir*.72f-side*1.32f;
   fx.Orb(p,.16f+charge*.48f,Violet,now);
   for(int k=0;k<2;k++){
    Color col=k==0?Blue:Red;
    V arm=Quaternion.AngleAxis(charge*390,dir)*side*(k==0?-1:1);
    V orb=p+arm*(1.54f-charge*1.15f);
    fx.Orb(orb,.32f,col,now);
    fx.Ring(p,(orb-p).magnitude,.051f,col,dir,36,.29f,charge*6.8f+Mathf.PI*k);
    fx.Pop(orb,R.insideUnitSphere*2,col,.086f,.29f);
   }
   fx.Ring(Feet+V.up*.062f,1.68f-charge*.66f,.045f,Violet,V.up,32,.86f,now*6);
  }
  if(ultimate>0){
   for(int i=0;i<5;i++)fx.Ring(player+V.up*(.13f+i*.096f),4+i*4,.072f,Violet,V.up,80,.89f,now*.7f+i);
   for(int i=0;i<40;i++){
    V x=Quaternion.Euler(0,i*9,0)*V.forward*22+player;
    fx.Segment(x,x+V.up*(14+4*Mathf.Sin(now+4*i)),.091f,i%2==0?Ice:Violet);
   }
   V core=boss+V.up*2.15f;
   for(int i=0;i<3;i++){
    V axis=Quaternion.Euler(40+i*55,now*64+i*60,28)*V.up;
    fx.Ring(core,2.16f+i*.22f,.059f,i==1?Ice:Violet,axis,56,.88f,i+now*2);
   }
   fx.Pop(player+R.insideUnitSphere*15,V.up*4,Violet,.15f,1);
  }
 }
 void Missiles(float dt){
  for(int i=0;i<shots.Count;i++){
   var q=shots[i]; q.time-=dt;
   if(q.guided)q.v=V.RotateTowards(q.v,((q.pet&&Hunting?BeastFeet:Opponent)-q.p).normalized*q.v.magnitude,dt*3.3f,0);
   q.p+=q.v*dt;shots[i]=q;
  }
  for(int i=shots.Count-1;i>=0;i--){
   var a=shots[i];if(a.kind!=1)continue;
   int j=-1;
   for(int n=0;n<shots.Count;n++)if(shots[n].kind==0&&(shots[n].p-a.p).sqrMagnitude<4.41f){j=n;break;}
   if(j<0)continue;
   a.kind=2;a.v=a.v.normalized*44;shots[i]=a;shots.RemoveAt(j);if(j<i)i--;
   Wave(a.p+V.up,Violet,4);fx.Burst(a.p+V.up,Violet);Sound(2);Say("相消 · 紫");fusions++;
  }
  for(int i=shots.Count-1;i>=0;i--){
   var q=shots[i];Color color=q.kind==0?Blue:q.kind==1?Red:Violet;
   V p=q.p+V.up*1.39f;
   fx.Orb(p,q.kind==2?1.02f:.53f,color,now);
   fx.Segment(p,p-q.v*Mathf.Min(.12f,2.75f-q.time),.21f,color);
   fx.Pop(p,R.insideUnitSphere*4,color,.18f,.4f);
   V stepV=q.v*dt;
   float travel=Mathf.Max(.00001f,stepV.sqrMagnitude);
   float BossDistance(V pos){
    float closest=Mathf.Clamp01(V.Dot(q.p-pos,stepV)/travel);
    return (q.p-stepV*closest-pos).sqrMagnitude;
   }
   float mainDistance=BossDistance(Opponent);
   float petDistance=Hunting?BossDistance(BeastFeet):float.PositiveInfinity;
   if((!q.guided?petDistance<mainDistance:q.pet||coverTime>0)&&petDistance<(q.kind==2?6.25f:2.79f)){
    shots.RemoveAt(i);StrikeBeast(q.kind,q.v,color);continue;
   }
   if((!q.guided||!q.pet||!Hunting)&&mainDistance<(q.kind==2?6.25f:2.1025f)){
    shots.RemoveAt(i);bool purple=q.kind==2;
    fx.Burst(p,color,purple?1.85f:.84f);Wave(boss+V.up*.12f,color,purple?8:3.6f);
    Sound(purple?7:4,.58f);shake=purple?.29f:.105f;
    if(purple){
     hitStop=.057f;flash=.105f;
     for(int k=1;k<=7;k++){
      V x=p+q.v.normalized*k*1.35f;
      Wave(x-V.up*1.2f,Violet,4.7f-k*.39f);
      for(int n=0;n<9;n++)fx.Pop(x+R.insideUnitSphere, q.v*.22f+R.insideUnitSphere*13,n%3==0?Ice:Violet,.38f,.52f);
     }
    }
    if(q.kind==0){boss=Clamp(boss+Aim(boss,player)*Mathf.Min(2.8f,Mathf.Max(0,V.Distance(player,boss)-3)));slow=1.2f;}
    if(q.kind==1)boss=Clamp(boss+q.v.normalized*2.45f);
    Hit(purple?238:q.kind==0?42:64,color);if(mode!=Mode.Fight)return;
   }else if(q.time<=0||q.p.y< -1.37f)shots.RemoveAt(i);
  }
 }

 void Update(){
  if(parked||soundCheck||uiProof)return;
  if(!silentRun)song.volume=Mathf.MoveTowards(song.volume,cardTime>0?.17f:heating?.3f:.40f+.34f*aura,Time.unscaledDeltaTime*2);
  float real=Mathf.Min(.048f,Time.unscaledDeltaTime);
  var kb=Keyboard.current;var mouse=Mouse.current;
  if(!auto){
   if(!viewing||interludeTime>=0||(kb!=null&&kb.anyKey.isPressed)||
     (mouse!=null&&(mouse.delta.ReadValue().sqrMagnitude>0||mouse.leftButton.isPressed)))lastActive=Time.unscaledTime;
   int rate=paused||details||Time.unscaledTime-lastActive>5f?20:60;
   if(Application.targetFrameRate!=rate)Application.targetFrameRate=rate;
  }
  if(!silentRun&&Application.isFocused&&kb!=null&&kb.mKey.wasPressedThisFrame){muted=!muted;AudioListener.volume=muted?0:1;}
  if(viewing){SurveyInput(real,kb,mouse);return;}
  if(survey&&!auto&&kb!=null&&kb.tabKey.wasPressedThisFrame){OpenSurvey();return;}
  if(!paused&&!details&&cardTime>0){
   AdvanceCard(real,kb!=null&&(kb.enterKey.wasPressedThisFrame||kb.spaceKey.wasPressedThisFrame)
    ||mouse!=null&&mouse.leftButton.wasPressedThisFrame);
   return;
  }
  if(auto)TestUpdate(real);

  if(!auto&&kb!=null&&kb.escapeKey.wasPressedThisFrame){
   if(mode>=Mode.Win){Application.Quit();return;}
   details=false;Pause(!paused);
  }
  if(kb!=null&&kb.rKey.wasPressedThisFrame&&(paused||mode>=Mode.Win&&elapsed>EndAt)){ResetRound();return;}
  if(paused){if(kb!=null&&kb.qKey.wasPressedThisFrame)Application.Quit();return;}
  if(!auto&&kb!=null&&kb.hKey.wasPressedThisFrame&&mode<=Mode.Fight){details=!details;AudioListener.pause=details;Capture(!details);}
  if(details)return;
  if(!auto&&kb!=null&&mode==Mode.Walk&&kb.fKey.wasPressedThisFrame){
   roam=!roam;enemy.root.gameObject.SetActive(!roam);fx.Clear();Sound(8);
   if(!roam){ResetRound();return;}
  }
  // Do not drop a dodge or a counter during the impact freeze.
  if(!auto&&kb!=null){
   if(kb.vKey.wasPressedThisFrame)heavyQueue=.21f;
   if(kb.fKey.wasPressedThisFrame)lightQueue=.17f;
   if(kb.eKey.wasPressedThisFrame)edgeBuffer=.14f;
   if(kb.rKey.wasPressedThisFrame&&mode==Mode.Fight&&Dry)resetQueued=true;
   if(kb.leftShiftKey.wasPressedThisFrame||kb.rightShiftKey.wasPressedThisFrame)dashBuffer=.14f;
  }
  if(!auto&&Speaking&&kb!=null&&kb.spaceKey.wasPressedThisFrame)elapsed=EndAt;
  if(hitStop>0){hitStop-=real;return;}
  float dt=real;now+=dt;elapsed+=dt;
  if(!auto&&mode>=Mode.Win&&elapsed>EndAt&&mouse!=null&&mouse.leftButton.wasPressedThisFrame){ResetRound();return;}
  sceneFade=Mathf.Max(0,sceneFade-dt);shake=Mathf.Max(0,shake-dt);damage=Mathf.Max(0,damage-dt);flash=Mathf.Max(0,flash-dt);announcement-=dt;
  bool endingField=ultimate>0&&ultimate<=dt;
  inv-=dt;slow-=dt;ultimate=Mathf.Max(0,ultimate-dt);blinkCD=Mathf.Max(0,blinkCD-dt);combo-=dt;if(combo<=0)chain=0;
  if(endingField)Exhaust();
  Shader.SetGlobalFloat("_Eclipse",Mathf.Clamp01(Mathf.Min(ultimate,5.5f-ultimate)*3));
  Vector2 axis=Vector2.zero;bool dash=false,left=false,right=false,ult=false,go=false;
  if(auto){axis=testMove;dash=testDash;left=testLeft;right=testRight;ult=testUlt;go=testNext;}
  else if(kb!=null&&mouse!=null){
   axis=new Vector2((kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0),(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0));
   dash=dashBuffer>0&&blinkCD<=0;
   dashBuffer=dash?0:Mathf.Max(0,dashBuffer-dt);
   left=mouse.leftButton.isPressed||mouse.leftButton.wasPressedThisFrame;
   right=mouse.rightButton.isPressed||mouse.rightButton.wasPressedThisFrame;
   ult=edgeBuffer>0;edgeBuffer=0;
   go=kb.spaceKey.wasPressedThisFrame||mouse.leftButton.wasPressedThisFrame||kb.enterKey.wasPressedThisFrame;
   if(kb.qKey.wasPressedThisFrame&&mode==Mode.Fight)ToggleLock();
   if(mode==Mode.Fight&&(kb.tKey.wasPressedThisFrame||mouse.middleButton.wasPressedThisFrame))CycleTarget();
   if(mode==Mode.Walk||mode==Mode.Fight){
    var md=mouse.delta.ReadValue();pitch=Mathf.Clamp(pitch+md.y*-.072f,-12f,72f);
    if(mode==Mode.Walk||!locked)yaw+=md.x*.117f;
   }
  }
  V dir=Aim(player,locked?FocusTarget:boss);
  float dist=V.Distance(player,boss);moveBlend=0;
  if(mode==Mode.Walk||mode==Mode.Fight){
   bool fight=mode==Mode.Fight;
   if(fight&&locked)yaw=Mathf.LerpAngle(yaw,Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg,1-Mathf.Exp(-dt*12));
   V facing=Quaternion.Euler(0,yaw,0)*V.forward;
   V movement=Quaternion.Euler(0,yaw,0)*new V(axis.x,0,axis.y).normalized;
   float climb=auto?testClimb:kb==null?0:(kb.spaceKey.isPressed?1:0)-(kb.leftCtrlKey.isPressed||kb.cKey.isPressed?1:0);
   bool fistKey=fight&&(heavyQueue>0||lightQueue>0||(auto?testFist:kb!=null&&kb.fKey.isPressed));
   bool guardKey=fight&&(auto?testGuard:kb!=null&&kb.gKey.isPressed);
   if(fight)CombatTick(dt,fistKey,guardKey,auto?testParry:kb!=null&&kb.gKey.wasPressedThisFrame,auto?testRestore:resetQueued);
   resetQueued=false;
   if(fight&&mode!=Mode.Fight){SyncStage();return;}
   if(Dry||guardKey||fistKey||strikeTimer>0){left=right=false;charging=false;charge=lastHold=hold=0;}
   Fly(dt,Dry?-1:climb);
   if(fight)Ward(dt);
   moveBlend=movement.magnitude;
   float speed=fight?(charging?3.2f:8.4f):(!roam&&dist<20?3.05f:5.85f);
   if(lift>.1f)speed=charging?5.4f:11.4f;
   if(guarding)speed*=.45f;
   if(dash)Blink(moveBlend>0?movement:(fight&&locked?V.Cross(V.up,dir):facing));
   player=LimitHero(player+movement*dt*speed);
   footstep-=dt;
   if(lift<.05f&&moveBlend>.1f&&footstep<=0&&inv<=0){
    footstep=Mathf.Clamp(1.56f/speed,.225f,.42f);
    if(stepSound)sfx.PlayOneShot(stepSound,fight?.20f:.41f);
    Wave(player+V.up*.047f,Fade(Ice,.23f),.46f);
   }
   if(fight||moveBlend>0)face=fight?(locked?dir:facing):movement;
   if(!fight&&!roam&&V.Distance(player,boss)<11.8f){mode=Mode.Talk;lift=airSpeed=0;elapsed=0;step=0;Sound(8);pitch=7;}
   if(fight){
    // A small chord window lets a two-button press pre-empt single shots.
    hold=left||right?hold+dt:0;
    if(hold>.072f||left&&right||ult||charging)Skills(dt,left,right,ult);
    else {Skills(dt,false,false,false);if(!Dry&&hold==0&&lastHold>0&&lastHold<=.072f){
      if(wasBlue&&blueCD<=0)Fire(0);else if(!wasBlue&&redCD<=0)Fire(1);
    }}
    lastHold=hold;wasBlue=left;
    if(Hunting&&ultimate<=0)Protect(dt);
    Missiles(dt);if(mode==Mode.Fight)BeatUpdate(dt);if(mode==Mode.Fight)BeastUpdate(dt);if(mode==Mode.Fight)Boss(dt);if(mode==Mode.Fight)CombatFx(dt);
    if(Mathf.Abs(lift-bossLift)<2.2f&&V.Distance(player,boss)<2.45f)boss=Clamp(player+Aim(player,boss)*2.5f);
    if(Enclosed)boss=seal+V.ClampMagnitude(boss-seal,WallRadius-.6f);
   }
  }else if(mode==Mode.Talk){
   face=dir;
   if(elapsed>.25f&&(go||elapsed>2.36f)){step++;elapsed=0;Sound(8);if(step==3){BeginFight();}}
  }
  SyncStage();Position(dt);
  enemy.guard=Mathf.MoveTowards(enemy.guard,warning>0||echoWait>0||clash>0?1:0,dt*6);
  hero.Pose(now,lift>.1f?0:moveBlend,charging,dt,false,lift,moveBlend);enemy.Pose(now,bossLift>.1f?0:mode==Mode.Fight?enemyMove:0,warning>0&&pattern==3||heating,dt,mode==Mode.Win,bossLift,enemyMove);
  if(mode==Mode.Fight)PoseStrikes();
  if(mode>=Mode.Win){
   if(detonation>0)CombatFx(dt);
   if(elapsed>CutAt&&!cut){cut=true;Sound(7);Capture(false);shake=.12f;flash=.19f;Debug.Log("[survey] split / "+mode);}
   if(cut&&mode==Mode.Loss){
    float t=elapsed-CutAt;
    hero.Split(t);
    if(t<.37f){
     V a=player+V.up*.878f,cutAxis=V.Cross(V.up,Aim(player,boss));
     fx.Segment(a-cutAxis*10,a+cutAxis*10,.145f*(1-t/.37f),Fade(Violet,.24f));
    }
    if(t<.26f){
     V p=player+V.up*.878f;
     V side=V.Cross(V.up,Aim(player,boss));
     fx.Segment(p-side*6,p+side*6,.046f,Color.white*6);
    }
   }
  }
  if(!roam&&(mode==Mode.Walk||mode==Mode.Fight||mode==Mode.Talk)){
   fx.Ring(boss+V.up*.08f,1.38f,.055f,Red,V.up);
   fx.Ring(boss+V.up*.08f,1.57f,.08f,Gold,V.up,28,.67f,now*2);
   for(int j=0;j<2;j++)fx.Pop(boss+R.insideUnitSphere*1.36f+V.up*.73f,V.up*R.Range(1,4),j==0?Red:Gold,.096f,.64f);
   if(inv>0)fx.Ring(Feet+V.up*.1f,1.26f,.09f,Ice,V.up);
  }
  for(int i=waves.Count-1;i>=0;i--){
   var w=waves[i];w.ttl-=dt;if(w.ttl<=0){waves.RemoveAt(i);continue;}
   float a=w.ttl/.48f;fx.Ring(w.p,w.size*(1-a*a),Mathf.Min(.2f,w.size*.047f)*a,Fade(w.c,a*w.c.a),V.up);waves[i]=w;
  }
  for(int i=numbers.Count-1;i>=0;i--){var n=numbers[i];n.p+=V.up*dt*1.7f;n.ttl-=dt;numbers[i]=n;if(n.ttl<0)numbers.RemoveAt(i);}
  fx.End(dt);
 }
 float lastHold;bool wasBlue;
 void Position(float dt){
  hero.root.position=Feet;enemy.root.position=Opponent;
  hero.root.rotation=Quaternion.Slerp(hero.root.rotation,Quaternion.LookRotation(face),1-Mathf.Exp(-dt*21));
  enemy.root.rotation=Quaternion.LookRotation(Aim(boss,player));
  V focus=Feet+V.up*1.53f;
  var q=Quaternion.Euler(pitch,yaw,0);
  float range=mode==Mode.Walk?4.8f:6.03f;
  V eye=focus+q*new V(.78f,.77f,-range);V look=eye+q*V.forward*11f;
  if(mode==Mode.Fight&&locked){
   float close=1-Mathf.InverseLerp(2.5f,8f,V.Distance(player,FocusTarget));
   eye+=q*V.right*(.95f+.69f*close)+V.up*(.89f+.28f*close);
   look=V.Lerp(look,FocusTarget+V.up*1.8f,.58f);
  }
  if(mode==Mode.Talk){
   V dir=Aim(player,boss);
   bool close=step!=1;V who=close?boss:player;
   eye=who+(close?-dir:dir)*4.36f+V.Cross(V.up,dir)*1.87f+V.up*1.63f;
   look=who+V.up*(close?2.15f:1.5f);
  }
  if(mode>=Mode.Win){
   V forward=Aim(player,boss);
   float dolly=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-CutAt)*.59f));
   eye=player+forward*(4.88f-1.22f*dolly)+V.Cross(V.up,forward)*(2.42f+dolly)+V.up*(1.68f+.55f*dolly);
   look=player+V.up*(1.07f-.41f*dolly)+V.right*(.36f*dolly);
  }
  float over=Mathf.Max(0,Mathf.Abs(eye.x)-13.92f);
  if(over>0){
   eye.x=Mathf.Clamp(eye.x,-13.92f,13.92f);
   if(mode==Mode.Walk||mode==Mode.Fight){
    eye.y+=over*.56f;
    look=V.Lerp(look,focus+q*V.forward*1.3f,Mathf.Clamp01(over/3.8f));
   }
  }
  if(mode==Mode.Walk||mode==Mode.Fight){
   // Constrain the boom to the street, even under a bridge or looking up.
   eye.y=Mathf.Max(.31f,eye.y);
   V boom=eye-focus;
   if(west&&Physics.SphereCast(focus,.21f,boom.normalized,out RaycastHit block,boom.magnitude,1<<8,QueryTriggerInteraction.Ignore))
    eye=focus+boom.normalized*Mathf.Max(.39f,block.distance-.08f);
   if(!locked)look=eye+q*V.forward*11;
   else look=V.Lerp(look,FocusTarget+V.up*1.3f,.72f*Mathf.Clamp01(Mathf.Abs(lift-FocusTarget.y)/5));
  }
  var c=cam.transform;float k=dt>=1?1:1-Mathf.Exp(-dt*(mode==Mode.Talk?10:21));
  c.position=V.Lerp(c.position,eye,k)+R.insideUnitSphere*shake*.48f;
  c.rotation=Quaternion.Slerp(c.rotation,Quaternion.LookRotation(look-eye),k);
  cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,mode>=Mode.Win?41:mode==Mode.Talk?38:mode==Mode.Walk?62:inv>.2f?77:64+impactZoom+7*aura,k);
 }
}
}
