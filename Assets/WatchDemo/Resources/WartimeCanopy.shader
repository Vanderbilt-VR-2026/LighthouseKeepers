Shader "Lighthouse/Flare lit canopy"
{
 Properties { _BaseColor("Cloth",Color)=(.82,.85,.73,1) }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass
  {
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    half4 _BaseColor;
   CBUFFER_END
   struct A { float4 position:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct V { float4 position:SV_POSITION;half3 normal:TEXCOORD0;float2 uv:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO };
   V vert(A i){V o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.position=TransformObjectToHClip(i.position.xyz);o.normal=TransformObjectToWorldNormal(i.normal);o.uv=i.uv;return o;}
   half4 frag(V i):SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    // The flare directly beneath lights the fabric through the night fog.
    half illumination=.55+.45*abs(normalize(i.normal).y);
    half seam=smoothstep(.015,.055,min(frac(i.uv.x*12),1-frac(i.uv.x*12)));
    return half4(_BaseColor.rgb*illumination*lerp(.60,1,seam),1);
   }
   ENDHLSL
  }
 }
}
