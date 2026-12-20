using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 // 新宿决战真正的骨架是双方反复易手：谁占上风每隔一会儿就翻一次。所以战斗
 // 按「段」推进，每段换一次强度、换一次主动权。段位只输出倍率，不替换已有
 // 的屏障、领域、召唤物和熔断逻辑，原来的验收条件仍然成立。
 enum Beat { Overture, Shrine, Reversal, Counter, Endgame }
 static readonly string[] BeatNames={"序  ·  会赢的","领 域  ·  外壳","反 转  ·  摩虚罗","反 击  ·  黑闪","终 局  ·  空间斩"};
 Beat beat=Beat.Overture;
 float beatClock, tempo=.94f, force=.86f, poise=1.1f, aura=.18f;
 float flashCharge, flashGlow;
 int flashCount, beatMask;
 bool SpaceCleave=>beat==Beat.Endgame;
 string BeatName=>BeatNames[(int)beat];

 void ResetBeats(){
  beat=Beat.Overture;beatClock=0;
  tempo=.94f;force=.86f;poise=1.10f;aura=.18f;
  flashCharge=flashGlow=0;flashCount=0;beatMask=1;
 }
 void SetBeat(Beat next){
  if(beat==next)return;
  beat=next;beatClock=0;beatMask|=1<<(int)next;
  switch(next){
   case Beat.Shrine:   tempo=1.06f;force=1.05f;poise=.94f;aura=.55f;break;
   case Beat.Reversal: tempo=1.22f;force=1.22f;poise=.80f;aura=.80f;break;
   case Beat.Counter:  tempo=1.08f;force=1.02f;poise=.86f;aura=.68f;break;
   case Beat.Endgame:  tempo=1.34f;force=1.48f;poise=.70f;aura=1f;break;
   default:            tempo=.94f;force=.86f;poise=1.10f;aura=.18f;break;
  }
  if(auto)Debug.Log($"[beat] {beat} t={now:F1} armor={armor:F0} hp={hp:F0}");
 }
 void BeatUpdate(float dt){
  if(mode!=Mode.Fight)return;
  beatClock+=dt;
  flashGlow=Mathf.Max(0,flashGlow-dt*2.4f);
  // The charge only exists while the player is the one pressing the attack.
  flashCharge=Mathf.Max(0,flashCharge-dt*(beat>=Beat.Counter?.20f:.5f));
  switch(beat){
   case Beat.Overture:
    // Sukuna answers with Malevolent Shrine: the open field starts eroding.
    if(enemyField>0||turn>=3)SetBeat(Beat.Shrine);
    break;
   case Beat.Shrine:
    if(called)SetBeat(Beat.Reversal);
    break;
   case Beat.Reversal:
    // Once the wheel has read the ward, the player's free ride is over.
    if(shattered||study[ShieldTrack]>=1f)Reversal();
    break;
   case Beat.Counter:
    if(armor<=Life*.3f||beatClock>26)Endgame();
    break;
  }
 }
 void Reversal(){
  SetBeat(Beat.Counter);
  Cue(0,"还没结束。",1.55f);
  Say("反击窗口    /    连续命中积攒黑闪",2.2f);
 }
 void Endgame(){
  SetBeat(Beat.Endgame);
  // The cleave stops targeting the fighter and starts targeting the space the
  // fighter stands in, which is exactly why the ward stops mattering.
  Cue(1,"斩的不是你，是这个世界。",2.2f);
  Say("空间斩    /    屏障与格挡无效",2.6f);
  flash=.22f;shake=Mathf.Max(shake,.3f);Sound(7);
  if(auto)Debug.Log("[beat] space cleave armed");
 }
 // Landing hits inside the comeback window builds the charge; a full charge
 // turns the next real hit into a Black Flash.
 void BlackFlash(ref float amount){
  if(beat<Beat.Counter)return;
  flashCharge=Mathf.Min(1,flashCharge+.26f);
  if(flashCharge<1f||amount<18f)return;
  flashCharge=0;flashCount++;flashGlow=1;
  amount*=2.6f;hitStop=.16f;shake=Mathf.Max(shake,.4f);flash=.3f;
  fx.Burst(Opponent+V.up,Violet,2.1f);Wave(Opponent+V.up*.1f,Violet,26);Sound(5);
  Say("黑 闪",1.2f);
  if(auto)Debug.Log($"[beat] blackflash x{flashCount} dmg={amount:F0}");
 }
}
}
