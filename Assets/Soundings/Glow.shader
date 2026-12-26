Shader "StillSea/SoundingsGlow"{
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Pass {
   Cull Off ZWrite Off Blend One One
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float _FathomTime;
   struct In {float3 pos:POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
   struct Out {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 c:TEXCOORD1;};
   Out vert(In i){
    Out o;float3 eye=TransformWorldToView(i.pos);
    float r=i.col.a;float depth=-eye.z;
    eye.xy+=i.uv*r;eye.z+=r*.21;
    o.pos=mul(UNITY_MATRIX_P,float4(eye,1));o.uv=i.uv;
    float k=(.73+.26*sin(_FathomTime*1.64+i.pos.x*.87+i.pos.z*.76));
    o.c=i.col.rgb*k*smoothstep(.2,2.,depth)*(1-smoothstep(8.,29.,depth));return o;
   }
   half4 frag(Out i):SV_Target{
    float r=dot(i.uv,i.uv);
    return half4(i.c*(.31*exp(-38*r)+.063*exp(-5*r))*saturate(1-r),0);
   }
   ENDHLSL
  }
 }
}
