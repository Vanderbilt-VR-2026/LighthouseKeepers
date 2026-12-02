Shader "Hidden/PosterCapture/BoxDownsample"
{
    Properties { _MainTex("HDR frame",2D)="black"{} _Samples("Supersampling",Int)=2 }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;float4 _MainTex_TexelSize;int _Samples;
            float4 frag(v2f_img i):SV_Target
            {
                int count=clamp(_Samples,1,3);float4 result=0;
                for(int y=0;y<3;y++)for(int x=0;x<3;x++)if(x<count&&y<count)
                    result+=tex2D(_MainTex,i.uv+(float2(x,y)-(count-1)*.5)*_MainTex_TexelSize.xy);
                return result/(count*count);
            }
            ENDCG
        }
    }
}
