Shader "StillSea/EchoOrca"
{
Properties {
 _Hide ("Skin",2D)="white"{}
 [Normal] _Relief ("Detail",2D)="bump"{}
 _Rough ("Surface",2D)="white"{}
  _DepthAtlas ("Light depth",2D)="black"{} _Kind("Surface",Float)=5 }
SubShader
{
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
Pass
{
Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.5
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Kind;
CBUFFER_END
float _FathomTime;
TEXTURE2D(_Hide);SAMPLER(sampler_Hide);
TEXTURE2D(_Relief);SAMPLER(sampler_Relief);
TEXTURE2D(_Rough);SAMPLER(sampler_Rough);
UNITY_INSTANCING_BUFFER_START(Shoal)
 UNITY_DEFINE_INSTANCED_PROP(float4, _Rhythm)
UNITY_INSTANCING_BUFFER_END(Shoal)
float4 _Hunter;
float _BodyScale;
struct In { UNITY_VERTEX_INPUT_INSTANCE_ID
float4 tan:TANGENT;float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;};
struct V {float4 tangent:TEXCOORD4;float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float3 local:TEXCOORD2;float2 uv:TEXCOORD3;};
V vert(In a){
 float z=a.p.z;
 float u=saturate((1.2-z)*.2);
 float wave=_FathomTime*4.45+z*.99;
 float lift=.88*u*u*sin(wave);
 float slope=.87*u*u*cos(wave)-.352*u*sin(wave);
 a.p.y+=lift;
 a.n.z-=slope*a.n.y;
 float4 beat=a.c;
 V o;o.tangent=float4(TransformObjectToWorldDir(a.tan.xyz),a.tan.w*GetOddNegativeScale());o.w=TransformObjectToWorld(a.p);o.local=a.p;o.uv=a.uv;
 o.pos=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(a.n);o.c=beat;return o;
}
float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
float noise(float2 p){float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);}
float fb(float2 p){return noise(p)*.54+noise(p*2.21)*.27+noise(p*5.13)*.13+noise(p*12.8)*.06;}
TEXTURE2D(_DepthAtlas); SAMPLER(sampler_DepthAtlas);
float contact(float2 uv, float y){
 float top=SAMPLE_TEXTURE2D_LOD(_DepthAtlas,sampler_DepthAtlas,uv,0).r*56.-40.;
 return smoothstep(.07,.34,top-y);
}
float field(float2 uv,float t){
 float2 swell=float2(sin(uv.y*1.17+t*.52)+sin(uv.x*1.43+t*.67),cos(uv.y*1.32-t*.61)+sin(uv.x*1.2-t*.71));
 float2 a=uv*1.4+.48*swell;
 float k=noise(a+t*float2(.23,.14))+.47*noise(a.yx*1.63+float2(-.38*t,.18*t));
 float delta=abs(k-.73);
 return .7*exp(-delta*17.)+.3*exp(-delta*4.);
}
float4 frag(V i):SV_Target{
 float3 q=i.w-_WorldSpaceCameraPos;
 float d=length(q);if(d<.67)clip(d-.62);
 float3 v=q/max(.0001,d);
 float t=_FathomTime;
 float3 L=normalize(float3(-.46+.076*sin(.23*t),1.,.31+.057*cos(.16*t)));
 float2 p=i.w.xz-L.xz*i.w.y/L.y;
 float2 a=v.xz-v.y*L.xz/L.y;
 float2 entry=_WorldSpaceCameraPos.xz+L.xz*(8.-_WorldSpaceCameraPos.y)/L.y;
 float2 skyUV=entry+v.xz*max(.05,8.-_WorldSpaceCameraPos.y)/max(.07,v.y);
 float phase=t*.19;
 float haze=.34+.66*smoothstep(-.6,.64,v.y);
 float beam=exp(-2.95*(v.x+.08)*(v.x+.08))*haze;
 float density=0.;
 [unroll] for(int j=0;j<6;j++){
  float depth=(.11+j*.165)*min(d,15.);
  float2 g=entry+a*depth+float2(sin(phase+depth*.05)*.28,phase*.78);
  float m=noise(g*.92+float2(phase,.16*phase));
  float h=noise(g*2.13+.28*float2(m,cos(phase+g.x)));
  density+=pow(saturate(m*.72+.51*h-.064),4)*.1667;
 }
 float3 water=float3(.009,.033,.059)+float3(.006,.194,.24)*pow(haze,2)*(.36+beam*.85);
 float3 shafts=float3(.063,.54,.62)*beam*(density*1.83+.22*pow(noise(float2(28.*v.x+13.*v.y+phase+1.22*density,phase*.77+v.z)),4.));
 if(_Kind==6){
 float2 top=skyUV*float2(.74,1.9);
 float wave=field(top*.36,t*.58);
 water+=float3(.27,.59,.62)*smoothstep(.21,.68,v.y)*(.18+wave*.64)*(.4+noise(top));
 }
 float3 N=normalize(i.n);if(dot(N,v)>0)N=-N;
 float2 shadowUV=(i.w.xz+float2(.46,-.31)*i.w.y+float2(168.,24.))/256.;
 float occ=0;
 if(_Kind<6&&all(shadowUV>0.)&&all(shadowUV<1.)){
 float2 b=float2(.0006,.00028);
 occ=.25*(contact(shadowUV+b,i.w.y)+contact(shadowUV-b,i.w.y)+contact(shadowUV+float2(b.y,-b.x),i.w.y)+contact(shadowUV+float2(-b.y,b.x),i.w.y));
 }
 float s=fb(p*.68);
 float fine=noise(p*84);
 float rays=field(p,t*.79);
 float shallow=saturate(.59+i.w.y*.06);
 float lightPool=.55+.78*noise(p*.44+float2(-.07,.06)*t)+.23*noise(p*.93+t*.13);
 float pool=lightPool*(.73+rays*(.92+.29*shallow));
 float2 offset=p-_Hunter.xz+L.xz*_Hunter.y/L.y;
 float2 fwd=float2(sin(_Hunter.w),cos(_Hunter.w));
 float2 qd=float2(dot(offset,fwd)*.51,dot(offset,float2(fwd.y,-fwd.x))*1.35);
 qd/=max(.25,_BodyScale);
 float actorShadow=(1-.68*exp(-dot(qd,qd))*smoothstep(.25,1.3,_Hunter.y-i.w.y));
 if(_Kind<4.)pool*=actorShadow;pool*=1.-.53*occ;
 float3 n=N;
 float rough=.42;
 float3 P=i.local;
 float z=P.z;
 float y=P.y-.032*sin(z*2.5);
 float belly=1.-smoothstep(-.016,.016,y+.48-.34*smoothstep(1.,3.72,z)-.19*exp(-pow(abs(z+1.93),2)*1.55));
 float2 mark=float2((z-2.11)/.53,(P.y-.216+.21*(z-2.11))/.185);
 float patch=1.-smoothstep(.91,1.05,dot(mark,mark));
 float saddle=.43*exp(-pow(abs(z+1.36+(y-.5)*.86),2)*3.62)*smoothstep(.10,.6,y);
 float2 streak=float2((z+1.73)/.83,(P.y+.255+.43*(z+1.73))/.125);
 float white=max(belly,max(patch,1.-smoothstep(.84,1.12,dot(streak,streak))));
 white*=1.-smoothstep(2.23,2.95,-z);
 float ink=i.c.r;
 float jaw=1.-smoothstep(.007,.028,abs(y+.183-.043*(z-2.55)-.036*sin((z-2.55)*3.8)));
 white*=1.-jaw*smoothstep(2.36,2.58,z);
 float3 base=lerp(float3(.037,.055,.071),float3(.89,.92,.87),ink*max(saddle,white));
 base*=.93+.084*noise(P.zy*22)+.045*noise(P.zy*83);
 float rim=pow(saturate(1.+dot(v,n)),3.);
 float3 halfVector=normalize(L-v);
 float diffuse=saturate(dot(n,L));
 float glint=pow(saturate(dot(n,halfVector)),lerp(97.,14.,rough))*(1.-rough*.65);
 float3 color=base*float3(.61,.83,.88)*(.57+.58*diffuse)*(.80+.3*pool)*(.88+.18*i.c.w)
    +float3(.36,.73,.86)*(.165*rim+.35*glint+.14*rays*rays*diffuse*lightPool);
 float flash=pow(saturate(dot(n,normalize(float3(-.15,.28,.14)-v))),18.);
 color+=float3(.28,.59,.63)*flash*(.05+.23*base.b);
 color+=float3(.023,.064,.068)*diffuse*(1.-base.g)*(.42+.62*pool);
 color*=float3(.84,.94,1.)*(1.-.17*occ);
 float fog=1-exp(-max(0.,d-3.)*.061);
 color=lerp(color,water,fog);
 if(_Kind==6) color=water;
 color+=shafts*smoothstep(1.,13.,d);
 float2 uv=GetNormalizedScreenSpaceUV(i.pos)-.5;
 float shelf=1.-smoothstep(-88.,-40.,_WorldSpaceCameraPos.x);
 float corals=shelf*(1.-smoothstep(47.,68.,_WorldSpaceCameraPos.z));
 float wreck=shelf*smoothstep(58.,78.,_WorldSpaceCameraPos.z)*(1.-smoothstep(96.,123.,_WorldSpaceCameraPos.z));
 float abyss=smoothstep(145.,178.,_WorldSpaceCameraPos.z)*smoothstep(5.,24.,-_WorldSpaceCameraPos.y);
 float deep=smoothstep(55.,88.,_WorldSpaceCameraPos.z)*(1.-wreck);
 color*=lerp(1.,float3(1.27,1.12,1.01),corals);
 color*=lerp(1.,float3(1.14,.99,.83),wreck);
 color*=lerp(1.,float3(.62,.75,1.08),abyss);
 float kelp=smoothstep(24.,42.,_WorldSpaceCameraPos.z)*(1.-deep);
 float depth=saturate(-_WorldSpaceCameraPos.y*.096);
 color*=lerp(float3(1.,1.,1.),float3(.86,1.04,.82),kelp);
 color*=lerp(float3(1.,1.,1.),float3(.74,.72,.94),deep);
 color*=1.-depth*float3(.44,.28,.17);
 color*=1.-.88*dot(uv,uv);
 color+=float3(.013,.065,.11)*abyss*exp(-d*.1);
 return float4(pow(saturate(color),2.2),1);
}
ENDHLSL
}
}
}


