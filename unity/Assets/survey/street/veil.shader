Shader "Survey/Veil" {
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
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 Tags {"LightMode"="UniversalForward"}
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 TEXTURE2D(_Albedo); SAMPLER(sampler_Albedo);
 TEXTURE2D(_Normal); TEXTURE2D(_Rough);
 TEXTURECUBE(_StreetCube);SAMPLER(sampler_StreetCube);
 float _Evening, _StreetReady, _Echo;
 CBUFFER_START(UnityPerMaterial)
 float _Mode;
 CBUFFER_END
 struct I{float3 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 col:COLOR;};
 struct O{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 col:TEXCOORD3;};
 O vert(I v){O o;o.w=TransformObjectToWorld(v.p);o.p=TransformWorldToHClip(o.w);o.uv=v.uv;o.n=TransformObjectToWorldNormal(v.n);o.col=v.col;return o;}
 float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float noise(float2 p){float2 r=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(r),hash(r+float2(1,0)),f.x),lerp(hash(r+float2(0,1)),hash(r+1),f.x),f.y);}
 half4 frag(O i):SV_Target {
 float2 a=i.uv*2-1;
 if(_Mode==16)return half4(.007,.009,.012,pow(saturate(1-dot(a,a)),2)*i.col.a);
 float3 view=normalize(i.w-_WorldSpaceCameraPos);
 if(_Mode==23){
 float r=length(a);clip(1-r);
 float b=abs(frac(r*17)-.5);
 float theta=atan2(a.x,a.y);
 float grid=abs(frac(theta*10.186+.5*floor(r*17))-.5);
 float lug=smoothstep(.09,.24,b)*smoothstep(.07,.16,grid);
 float metal=lerp(.26+.72*lug,smoothstep(.93,.94,r)*.57,r>.88?1:0);
 metal=lerp(metal,.71,1-smoothstep(.18,.21,r));
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,reflect(view,float3(0,1,0)),3.5).rgb*_StreetReady;
 return half4((float3(.12,.119,.113)*metal*(.44+.63*noise(i.w.xz*90))+.048*env)*lerp(1,.55,_Evening),1);
 }
 if(_Mode==24){
 clip(1-abs(a.x)-a.y*a.y);
 return half4(i.col.rgb*(.62+.22*a.y+.3*noise(i.uv*5))*(1-.64*_Evening),.92);
 }
 if(_Mode==17){
 float3 n=normalize(i.n);
 float3 env=SAMPLE_TEXTURECUBE_LOD(_StreetCube,sampler_StreetCube,reflect(view,n),.82).rgb*_StreetReady;
 float fres=pow(1-saturate(abs(dot(n,view))),3);
  float2 pane=i.w.zy;
 float drip=noise(pane*float2(81,.71))*.31+noise(pane*float2(26,1.8))*.27+noise(pane*25)*.42;
 float sill=1-smoothstep(.06,.43,i.uv.y);
 float film=pow(saturate(drip),3)*.084+sill*.083;
 return half4(env*.86+float3(.027,.042,.055)+film,.17+.49*fres+film);
 }
 float2 uv=i.uv*3+float2(0,-_Time.y*.29)+i.w.x*.064;
 float m=noise(uv)*.54+noise(uv*2.35)*.27+noise(uv*6.1)*.19;
 float alpha=saturate(1-dot(a,a))*smoothstep(.18,.79,m);
 if(i.w.x>1600){
 float rise=smoothstep(1.34,2.1,_Echo)*(1-smoothstep(2.3,5.6,_Echo)*.88);
 float3 fire=float3(1.26,.34,2.7)*exp(-abs(_Echo-1.82)*2.1);
 return half4(i.col.rgb*(.41+m*.75)+fire,alpha*i.col.a*rise);
 }
 return half4(i.col.rgb*(.25+m*.86),alpha*i.col.a);
 }
 ENDHLSL
 }
 }
}