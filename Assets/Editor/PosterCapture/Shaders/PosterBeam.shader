Shader "Hidden/PosterCapture/Beam"
{
 Properties{_BaseColor("Colour",Color)=(1,.75,.45,.04)}
 SubShader
 {
  Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
  Pass
  {
   Blend SrcAlpha One ZWrite Off Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;float2 uv:TEXCOORD2;};
   CBUFFER_START(UnityPerMaterial) float4 _BaseColor; CBUFFER_END
   V vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.w=TransformObjectToWorld(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;return o;}
   half4 frag(V i):SV_Target{float edge=pow(abs(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w))),.65);float fade=pow(1-saturate(i.uv.y),.65)*smoothstep(0,.04,i.uv.y);float noise=.8+.2*sin(i.w.y*3+sin(i.w.z*.7));return half4(_BaseColor.rgb,_BaseColor.a*edge*fade*noise);}
   ENDHLSL
  }
 }
}
