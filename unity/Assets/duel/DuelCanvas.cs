using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using V=UnityEngine.Vector3;
using static RainCity.Sparks;
namespace RainCity {
public partial class Duel {
 Canvas page;
 Font cn,latin,headline;
 float unit;
 readonly List<RawImage> marks=new();
 readonly List<Text> captions=new();
 int markCount,captionCount,order;
 Texture2D shade,halo,sealArt,panelArt;
 static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
 static readonly Color snow=Hex("f5f2e9"),ice=Hex("7be3ee"),pink=Hex("ff6964"),orange=Hex("f8c67c"),ink=Hex("0a0d17"),lav=Hex("c0a8ff");
 void SetupUI(){
  uiProof=Application.isBatchMode&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dueltest")>=0&&
   System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-uitest")>=0;
  if(Application.isBatchMode&&!uiProof)return;
  cn=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","SimSun"},26);
  latin=Font.CreateDynamicFontFromOSFont(new[]{"Bahnschrift","Arial"},25);
  headline=Font.CreateDynamicFontFromOSFont(new[]{"SimSun","Microsoft YaHei"},38);
  var go=new GameObject("Duel • overlay",typeof(RectTransform),typeof(Canvas));
  go.layer=5;go.transform.SetParent(transform,false);
  page=go.GetComponent<Canvas>();page.sortingOrder=81;
  page.renderMode=uiProof?RenderMode.ScreenSpaceCamera:RenderMode.ScreenSpaceOverlay;
  if(uiProof){page.worldCamera=cam;page.planeDistance=.38f;}
  shade=Mask(256,1,(x,y)=>Mathf.SmoothStep(1,0,x));
  halo=Mask(256,256,(x,y)=>Mathf.Pow(Mathf.Clamp01(1-2*Vector2.Distance(new Vector2(x,y),Vector2.one*.5f)),2));
  // Single-channel manga panel: a diagonal gutter, tapered rays and screen tone.
  panelArt=Mask(1024,1024,(x,y)=>{
   float edge=.922f+.142f*(y-.5f);
   if(x>edge)return 0;
   if(x>edge-.006f)return 1;
   if(x>edge-.015f)return 0;
   float u=x-.469f,v=y-.5f;
   float r=Mathf.Sqrt(u*u+v*v);
   float ray=(Mathf.Atan2(v,u)/Mathf.PI+1)*210;
   float id=Mathf.Floor(ray);
   float seed=Mathf.Repeat(Mathf.Sin(id*37.17f)*4231,1);
   float span=Mathf.Max(0,r-.292f-seed*.246f);
   float stroke=Mathf.Clamp01(110*(span*(.45f+seed)-Mathf.Abs(ray-id-.5f)));
   float a=Mathf.Repeat((x+y)*56,1)-.5f,b=Mathf.Repeat((x-y)*56,1)-.5f;
   float dot=Mathf.Clamp01((Mathf.Clamp01((r-.16f)*2.8f)*.37f-Mathf.Sqrt(a*a+b*b))*12);
   return 1-Mathf.Max(stroke*.92f,dot*.38f);
  });
  // Dry-brush stamp. Build once; the same alpha mask is tinted by the current speaker.
  sealArt=Mask(768,768,(x,y)=>{
   x-=.5f;y-=.5f;float a=Mathf.Atan2(y,x),r=Mathf.Sqrt(x*x+y*y);
   float n=Mathf.PerlinNoise(x*41+6,y*41+10);
   float d=r-.437f+.006f*Mathf.Sin(5*a)+.007f*n;
   float inkWidth=.009f+.036f*(.5f+.5f*Mathf.Sin(a+.8f));
   float hair=Mathf.PerlinNoise(380*r,2*a+9);
   float k=Mathf.Clamp01((inkWidth*(.59f+.8f*hair)-Mathf.Abs(d))*430);
   float rim=Mathf.Clamp01((.0017f-Mathf.Abs(r-.49f))*670);
   return Mathf.Max(.68f*rim,k*Mathf.Clamp01((hair+n-.57f)*3));
  });
 }
 static Texture2D Mask(int w,int h,System.Func<float,float,float> sample){
  var t=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
  var pixels=new Color32[w*h];
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)
   pixels[y*w+x]=new Color(1,1,1,sample(x/(float)(w-1),h==1?0:y/(float)(h-1)));
  t.SetPixels32(pixels);t.Apply(false,true);return t;
 }
 // The draw list is reused frame to frame. No creation or destruction during a combo.
 T Slot<T>(List<T> pool,int index,float x,float y,float w,float h,Color c,float angle=0) where T:Graphic{
  if(index==pool.Count){
   var go=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(T));go.layer=5;
   go.transform.SetParent(page.transform,false);
   T element=go.GetComponent<T>();element.raycastTarget=false;
   element.rectTransform.anchorMin=element.rectTransform.anchorMax=Vector2.up;
   if(element is Text label){
    label.horizontalOverflow=HorizontalWrapMode.Overflow;label.verticalOverflow=VerticalWrapMode.Overflow;
    label.supportRichText=false;
    var sh=go.AddComponent<Shadow>();sh.effectDistance=new Vector2(0,-1.45f);sh.effectColor=new Color(0,0,0,.82f);
   }
   pool.Add(element);
  }
  var item=pool[index];if(!item.enabled)item.enabled=true;
  var rect=item.rectTransform;
  if(rect.GetSiblingIndex()!=order)rect.SetSiblingIndex(order);
  order++;
  Vector2 pos=new((x+w*.5f)*unit,-(y+h*.5f)*unit),size=new(w*unit,h*unit);
  if(rect.anchoredPosition!=pos)rect.anchoredPosition=pos;
  if(rect.sizeDelta!=size)rect.sizeDelta=size;
  var q=Quaternion.Euler(0,0,angle);
  if(rect.localRotation!=q)rect.localRotation=q;
  item.color=c;
  return item;
 }
 void Art(Texture texture,float x,float y,float w,float h,Color color,float angle=0,bool mirror=false){
  if(w<=0||h<=0||color.a<=0)return;
  var item=Slot(marks,markCount++,x,y,w,h,color,angle);
  item.texture=texture;item.uvRect=mirror?new Rect(1,0,-1,1):new Rect(0,0,1,1);
 }
 void Bar(float x,float y,float w,float h,Color color)=>Art(Texture2D.whiteTexture,x,y,w,h,color);
 void Diamond(float x,float y,float r,Color c)=>Art(Texture2D.whiteTexture,x-r,y-r,2*r,2*r,c,45);
 void VerticalFade(float w,float h,float depth,bool bottom,float alpha){
  Art(shade,(w-depth)*.5f,(bottom?h-depth*.5f:depth*.5f)-w*.5f,depth,w,Fade(ink,alpha),bottom?90:-90);
 }
 void Word(string text,float x,float y,float size,Color color,int align=0,bool bold=true,bool en=false,float width=660,bool serif=false){
  var t=Slot(captions,captionCount++,x-(align==1?width*.5f:align==2?width:0),y-size,width,2*size,color);
  var shadow=t.GetComponent<Shadow>();
  bool lightText=color.maxColorComponent>.29f;
  if(shadow.enabled!=lightText)shadow.enabled=lightText;
  t.font=serif?headline:en?latin:cn;t.fontSize=Mathf.Max(10,Mathf.RoundToInt(unit*size));
  t.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
  t.alignment=align==0?TextAnchor.MiddleLeft:align==1?TextAnchor.MiddleCenter:TextAnchor.MiddleRight;
  t.text=text;
 }
 void DrawFrame(int width,int height){
  markCount=captionCount=order=0;
  unit=Mathf.Min(height/810f,width/1170f);
  if(unit<=0)return;
  float w=width/unit,h=height/unit;
  if(viewing)SurveyGui(w,h);else DrawDuel(w,h);
  for(int i=markCount;i<marks.Count;i++)if(marks[i].enabled)marks[i].enabled=false;
  for(int i=captionCount;i<captions.Count;i++)if(captions[i].enabled)captions[i].enabled=false;
 }
}
}
