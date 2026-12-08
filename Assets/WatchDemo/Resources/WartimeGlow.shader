Shader "Lighthouse/Camera facing signal glow" {
Properties { _BaseColor("Colour",Color)=(.95,1,.85,.85) }
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
Pass { Blend SrcAlpha One ZWrite Off Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _BaseColor;
CBUFFER_END
struct A {float4 p:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
V vert(A i){V o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);float3 center=TransformObjectToWorld(float3(0,0,0));float scale=length(TransformObjectToWorldDir(float3(1,0,0),false));float3 offset=mul(UNITY_MATRIX_I_V,float4(i.p.xy*scale,0,0)).xyz;o.p=TransformWorldToHClip(center+offset);o.uv=i.uv;return o;}
half4 frag(V i):SV_Target{UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);half a=pow(saturate(1-length(i.uv*2-1)),2);return half4(_BaseColor.rgb,_BaseColor.a*a);}
ENDHLSL
} } }
