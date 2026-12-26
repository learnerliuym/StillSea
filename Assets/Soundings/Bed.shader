Shader "StillSea/SoundingsBed"
{
Properties { _DepthAtlas ("Light depth",2D)="black"{} _Kind("Surface",Float)=0 }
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
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Kind;
CBUFFER_END
float _FathomTime;
struct In {float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;};
struct V {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float3 local:TEXCOORD2;float2 uv:TEXCOORD3;};
V vert(In a){
 V o;o.w=TransformObjectToWorld(a.p);o.local=a.p;o.uv=a.uv;
 if(_Kind==3) o.w.x+=a.c.a*.15*sin(_FathomTime*1.2+o.w.z+o.w.y*1.3);
 if(_Kind==5) {
 float seed=unity_ObjectToWorld[0].w*2.8+unity_ObjectToWorld[2].w;
 float3 b=a.p;
 b.x+=.086*pow(saturate((.12-a.p.z)*2.12),2)*sin(_FathomTime*10.+a.p.z*9.5+seed);
 o.w=TransformObjectToWorld(b);
 }
 if(_Kind==7) o.w+=float3(.22*sin(_FathomTime*.48+a.p.z),.21*sin(a.p.x*4+_FathomTime*.7),0);
 o.pos=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(a.n);o.c=a.c;return o;
}
float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
float noise(float2 p){float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);}
float fb(float2 p){return noise(p)*.54+noise(p*2.21)*.27+noise(p*5.13)*.13+noise(p*12.8)*.06;}
float4 _Hunter;
float _BodyScale;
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
float scar(float2 st,float2 a,float2 b,float radius){
 float2 v=b-a;float f=saturate(dot(st-a,v)/dot(v,v));
 float r=length(st-a-v*f);
 return (1.-smoothstep(0.,radius,r))*sin(f*3.14159);
}
float4 frag(V i):SV_Target{
 float3 q=i.w-_WorldSpaceCameraPos;
 float d=length(q);if(_Kind==5&&d<1.09)clip(d-1.08);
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
 float3 tint=i.c.rgb;
 float lam=saturate(dot(N,L));
 float rim=pow(1-saturate(dot(-v,N)),3);
 float3 color=tint*(.25+.86*lam)*pool;
 if(_Kind==0){
 float sand=exp(-.44*pow(abs(i.w.x-2.4-sin(i.w.z*.4)*.9),2));
 sand=max(sand,(1.-smoothstep(-76.,-41.,i.w.x))*(.18+.54*smoothstep(.31,.67,s)));
 color=lerp(float3(.048,.103,.115),float3(.25,.51,.49),sand)*(.38+.88*lam)*pool*(.6+.38*fine+.32*s+.05*sin(p.y*30+s*25));
 }
 if(_Kind==1){
 float2 stoneUV=i.w.xz+float2(.29,.91)*i.w.y;float crag=fb(stoneUV*4)*.63+fb(i.w.xy*5+i.w.z*.45)*.37+.13*noise(i.w.zy*77);fine=noise(stoneUV*97);
 float3 rock=lerp(float3(.052,.075,.09),float3(.34,.32,.24),smoothstep(.31,.77,crag));
 rock=lerp(rock,float3(.21,.089,.13),smoothstep(.62,.81,s));
 color=rock*(.4+.83*lam)*(.4+.69*i.c.a)*pool*(.62+.64*fine)*i.c.rgb;
 }
 if(_Kind==2||_Kind==3)color*=.82+.4*fine+.21*s;
 if(_Kind==4){
 float3 skin=sqrt(abs(i.c.rgb));
 float2 st=i.uv*float2(5.7,3.2);
 float spots=noise(st*11)*.45+noise(st*27)*.34+noise(st*49)*.21;
 float grain=noise(st*float2(210,360));
 float spec=pow(saturate(dot(N,normalize(L-v))),39.);
 float3 albedo=skin*float3(.66,.85,.91);
 if(i.uv.y>1.5){
  float2 coord=float2(st.x-3.3,sin(i.uv.y*6.2831853)*.52);
  float scars=scar(coord,float2(-1.16,.12),float2(-.95,.41),.022)+scar(coord,float2(-1.1,.14),float2(-.87,.4),.013)+scar(coord,float2(.43,.38),float2(.62,.06),.012)+scar(coord,float2(-.61,.43),float2(-.25,.2),.017);
  scars+=scar(coord,float2(-1.64,.17),float2(-1.81,.39),.024)+scar(coord,float2(1.21,.21),float2(1.42,.25),.011);
  albedo=lerp(albedo,float3(.63,.71,.7),.8*scars);
  albedo*=.91+.19*spots+.13*grain-.25*smoothstep(.76,.9,spots);
 }
 float3 gleam=float3(.37,.71,.79);
 color=albedo*(.38+.78*lam)*(.73+.37*pool)+gleam*(.18*rim+.58*spec)*(.64+.47*grain);
 color+=gleam*(.22*rays*rays+.044*rays)*lam*lightPool;
 }
 if(_Kind==5){
 float2 a=i.local.zy;
 float3 base=tint;
 float stripe=1.-smoothstep(.001,.009,abs(a.y+.02*a.x));
 float glint=pow(saturate(dot(N,normalize(float3(.2,.7,.4)-v))),12);
 float rows=floor(a.y*112);
 float2 cells=frac(float2(a.x*97+rows*.5,a.y*112))-.5;
 float scale=.82+.15*saturate(1.-length(cells));
 color=base*scale*(.52+.59*lam)*(.78+.35*pool)+float3(.32,.44,.45)*(rim*.6+glint+.22*stripe+.13*scale)*(.63+.56*pool);
 }
 if(_Kind==7)color=tint;
 if(_Kind==8){
  float rust=fb(i.w.xy*2.4+i.w.z*.41);
  float streak=fb(i.w.xz*10.+i.w.y*.28);
  float3 hull=lerp(tint,float3(.52,.18,.079),smoothstep(.47,.78,rust*.68+streak*.43)*.84);
  color=hull*(.75+.52*lam+.23*rim)*(.81+.42*pool)*(.77+.42*fine);
  color+=tint*float3(.37,.56,.62)*(.34+.4*noise(i.w.xy*.55));
 }
 if(_Kind==9)color=tint*(.49+.48*lam)*(.61+.62*pool)*(.67+.56*fine+.15*s);
 
 color*=float3(.84,.94,1.)*(1.-.17*occ);
 float fog=1-exp(-max(0.,d-2.)*(_Kind==8?.044:.068));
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
 color+=float3(.022,.135,.22)*abyss*exp(-d*.062);
 if(_Kind==1||_Kind==0)color+=abyss*float3(.032,.11,.194)*smoothstep(.23,.72,s)*saturate(.4+lam)*exp(-d*.046);
 
 if(_Kind==10||_Kind==11){
  float pulse=.76+.23*sin(t*(_Kind==10?3.3:1.3)+(_Kind==10?0.:i.w.x*.74+i.w.z));
  color=lerp(tint*(.84+.54*pulse),color,smoothstep(5.,_Kind==10?40.:30.,d));
  if(_Kind==10)color*=.74+.26*saturate(dot(N,L));
 
 }
 return float4(pow(saturate(color),2.2),1);
}
ENDHLSL
}
}
}
