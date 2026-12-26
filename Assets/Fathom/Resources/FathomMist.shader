Shader "StillSea/FathomMist" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct In {float3 p:POSITION; float2 uv:TEXCOORD0;float4 c:COLOR;};
  struct Out {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
  Out vert(In i){Out o;o.p=TransformObjectToHClip(i.p);o.uv=i.uv;o.c=i.c;return o;}
  half4 frag(Out i):SV_Target {
   float2 u=i.uv;
   float radius=length(u);
   float rim=smoothstep(.41,.78,radius)*(1-smoothstep(.78,1.,radius));
   float shine=1-smoothstep(.05,.42,length(u-float2(-.27,.48)));
   return half4(.46,.91,1,saturate((.52*rim+.87*shine+.045)*i.c.a*(1-smoothstep(.85,.99,radius))));
  }
  ENDHLSL
 }
 }
}
