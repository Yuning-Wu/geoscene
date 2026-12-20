using System.Collections;
using UnityEngine;
namespace RainCity {
public partial class Duel {

 bool soundCheck;
 AudioClip bell,crack,roar;
 AudioClip Design(string title,int kind,float duration){
  const int rate=24000;
  var pcm=new float[(int)(rate*duration)];
  var noise=new System.Random(95);
  float low=0;
  for(int i=0;i<pcm.Length;i++){
   float t=i/(float)rate,q=t*2*Mathf.PI;
   float hiss=(float)noise.NextDouble()*2-1;
   low+=.14f*(hiss-low);
   float tone=kind switch{
    0=>.43f*Mathf.Sin(q*739)+.26f*Mathf.Sin(q*1113)+.14f*Mathf.Sin(q*1720),
    1=>.65f*(hiss-low)+.32f*Mathf.Sin(q*(1130-2700*t)),
    _=>low*1.32f+.45f*Mathf.Sin(q*(62+24*Mathf.Exp(-t*8)))+.16f*hiss
   };
   pcm[i]=Mathf.Clamp(tone,-1,1)*Mathf.Min(1,t*620)*Mathf.Exp(-t*5/duration);
  }
  AudioClip clip=AudioClip.Create(title,pcm.Length,1,rate,false);
  clip.SetData(pcm,0);return clip;
 }
 void Bell(){if(bell)sfx.PlayOneShot(bell,.34f);}
 void Slash(){if(crack)sfx.PlayOneShot(crack,.39f);}
 void Boom(){if(roar)sfx.PlayOneShot(roar,.62f);}
 // Read the listener mix, not the unattenuated source or the launch flags.
 IEnumerator Meter(){
  var samples=new float[1024];
  int loaded=0;foreach(var c in clips)if(c)loaded++;
  Debug.Log($"[audio] listener={AudioListener.volume} Hz={AudioSettings.outputSampleRate} ambience={rain.clip!=null} music={song.clip!=null} steps={stepSound!=null} fx={loaded}");
  for(int pass=0;pass<2;pass++){
   if(pass==1){
    if(soundCheck){rain.Stop();StartDuel();BeginFight();}
    else while(mode!=Mode.Fight)yield return null;
   }
   float peak=0;double sum=0;int count=0;
   for(int i=0;i<20;i++){
    yield return new WaitForSecondsRealtime(.06f);
    AudioListener.GetOutputData(samples,0);
    foreach(float v in samples){peak=Mathf.Max(peak,Mathf.Abs(v));sum+=v*v;count++;}
   }
   bool valid=peak>.0001f&&loaded==9&&stepSound&&rain.clip&&song.clip&&(pass==0?rain:song).isPlaying;
   Debug.Log($"[audio] mix={(pass==0?"street":"fight")} peak={peak:F5} rms={Mathf.Sqrt((float)(sum/count)):F5} PASS={valid}");
   if(soundCheck&&!valid){Application.Quit(14);yield break;}
  }
  if(soundCheck)Application.Quit();
 }
}
}
