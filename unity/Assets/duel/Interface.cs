using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 readonly string[] lines={"五条老师，没问题吧？","会赢的。","那就让我看看，你怎么赢。"};
 readonly int[] lineWho={3,0,1};
 void Gauge(float x,float y,float width,float fill,Color tone,float height=4){
  Bar(x-1,y-1,width+2,height+2,ink);
  Bar(x,y,width,height,Fade(tone,.23f));Bar(x,y,width*Mathf.Clamp01(fill),height,tone);
 }
 void Skill(float x,float y,string key,string title,Color tone,float cooldown,float span){
  Color c=cooldown<=0?tone:Color.Lerp(tone,Hex("aba7aa"),.77f);
  Diamond(x+37,y,26,Fade(ink,.68f));
  Art(sealArt,x+7,y-30,60,60,Fade(c,.85f),-18);
  string cap=cooldown>0?cooldown.ToString("0.0"):title;
  Word(cap,x+37,y,cap.Length>2?15:20,c,1,true,false,72,true);
  Word(key,x+37,y+45,14,snow,1,false);
  if(cooldown>0)Gauge(x+12,y+28,50,1-cooldown/span,tone,2);
 }
 void FightHud(float w,float h,float sc){
  float m=w*.5f;
  VerticalFade(w,h,264,true,.98f);
  float len=Mathf.Min(506,w*.39f),start=m-len/2;
  Word(BeatName,m,36,23,snow,1,true,false,400,true);
  Word("0"+((int)beat+1)+"    /    05",start,39,14,orange,0,false,true);
  Word(Mathf.CeilToInt(armor).ToString(),start+len,38,17,snow,2,true,true);
  Gauge(start,61,len,armor/Life,pink,6);
  for(int i=1;i<5;i++)Bar(start+len*i*.2f,61,2,6,ink);
  Diamond(start-11,64,4,pink);Diamond(start+len+11,64,4,pink);
  Gauge(start,72,len,aura,aura>.75f?pink:orange,1.7f);
  if(Present){
   float x=w-228;
   Art(shade,x-91,11,319,196,Fade(ink,.49f),0,true);
   Word(locked&&aimBeast?"魔虚罗   ·   锁定":"魔虚罗   ·   护主",w-39,41,16,orange,2);
   Gauge(x,62,189,vitality/BeastLife,orange);
   int row=0;
   for(int i=0;i<5;i++)if(study[i]>0){
    float y=83+row++*22;
    Word(StudyNames[i],x,y,14,snow);
    Gauge(x+40,y-1,98,study[i],orange,3);
    Word(study[i]>=1?"适应":(int)(100*study[i])+"%",w-39,y,13,orange,2);
   }
  }
  string prompt="";Color tint=snow;
  if(clash>0){
   prompt=(compressed?"结界压缩":"E 压缩")+"    ·    外壳 "+Mathf.CeilToInt(pressure*100)+"%    ·    压制 "+(int)clashDamage+" / "+BreakDamage;
   Gauge(m-173,116,346,pressure,ice);Gauge(m-173,123,346,clashDamage/BreakDamage,orange,2);
  }else if(enemyField>0){
   tint=Inside?orange:ice;
   prompt=!Inside?"已出界":heating?"灶   ·   离开火圈":("连斩    ·    距边界 "+Mathf.CeilToInt(Reach-Flat(player-anchor).magnitude)+" m"+(CanSeal&&!Dry&&!Sealed&&energy>=99.9f?"    E 争夺":""));
   Gauge(m-112,115,224,enemyField/CourtTime,pink,2);
  }else if(ultimate>0){prompt="封闭领域    "+ultimate.ToString("0.0");tint=lav;}
  else if(handWind>0){prompt=handStep==3?"捌    ·    触身斩":"近身";tint=orange;}
  else if(echoWait>0){prompt="追斩";tint=orange;}
  else if(warning>0){prompt=warningName;tint=pink;Gauge(m-110,115,220,warning/windup,pink,2);}
  else if(announcement>0)prompt=message;
  else if(enemyBurn>0)prompt="敌方熔断   "+enemyBurn.ToString("0.0");
  if(prompt!=""){
   float width=Mathf.Clamp(prompt.Length*17+46,240,504);
   Bar(m-width/2,85,width,30,Fade(ink,.77f));
   Bar(m-width/2,85,2,30,tint);
   Word(prompt,m,100,17,tint,1);
  }
  if(chain>=2){Word(chain+"   HIT",39,53,26,orange,0,true,true);Gauge(40,75,78,combo/2.7f,orange,2);}
  if(!locked){
   float cy=h*.5f;
   Diamond(m,cy,4,ink);Diamond(m,cy,2,snow);
   var pt=cam.WorldToViewportPoint(Opponent+V.up);
   if(pt.z<0||pt.x<.02f||pt.x>.98f||pt.y<.03f||pt.y>.95f){
    bool right=V.Dot(cam.transform.right,boss-player)>=0;
    Word(right?"宿傩  >":"<  宿傩",right?w-24:24,cy,17,orange,right?2:0);
   }
  }
  string status=Dry?"熔断   "+burn.ToString("0.0")+" s":shattered?"屏障已破":breach>0?"屏障瓦解":"屏障";
  Word(status,42,h-98,19,Dry||shattered||breach>0?pink:ice);
  Word(" /  100",344,h-97,14,Fade(snow,.8f),2,false,true);
  Word(Mathf.CeilToInt(hp).ToString(),299,h-101,30,snow,2,true,true);
  Gauge(42,h-73,302,hp/100,hp<28?pink:ice,7);
  Gauge(42,h-58,302,energy/100,lav,3);
  for(int j=0;j<3;j++)Diamond(48+j*18,h-34,4,j<trauma?pink:Fade(snow,.47f));
  Word(locked?"Q 解锁":"Q 锁定",106,h-34,14,snow,0,false);
  Word(muted?"M 静音":"M 有声",202,h-34,14,snow,0,false);
  Word("H 招式",342,h-34,14,snow,2,false);
  {float x=w-490,y=h-85;
  if(Dry){
   Skill(x,y,"F","连击",orange,0,1);Skill(x+93,y,"V","重击",pink,0,1);Skill(x+186,y,"R",Sealed?"封锁":"修复",lav,0,1);
  }else{
   Skill(x,y,"左键","苍",ice,blueCD,purpleCD?2.9f:.85f);
   Skill(x+93,y,"右键","赤",pink,redCD,purpleCD?2.9f:1.18f);
   Skill(x+186,y,"双键","紫",lav,Mathf.Max(blueCD,redCD),2.9f);
  }
  Skill(x+279,y,"Shift",Dry?"撤步":"瞬移",orange,blinkCD,1.38f);
  Skill(x+372,y,"E",Sealed?"封锁":Dry?"熔断":clash>0?compressed?"强化":"压缩":ultimate>0?"展开中":energy<99.9f?(int)energy+"%":CounterWindow?"争夺":"领域",lav,0,1);
  }
  if(charging)Gauge(m-99,h-128,198,charge/1.08f,lav,5);
   if(beat>=Beat.Counter&&flashCharge>0)Word(flashCharge>=1?"黑 闪   就绪":"黑 闪   "+(int)(flashCharge*100)+"%",m,h-186,19,flashCharge>=1?pink:lav,1);
  if(counterTime>0)Word("反击    F",m,h-158,23,orange,1);
  else if(fistChain>0&&fist<=2)Word("V   挑空",m,h-145,16,snow,1);
  foreach(var n in numbers){
   V pt=cam.WorldToScreenPoint(n.p);
   if(pt.z>0)Word(n.label,pt.x/sc,h-pt.y/sc,22,Fade(snow,Mathf.Min(n.ttl*3,1)),1,true,true);
  }
 }
 void DrawDuel(float w,float h){
  float m=w*.5f;
  if(details||paused){Guide(w,h);return;}
  if(mode==Mode.Fight&&cardTime>0){
   Print(w,h,speaker,sentence,cardSpan-cardTime,"新 宿    /    交 锋");return;
  }
  if(flash>0)Bar(0,0,w,h,new Color(.85f,.76f,1,flash*1.4f));
  if(damage>0){for(int i=0;i<20;i++){Bar(0,i*5,w,5,Fade(pink,damage*(1-i/20f)));Bar(0,h-i*5-5,w,5,Fade(pink,damage*(1-i/20f)));}}
  if(mode==Mode.Walk||mode==Mode.Fight){
   bool fight=mode==Mode.Fight;
   VerticalFade(w,h,182,false,.9f);
   if(!fight){
    VerticalFade(w,h,182,true,.81f);
    Art(sealArt,20,22,90,90,Fade(orange,.43f));
    Word("西 新 宿   /   决 战",56,61,31,snow,0,true,false,500,true);
    Word("SHINJUKU     ·     TOKYO",56,94,14,orange,0,true,true);
    Bar(37,h-114,3,49,ice);

    Word(roam?"漫游中  ·  F 返回挑战":"沿主路靠近对手",59,h-89,23,snow);
    Word("空格 升空     C 下降     Shift 瞬移     F 漫游     H 招式",w-38,h-65,17,snow,2);
    Word(survey?"TAB    /    返回实景":"夜 雨    /    AFTER  RAIN",w-38,49,19,snow,2);
    if(!roam){
    V screen=cam.WorldToScreenPoint(boss+V.up*5.95f);
    float x=screen.z<0?(V.Dot(cam.transform.right,boss-player)>0?w-89:89):Mathf.Clamp(screen.x/unit,89,w-89);
    float y=screen.z<0?h*.5f:Mathf.Clamp(h-screen.y/unit,150,h-200);
    Diamond(x,y,11,orange);Diamond(x,y,8,ink);Diamond(x,y,3,orange);
    Word("宿傩   "+Mathf.RoundToInt(V.Distance(player,boss))+" m",x,y-36,19,orange,1);
    if(screen.z<0)Word("转身",x,y+33,14,snow,1);
    }
    Word(survey?"国土地理院 · 全国最新写真（加工） / PLATEAU 2023":"© OpenStreetMap contributors   ·   MLIT Japan / Project PLATEAU 2023   ·   Edited",38,h-19,12,Fade(snow,.8f),0,false,true);
   }else{
    FightHud(w,h,unit);
   }
  }else if(mode==Mode.Talk){
   Print(w,h,lineWho[step],lines[step],elapsed,"新 宿    /    序");
  }else{
   bool won=mode==Mode.Win;
   if(elapsed<1.5f)Word(won?"胜。":"败。",m,h*.21f,54,snow,1);
   else if(Speaking)Print(w,h,won?1:0,won?"这一次，算你赢。":Farewell,elapsed-LineAt,"新 宿    /    终");
   else if(elapsed>=EndAt){
    VerticalFade(w,h,360,true,.98f);
    Word(won?"胜 负 已 分    ·    胜":"胜 负 已 分    ·    败",m,h-106,34,snow,1,true,false,660,true);
    Word("R   再战      ·      TAB   回街景      ·      ESC   退出",m,h-42,16,snow,1);
   }
  }
  if(sceneFade>0)Bar(0,0,w,h,Fade(ink,sceneFade*2));
 }
 static readonly string[] guideKeys={"WASD","空格   /   C","Shift","Q   /   T","左键   /   右键","双键","F   /   V","G","E","R"};
 static readonly string[] guideText={"移动","升空   /   下降","瞬移，熔断时撤步","锁定   /   切换目标","牵引   /   击退","按住蓄力，或追撞融合","连击   /   重击，连击接重击挑空","格挡，精准格挡后按 F 反击","展开领域，争夺时再按压缩","修复熔断，第三次封锁领域"};
 void Guide(float w,float h){
  float x=w*.5f-478,y=h*.5f-280;
  Bar(0,0,w,h,Fade(ink,.93f));
  Art(halo,x-220,y-182,700,800,Fade(ice,.21f));
  Art(sealArt,x-76,y-30,228,228,Fade(ice,.19f));
  Word(paused?"暂 停":"招 式",x,y+64,48,snow,0,true,false,260,true);
  Word(paused?"P A U S E":"F I E L D    G U I D E",x+3,y+112,14,ice,0,false,true);
  for(int i=0;i<10;i++){
   float l=x+i/5*502,top=y+192+(i%5)*57;
   Bar(l,top+27,453,1,Fade(snow,.16f));
   Word(guideKeys[i],l,top,17,i<5?ice:orange);
   Word(guideText[i],l+136,top,17,snow,0,false);
  }
  Word(paused?"Esc   继续          R   重新开始          Q   退出":"H   返回对决",w/2,y+546,18,snow,1);
 }
}
}

