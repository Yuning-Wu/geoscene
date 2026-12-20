Shader "Survey/Promenade" {
 Properties {
 [MainTexture] _BaseMap("Photo",2D)="white"{}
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
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 TEXTURE2D(_Albedo); SAMPLER(sampler_Albedo);
 TEXTURE2D(_Normal); TEXTURE2D(_Rough);
 TEXTURECUBE(_StreetCube);SAMPLER(sampler_StreetCube);
 float _Evening, _StreetReady;
 CBUFFER_START(UnityPerMaterial)
 float _Mode;
 CBUFFER_END
 struct I{float3 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 col:COLOR;};
 struct O{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 col:TEXCOORD3;};
 O vert(I v){O o;o.w=TransformObjectToWorld(v.p);o.p=TransformWorldToHClip(o.w);o.uv=v.uv;o.n=TransformObjectToWorldNormal(v.n);o.col=v.col;return o;}
 float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float noise(float2 p){float2 r=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(r),hash(r+float2(1,0)),f.x),lerp(hash(r+float2(0,1)),hash(r+1),f.x),f.y);}
 half4 frag(O i):SV_Target {
 float3 v=i.w-_WorldSpaceCameraPos;float d=length(v);float3 ray=v/max(.001,d);
 float dusk=_Evening;
 if(_Mode==11){
 float2 a=abs(i.uv-.5)*2;
 clip(1.03-a.x*a.x-a.y*1.04);
 }
 float3 haze=lerp(float3(.67,.765,.892),float3(.64,.45,.386),dusk);
 float3 n=normalize(i.n);if(dot(n,ray)>0)n=-n;
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
 float sh=sun.shadowAttenuation;
 float facing=saturate(dot(sun.direction,n));
 float3 solar=lerp(float3(1.51,1.26,.91),float3(2.12,.91,.385),dusk);
 float3 ambient=lerp(float3(.49,.575,.709),float3(.206,.264,.424),dusk);
 float3 light=ambient+solar*facing*sh;
 if(_Mode==4){
 float2 uv=float2(atan2(ray.z,ray.x)*.1591549+.5,asin(clamp(ray.y,-1,1))*.31830989+.5);
 float3 sky=SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,uv,0).rgb;
 sky=lerp(haze,sky*lerp(float3(.82,.88,.94),float3(.63,.424,.49),dusk),smoothstep(-.01,.24,ray.y));
 float a=saturate(dot(ray,sun.direction));
 return half4(sky+solar*(pow(a,28)*.21+pow(a,480)*1.3),1);
 }
 float3 rgb=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
 if(_Mode==0){
 if(i.uv.x<0)rgb=float3(.43,.44,.435);
 float ao=lerp(.63,1,smoothstep(0,15,i.w.y));
 rgb=rgb*(.31+light*.88)*ao;
 }else if(_Mode==1){
 rgb=rgb*(.31+light*.56);
 }else if(_Mode==2||_Mode==3){
 float2 p=i.w.xz;
 bool pave=_Mode==3&&abs(p.x)>14.12&&i.w.y<.18&&i.w.y>.08&&n.y>.95;
 bool road=_Mode==2;
 if(road||pave){
 float2 uv=p/(road?4.1:3.05);
 float3 grain=SAMPLE_TEXTURE2D(_Albedo,sampler_Albedo,uv).rgb;
 float2 norm=SAMPLE_TEXTURE2D(_Normal,sampler_Albedo,uv).rg*2-1;
 float rough=SAMPLE_TEXTURE2D(_Rough,sampler_Albedo,uv).r;
 float wear=noise(p*.63)*.55+noise(p*1.9)*.22+noise(p*.19)*.23;
 float wet=smoothstep(.43,.76,wear+.095*(1-rough))*(road?.86:.41);
 n=normalize(float3(norm.x,3+wet*9,norm.y));
 float3 ref=reflect(ray,n);
 float fres=pow(1-saturate(-dot(n,ray)),4);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,ref,1.4+rough*3-wet*1.7).rgb;
 float spec=pow(saturate(dot(ref,sun.direction)),lerp(42,330,wet));
 float3 direct=ambient+solar*sh*saturate(dot(n,sun.direction));
 float contact=1-.57*smoothstep(18.42,21.12,abs(p.x));
 if(pave){
 float pot=min(min(min(abs(p.y+42),abs(p.y+35)),min(abs(p.y+31),abs(p.y+21))),min(min(abs(p.y+13),abs(p.y-21)),min(abs(p.y-26),abs(p.y-38))));
 contact*=lerp(.34,1,smoothstep(.23,.84,length(float2(p.x+19.84,pot))));
 float lamp=abs(frac((p.y+32)/28+.5)-.5)*28;
 contact*=lerp(.53,1,smoothstep(.04,.52,length(float2(abs(p.x)-14.91,lamp))));
 contact*=.73+.27*smoothstep(.08,.75,abs(abs(p.x)-14.58));
 if(abs(abs(p.x)-16.76)<.154){
 float strip=abs(frac((abs(p.x)-16.61)*12.8)-.5);
 grain*=.75+.29*smoothstep(.18,.29,strip);
 }
 }
 if(road)contact=1-.43*smoothstep(13.56,14.2,abs(p.x));
 float rubber=abs(frac((abs(p.x)-.22)/3.24)-.5);
 float rut=road?1-.155*(1-smoothstep(.045,.16,abs(rubber-.27))):1;
 rgb=grain*(road?.81:1.04)*(.95+wear*.33)*rut*contact*direct*(1-wet*.47);
 if(pave&&i.col.r>i.col.b*2)rgb=lerp(rgb,i.col.rgb*direct*(.64+.29*smoothstep(.14,.28,abs(frac((abs(p.x)-16.61)*12.8)-.5))),.82);
 rgb+=solar*spec*sh*(.04+wet*.69)+env*_StreetReady*(.025+fres*.59)*(.04+wet*.68);
 }else{
 float burr=noise(p*69);
 rgb=i.col.rgb*(.72+.31*burr)*light;
 if(i.w.y<.057&&n.y>.92)rgb*=.58+.41*burr;
 if(i.col.r>.74&&i.col.g<.13)rgb+=i.col.rgb;
 }
 }else if(_Mode==5){
 float3 m=i.col.rgb;float grime=noise(float2(dot(i.w.xz,float2(.88,.69)),i.w.y*.2)*13);
 rgb=m*light*(.84+.24*grime)*lerp(.52,1,smoothstep(.12,1.25,i.w.y));
 rgb+=solar*sh*pow(saturate(dot(reflect(ray,n),sun.direction)),62)*.16;
 }else if(_Mode==6||_Mode==7||_Mode==8){
 float3 ref=reflect(ray,n);
 float fres=pow(1-saturate(-dot(n,ray)),3);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,ref,1.2).rgb*_StreetReady;
 if(_Mode==6){
 float l=dot(rgb,float3(.24,.65,.11));
 float glow=pow(saturate(l),2)*1.32;
 rgb=rgb*(.55+light*.46+glow*float3(1.28,1.04,.78)+dusk*.21);
 if(i.w.y<2.94)rgb=rgb*(1-.20*fres)+env*(.048+.238*fres);
 rgb*=lerp(.57,1,smoothstep(.1,.53,i.w.y));
 }else if(_Mode==7){
 rgb=rgb*(1.05+.52*light+dusk*.59);
 }else{
 float illum=smoothstep(.45,.95,i.col.r);
 float3 interior=i.col.rgb*(.29+.27*sh)+float3(.87,.49,.16)*illum*.68;
 float blinds=smoothstep(.91,.99,frac(i.uv.y*24))*.11;
 rgb=interior+env*(.24+.51*fres)+blinds*.22+float3(.018,.029,.041);
 }
 }else if(_Mode==9)rgb=i.col.rgb*2.14;
 else {
 rgb=i.col.rgb*(ambient+solar*sh*(.24+.6*abs(dot(n,sun.direction))))*(.63+.44*i.uv.y+.17*smoothstep(.45,.50,i.uv.x));
 }
 float f=1-exp(-pow(length(v.xz)*.0017,2.6));
 f=lerp(f*.93+.024*saturate(d/160),1,smoothstep(450,950,length(v.xz)));
 float lum=dot(rgb,float3(.21,.72,.07));rgb=lerp(lum.xxx,rgb,1.07);
 return half4(lerp(max(.0006,rgb),haze,f),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
