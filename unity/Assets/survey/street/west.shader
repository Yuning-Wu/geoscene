Shader "Survey/West" {
 Properties {
 [MainTexture] _BaseMap("Photo",2D)="white"{}
 _Patch("Worn asphalt",2D)="gray"{}
 _GroundSky("Sky visibility",2D)="black"{}
 _Albedo("Stone",2D)="white"{}
 _Normal("Detail",2D)="gray"{}
 _Rough("Microsurface",2D)="white"{}
 _Mode("Surface",Float)=0
 _Cull("Cull",Float)=0
 _BaseColor("Base",Color)=(1,1,1,1)
 _Cutoff("Cutoff",Float)=0.5
 }
 SubShader{
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
 Pass {
 Tags {"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_HIGH
 #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 TEXTURE2D(_Albedo); SAMPLER(sampler_Albedo);
 TEXTURE2D(_Normal); TEXTURE2D(_Rough);
 TEXTURE2D(_Patch);
 TEXTURE2D(_GroundSky);SAMPLER(sampler_GroundSky);
 TEXTURE2D(_WetTex);SAMPLER(sampler_WetTex);
 float4x4 _WetVP;
 float _Planar;
 float4 _OpenCourt, _Truce;
 TEXTURECUBE(_StreetCube);SAMPLER(sampler_StreetCube);
 float _Evening, _StreetReady, _Pulse, _Echo;
 CBUFFER_START(UnityPerMaterial)
 float _Mode;
 CBUFFER_END
 struct I{float3 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 col:COLOR;float2 oc:TEXCOORD2;};
 struct O{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 col:TEXCOORD3;float2 oc:TEXCOORD4;};
 O vert(I v){O o;o.w=TransformObjectToWorld(v.p);o.p=TransformWorldToHClip(o.w);o.uv=v.uv;o.n=TransformObjectToWorldNormal(v.n);o.col=v.col;o.oc=v.oc;return o;}
 float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float noise(float2 p){float2 r=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(r),hash(r+float2(1,0)),f.x),lerp(hash(r+float2(0,1)),hash(r+1),f.x),f.y);}
 half4 frag(O i):SV_Target {
 float3 v=i.w-_WorldSpaceCameraPos;float d=length(v);float3 ray=v/max(.001,d);
 float dusk=_Evening;
 if(_Pulse>0.001){
 float3 delta=ray-normalize(float3(1800,6,6)-_WorldSpaceCameraPos);
 float r=length(delta);
 float flare=exp(-r*r*13)+3*exp(-abs(r-.33)*82);
 if(_Pulse>.035)return half4(float3(.745,.42,1.38)*_Pulse*flare*6+float3(.12,.10,.19),1);
 }
 if(_Mode==11||_Mode==21){
 clip(SAMPLE_TEXTURE2D(_Rough,sampler_BaseMap,i.uv).r-(_Mode==21?.195:.44));
 }
 float3 haze=lerp(float3(.555,.633,.73),float3(.64,.43,.34),dusk);
 float3 n=normalize(i.n);if(dot(n,ray)>0)n=-n;
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
 float sh=sun.shadowAttenuation;
 float facing=saturate(dot(sun.direction,n));
 float3 solar=lerp(float3(1.88,1.654,1.421),float3(2.58,1.24,.62),dusk);
 float2 occ=i.oc;
 if(_Mode==2||_Mode==3){
 float2 q=(i.w.xz+float2(28,76.8))/float2(76.8,153.6);
 float2 bounds=abs(q-.5);
 occ=SAMPLE_TEXTURE2D_LOD(_GroundSky,sampler_GroundSky,q,0).rg*(1-smoothstep(.45,.5,max(bounds.x,bounds.y)));
 }
 float ssao=GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.p),false).indirectAmbientOcclusion;
 float visibility=(1-.67*occ.x)*(1-.61*occ.y);
 float contactAO=lerp(.34,1,pow(saturate(ssao),1.62));
 float3 ambient=lerp(float3(.431,.52,.665),float3(.24,.293,.427),dusk);
 float3 bounce=lerp(float3(.182,.161,.138),float3(.116,.094,.099),dusk);
 ambient=lerp(bounce,ambient,saturate(.6+.47*n.y))*visibility*contactAO;
 solar*=lerp(.54,1,ssao);
 float3 light=ambient+solar*facing*sh;
 if(_Mode==4){
 float2 uv=float2(atan2(ray.z,ray.x)*.1591549+.5,asin(clamp(ray.y,-1,1))*.31830989+.5);
 float3 sky=SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,uv,0).rgb;
 sky=lerp(haze,sky*lerp(float3(.67,.73,.84),float3(.58,.379,.435),dusk),smoothstep(-.01,.24,ray.y));
 float a=saturate(dot(ray,sun.direction));
 if(_OpenCourt.w>.5)sky=lerp(sky, float3(.54,.091,.065)*(.62+sky.r),.73);
 return half4(sky+solar*(pow(a,28)*.21+pow(a,480)*1.3),1);
 }
 float3 rgb=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
 if(_Mode==0){
 if(i.uv.x<0)rgb=float3(.43,.44,.435);
 float ao=lerp(.63,1,smoothstep(0,15,i.w.y));
 float3 facade=rgb*(.36+light*.85)*ao;
 float2 local=float2(abs(n.x)>.7?i.w.z:i.w.x,i.w.y);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,reflect(ray,n),1.25).rgb*_StreetReady;
 // Perspective-filtered stone piers, transoms, curtain wall recesses & varied blind heights.
 float section=abs(n.x)>.7?i.w.x:i.w.z;
 float style=hash(floor(section*.103));
 float2 st=local/float2(1.42+floor(style*4)*.178,3.77+floor(style*4)*.12);
 float styleB=step(.53,style);
 float styleC=step(.76,style);
 float2 cell=frac(st),id=floor(st),edge=abs(cell-.5)*2;
 float2 aa=clamp(fwidth(st)*1.3,.003,.34);
 float vertical=smoothstep(.78-aa.x,.84+aa.x,edge.x);
 float horizontal=smoothstep(.47+.24*styleB-aa.y,.56+.24*styleB+aa.y,edge.y);
 float surround=max(vertical,horizontal);
 float seam=smoothstep(.953-aa.x,.997+aa.x,edge.x);
 float course=smoothstep(.962-aa.y,.997+aa.y,edge.y);
 float wide=step(3.0,abs(fmod(id.x,5)))*.21+step(6.0,abs(fmod(id.y,9)))*.18;
 float slab=saturate(surround+wide*.54);
 float mech=step(.93,frac((id.y+2)*.0667));
 float pilaster=step(.86,frac(id.x*.16667));
 slab=saturate(slab+mech*.85+pilaster*.44*(1-styleB));
 float frame=1-smoothstep(.03,.095,abs(edge.y-.38));
 float bevel=.68+.25*step(.5,cell.x)+.16*step(.5,cell.y);
 float3 stone=lerp(float3(.39,.381,.36),saturate(rgb),.22)*light*bevel*(1-.46*max(course,seam));
 stone*=lerp(float3(.94,.922,.875),float3(.385,.423,.474),styleC);
 stone*=lerp(.79,1.035,noise(local*float2(.8,.12)));
 float3 glass=float3(.035,.062,.088)*(.68+hash(id)*.6)+env*(.21+pow(1-abs(dot(n,ray)),4)*.36);
 glass=lerp(glass,glass*float3(.69,1.06,1.118),styleB);
 float blind=step(.73,hash(id*.4))*step(hash(id)*.28+.3,cell.y);
 glass=lerp(glass,float3(.21,.22,.21)*light,.46*blind);
 glass+=float3(1,.69,.34)*step(.961,hash(id+41))*dusk*.56;
 glass*=1-frame*.31;
 glass+=float3(.151,.142,.109)*step(.87,hash(id+4.3))*step(.55,cell.y);
 stone*=1-.45*mech*smoothstep(.44,.53,frac(st.y*12));
 
 rgb=lerp(facade,lerp(glass,stone,slab)*ao,(1-smoothstep(.16,.71,abs(n.y)))*lerp(.96,.54,smoothstep(130,320,d)));
 if(i.w.x < -21&&abs(i.w.z)<63&&i.w.y<99){
 float cut=abs(i.w.y-30-i.w.z*.452+noise(i.w.zy*.9)*1.41+noise(i.w.zy*5)*.49);
 float burn=1-smoothstep(.41,2.52+noise(i.w.zy*2)*2.1,cut);
 rgb*=1-.94*burn;
 rgb+=float3(.97,.165,.029)*(1-smoothstep(.04,.31,cut))*smoothstep(.29,.76,noise(i.w.yz*2));
 }
 
 }else if(_Mode==1){
 rgb=rgb*(.31+light*.56);
 }else if(_Mode==2||_Mode==3){
 float2 p=i.w.xz;
 bool pave=_Mode==3&&abs(p.x)>11.53&&i.w.y<.18&&i.w.y>.08&&n.y>.95;
 bool road=_Mode==2;
 if(road||pave){
 float2 uv=p/(road?5.42:3.05);
 float3 grain=SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,uv).rgb;
 float2 norm=SAMPLE_TEXTURE2D(_Normal,sampler_Albedo,uv).rg*2-1;
 float rough=SAMPLE_TEXTURE2D(_Rough,sampler_Albedo,uv).r;
 if(road){
 float2 uv2=float2(uv.y*.82+uv.x*.21,-uv.x*.82+uv.y*.21)+float2(.21,.57);
 float3 other=SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,uv2).rgb;
 float2 nm2=SAMPLE_TEXTURE2D(_Normal,sampler_Albedo,uv2).rg*2-1;
 float blend=smoothstep(.25,.78,noise(p*.29)+.15*(noise(p*2.67)-.5));
 grain=lerp(grain,other,blend)*lerp(.73,.99,noise(p*float2(.42,.17)));
 norm=lerp(norm,float2(-nm2.y,nm2.x),blend);
 rough=lerp(rough,SAMPLE_TEXTURE2D(_Rough,sampler_Albedo,uv2).r,blend);
 }
 // Lane-scale resurfacing, overlapping contractor cuts, feathered track wear.
 float2 streetUV=p*float2(.29,.22);
 float3 patch=SAMPLE_TEXTURE2D(_Patch,sampler_Albedo,streetUV).rgb;
 float mottling=noise(p*float2(1.32,.21));
 float chip=noise(p*28)*.035;
 float repaired=0;
 if(road){
 float2 a=abs(p-float2(-4.69,-39.46))-float2(.67,1.28);
 float2 b=abs(p-float2(-8.35,-11.84))-float2(1.43,4.6);
 float2 c=abs(p-float2(4.31,10.42))-float2(1.91,1.16);
 float edge=min(max(a.x,a.y),min(max(b.x,b.y),max(c.x,c.y)))+chip;
 repaired=1-smoothstep(-.03,.04,edge);
 float joint=1-smoothstep(.012,.047,abs(edge));
 float3 grey=lerp(patch,dot(patch,float3(.27,.61,.12)).xxx,.78);
 grain=lerp(grain,grey*1.67,.104+.19*mottling+.69*repaired)*(1-.57*joint);
 float gutter=smoothstep(10.89,11.66,abs(p.x));
 grain*=.83+.141*noise(p*float2(.73,.083))-.32*gutter;
 grain*=1-.13*(1-smoothstep(.005,.055,abs(abs(p.x)-11.28)));
 }
 float wear=noise(p*float2(.59,.32))*.45+noise(p*2.35)*.19+noise(p*.122)*.36;
 float wet=smoothstep(.427,.643,wear+.096*(1-rough))*(road?.86:.27);
 if(road){
 wet=saturate(wet+.32*smoothstep(9.53,11.4,abs(p.x))-.15*repaired);
 float pooling=noise(p*float2(1.82,.59))*.69+noise(p*6.1)*.15+noise(p*.23)*.16;
 wet=lerp(wet,.94,smoothstep(.60,.712,pooling));
 }
 n=normalize(float3(norm.x,3+wet*9,norm.y));
 float3 ref=reflect(ray,n);
 float fres=pow(1-saturate(-dot(n,ray)),4);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,ref,1.4+rough*3-wet*1.7).rgb;
 if(_Planar>.5&&road){
 float4 projected=mul(_WetVP,float4(i.w,1));
 float2 wetUV=projected.xy/max(.01,projected.w)*.5+.5;
 float2 edge=abs(wetUV-.5);
 float mask=1-smoothstep(.44,.5,max(edge.x,edge.y));
 float2 distortion=(norm.xy*.018+float2(noise(p*6.3)-.5,noise(p*3.84)-.5)*.009)*(1-.72*wet);
 float3 reflected=SAMPLE_TEXTURE2D_LOD(_WetTex,sampler_WetTex,wetUV+distortion,4.34-3.93*wet+rough*.48).rgb;
 env=lerp(env,reflected,mask);
 }
 float spec=pow(saturate(dot(ref,sun.direction)),lerp(42,330,wet));
 float3 direct=ambient+solar*sh*saturate(dot(n,sun.direction));
 float contact=1-.51*smoothstep(17.42,20.8,-p.x);
 if(pave){
 contact*=.81+.19*smoothstep(.19,1.05,abs(abs(p.x)-11.71));
 if(abs(abs(p.x)-15.51)<.154){
 float strip=abs(frac((abs(p.x)-15.36)*12.8)-.5);
 grain*=.75+.29*smoothstep(.18,.29,strip);
 }
 }
 if(road)contact=1-.43*smoothstep(11.13,11.76,abs(p.x));
 float rubber=abs(frac((abs(p.x)-.22)/3.59)-.5);
 float rut=road?1-(.141+.16*mottling)*(1-smoothstep(.037,.14,abs(rubber-.27))):1;
 if(pave){
 float2 slab=floor(p/float2(.61,.43));
 float age=hash(slab);
 float scuff=dot(patch,float3(.25,.65,.10));
 float patina=smoothstep(.38,.79,noise(p*.56)*.74+noise(p*7)*.26);
 grain*=lerp(.79,1.054,age)*lerp(.89,1.07,mottling);
 grain*=1-.36*patina*(1-saturate(scuff*4));
 float seam=1-smoothstep(.006,.024,abs(frac(p.y/8.81+.14)-.5)*8.81);
 grain*=1-.29*seam;
 wet+=.14*patina;
 }
 if(pave&&p.x>13){
 float2 plaza=p-float2(48,0);
 float radial=length(plaza);
 float spokes=abs(frac(atan2(plaza.y,plaza.x)*12.7324)-.5);
 float bands=abs(frac(radial*.24)-.5);
 grain=lerp(grain,dot(grain,float3(.23,.67,.10)).xxx,.62);
 grain*=.92-.35*smoothstep(.45,.482,bands)-.26*smoothstep(.47,.49,spokes);
 }
 rgb=grain*(road?.81:1.04)*(.95+wear*.33)*rut*contact*direct*(1-wet*.47);
 if(pave&&i.col.r>i.col.b*2)rgb=lerp(rgb,i.col.rgb*direct*(.64+.29*smoothstep(.14,.28,abs(frac((abs(p.x)-15.36)*12.8)-.5))),.82);
 rgb+=solar*spec*sh*(.04+wet*.69)+env*_StreetReady*(.022+fres*.52)*(.067+wet*.74)*contactAO;
 }else{
 float burr=noise(p*69);
 if(i.w.y<.057&&n.y>.92) {
 float worn=dot(SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,p/3.24).rgb,float3(.25,.58,.17));
 burr*=smoothstep(.05,.24,worn+.12*noise(p*22));
 }
 rgb=i.col.rgb*(.72+.31*burr)*light;
 if(i.w.y<.057&&n.y>.92){
 float abrasive=noise(p*48)*.62+noise(p*6.5)*.38;
 float missing=smoothstep(.51,.77,abrasive+.08*noise(p*11));
 rgb=lerp(rgb*(.72+.28*burr),light*.107,missing);
 }
 if(i.col.r>.74&&i.col.g<.13)rgb+=i.col.rgb;
 }
 }else if(_Mode>=12&&_Mode<=15){
 float3 an=abs(n);float2 p=an.y>.63?i.w.xz:float2(an.x>an.z?i.w.z:i.w.x,i.w.y);
 float scale=_Mode==12?3.58:_Mode==13?1.67:_Mode==14?2.16:3.74;
 float2 uv=p/scale;
 float3 base=SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,uv).rgb;
 float2 bump=SAMPLE_TEXTURE2D(_Normal,sampler_Albedo,uv).rg*2-1;
 float rough=SAMPLE_TEXTURE2D(_Rough,sampler_Albedo,uv).r;
 float3 grad=an.y>.63?float3(bump.x,0,bump.y):float3(bump.x*an.z,bump.y,bump.x*an.x);
 n=normalize(n+grad*(_Mode==12?.32:.83));
 float3 lit=ambient+solar*sh*saturate(dot(n,sun.direction));
 if(_Mode==12){
 float2 panels=floor(p/float2(1.18,.79));
 float patina=noise(p*float2(8.9,.33))*.5+noise(p*float2(3.2,.13))*.5;
 base=clamp(base*7+.126,.105,.51)*(.79+.28*hash(panels)+.19*patina);
 float leaks=noise(p*float2(5,.26)+21)*.65+noise(p*float2(27,.73))*.35;
 float tide=1-smoothstep(.16,.73+noise(p*11)*.18,i.w.y);
 base*=1-.34*smoothstep(.61,.83,leaks)-.24*tide;
 base*=lerp(float3(.76,.695,.537),float3(.972,.99,.99),smoothstep(.18,.71,patina));
 }
 if(_Mode==13||_Mode==14){
 float3 weight=pow(abs(n),4);weight/=max(.001,weight.x+weight.y+weight.z);
 base=weight.x*SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,i.w.zy/scale).rgb
     +weight.y*SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,i.w.xz/scale).rgb
     +weight.z*SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,i.w.xy/scale).rgb;
 }
 if(_Mode==13)base=dot(base,float3(.14,.66,.2))*float3(1.04,1.015,.97)*(.6+.74*noise(p*6));
 if(_Mode==14)base=lerp(dot(base,float3(.21,.72,.07)).xxx,base,.38);
 float level=_Mode==12?1.12:_Mode==14?.56:.87;
 rgb=base*lit*(.21+1.01*i.col.rgb)*level*(.72+.37*noise(p*.74));
 rgb+=solar*sh*pow(saturate(dot(reflect(ray,n),sun.direction)),52)*(1-rough)*.17;
 if(_Mode==12){
 float2 seam=abs(frac(p/float2(1.18,.79))-.5);
 rgb*=.71+.29*(1-smoothstep(.478,.5,max(seam.x,seam.y)));
 rgb*=lerp(.51,1,smoothstep(.14,1.41,i.w.y));
 }
 }else if(_Mode==22){
 float f=pow(1-saturate(-dot(n,ray)),3);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,reflect(ray,n),3.75).rgb*_StreetReady;
 rgb=rgb*(light*.96+.064)*lerp(.48,1,smoothstep(.12,.61,i.w.y))+env*(.018+f*.069);
 }else if(_Mode==20){
 rgb=rgb*light*.83;
 }else if(_Mode==21){
 float through=pow(saturate(dot(ray,sun.direction)),4);
 float depth=lerp(.49,1.12,smoothstep(2.4,6.9,i.w.y));
 rgb=rgb*(ambient*1.24+solar*sh*(.31+.84*facing+through*.68))*depth*float3(1.26,1.19,.91);
 }else if(_Mode==19){
 float tint=hash(floor(i.w.xz*36));
 rgb=i.col.rgb*(ambient*.84+solar*sh*(.21+.53*abs(dot(n,sun.direction))))*(.75+.32*tint);
 }else if(_Mode==5){
 float3 m=i.col.rgb;float grime=noise(float2(dot(i.w.xz,float2(.88,.69)),i.w.y*.2)*13);
 rgb=m*light*(.84+.24*grime)*lerp(.52,1,smoothstep(.12,1.25,i.w.y));
 float fres=pow(1-saturate(-dot(ray,n)),3);
 float3 skyRefl=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,reflect(ray,n),3.27).rgb*_StreetReady;
 rgb+=skyRefl*visibility*(.023+fres*.14)*saturate(m.b*4);
 rgb+=solar*sh*pow(saturate(dot(reflect(ray,n),sun.direction)),62)*.16;
 }else if(_Mode==6||_Mode==7||_Mode==8){
 float3 ref=reflect(ray,n);
 float fres=pow(1-saturate(-dot(n,ray)),3);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,ref,1.2).rgb*_StreetReady;
 if(_Mode==6){
 float l=dot(rgb,float3(.24,.65,.11));
 float glow=pow(saturate(l),2)*1.32;
 rgb=rgb*(.55+light*.36+glow*float3(1.28,1.04,.78)+dusk*.21);
 if(i.w.y<2.94)rgb=rgb*(1-.20*fres)+env*(.048+.238*fres);
 rgb*=lerp(.57,1,smoothstep(.1,.53,i.w.y));
 }else if(_Mode==7){
 rgb=rgb*(1.05+.52*light+dusk*.59);
 }else{
 float illum=smoothstep(.45,.95,i.col.r);
 float3 interior=i.col.rgb*(.29+.27*sh)+float3(.87,.49,.16)*illum*.68;
 float blinds=smoothstep(.91,.99,frac(i.uv.y*24))*.11;
 float2 paneID=floor(float2(i.w.x+i.w.z,i.w.y)/float2(1.72,3.94));
 float shade=hash(paneID);
 float stripe=1-smoothstep(.44,.5,abs(frac(i.w.y*8.2)-.5));
 float behind=step(.7,shade)*smoothstep(.21,.52,i.uv.y+shade-.72);
 rgb=(interior+blinds*.22+float3(.014,.024,.03)+behind*float3(.115,.106,.087)*stripe)*visibility
  +env*(.193+.47*fres)*(.74+.43*shade);
 rgb*=contactAO;
 }
 }else if(_Mode==9)rgb=i.col.rgb*2.14;
 else {
 rgb=rgb*float3(.84,.91,.79)*(ambient+solar*sh*(.17+.54*abs(dot(n,sun.direction))))*(.37+.66*smoothstep(.38,1.18,i.w.y));
 }
 if(_Mode!=9){
 float2 dust=float2(length(i.w.xz-float2(7.7,-20.3)),length(i.w.xz-float2(-7.3,31)));
 float near=min(dust.x,dust.y);
 float dirty=(1-smoothstep(1.5,10,near))*(1-smoothstep(.2,2,i.w.y));
 rgb*=1-dirty*(.32+.31*noise(i.w.xz*1.6));
 rgb+=float3(.33,.062,.009)*exp(-near*.61)*(.77+.21*sin(_Time.y*6.53));
 }
 if(i.w.x>1600&&_Echo>1.3){
 float r=length(i.w-float3(1800,3,7));
 float wave=abs(r-(_Echo-1.3)*21);
 float glow=exp(-wave*1.3)*3.2+exp(-abs(_Echo-1.7)*2.5)*.51;
 rgb+=glow*float3(.67,.14,1.63);
 }
 float f=1-exp(-pow(length(v.xz)*.00136,1.59));
 f=lerp(f*.93+.024*saturate(d/160),1,smoothstep(345,552,length(v.xz)));
 float lum=dot(rgb,float3(.21,.72,.07));rgb=lerp(lum.xxx,rgb,1.05);
 if(_OpenCourt.w>.5){
  float rad=length(i.w.xz-_OpenCourt.xy);
  float cover=1-smoothstep(_OpenCourt.z-.16,_OpenCourt.z+.11,rad);
  if(_Truce.w>.5)cover*=smoothstep(_Truce.z-.18,_Truce.z+.05,length(i.w.xz-_Truce.xy));
  float3 warm=rgb*float3(.86,.26,.19)+float3(.052,.005,.009);
  rgb=lerp(rgb,warm,cover);
  float2 trace=abs(frac(float2(i.w.x*.38+i.w.z*.23,i.w.x*.2-i.w.z*.32))-.5);
  rgb+=float3(.69,.048,.009)*cover*(1-smoothstep(0,.016,min(trace.x,trace.y)))*saturate(1-i.w.y*.45);
 }
 return half4(lerp(max(.0006,rgb),haze,f),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 UsePass "Universal Render Pipeline/Lit/DepthNormals"
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}