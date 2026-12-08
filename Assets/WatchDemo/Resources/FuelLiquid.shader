Shader "Lighthouse/Fuel liquid"
{
 Properties { _Droplet("Droplet",Float)=0 }
 SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
 Pass { Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half _Droplet;
 CBUFFER_END
 struct A {float4 positionOS:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct V {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 V vert(A a){V o;UNITY_SETUP_INSTANCE_ID(a);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.positionCS=TransformObjectToHClip(a.positionOS.xyz);o.uv=a.uv;o.color=a.color;return o;}
 half4 frag(V i):SV_Target {
  UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
  half rim=saturate(1-abs(i.uv.y*2-1));half drop=saturate(1-length(i.uv*2-1));
  half alpha=lerp(pow(rim,.5)*(.8+.2*sin(i.uv.x*36-_Time.y*19)),smoothstep(0,.3,drop),_Droplet);
  half glint=pow(saturate(1-abs(i.uv.y-.34)*8),8);
  return half4(lerp(half3(.62,.31,.075),half3(1,.92,.61),glint*.8+rim*.2)*i.color.rgb,alpha*.83*i.color.a);
 }
 ENDHLSL
 }}
}
