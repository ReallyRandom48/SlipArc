Shader "SlipArc/Ribbon" {
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Cull Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile_fog
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Attributes {
    float4 positionOS:POSITION;
    half4 color:COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Out { float4 pos:SV_POSITION; half4 color:COLOR; half fog:TEXCOORD0; };
   Out Vert(Attributes a){
    UNITY_SETUP_INSTANCE_ID(a);
    Out o;
    o.pos=TransformObjectToHClip(a.positionOS.xyz);
    o.color=a.color;
    o.fog=ComputeFogFactor(o.pos.z);
    return o;
   }
   half4 Frag(Out i):SV_Target{
    half3 c=i.color.rgb;
    #if !defined(UNITY_COLORSPACE_GAMMA)
     c=c*c;
    #endif
    c*=1+0.6*step(0.94,max(c.r,max(c.g,c.b)));
    return half4(MixFog(c,i.fog),1);
   }
   ENDHLSL
  }
 }
}
