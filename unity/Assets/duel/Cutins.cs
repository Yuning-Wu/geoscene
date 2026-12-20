using static RainCity.Sparks;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
namespace RainCity {
public partial class Duel {
 readonly Queue<(int who,string line,float span)> queue=new();
 int speaker,scenes;
 string sentence;
 float cardTime,cardSpan;
 Texture2D[] prints=new Texture2D[4];
 readonly string[] titles={"五条悟","宿傩","魔虚罗","虎杖悠仁"};
 readonly string[] slots={"player","boss","beast","student"};
 void Cue(int who,string line,float span){
  if(cardTime>0){queue.Enqueue((who,line,span));return;}
  scenes++;speaker=who;sentence=line;cardSpan=cardTime=span;
  Sound(who==2?8:6,.31f);
 }
 void AdvanceCard(float dt,bool skip){
  cardTime-=dt;
  if(skip&&cardSpan-cardTime>.19f)cardTime=0;
  if(cardTime<=0&&queue.Count>0){
   var c=queue.Dequeue();Cue(c.who,c.line,c.span);
  }
 }
 void LoadPrints(){
  string folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"portraits");
  for(int i=0;i<prints.Length;i++){
   string path=Path.Combine(folder,slots[i]+".png");
   if(!File.Exists(path))continue;
   var tex=new Texture2D(2,2,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
   try{
    if(new FileInfo(path).Length<=24*1024*1024&&tex.LoadImage(File.ReadAllBytes(path),true)){
     prints[i]=tex;
     Debug.Log($"[cutin] {slots[i]} {tex.width}x{tex.height}");
     continue;
    }
   }catch(System.Exception e){Debug.LogWarning($"[cutin] {slots[i]}: {e.Message}");}
   Destroy(tex);
   Debug.LogWarning($"[cutin] Ignored invalid portrait: {slots[i]}");
  }
 }
 void OnDestroy(){
  foreach(var tex in prints)if(tex)Destroy(tex);
  if(panelArt)Destroy(panelArt);
  if(shade)Destroy(shade);
  if(halo)Destroy(halo);
  if(sealArt)Destroy(sealArt);
 }
 void Print(float w,float h,int who,string line,float time,string chapter){
  float entry=Mathf.SmoothStep(0,1,time/.24f);
  float progress=Mathf.Clamp01(time/(mode==Mode.Talk?2.36f:mode==Mode.Fight?cardSpan:EndAt-LineAt));
  Color paper=snow,black=new Color(.042f,.04f,.047f);
  float m=w*.5f,half=Mathf.Min(m,795),top=h*.5f;
  float left=m+.112f*half+(1-entry)*36;
  float cx=m-half*.566f;
  float stamp=Mathf.Min(624+entry*28,half*.811f);
  Bar(0,0,w,h,Fade(paper,entry));
  Bar(0,0,m-half*1.12f,h,Fade(black,entry));
  Art(panelArt,m-half*1.12f,0,half*1.18f,h,Fade(black,entry));
  Art(sealArt,cx-stamp*.5f,top-stamp*.5f,stamp,stamp,Fade(paper,.42f*entry),16+progress*3);
  Texture2D tex=prints[who];
  if(tex){
   float aspect=(float)tex.width/tex.height;
   float ph=Mathf.Min(h-94,half*.711f/aspect)*(.99f+.01f*progress);
   float pw=ph*aspect;
   Art(tex,cx-pw*.5f-(1-entry)*78,top-ph*.5f,pw,ph,Fade(Color.white,entry));
  }else{
   string name=titles[who];
   float size=stamp*(name.Length==4?.132f:.165f);
   float spacing=size*1.2f;
   for(int i=0;i<name.Length;i++){
    float yName=top+(i-(name.Length-1)*.5f)*spacing;
    Word(name[i].ToString(),cx,yName+(1-entry)*24,size,Fade(paper,entry),1,true,false,size*2,true);
   }
   for(int sign=-1;sign<=1;sign+=2){
    float end=top+sign*stamp*.36f;
    Diamond(cx,end,4,paper);
    Bar(cx-.6f,end+sign*stamp*.034f-12,1.2f,24,Fade(paper,.8f*entry));
   }
  }
  float edge=47;
  Bar(0,0,w,edge,black);Bar(0,h-edge,w,edge,black);
  Bar(0,h-edge,w*progress,2,paper);
  string part=mode==Mode.Talk?"序":mode==Mode.Fight?"战":"终";
  Art(sealArt,m+half*.59f,top-300,175,175,Fade(black,.14f*entry));
  Word(part,m+half*.59f+87,top-211,94,Fade(black,.17f*entry),1,true,false,155,true);
  Word(chapter,40,23,15,paper,0,false);
  Word("SHINJUKU    /    WEST",w-40,23,13,paper,2,false,true);
  float fs=Mathf.Min(line.Length<=5?76:50,half*.754f/Mathf.Max(1,line.Length));
  float right=left+half*.755f;
  Color pen=Fade(black,entry);
  // Oversized corner quotes keep the type clear of the diagonal gutter.
  Bar(left,top-108,4,47,pen);Bar(left,top-108,46,4,pen);
  Bar(right-4,top+61,4,47,pen);Bar(right-46,top+104,46,4,pen);
  if(tex)Word(titles[who],left+66,top-106,23,pen);
  Word(line,(left+right)*.5f,top,fs,pen,1,true,false,half*.79f,true);
  Word("空格   继续",w-53,h-24,15,snow,2,false);
  Diamond(w-34,h-24,3.5f,paper);
 }
}
}

