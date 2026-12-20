using UnityEngine;
namespace RainCity {
public partial class Duel {
 bool uiProof;
 int proofTick;
 static readonly string[] sheets={"intro","reply","duelist","adapt","combat-ui","guide","pause","outro","portrait-narrow"};
 void ProofFrame(){
  int index=proofTick/6;
  if(index>=sheets.Length){Application.Quit();return;}
  if(index==8&&proofTick%6==0){
   cam.targetTexture=null;qa.Release();
   qa=new RenderTexture(1280,960,24,RenderTextureFormat.ARGB32);qa.Create();cam.targetTexture=qa;
  }
  if(proofTick==0){
   Debug.Log($"[canvas] custom portraits={System.Array.FindAll(prints,p=>p!=null).Length}");
   player=Vector3.back*7;boss=Vector3.zero;
   sceneFade=flash=shake=0;cam.cullingMask|=1<<5;
  }
  step=index==8?1:Mathf.Min(index,2);
  mode=index<=2||index==8?Mode.Talk:index==7?Mode.Loss:Mode.Fight;
  elapsed=index==7?LineAt+1:.95f;cut=index==7;
  cardTime=index==3?1:0;cardSpan=2;speaker=2;sentence="「屏障」……已经适应了。";
  details=index==5;paused=index==6;
  if(index==4){
   hp=76;armor=997;energy=65;redCD=.8f;vitality=210;study[3]=.72f;
   chain=5;combo=2;warningName="十字斩";warning=.3f;windup=.55f;
  }
  Position(1);
  DrawFrame(qa.width,qa.height);
  Canvas.ForceUpdateCanvases();cam.Render();
  if(proofTick%6==5){
   Debug.Log($"[canvas] {sheets[index]} rect={page.pixelRect} images={markCount} texts={captionCount}");
   SaveFrame(sheets[index]);
  }
  proofTick++;
 }
}
}
