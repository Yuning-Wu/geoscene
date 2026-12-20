using UnityEngine;
using V=UnityEngine.Vector3;
using static RainCity.District;
namespace RainCity {
public sealed partial class Fighter {
 public Transform root,body,head,scarf;
 Transform contact;
 public Transform[] feet=new Transform[2],hands=new Transform[2];
 public Material skin;
 public float hit,cast,lunge;
 public int side;
 public float guard;
 bool demon;
 public Fighter(string name,bool boss,Transform parent){
  demon=boss;skin=Mat(4);
  root=new GameObject(name).transform;root.SetParent(parent,false);
  var shadow=new Batch();
  shadow.Quad(V.up*.039f,V.right*2.3f,V.forward*1.65f,Color.white);
  contact=shadow.Draw("Contact",root,Mat(8,null,3001)).transform;
  body=new GameObject("rig").transform;body.SetParent(root,false);
  if(boss)root.localScale=V.one*1.13f;
  if(!Application.isBatchMode&&LoadOutfit(boss))return;
  Color ink=C("161621"),smoke=C("302d39"),ivory=C("e7dacf"),brass=C("f1ad4a");
  Color face=boss?C("c58564"):C("ebaf85"),shade=boss?C("965339"):C("bd755f");
  Color jacket=boss?C("32252f"):C("203553"),edge=boss?C("e65926"):C("2cbbcf");
  Color trouser=boss?ink:C("99a4aa"),hair=boss?C("301928"):C("214058"),tips=boss?C("853537"):C("56889e");
  Transform Joint(string id,V pos,Batch geo,Transform owner=null){
   var part=geo.Draw(id,owner?owner:body,skin).transform;part.localPosition=pos;return part;
  }
  var b=new Batch();
  void B(float x,float y,float z,float w,float h,float d,Color c)=>b.Box(new(x,y,z),new(w,h,d),c);
  // Layered street clothes and a low stance; no helmets or hard-surface armor.
  B(0,1.22f,0,.65f,.71f,.385f,boss?ivory:jacket);
  B(0,1.58f,0,.31f,.19f,.32f,shade);
  B(0,1.29f,-.172f,.68f,.596f,.12f,jacket);
  B(0,.926f,0,.675f,.127f,.438f,boss?edge:ink);
  B(.17f,.932f,.222f,.102f,.094f,.05f,boss?brass:edge);
  for(int j=-1;j<=1;j+=2){
   B(j*.266f,1.287f,.145f,.159f,.614f,.156f,jacket);
   B(j*.276f,1.013f,-.1f,.19f,.31f,.215f,jacket);
   if(boss){
    B(j*.246f,1.55f,-.018f,.215f,.115f,.502f,ink);
    for(int k=0;k<6;k++)B(j*(.097f+.022f*k),1.295f+.053f*k,.229f,.116f,.068f,.058f,ink);
    B(j*.174f,.877f,-.221f,.33f,.52f,.104f,jacket);
    B(j*.172f,.638f,-.227f,.329f,.058f,.115f,edge);
   }else{
    B(j*.225f,1.55f,0,.274f,.13f,.455f,ink);
    B(j*.182f,1.46f,-.235f,.265f,.052f,.02f,edge);
   }
  }
  if(boss){
   B(0,1.506f,.2f,.295f,.173f,.045f,face);
   for(int k=0;k<4;k++)B(-.074f+k*.047f,1.122f+.078f*k,.205f,.132f,.083f,.026f,C("aa9885"));
   B(.264f,.794f,.243f,.101f,.318f,.056f,edge);
  }else{
   B(0,1.225f,.212f,.036f,.561f,.028f,ivory);
   B(0,1.45f,-.235f,.104f,.186f,.034f,ivory);
   B(0,1.571f,-.034f,.59f,.17f,.489f,ink);
  }
  Joint("jacket",V.zero,b);b=new();
  B(0,.25f,0,.579f,.51f,.52f,face);
  B(0,.455f,0,.62f,.142f,.584f,hair);
  B(0,.303f,-.231f,.601f,.322f,.125f,hair);
  for(int j=-1;j<=1;j+=2){
   B(.301f*j,.202f,0,.056f,.113f,.085f,shade);
   B(.261f*j,.33f,.106f,.087f,.195f,.212f,hair);
   B(.129f*j,.23f,.266f,.137f,.05f,.021f,ivory);
   B(.116f*j,.236f,.282f,.059f,.057f,.022f,ink);
   B(.113f*j,.235f,.298f,.029f,.035f,.015f,boss?brass:edge);
   B(.161f*j,.31f,.27f,.098f,.038f,.034f,hair);
   B(.087f*j,boss?.288f:.311f,.27f,.073f,.034f,.034f,hair);
  }
  B(.007f,.091f,.268f,.125f,.021f,.018f,shade);
  if(boss){
   B(.092f,.111f,.268f,.052f,.024f,.022f,ink);
   B(-.31f,.124f,.049f,.028f,.092f,.032f,brass);
   // Asymmetric, brushed-back maroon crest with a clipped side.
   for(int k=0;k<6;k++){
    float y=.51f+.043f*Mathf.Min(k,5-k);
    B(-.214f+k*.093f,y,-.011f,.099f,.124f,.486f,hair);
    B(-.208f+k*.093f,y+.046f,.134f,.087f,.057f,.216f,tips);
   }
   B(.227f,.386f,.273f,.102f,.183f,.073f,hair);
  }else{
   B(0,.489f,-.337f,.24f,.196f,.187f,hair);
   B(0,.51f,-.291f,.26f,.116f,.07f,edge);
   for(int k=0;k<6;k++){
    B(-.245f+k*.095f,.512f,0,.11f,.107f+.038f*(k%3),.491f,tips);
    B(-.24f+k*.095f,.421f,.266f,.105f,.116f+.053f*(k%2),.083f,hair);
   }
  }
  head=Joint("head",new(0,1.63f,0),b);
  b=new();B(0,-.152f,0,.083f,.3f,.06f,edge);B(0,-.312f,0,.083f,.021f,.063f,ivory);
  scarf=Joint("belt",new(.242f,.947f,-.256f),b);
  for(int i=0;i<2;i++){
   int j=2*i-1;
   b=new();
   B(0,-.317f,0,.327f,.674f,.37f,trouser);
   B(0,-.58f,0,.345f,.115f,.395f,boss?smoke:C("78818c"));
   B(0,-.736f,.055f,.292f,.2f,.458f,ink);
   B(0,-.814f,.052f,.314f,.054f,.484f,boss?smoke:ivory);
   B(j*.164f,-.295f,0,.025f,.48f,.06f,boss?smoke:ivory);
   feet[i]=Joint("shoe",new(.183f*j,.85f,0),b,boss?body:root);
   b=new();
   bool bare=boss&&i==1;
   B(0,-.276f,0,.243f,.579f,.293f,bare?face:jacket);
   B(0,-.062f,0,.285f,.231f,.342f,bare?face:jacket);
   B(0,-.516f,.021f,.267f,.252f,.295f,boss?ink:jacket);
   B(0,-.673f,.042f,.225f,.187f,.26f,face);
   for(int k=0;k<3;k++)B(0,-.429f-.068f*k,.019f,.275f,.042f,.303f,boss?(bare?ivory:smoke):edge);
   if(!bare)B(j*.128f,-.225f,0,.03f,.31f,.065f,boss?edge:ivory);
   hands[i]=Joint("wrist",new(j*.481f,1.46f,0),b);
  }
 }
 public void Split(float t){
  float k=Mathf.SmoothStep(0,1,t/.72f);
  var q=Quaternion.Euler(0,0,-86*k);
  body.localRotation=q;
  body.localPosition=new V(.91f*k,.86f-.50f*k,0)-q*V.up*.86f;
 }
 public void Pose(float t,float speed,bool charge,float dt,bool down,float height=0,float drift=0){
  contact.localPosition=V.down*height;
  float hover=Mathf.Clamp01(height*2);
  float lean=hover*drift;
  float w=Mathf.Sin(t*10)*speed;hit=Mathf.Max(0,hit-dt*7);cast=Mathf.Max(0,cast-dt*5);lunge=Mathf.Max(0,lunge-dt*4);
  skin.SetColor("_Tint",Color.white*(1+hit*4));
  body.localPosition=V.up*(.024f*Mathf.Sin(t*3)+.073f*Mathf.Abs(w));
  body.localRotation=Quaternion.Euler(down?82:6*speed+18*lunge-hit*10+lean*16,12*w+(demon?-16+guard*31:0),0);
  scarf.localRotation=Quaternion.Euler(7*Mathf.Sin(t*7)+10*speed,18*Mathf.Sin(t*4),8*Mathf.Sin(7*t));
  head.localRotation=Quaternion.Euler(Mathf.Sin(2.5f*t)*3+(demon?4:0),-11*w+(demon?15-guard*28:0),0);
  for(int i=0;i<2;i++){
   float j=i*2-1;
   feet[i].localRotation=Quaternion.Euler(31*j*w+(demon?11:4)*j+hover*(12+9*j)+lean*15,0,j*(4+hover*4));
   float attack=charge?1:Mathf.Max(i==side?cast:0,demon?guard*(i==1?1:.6f):guard*.84f);
   hands[i].localRotation=Quaternion.Euler(-16-attack*77+26*j*w-lunge*62+Mathf.Sin(3*t)*4, -j*attack*(demon?32:16),j*(9+attack*9+hover*14));
  }
 }
}
}