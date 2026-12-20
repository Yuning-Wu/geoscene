Shader "Survey/Daylight" {
 Properties {
 [MainTexture] _BaseMap("Photo",2D)="white"{}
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
 float3 haze=float3(.68,.766,.846);
 float3 n=normalize(i.n);
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
 float sh=sun.shadowAttenuation;
 float facing=saturate(dot(sun.direction,n));
 if(_Mode==4){
 float t=saturate(ray.y);
 float3 sky=lerp(haze,float3(.12,.36,.69),pow(t,.55));
 float2 p=ray.xz/max(.02,ray.y+.016);
 float cloud=noise(p*1.8)*.64+noise(p*6)*.25+noise(p*18)*.11;
 sky=lerp(sky,float3(.94,.95,.95),smoothstep(.49,.85,cloud)*.85*smoothstep(0,.24,t));
 float a=saturate(dot(ray,sun.direction));
 return half4(sky+pow(a,24)*.24+pow(a,420)*1.1,1);
 }
 float3 rgb=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
 if(_Mode==0){
 if(i.uv.x<0)rgb=float3(.43,.44,.435);
 float3 blur=SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,i.uv,1.1).rgb;
 rgb=max(.0004,rgb+(rgb-blur)*.40*(1-smoothstep(20,85,d)))*1.16;
 if(i.uv.x<0)rgb=float3(.43,.44,.435);
 float ao=lerp(.64,1,smoothstep(0,18,i.w.y));
 rgb*=ao*(float3(.82,.88,.94)+facing*sh*float3(.66,.58,.47));
 }else if(_Mode==1){
 rgb=rgb*1.13*(.56+.44*sh);
 }else{
 float2 p=i.w.xz;float2 q=floor(p*94);
 float grain=(hash(q)-.5)*(1-smoothstep(14,60,d));
 float worn=noise(p*.48)*.15+noise(p*5)*.10+grain*.38;
 rgb=i.col.rgb*(.78+worn);
 if(_Mode==2){
 float rubber=abs(frac((abs(p.x)-.22)/3.24)-.5);
 rgb*=1-.14*smoothstep(.17,.21,rubber)*(1-smoothstep(.31,.39,rubber));
 rgb+=.024*noise(p*float2(1.3,.15));
 }
 rgb*=float3(.51,.61,.77)+sh*float3(.64,.54,.415);
 }
 float f=1-exp(-pow(length(v.xz)*.00143,3.25));
 f=lerp(f*.85+.024*saturate(d/360),1,smoothstep(590,1060,length(v.xz)));
 float lum=dot(rgb,float3(.21,.72,.07));
 rgb=lerp(lum.xxx,rgb,1.23);
 rgb=max(0,(rgb-.03)*1.18)*float3(1.10,1.025,.94);
 return half4(lerp(rgb,haze,f),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
