Shader "Hidden/PosterCapture/Mist"
{
 Properties{_BaseColor("Colour",Color)=(.6,.7,.8,.06) _Seed("Seed",Float)=0}
 SubShader
 {
  Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent"}
  Pass
  {
   Blend SrcAlpha One
   ZWrite Off Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;};
   CBUFFER_START(UnityPerMaterial) float4 _BaseColor;float _Seed; CBUFFER_END
   V vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.uv=a.uv;o.world=TransformObjectToWorld(a.p.xyz);return o;}
   half4 frag(V i):SV_Target
   {float2 d=(i.uv-.5)*2;float edge=pow(saturate(1-dot(d,d)),2);float n=.7+.3*sin(i.uv.x*31+sin(i.uv.y*19+_Seed));return half4(_BaseColor.rgb,_BaseColor.a*edge*n);}
   ENDHLSL
  }
 }
}
